using System.Text.Json;
using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory.Infrastructure.Internal;
using Microsoft.Extensions.Configuration;
using ServiceCore.Planning;
using Xunit;

/// <summary>Deadlinewaarschuwingen (E5): de regels, de bewaarde stand en de mail aan de projectleider.</summary>
public class PlanningDeadlineTests
{
    private class TestDb : cpmRunningContext
    {
        private readonly string _name;
        public TestDb(string name) { _name = name; }
        protected override void OnConfiguring(DbContextOptionsBuilder b)
            => b.UseInMemoryDatabase(_name).ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
    }

    private sealed class MailDubbel : IEmailSender
    {
        public List<(string Aan, string Onderwerp, string Body)> Verzonden { get; } = new();
        public bool Faalt { get; set; }
        public Task SendEmailAsync(string toEmail, string subject, string htmlMessage, IEnumerable<EmailAttachment>? attachments = null, string? cc = null, string? bcc = null, string? fromEmail = null, string? replyTo = null)
        {
            if (Faalt) throw new InvalidOperationException("geen mailserver");
            Verzonden.Add((toEmail, subject, htmlMessage));
            return Task.CompletedTask;
        }
    }

    private const int ProjectId = 1;
    private static readonly WerkKalender Kal = new(Array.Empty<DateOnly>(), Array.Empty<DateOnly>());
    private static readonly DateOnly Maandag = new(2026, 11, 16);

    private static DeadlinePlanning Plan(int id, string naam, DateOnly einde, bool hoofd = false, params int[] eenheden)
        => new(id, naam, hoofd, einde, eenheden);

    private static List<PlanningDeadline> Bereken(DateOnly? deadline, IReadOnlyList<DeadlinePlanning> plannings, params DeadlineKlant[] klanten)
        => PlanningDeadlines.Bereken(Kal, false, deadline, plannings, klanten);

    [Fact]
    public void Vanaf_tien_werkdagen_marge_geeft_niets()
    {
        var einde = Kal.Voeg(Maandag, 19);
        Assert.Empty(Bereken(Kal.Voeg(einde, 10), new[] { Plan(1, "Hoofdplanning", einde, true) }));
    }

    [Theory]
    [InlineData(9, 9)]
    [InlineData(1, 1)]
    [InlineData(0, 0)]
    public void Minder_dan_tien_werkdagen_marge_is_krap(int tussen, int marge)
    {
        var einde = Kal.Voeg(Maandag, 20);
        var deadline = tussen == 0 ? einde : Kal.Voeg(einde, tussen);
        var d = Assert.Single(Bereken(deadline, new[] { Plan(1, "Hoofdplanning", einde, true) }));
        Assert.Equal((PlanningDeadlineErnst.Krap, marge), (d.Ernst, d.Marge));
    }

    [Fact]
    public void Een_einde_na_de_deadline_is_te_laat_en_noemt_de_plannings_die_uitlopen()
    {
        var deadline = new DateOnly(2026, 11, 20);
        var d = Assert.Single(Bereken(deadline, new[]
        {
            Plan(1, "Hoofdplanning", new DateOnly(2026, 11, 18), true),
            Plan(2, "Woning 1", new DateOnly(2026, 11, 20)),
            Plan(3, "Woning 2", new DateOnly(2026, 11, 25)),
        }));
        Assert.Equal((PlanningDeadlineErnst.TeLaat, -3, "Woning 2"), (d.Ernst, d.Marge, d.Plannings));
        Assert.Contains("3 werkdagen te laat", d.Tekst);
    }

    [Fact]
    public void Een_koper_wordt_vergeleken_met_de_planning_van_zijn_woning_en_niet_met_het_hele_project()
    {
        var plannings = new[]
        {
            Plan(2, "Woning 1", new DateOnly(2026, 11, 20), false, 11),
            Plan(3, "Woning 2", new DateOnly(2027, 3, 1), false, 12),
        };
        var deadline = new DateOnly(2026, 11, 18);
        var uit = Bereken(null, plannings, new DeadlineKlant(5, "Peeters", deadline, new[] { 11 }), new DeadlineKlant(6, "Maes", new DateOnly(2027, 6, 1), new[] { 12 }));
        var d = Assert.Single(uit);
        Assert.Equal(("klant:5", new DateOnly(2026, 11, 20), -2, "Woning 1", (int?)2), (d.Sleutel, d.Einde, d.Marge, d.Plannings, d.BouwPlanningId));
    }

    [Fact]
    public void Een_koper_zonder_eigen_planning_volgt_het_einde_van_het_project()
    {
        var d = Assert.Single(Bereken(null, new[] { Plan(1, "Hoofdplanning", new DateOnly(2026, 11, 27), true) },
            new DeadlineKlant(5, "Peeters", new DateOnly(2026, 11, 20), new[] { 11 })));
        Assert.Equal((new DateOnly(2026, 11, 27), (int?)null), (d.Einde, d.BouwPlanningId));
    }

