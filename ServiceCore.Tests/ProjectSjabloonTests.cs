using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory.Infrastructure.Internal;
using ServiceCore.Planning;
using Xunit;

/// <summary>Projectsjablonen: beheer en toepassen (vult enkel aan wat nog leeg is).</summary>
public class ProjectSjabloonTests
{
    private class TestDb : cpmRunningContext
    {
        private readonly string _name;
        public TestDb(string name) { _name = name; }
        protected override void OnConfiguring(DbContextOptionsBuilder b)
            => b.UseInMemoryDatabase(_name).ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
    }

    /// <summary>Maakt enkel een leeg traject aan; de echte opbouw uit een sjabloon is getest bij de trajecttests.</summary>
    private sealed class TrajectDubbel : ITrajectInstantiationService
    {
        private readonly cpmRunningContext _db;
        public TrajectDubbel(cpmRunningContext db) { _db = db; }
        public async Task<Projecttraject> Instantiate(BOCore.TrajectInstantiatieBO dto, string? userId)
        {
            var t = new Projecttraject { ProjectId = dto.ProjectId, Naam = "Traject", TrajectSjabloonId = dto.TrajectSjabloonId };
            _db.Projecttraject.Add(t);
            await _db.SaveChangesAsync();
            return t;
        }
        public Task<int> SyncMissing(int projecttrajectId, string? userId) => Task.FromResult(0);
        public Task<TrajectSyncPreview?> PreviewSync(int projecttrajectId) => Task.FromResult<TrajectSyncPreview?>(null);
        public Task<int> ApplySync(int projecttrajectId, IReadOnlyCollection<string> keys, string? userId) => Task.FromResult(0);
    }

    private const int ProjectId = 1;

    private static (ProjectSjabloonService Svc, TestDb Db, int SjabloonId) Maak(bool metTraject = true)
    {
        var db = new TestDb(Guid.NewGuid().ToString());
        db.Project.Add(new Project { ProjectId = ProjectId, ProjectName = "Verkaveling", StartDateConstruction = new DateOnly(2026, 11, 16) });
        // planningssjabloon met een taak die de code VLOER draagt
        var ps = new PlanningSjabloon { Naam = "Woning", IsActief = true, CreatedDate = DateTime.UtcNow };
        var blok = new PlanningSjabloonBlok { Naam = "Ruwbouw", Volgorde = 10 };
        blok.Taken.Add(new PlanningSjabloonTaak { Naam = "Vloerplaat gieten", Code = "VLOER", Duur = 3, Volgorde = 10 });
        ps.Blokken.Add(blok);
        db.PlanningSjabloon.Add(ps);
        db.TrajectSjabloon.Add(new TrajectSjabloon { Id = 50, Naam = "Standaardtraject", IsActief = true });
        var ss = new SchijfSjabloon { Naam = "Woning schijven", IsActief = true, CreatedDate = DateTime.UtcNow };
        ss.Schijven.Add(new SchijfSjabloonSchijf { Volgorde = 10, Naam = "Bij het gieten van de vloerplaat", PlanningCode = "VLOER", Gewicht = 1 });
        ss.Schijven.Add(new SchijfSjabloonSchijf { Volgorde = 20, Naam = "Bij de voorlopige oplevering", VastPercentage = 5 });
        db.SchijfSjabloon.Add(ss);
        db.SaveChanges();
        db.ProjectSjabloon.Add(new ProjectSjabloon { Naam = "Rijwoning", IsActief = true, CreatedDate = DateTime.UtcNow, PlanningSjabloonId = ps.Id, TrajectSjabloonId = metTraject ? 50 : null, SchijfSjabloonId = ss.Id });
        // twee eenheden zonder planning, één groep met de standaardschijf
        db.Units.Add(new Units { Id = 11, Name = "Woning 1", ProjectId = ProjectId });
        db.Units.Add(new Units { Id = 12, Name = "Woning 2", ProjectId = ProjectId });
        db.InvoicingPaymentGroup.Add(new InvoicingPaymentGroup { Id = 5, Name = "Woningen", ProjectId = ProjectId });
        db.InvoicingPaymentStages.Add(new InvoicingPaymentStages { Id = 101, GroupId = 5, Name = "Bij de voorlopige oplevering (ontvangst van de sleutels)", Percentage = 100 });
        db.UnitConstructionValue.Add(new UnitConstructionValue { UnitId = 11, PaymentGroupId = 5, ValueSold = 1 });
        db.UnitConstructionValue.Add(new UnitConstructionValue { UnitId = 12, PaymentGroupId = 5, ValueSold = 1 });
        db.SaveChanges();
        var sjabloonId = db.ProjectSjabloon.Single().Id;
        var schijven = new SchijfSjabloonService(db);
        var svc = new ProjectSjabloonService(db, new PlanningService(db), new TrajectDubbel(db), schijven);
        return (svc, db, sjabloonId);
    }

