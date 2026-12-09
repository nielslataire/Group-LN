using System.Xml.Linq;
using FacadeCore;
using ServiceCore.Planning;
using Xunit;

/// <summary>De export naar MS Project-XML (MSPDI): wat we wegschrijven, lezen we zelf ook weer correct in.</summary>
public class PlanningMsProjectTests
{
    private static readonly XNamespace Ns = "http://schemas.microsoft.com/project";

    private static PlanningStaat Staat() => new()
    {
        ActiefPlanningId = 7,
        Planningen = { new PlanningInfo { Id = 7, Naam = "Gebouw A", IsHoofd = true } },
        Kop = new PlanningKop { Start = "2026-11-16", Einde = "2026-12-04", VerletMeetellen = false },
        NietWerkdagen =
        {
            new PlanningNietWerkdag { Datum = "2026-11-27", Soort = "verlof" },
            new PlanningNietWerkdag { Datum = "2026-11-30", Soort = "verlof" },   // weekend ertussen: één periode
            new PlanningNietWerkdag { Datum = "2026-12-01", Soort = "verlet" },   // verlet telt niet mee: niet in de kalender
        },
        Rijen =
        {
            new PlanningRij { Sleutel = "f1", Soort = "fase", Id = 1, Wbs = "1", Niveau = 0, Naam = "Ruwbouw", Start = "2026-11-16", Einde = "2026-12-04" },
            new PlanningRij { Sleutel = "t10", Soort = "taak", Id = 10, Wbs = "1.1", Niveau = 1, Naam = "Funderingen", Duur = 5, Start = "2026-11-16", Einde = "2026-11-20",
                UitvoerderEffectiefId = 3, UitvoerderNaam = "Bouw NV", Voortgang = 40, Notitie = "met landmeter" },
            new PlanningRij { Sleutel = "t11", Soort = "taak", Id = 11, Wbs = "1.2", Niveau = 1, Naam = "Metselwerk", Duur = 8, Start = "2026-11-25", Einde = "2026-12-04",
                Beperking = 0, VoorgangerLinks = { new PlanningLinkInfo { TaakId = 10, Type = "FS", Wacht = 2 } }, UitvoerderEffectiefId = 3, UitvoerderNaam = "Bouw NV" },
            new PlanningRij { Sleutel = "t12", Soort = "taak", Id = 12, Wbs = "1.3", Niveau = 1, Naam = "Ruwbouw klaar", Duur = 0, IsMijlpaal = true, Start = "2026-12-04", Einde = "2026-12-04",
                VoorgangerLinks = { new PlanningLinkInfo { TaakId = 11, Type = "SS", Wacht = 0 }, new PlanningLinkInfo { TaakId = 999, Type = "FS" } } },
        },
    };

    [Fact]
    public void Wat_we_exporteren_lezen_we_zelf_weer_in()
    {
        var bytes = PlanningMsProject.Maak(Staat(), "Residentie");
        var uit = MsProjectXmlParser.Lees(new MemoryStream(bytes), "export.xml");
        Assert.True(uit.Ok, uit.Fout);
        Assert.Equal(new[] { "Ruwbouw", "Funderingen", "Metselwerk", "Ruwbouw klaar" }, uit.Rijen.Select(r => r.Naam));
        Assert.Equal("fase", uit.Rijen[0].Soort);
        Assert.Equal("mijlpaal", uit.Rijen[3].Soort);
        Assert.Equal(5, uit.Rijen[1].Duur);
        Assert.Equal(8, uit.Rijen[2].Duur);
        Assert.Equal(40, uit.Rijen[1].Voortgang);
        Assert.Equal("met landmeter", uit.Rijen[1].Notitie);
        var vg = Assert.Single(uit.Rijen[2].Voorgangers);
        Assert.Equal(uit.Rijen[1].Uid, vg.Uid);
        Assert.Equal(2, vg.Wacht);
        Assert.Equal("Bouw NV", Assert.Single(uit.Rijen[1].Resources));
        Assert.Equal("2026-11-16", uit.ProjectStart);
    }

    [Fact]
    public void De_kalender_bevat_verlof_als_periode_en_geen_verlet_als_het_niet_meetelt()
    {
        var doc = XDocument.Load(new MemoryStream(PlanningMsProject.Maak(Staat(), "Residentie")));
        var uitzonderingen = doc.Descendants(Ns + "Exception").ToList();
        var periode = Assert.Single(uitzonderingen);
        Assert.Equal("2026-11-27T00:00:00", periode.Element(Ns + "TimePeriod")!.Element(Ns + "FromDate")!.Value);
        Assert.Equal("2026-11-30T23:59:00", periode.Element(Ns + "TimePeriod")!.Element(Ns + "ToDate")!.Value);
        Assert.Equal("Bouwverlof", periode.Element(Ns + "Name")!.Value);
    }

    [Fact]
    public void Een_taak_zonder_voorganger_houdt_haar_plaats_en_een_link_naar_een_andere_planning_valt_weg()
    {
        var doc = XDocument.Load(new MemoryStream(PlanningMsProject.Maak(Staat(), "Residentie")));
        var taken = doc.Descendants(Ns + "Task").ToDictionary(t => t.Element(Ns + "Name")!.Value);
        Assert.Equal("0", taken["Funderingen"].Element(Ns + "ConstraintType")!.Value);              // start = projectstart
        Assert.Equal("0", taken["Metselwerk"].Element(Ns + "ConstraintType")!.Value);               // volgt zijn voorganger
        Assert.Equal("4", taken["Ruwbouw klaar"].Element(Ns + "ConstraintType")!.Value);            // voorganger elders: niet eerder dan
        Assert.Single(taken["Ruwbouw klaar"].Elements(Ns + "PredecessorLink"));
        Assert.Equal("3", taken["Ruwbouw klaar"].Element(Ns + "PredecessorLink")!.Element(Ns + "Type")!.Value);   // SS
        Assert.Equal("1", taken["Ruwbouw"].Element(Ns + "Summary")!.Value);
    }
}