    // ── Met de database ──

    private static async Task<(PlanningDeadlineService Svc, PlanningService Planning, TestDb Db, MailDubbel Mail, int TaakId)> Maak(int termijn, int duur, bool mailAan = true)
    {
        var db = new TestDb(Guid.NewGuid().ToString());
        db.Project.Add(new Project { ProjectId = ProjectId, ProjectName = "Residentie Test", StartDateConstruction = Maandag, ExecutionDays = termijn, AspNetUserId = "u1" });
        db.Users.Add(new Users { Id = 7, UserId = "u1", Email = "leider@voorbeeld.be", IsActive = true });
        await db.SaveChangesAsync();
        var planning = new PlanningService(db);
        var f = await planning.Voer(ProjectId, new PlanningCommando
        {
            Type = "faseToevoegen", Versie = 0, Velden = new() { ["naam"] = JsonSerializer.SerializeToElement("Ruwbouw") }, EersteTaakNaam = "Alles", EersteTaakDuur = duur,
        }, "u1");
        Assert.True(f.Ok, f.Fout);
        var mail = new MailDubbel();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["App:BaseUrl"] = "https://cpm.test", ["Planning:DeadlineMail"] = mailAan ? null : "false",
        }).Build();
        var taakId = await db.PlanningTaak.Select(t => t.Id).SingleAsync();
        return (new PlanningDeadlineService(db, planning, mail, config), planning, db, mail, taakId);
    }

    private static async Task Duur(PlanningService planning, TestDb db, int taakId, int duur)
    {
        var versie = await db.ProjectPlanning.Select(p => p.Versie).SingleAsync();
        var u = await planning.Voer(ProjectId, new PlanningCommando
        {
            Type = "wijzig", Soort = "taak", Id = taakId, Versie = versie, Velden = new() { ["duur"] = JsonSerializer.SerializeToElement(duur) },
        }, "u1");
        Assert.True(u.Ok, u.Fout);
    }

    [Fact]
    public async Task Een_wijziging_van_de_planning_werkt_de_bewaarde_stand_meteen_bij_zonder_mail()
    {
        var (svc, planning, db, mail, taakId) = await Maak(termijn: 5, duur: 8);
        var d = Assert.Single(await svc.Bewaard(new[] { ProjectId }));
        Assert.Equal(PlanningDeadlineErnst.TeLaat, d.Ernst);
        Assert.Empty(mail.Verzonden);

        await Duur(planning, db, taakId, 1);          // nog enkele dagen marge
        Assert.Equal(PlanningDeadlineErnst.Krap, Assert.Single(await svc.Bewaard(new[] { ProjectId })).Ernst);

        db.Project.Single().ExecutionDays = 60;
        await db.SaveChangesAsync();
        await svc.Ververs(ProjectId);
        Assert.Empty(await svc.Bewaard(new[] { ProjectId }));
    }

    [Fact]
    public async Task De_projectleider_krijgt_een_keer_een_mail_en_opnieuw_als_het_verder_uitloopt()
    {
        var (svc, planning, db, mail, taakId) = await Maak(termijn: 5, duur: 8);
        await svc.Ververs(ProjectId);
        Assert.Equal(1, await svc.Mail(ProjectId));
        Assert.Equal("leider@voorbeeld.be", mail.Verzonden[0].Aan);
        Assert.Contains("Residentie Test", mail.Verzonden[0].Onderwerp);
        Assert.Contains("https://cpm.test/Projects/1/Planning", mail.Verzonden[0].Body);

        await svc.Ververs(ProjectId);
        Assert.Equal(0, await svc.Mail(ProjectId));   // niets gewijzigd

        await Duur(planning, db, taakId, 7);          // minder laat: geen nieuwe mail
        Assert.Equal(0, await svc.Mail(ProjectId));

        await Duur(planning, db, taakId, 12);         // verder uitgelopen
        Assert.Equal(1, await svc.Mail(ProjectId));
        Assert.Equal(2, mail.Verzonden.Count);
    }

    [Fact]
    public async Task Na_herstel_is_een_nieuwe_overschrijding_weer_nieuw()
    {
        var (svc, planning, db, mail, taakId) = await Maak(termijn: 5, duur: 8);
        await svc.Mail(ProjectId);
        await Duur(planning, db, taakId, 3);
        await Duur(planning, db, taakId, 8);
        Assert.Equal(1, await svc.Mail(ProjectId));
        Assert.Equal(2, mail.Verzonden.Count);
    }

    [Fact]
    public async Task Een_mislukte_verzending_wordt_later_opnieuw_geprobeerd()
    {
        var (svc, _, _, mail, _) = await Maak(termijn: 5, duur: 8);
        mail.Faalt = true;
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.Mail(ProjectId));
        mail.Faalt = false;
        Assert.Equal(1, await svc.Mail(ProjectId));
    }

    [Theory]
    [InlineData(false, 8)]   // uitgeschakeld in de instellingen
    [InlineData(true, 1)]    // krap, niet te laat
    public async Task Geen_mail_als_mailen_uit_staat_of_de_planning_enkel_krap_is(bool mailAan, int duur)
    {
        var (svc, _, _, mail, _) = await Maak(termijn: 5, duur: duur, mailAan: mailAan);
        Assert.NotEmpty(await svc.Bewaard(new[] { ProjectId }));
        Assert.Equal(0, await svc.Mail(ProjectId));
        Assert.Empty(mail.Verzonden);
    }

    [Fact]
    public async Task Een_opgeleverd_project_wordt_niet_meer_bewaakt()
    {
        var (svc, _, db, _, _) = await Maak(termijn: 5, duur: 8);
        db.Project.Single().DeliveryDate = new DateOnly(2026, 12, 1);
        await db.SaveChangesAsync();
        Assert.Contains(ProjectId, await svc.TeBewakenProjecten());
        Assert.Empty(await svc.Ververs(ProjectId));
        Assert.Empty(await svc.Bewaard(new[] { ProjectId }));
    }

    // ── Dashboard van de projectleider (design-handoff 1d) ──

    [Fact]
    public async Task Het_dashboard_toont_einde_deadline_marge_en_de_geplande_stand_van_vandaag()
    {
        var (_, planning, _, _, _) = await Maak(termijn: 5, duur: 8);
        var k = Assert.Single(await planning.Dashboard(new[] { ProjectId }, new DateOnly(2026, 11, 19)));
        Assert.True(k.HeeftPlanning);
        Assert.Equal((Maandag, new DateOnly(2026, 11, 25), new DateOnly(2026, 11, 23), -2), (k.Start!.Value, k.Einde!.Value, k.Deadline!.Value, k.Marge!.Value));
        Assert.Equal((38, 0), (k.GeplandPct!.Value, k.Achterstallig));          // 3 van de 8 werkdagen voorbij
        Assert.Equal(PlanningDeadlineErnst.TeLaat, Assert.Single(k.Deadlines).Ernst);
    }

    [Fact]
    public async Task Een_taak_voorbij_haar_einde_die_niet_afgevinkt_is_telt_als_achterstallig()
    {
        var (_, planning, db, _, _) = await Maak(termijn: 5, duur: 8);
        var donderdag = new DateOnly(2026, 11, 26);
        var k = Assert.Single(await planning.Dashboard(new[] { ProjectId }, donderdag));
        Assert.Equal((1, 100), (k.Achterstallig, k.GeplandPct!.Value));

        var taak = db.PlanningTaak.Single();
        taak.IsAfgerond = true; taak.VoortgangPct = 100; taak.AfgerondOp = new DateOnly(2026, 11, 25);
        await db.SaveChangesAsync();
        Assert.Equal(0, Assert.Single(await planning.Dashboard(new[] { ProjectId }, donderdag)).Achterstallig);
    }

    [Fact]
    public async Task Voor_de_start_is_er_geen_geplande_stand_en_zonder_aanvangsdatum_ook_geen_deadline()
    {
        var (_, planning, db, _, _) = await Maak(termijn: 5, duur: 8);
        Assert.Null(Assert.Single(await planning.Dashboard(new[] { ProjectId }, new DateOnly(2026, 11, 13))).GeplandPct);

        db.ChangeTracker.Clear();
        db.Project.Single().StartDateConstruction = null;
        await db.SaveChangesAsync();
        var k = Assert.Single(await planning.Dashboard(new[] { ProjectId }, new DateOnly(2030, 1, 1)));
        Assert.True(k.HeeftPlanning);
        Assert.Equal(((DateOnly?)null, (int?)null, (int?)null, 0), (k.Deadline, k.Marge, k.GeplandPct, k.Achterstallig));
    }

    [Fact]
    public async Task Het_dashboard_slaat_opgeleverde_projecten_over_en_kent_een_project_zonder_planning()
    {
        var (_, planning, db, _, _) = await Maak(termijn: 5, duur: 8);
        db.Project.Add(new Project { ProjectId = 2, ProjectName = "Leeg" });
        db.Project.Single(p => p.ProjectId == ProjectId).DeliveryDate = new DateOnly(2026, 12, 1);
        await db.SaveChangesAsync();
        var k = Assert.Single(await planning.Dashboard(new[] { ProjectId, 2 }));
        Assert.Equal((2, false), (k.ProjectId, k.HeeftPlanning));
    }
}