    [Fact]
    public async Task Het_voorbeeld_beschrijft_wat_er_zou_gebeuren_en_bewaart_niets()
    {
        var (svc, db, id) = Maak();
        var r = await svc.Voorbeeld(ProjectId, id, new ProjectSjabloonAntwoorden { Verdiepingen = 1 });
        Assert.True(r.Ok, r.Fout);
        Assert.Contains(r.Stappen, s => s.StartsWith("Planning") && s.Contains("Woning 1") && s.Contains("Woning 2"));
        Assert.Contains(r.Stappen, s => s.StartsWith("Traject"));
        Assert.Contains(r.Stappen, s => s.StartsWith("Schijven"));
        Assert.Equal(new[] { 95m, 5m }, r.Schijven.Select(x => x.Percentage).ToArray());
        Assert.Empty(db.BouwPlanning);
        Assert.Empty(db.Projecttraject);
        Assert.Single(db.InvoicingPaymentStages);       // de standaardschijf staat er nog
    }

    [Fact]
    public async Task Toepassen_maakt_planning_per_eenheid_traject_en_schijven_en_hangt_de_schijf_aan_de_taak()
    {
        var (svc, db, id) = Maak();
        var r = await svc.Toepassen(ProjectId, id, new ProjectSjabloonAntwoorden { Verdiepingen = 1 }, "u1");
        Assert.True(r.Ok, r.Fout);
        Assert.Equal(2, db.BouwPlanning.Count(b => !b.IsHoofd));
        Assert.Single(db.Projecttraject);
        var stages = db.InvoicingPaymentStages.OrderBy(s => s.Id).ToList();
        Assert.Equal(2, stages.Count);
        Assert.Equal(new[] { 95m, 5m }, stages.Select(s => s.Percentage).ToArray());
        Assert.Equal("VLOER", stages[0].PlanningCode);
        // elke planning (woning) heeft de schijf aan haar eigen taak met code VLOER hangen
        var koppelingen = db.PlanningSchijfKoppeling.Where(k => k.PaymentStageId == stages[0].Id).ToList();
        Assert.Equal(2, koppelingen.Count);
        Assert.Equal(2, koppelingen.Select(k => k.BouwPlanningId).Distinct().Count());
        Assert.All(koppelingen, k => Assert.NotNull(k.TaakId));
    }

