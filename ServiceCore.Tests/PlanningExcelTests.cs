using ClosedXML.Excel;
using FacadeCore;
using ServiceCore.Planning;
using Xunit;

/// <summary>De Excel-export van een planning (D4).</summary>
public class PlanningExcelTests
{
    private static PlanningStaat Staat() => new()
    {
        ActiefPlanningId = 7,
        Planningen = { new PlanningInfo { Id = 7, Naam = "Appartementen: gebouw A/B", IsHoofd = false } },
        Kop = new PlanningKop { Start = "2026-11-16", Einde = "2027-03-05", DuurWerkdagen = 78, Uitvoeringstermijn = 100, Marge = 22 },
        Rijen =
        {
            new PlanningRij { Soort = "fase", Wbs = "1", Niveau = 0, Naam = "Voorbereiding", Duur = 8, Start = "2026-11-16", Einde = "2026-11-25" },
            new PlanningRij { Soort = "taak", Wbs = "1.1", Niveau = 1, Naam = "Werf inrichten", Duur = 5, Start = "2026-11-16", Einde = "2026-11-20", Voorgangers = "", UitvoerderNaam = "Bouw NV", Voortgang = 100 },
            new PlanningRij { Soort = "taak", Wbs = "1.2", Niveau = 1, Naam = "Uitzetten", Duur = 3, Start = "2026-11-23", Einde = "2026-11-25", Voorgangers = "1.1", Kritiek = true, Speling = 0, Notitie = "met landmeter" },
        },
    };

    [Fact]
    public void De_export_bevat_de_kop_en_een_rij_per_fase_en_taak()
    {
        var bytes = PlanningExcel.Maak(Staat(), "Residentie");
        using var wb = new XLWorkbook(new MemoryStream(bytes));
        var ws = wb.Worksheet(1);
        Assert.Equal("Appartementen gebouw AB", ws.Name);                       // niet-toegelaten tekens in de bladnaam weg
        Assert.Equal("Residentie · Appartementen: gebouw A/B", ws.Cell(1, 1).GetString());
        Assert.Contains("78 werkdagen", ws.Cell(2, 1).GetString());
        Assert.Contains("marge 22", ws.Cell(2, 1).GetString());
        Assert.Equal("WBS", ws.Cell(4, 1).GetString());
        Assert.Equal("Voorbereiding", ws.Cell(5, 2).GetString());
        Assert.Equal("   Werf inrichten", ws.Cell(6, 2).GetString());          // taken zijn ingesprongen
        Assert.Equal(5, ws.Cell(6, 3).GetDouble());
        Assert.Equal(new DateTime(2026, 11, 16), ws.Cell(6, 4).GetDateTime());   // datums zijn echte datums
        Assert.Equal("1.1", ws.Cell(7, 6).GetString());
        Assert.Equal("ja", ws.Cell(7, 10).GetString());
        Assert.Equal("met landmeter", ws.Cell(7, 11).GetString());
        Assert.True(ws.Cell(5, 1).Style.Font.Bold);                             // fases vet
    }

    [Fact]
    public void Een_lege_planning_geeft_toch_een_geldig_bestand()
    {
        var bytes = PlanningExcel.Maak(new PlanningStaat(), "Project");
        using var wb = new XLWorkbook(new MemoryStream(bytes));
        Assert.Equal("Planning", wb.Worksheet(1).Name);
    }
}
