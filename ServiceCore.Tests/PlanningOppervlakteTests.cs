using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;
using ServiceCore.Planning;
using Xunit;

/// <summary>De voorgestelde vloeroppervlakte per bouwlaag bij het aanpassen van een planning.</summary>
public class PlanningOppervlakteTests
{
    private class TestDb : cpmRunningContext
    {
        private readonly string _naam = Guid.NewGuid().ToString();
        protected override void OnConfiguring(DbContextOptionsBuilder b) => b.UseInMemoryDatabase(_naam)
            .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning));
    }

    private static async Task<List<double>> Oppervlaktes(int bouwlagen, params (int Type, int? Verdieping, decimal M2)[] eenheden)
    {
        var db = new TestDb();
        db.ProjectSjabloon.Add(new ProjectSjabloon { Id = 1, Naam = "S", IsActief = true, PlanningSjabloonId = 1 });
        db.PlanningSjabloon.Add(new PlanningSjabloon { Id = 1, Naam = "P" });
        db.Project.Add(new Project { ProjectId = 1, ProjectName = "x" });
        db.Set<UnitTypes>().AddRange(new UnitTypes { Id = 1, Name = "Appartement", GroupId = 1 }, new UnitTypes { Id = 2, Name = "Berging", GroupId = 2 });
        var id = 0;
        foreach (var e in eenheden) db.Units.Add(new Units { Id = ++id, ProjectId = 1, Name = "e" + id, TypeId = e.Type, Level = e.Verdieping, Surface = e.M2 });
        await db.SaveChangesAsync();
        var c = await new ProjectSjabloonService(db, null!, null!, null!).AanpassingContext(1, 1, new ProjectSjabloonAntwoorden { Verdiepingen = bouwlagen });
        return c.Oppervlaktes;
    }

    [Fact]
    public async Task Toepassen_vervangt_de_hoofdplanning_met_de_oppervlaktes_en_wijzigingen_van_het_voorstel()
    {
        var db = new TestDb();
        var blok = new PlanningSjabloonBlok { Id = 1, Naam = "Ruwbouw", Volgorde = 1 };
        blok.Taken.Add(new PlanningSjabloonTaak { Id = 1, Code = "METS", Naam = "Metselwerk", Duur = 20, NormM2PerDag = 10, NormBasis = 0, Volgorde = 1 });
        blok.Taken.Add(new PlanningSjabloonTaak { Id = 2, Code = "SCHILDER", Naam = "Schilderwerk", Duur = 10, Volgorde = 2 });
        var sjabloon = new PlanningSjabloon { Id = 1, Naam = "P", IsActief = true };
        sjabloon.Blokken.Add(blok);
        db.PlanningSjabloon.Add(sjabloon);
        db.ProjectSjabloon.Add(new ProjectSjabloon { Id = 1, Naam = "S", IsActief = true, PlanningSjabloonId = 1 });
        db.Project.Add(new Project { ProjectId = 1, ProjectName = "x" });
        db.Units.Add(new Units { Id = 1, ProjectId = 1, Name = "e1" });
        await db.SaveChangesAsync();
        var svc = new ProjectSjabloonService(db, new PlanningService(db), null!, null!);
        ProjectSjabloonAntwoorden Antwoorden() => new() { Verdiepingen = 1, EenPlanningVoorAlles = true, InHoofdplanning = true, VervangPlanning = true };

        Assert.True((await svc.Toepassen(1, 1, Antwoorden(), null)).Ok);
        var metVoorstel = Antwoorden();
        metVoorstel.Oppervlaktes = new() { 300 };
        metVoorstel.Aanpassingen = new PlanningAanpassingen { Taken = { new() { Code = "SCHILDER", Weglaten = true, Aan = true } } };
        var res = await svc.Toepassen(1, 1, metVoorstel, null);

        Assert.True(res.Ok, res.Fout);
        var secties = await db.PlanningSectie.Where(s => s.IsActief).Select(s => s.Id).ToListAsync();
        var taak = Assert.Single(await db.PlanningTaak.Where(t => secties.Contains(t.PlanningSectieId)).ToListAsync());
        Assert.Equal(("Metselwerk", 30), (taak.Naam, taak.Duur));
    }

    [Fact]
    public async Task Bij_een_planning_per_woning_rekenen_de_normen_met_de_oppervlakte_van_die_woning()
    {
        var db = new TestDb();
        var blok = new PlanningSjabloonBlok { Id = 1, Naam = "Ruwbouw", Volgorde = 1 };
        blok.Taken.Add(new PlanningSjabloonTaak { Id = 1, Code = "METS", Naam = "Metselwerk", Duur = 15, NormM2PerDag = 10, NormBasis = 0, Volgorde = 1 });
        var sjabloon = new PlanningSjabloon { Id = 1, Naam = "Woning", IsActief = true };
        sjabloon.Blokken.Add(blok);
        db.PlanningSjabloon.Add(sjabloon);
        db.ProjectSjabloon.Add(new ProjectSjabloon { Id = 1, Naam = "S", IsActief = true, PlanningSjabloonId = 1 });
        db.Project.Add(new Project { ProjectId = 1, ProjectName = "x" });
        db.Units.Add(new Units { Id = 1, ProjectId = 1, Name = "A", Surface = 100 });
        db.Units.Add(new Units { Id = 2, ProjectId = 1, Name = "B" });   // zonder oppervlakte: vaste duur
        await db.SaveChangesAsync();

        var res = await new ProjectSjabloonService(db, new PlanningService(db), null!, null!).Toepassen(1, 1, new ProjectSjabloonAntwoorden { Verdiepingen = 1 }, null);

        Assert.True(res.Ok, res.Fout);
        Assert.Equal(new[] { 12, 15 }, await db.PlanningTaak.OrderBy(x => x.Id).Select(x => x.Duur).ToListAsync());
    }

    [Fact]
    public async Task Elke_bouwlaag_telt_haar_eigen_appartementen_zonder_bergingen()
        => Assert.Equal(new double[] { 230, 460, 115 }, await Oppervlaktes(3, (1, 0, 100), (1, 0, 100), (1, 1, 400), (1, 2, 60), (1, 5, 40), (2, 0, 500)));

    [Theory]
    [InlineData(null, null)]   // verdiepingen niet ingevuld
    [InlineData(0, 0)]         // woningen: alles op verdieping 0, maar twee bouwlagen
    public async Task Zonder_bruikbare_verdiepingen_wordt_het_totaal_gelijk_verdeeld(int? a, int? b)
        => Assert.Equal(new double[] { 115, 115 }, await Oppervlaktes(2, (1, a, 100), (1, b, 100)));
}