    [Fact]
    public async Task Een_gebouw_krijgt_een_planning_voor_alle_eenheden()
    {
        var (svc, db, id) = Maak();
        var r = await svc.Toepassen(ProjectId, id, new ProjectSjabloonAntwoorden { Verdiepingen = 3, EenPlanningVoorAlles = true }, "u1");
        Assert.True(r.Ok, r.Fout);
        var plan = Assert.Single(db.BouwPlanning.Where(b => !b.IsHoofd).ToList());
        Assert.Equal(2, db.BouwPlanningEenheid.Count(e => e.BouwPlanningId == plan.Id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]   // in de hoofdplanning hangen geen eenheden: toch tellen alle hoofdeenheden van het project mee
    public async Task Dagen_per_eenheid_tellen_alle_hoofdeenheden_van_een_gebouw(bool inHoofdplanning)
    {
        var (svc, db, id) = Maak();
        db.PlanningSjabloonTaak.Single().DuurPerEenheid = 2m;
        db.UnitTypes.Add(new UnitTypes { Id = 90, Name = "Parking", GroupId = 2 });
        db.Units.Add(new Units { Id = 13, Name = "Parking 1", ProjectId = ProjectId, TypeId = 90 });   // telt niet mee
        if (inHoofdplanning) db.BouwPlanning.Add(new BouwPlanning { ProjectId = ProjectId, Naam = "Hoofdplanning", IsHoofd = true, IsActief = true, CreatedDate = DateTime.UtcNow });
        db.SaveChanges();

        var r = await svc.Toepassen(ProjectId, id, new ProjectSjabloonAntwoorden { Verdiepingen = 1, EenPlanningVoorAlles = true, InHoofdplanning = inHoofdplanning }, "u1");

        Assert.True(r.Ok, r.Fout);
        Assert.Equal(inHoofdplanning, db.BouwPlanning.Single(b => db.PlanningSectie.Any(s => s.BouwPlanningId == b.Id)).IsHoofd);
        Assert.Equal(4, db.PlanningTaak.Single().Duur);   // 2 dagen x 2 woningen
    }

    [Fact]
    public async Task Een_sjabloon_met_blokken_per_bouwlaag_is_een_gebouw_en_woningen_niet()
    {
        var (svc, db, id) = Maak();
        Assert.False((await svc.Keuzes()).First(k => k.Id == id).IsGebouw);
        foreach (var blok in db.PlanningSjabloonBlok) blok.Herhaling = 1;
        db.SaveChanges();
        Assert.True((await svc.Keuzes()).First(k => k.Id == id).IsGebouw);
    }

    [Fact]
    public async Task De_keuze_en_de_antwoorden_worden_op_het_project_bewaard_en_het_traject_wordt_meteen_aangemaakt()
    {
        var (svc, db, id) = Maak();
        var leeg = await svc.ProjectKeuze(ProjectId);
        Assert.Null(leeg.SjabloonId);

        var r = await svc.BewaarProjectKeuze(ProjectId, id, new ProjectSjabloonAntwoorden { Verdiepingen = 3, Kelder = true, Dak = "plat", Terrassen = new() { 1, 3 }, Gevelafwerkingen = new() { "steen", "pleister" } }, true, "u1");
        Assert.True(r.Ok, r.Fout);
        Assert.Single(db.Projecttraject);                                        // het traject is meteen aangemaakt
        Assert.False(db.PlanningSectie.Any());                                   // planning blijft een bewuste actie
        Assert.Equal(100m, db.InvoicingPaymentStages.Single().Percentage);       // schijven ook

        var k = await svc.ProjectKeuze(ProjectId);
        Assert.Equal(id, k.SjabloonId);
        Assert.Equal("Rijwoning", k.SjabloonNaam);
        Assert.Equal(3, k.Antwoorden.Verdiepingen);
        Assert.True(k.Antwoorden.Kelder);
        Assert.Equal("plat", k.Antwoorden.Dak);
        Assert.Equal(new[] { 1, 3 }, k.Antwoorden.Terrassen);
        Assert.Equal(new[] { "steen", "pleister" }, k.Antwoorden.Gevelafwerkingen);
        Assert.True(k.HeeftTraject);
        Assert.False(k.HeeftPlanning);
    }

    [Fact]
    public async Task Een_tweede_keer_bewaren_past_enkel_de_antwoorden_aan_en_maakt_geen_tweede_traject()
    {
        var (svc, db, id) = Maak();
        await svc.BewaarProjectKeuze(ProjectId, id, new ProjectSjabloonAntwoorden { Verdiepingen = 2 }, true, "u1");
        var r = await svc.BewaarProjectKeuze(ProjectId, id, new ProjectSjabloonAntwoorden { Verdiepingen = 4 }, true, "u1");
        Assert.True(r.Ok, r.Fout);
        Assert.Single(db.Projecttraject);
        Assert.Equal(4, (await svc.ProjectKeuze(ProjectId)).Antwoorden.Verdiepingen);
        Assert.Contains(r.Opmerkingen, o => o.Contains("al een traject"));
    }

    [Fact]
    public async Task Zonder_traject_te_maken_en_bij_het_wissen_van_de_keuze()
    {
        var (svc, db, id) = Maak();
        var r = await svc.BewaarProjectKeuze(ProjectId, id, new ProjectSjabloonAntwoorden { Verdiepingen = 2 }, false, "u1");
        Assert.True(r.Ok, r.Fout);
        Assert.Empty(db.Projecttraject);
        Assert.Equal(id, (await svc.ProjectKeuze(ProjectId)).SjabloonId);
        Assert.True((await svc.BewaarProjectKeuze(ProjectId, null, null, false, "u1")).Ok);
        Assert.Null((await svc.ProjectKeuze(ProjectId)).SjabloonId);
        Assert.False((await svc.BewaarProjectKeuze(ProjectId, 9999, null, false, "u1")).Ok);   // onbekend sjabloon
    }

    [Fact]
    public async Task Wat_al_bestaat_blijft_ongemoeid()
    {
        var (svc, db, id) = Maak();
        // traject bestaat al, een schijf van de groep is gefactureerd, woning 1 heeft al een planning
        db.Projecttraject.Add(new Projecttraject { ProjectId = ProjectId, Naam = "Bestaand" });
        db.InvoicesDetails.Add(new InvoicesDetails { LineType = "Stages", PaymentStageId = 101, UnitId = 11 });
        var bp = new BouwPlanning { ProjectId = ProjectId, Naam = "Woning 1", IsActief = true, IsHoofd = false };
        db.BouwPlanning.Add(bp); db.SaveChanges();
        db.BouwPlanningEenheid.Add(new BouwPlanningEenheid { BouwPlanningId = bp.Id, UnitId = 11 }); db.SaveChanges();

        var r = await svc.Toepassen(ProjectId, id, new ProjectSjabloonAntwoorden { Verdiepingen = 1 }, "u1");
        Assert.True(r.Ok, r.Fout);
        Assert.Single(db.Projecttraject);                                    // geen tweede traject
        Assert.Single(db.InvoicingPaymentStages);                            // gefactureerde groep blijft zoals ze was
        Assert.Equal(100m, db.InvoicingPaymentStages.Single().Percentage);
        Assert.Equal(1, db.BouwPlanning.Count(b => !b.IsHoofd && b.Naam == "Woning 2"));   // enkel woning 2 kreeg een planning
        Assert.Contains(r.Opmerkingen, o => o.Contains("traject"));
        Assert.Contains(r.Opmerkingen, o => o.Contains("ongemoeid"));
        // per groep wat blijft en waarom
        Assert.Contains(r.Opmerkingen, o => o.StartsWith("Groep") && o.Contains("blijft ongemoeid") && o.Contains("gefactureerd"));
    }

    [Fact]
    public async Task Beheer_bewaren_valideren_en_verwijderen()
    {
        var (svc, db, id) = Maak();
        var fout = await svc.Bewaar(new ProjectSjabloonBewerk { Naam = "" }, "u1");
        Assert.False(fout.Ok);
        Assert.Contains(fout.Fouten, f => f.Contains("naam"));
        Assert.Contains(fout.Fouten, f => f.Contains("minstens één sjabloon"));

        var bestaand = await svc.Haal(id);
        Assert.Equal("Rijwoning", bestaand!.Naam);
        Assert.Contains((await svc.Bewaar(new ProjectSjabloonBewerk { Naam = "Rijwoning", SchijfSjabloonId = bestaand.SchijfSjabloonId }, "u1")).Fouten, f => f.Contains("bestaat al"));

        var nieuw = await svc.Bewaar(new ProjectSjabloonBewerk { Naam = "Appartementsgebouw", SchijfSjabloonId = bestaand.SchijfSjabloonId, StandaardVerdiepingen = 4, StandaardDak = "Plat" }, "u1");
        Assert.True(nieuw.Ok, string.Join(" ", nieuw.Fouten));
        Assert.Equal("plat", (await svc.Haal(nieuw.Id))!.StandaardDak);
        Assert.Equal(2, (await svc.Keuzes()).Count);
        Assert.Null(await svc.ZetActief(nieuw.Id, false, "u1"));
        Assert.Single(await svc.Keuzes());
        Assert.Null(await svc.Verwijder(nieuw.Id));
        Assert.Null(await svc.Haal(nieuw.Id));
    }

    [Fact]
    public void Een_schijf_met_voorwaarde_komt_enkel_voor_bij_dat_gebouw()
    {
        var invoer = new[]
        {
            new SchijfInvoer("Ruwbouw", null, null, 1m, false),
            new SchijfInvoer("Kelder gieten", null, null, 1m, false, "kelder", "ja"),
            new SchijfInvoer("Dakstoel", null, null, 1m, false, "dak", "hellend"),
            new SchijfInvoer("Oplevering", null, 5m, 1m, false),
        };
        Assert.Equal(new[] { "Ruwbouw", "Oplevering" }, SchijfSjabloonUitrol.Rol(5m, invoer, 1).Schijven.Select(s => s.Naam).ToArray());
        Assert.Equal(new[] { "Ruwbouw", "Kelder gieten", "Dakstoel", "Oplevering" }, SchijfSjabloonUitrol.Rol(5m, invoer, 1, kelder: true, dak: "hellend").Schijven.Select(s => s.Naam).ToArray());
        Assert.Equal(new[] { "Ruwbouw", "Oplevering" }, SchijfSjabloonUitrol.Rol(5m, invoer, 1, kelder: false, dak: "plat").Schijven.Select(s => s.Naam).ToArray());
    }

    [Fact]
    public async Task De_context_voor_de_AI_bevat_sjablonen_en_aantallen_maar_geen_namen_van_eenheden()
    {
        var (svc, db, sjabloonId) = Maak();
        db.Project.First(p => p.ProjectId == ProjectId).ExecutionDays = 300;
        db.SaveChanges();
        var ctx = await svc.AiContext(ProjectId);
        Assert.Equal(2, ctx.AantalEenheden);
        Assert.Equal(300, ctx.MaxWerkdagen);
        var k = Assert.Single(ctx.Keuzes);
        Assert.Equal(sjabloonId, k.Id);
        var bericht = ServiceCore.Planning.ProjectSjabloonAiVerwerker.BouwBericht("Een woning.", ctx);
        Assert.DoesNotContain("Woning 1", bericht);
        Assert.DoesNotContain("Verkaveling", bericht);   // de projectnaam gaat niet mee
    }

    [Fact]
    public async Task De_controle_rekent_de_duur_met_de_voorgangers_en_vergelijkt_met_de_uitvoeringstermijn()
    {
        var (svc, db, sjabloonId) = Maak();
        // Twee blokken die op elkaar wachten: 3 + 5 werkdagen. Zonder voorgangers zou de duur 5 zijn.
        var ps = db.PlanningSjabloon.Single();
        var blok = ps.Blokken.Single();
        var b = blok.Taken.Single();
        var tweede = new DALCore.Models.PlanningSjabloonTaak { Naam = "Afdek", Code = "AFDEK", Duur = 5, Volgorde = 20 };
        tweede.Voorgangers.Add(new DALCore.Models.PlanningSjabloonVoorganger { VoorgangerCode = "VLOER" });
        blok.Taken.Add(tweede);
        db.SaveChanges();

        var tekst = await svc.Controle(ProjectId, sjabloonId, new ProjectSjabloonAntwoorden { Verdiepingen = 1, EenPlanningVoorAlles = true });
        Assert.NotNull(tekst);
        Assert.Contains("ongeveer 8 werkdagen", tekst);
        Assert.Contains("nog geen uitvoeringstermijn", tekst);

        db.Project.First(p => p.ProjectId == ProjectId).ExecutionDays = 6;
        db.SaveChanges();
        var boven = await svc.Controle(ProjectId, sjabloonId, new ProjectSjabloonAntwoorden { Verdiepingen = 1, EenPlanningVoorAlles = true });
        Assert.Contains("2 werkdagen boven", boven);
        db.Project.First(p => p.ProjectId == ProjectId).ExecutionDays = 10;
        db.SaveChanges();
        var onder = await svc.Controle(ProjectId, sjabloonId, new ProjectSjabloonAntwoorden { Verdiepingen = 1, EenPlanningVoorAlles = true });
        Assert.Contains("2 werkdagen marge", onder);
    }
}
