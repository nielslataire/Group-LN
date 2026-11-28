using System.Text;
using ClosedXML.Excel;
using FacadeCore;
using ServiceCore.Planning;
using Xunit;

/// <summary>Planning importeren uit Excel of CSV (D5).</summary>
public class PlanningTabelParserTests
{
    private static PlanningImportBestand Csv(string tekst, string naam = "planning.csv")
        => PlanningTabelParser.Lees(new MemoryStream(Encoding.UTF8.GetBytes(tekst)), naam);

    [Fact]
    public void Een_csv_met_fases_taken_en_voorgangers_wordt_ingelezen()
    {
        var r = Csv("WBS;Taak;Duur;Voorgangers;Uitvoerder\n" +
                    "1;Ruwbouw;;;\n" +
                    "1.1;Vloerplaat;3;;Beton NV\n" +
                    "1.2;Metselwerk;10;1.1;Bouw BV\n" +
                    "1.3;Dak;5;1.2SS+2;Bouw BV\n" +
                    "2;Oplevering;0;1.3;\n");
        Assert.True(r.Ok, r.Fout);
        Assert.Equal(5, r.Rijen.Count);
        Assert.Equal("fase", r.Rijen[0].Soort);
        Assert.Equal(1, r.AantalFases); Assert.Equal(3, r.AantalTaken); Assert.Equal(1, r.AantalMijlpalen);
        Assert.Equal(2, r.Rijen[1].Niveau);
        Assert.Equal(10, r.Rijen[2].Duur);
        var dak = r.Rijen[3].Voorgangers.Single();
        Assert.Equal((r.Rijen[2].Uid, "SS", 2), (dak.Uid, dak.Type, dak.Wacht));
        Assert.Equal(new[] { "Beton NV", "Bouw BV" }, r.Resources.Select(x => x.Naam));
        Assert.Equal(3, r.AantalAfhankelijkheden);
    }

    [Fact]
    public void Een_voorganger_die_niet_bestaat_of_een_kring_vormt_wordt_weggelaten_met_een_waarschuwing()
    {
        var r = Csv("WBS,Naam,Duur,Voorgangers\n1,A,2,2\n2,B,2,1\n3,C,1,9\n");
        Assert.True(r.Ok, r.Fout);
        Assert.Single(r.Rijen[0].Voorgangers);                                  // A wacht op B
        Assert.Empty(r.Rijen[1].Voorgangers);                                   // B op A zou een kring maken
        Assert.Contains("kring", r.Rijen[1].Melding);
        Assert.Contains("bestaat niet", r.Rijen[2].Melding);
    }

    [Fact]
    public void Zonder_wbs_volgt_het_niveau_uit_de_kolom_niveau_en_komen_er_nummers()
    {
        var r = Csv("Niveau;Taak;Duur\n1;Fase A;\n2;Taak 1;3\n2;Taak 2;4\n1;Fase B;\n2;Taak 3;1\n");
        Assert.True(r.Ok, r.Fout);
        Assert.Equal(new[] { "1", "1.1", "1.2", "2", "2.1" }, r.Rijen.Select(x => x.Wbs));
        Assert.Equal(new[] { "fase", "taak", "taak", "fase", "taak" }, r.Rijen.Select(x => x.Soort));
    }

    [Fact]
    public void Een_bestand_zonder_kolom_taak_of_naam_geeft_een_duidelijke_fout()
    {
        var r = Csv("Foo;Bar\n1;2\n");
        Assert.False(r.Ok);
        Assert.Contains("kolom", r.Fout);
    }

    [Fact]
    public void De_excel_export_kan_weer_ingelezen_worden()
    {
        var staat = new PlanningStaat
        {
            ActiefPlanningId = 1, Planningen = { new PlanningInfo { Id = 1, Naam = "Hoofd" } },
            Rijen =
            {
                new PlanningRij { Soort = "fase", Wbs = "1", Niveau = 0, Naam = "Ruwbouw", Start = "2026-11-16", Einde = "2026-11-27" },
                new PlanningRij { Soort = "taak", Wbs = "1.1", Niveau = 1, Naam = "Vloerplaat", Duur = 3, Start = "2026-11-16", Einde = "2026-11-18", UitvoerderNaam = "Beton NV" },
                new PlanningRij { Soort = "taak", Wbs = "1.2", Niveau = 1, Naam = "Metselwerk", Duur = 10, Start = "2026-11-19", Einde = "2026-12-02", Voorgangers = "1.1" },
            },
        };
        var bytes = PlanningExcel.Maak(staat, "Project");
        var r = PlanningTabelParser.Lees(new MemoryStream(bytes), "export.xlsx");
        Assert.True(r.Ok, r.Fout);
        Assert.Equal(new[] { "Ruwbouw", "Vloerplaat", "Metselwerk" }, r.Rijen.Select(x => x.Naam));
        Assert.Equal(new[] { 0, 3, 10 }, r.Rijen.Select(x => x.Duur));
        Assert.Equal("2026-11-19", r.Rijen[2].Start);
        Assert.Equal(r.Rijen[1].Uid, r.Rijen[2].Voorgangers.Single().Uid);
        Assert.Equal("Beton NV", r.Resources.Single().Naam);
    }
}
