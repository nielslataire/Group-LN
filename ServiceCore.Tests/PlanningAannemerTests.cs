using FacadeCore;
using ServiceCore.Planning;
using Xunit;

namespace ServiceCore.Tests;

public class PlanningAannemerTests
{
    private static PlanningRij Fase(int id, string naam, int niveau) => new() { Id = id, Sleutel = "f" + id, Soort = "fase", Naam = naam, Niveau = niveau, Start = "2027-01-04", Einde = "2027-12-31" };

    private static PlanningRij Taak(int id, string naam, int niveau, int? wie, string start, string einde, params int[] wachtOp) => new()
    {
        Id = id, Sleutel = "t" + id, Soort = "taak", Naam = naam, Niveau = niveau, Start = start, Einde = einde, Kritiek = true, Notitie = "intern", Voortgang = 40,
        UitvoerderEffectiefId = wie, UitvoerderNaam = wie == null ? null : "Bedrijf " + wie,
        VoorgangerLinks = wachtOp.Select(v => new PlanningLinkInfo { TaakId = v, Type = "FS" }).ToList(),
    };

    private static PlanningStaat Alles() => new()
    {
        HeeftPlanning = true,
        Kop = new PlanningKop { Deadline = "2027-12-01" },
        Rijen = new List<PlanningRij>
        {
            Fase(1, "Ruwbouw", 0), Taak(1, "Metselwerk", 1, 10, "2027-03-01", "2027-03-12"), Taak(2, "Opkuis", 1, 10, "2027-03-15", "2027-03-19"),
            Fase(2, "Dak", 0), Fase(3, "Dakwerk", 1), Taak(3, "Dakbedekking", 2, 20, "2027-04-05", "2027-04-09", 1),
            Fase(4, "Afwerking", 0), Taak(4, "Pleisterwerk", 1, 30, "2027-05-03", "2027-05-07", 3),
        },
    };

    [Fact]
    public void Enkel_eigen_taken_met_hun_fases_en_wat_eraan_voorafgaat_zonder_namen_van_anderen()
    {
        var alles = Alles();
        var (staat, eigen) = PlanningAannemer.Filter(alles, 20, metVoorgaande: true, vanafVandaag: false, new DateOnly(2027, 1, 1));

        Assert.Equal(1, eigen);
        Assert.Equal(new[] { "Ruwbouw", "Vooraf: Metselwerk", "Dak", "Dakwerk", "Dakbedekking" }, staat.Rijen.Select(r => r.Naam));
        Assert.All(staat.Rijen, r => { Assert.Null(r.UitvoerderNaam); Assert.False(r.Kritiek); Assert.Null(r.Notitie); });
        Assert.Equal(("2027-03-01", "2027-03-12", 10), (staat.Rijen[0].Start, staat.Rijen[0].Einde, staat.Rijen[0].Duur));
        Assert.Null(staat.Kop.Deadline);
        // De oorspronkelijke stand blijft ongemoeid.
        Assert.Equal("Metselwerk", alles.Rijen[1].Naam);
        Assert.Equal("2027-12-01", alles.Kop.Deadline);
    }

    [Fact]
    public void De_gefilterde_planning_past_op_een_afdrukblad()
    {
        var (staat, _) = PlanningAannemer.Filter(Alles(), 20, true, false, new DateOnly(2027, 1, 1));
        var model = PlanningAfdruk.Maak(staat, new PlanningAfdrukOpties { Papier = "A4", Kolommen = "wbs,duur,start,einde", Gegevens = false, Kritiek = false, Basis = false, Deadline = false, Labels = false }, new DateOnly(2027, 1, 1));

        var blad = Assert.Single(model.Paginas);
        Assert.Equal(5, blad.Rijen.Count);
        Assert.Contains("<svg", blad.Svg);
        Assert.Null(blad.DeadlineX);
    }

    [Fact]
    public void Zonder_voorgaande_en_enkel_vanaf_vandaag()
    {
        var (staat, eigen) = PlanningAannemer.Filter(Alles(), 10, metVoorgaande: false, vanafVandaag: true, new DateOnly(2027, 3, 15));

        Assert.Equal(1, eigen);
        Assert.Equal(new[] { "Ruwbouw", "Opkuis" }, staat.Rijen.Select(r => r.Naam));
    }

    [Fact]
    public void Een_aannemer_zonder_taken_geeft_niets()
    {
        var (staat, eigen) = PlanningAannemer.Filter(Alles(), 99, true, false, new DateOnly(2027, 1, 1));
        Assert.Equal(0, eigen);
        Assert.Empty(staat.Rijen);
    }

    [Theory]
    [InlineData("jan@bedrijf.be; piet@ander.be", 2, null)]
    [InlineData("jan@bedrijf.be, jan@bedrijf.be", 1, null)]
    [InlineData("", 0, "minstens")]
    [InlineData("jan@bedrijf", 1, "geen geldig")]
    [InlineData("jan", 1, "geen geldig")]
    public void Adressen_worden_nagekeken(string tekst, int aantal, string? fout)
    {
        var (lijst, f) = PlanningAannemer.LeesAdressen(tekst);
        Assert.Equal(aantal, lijst.Count);
        if (fout == null) Assert.Null(f); else Assert.Contains(fout, f);
    }

    [Fact]
    public void Het_bericht_wordt_veilige_html()
        => Assert.Equal("<div style=\"font-family:Segoe UI,Arial,sans-serif;font-size:14px;line-height:1.5\"><p>Beste,</p><p>a &lt;b&gt;<br>c</p></div>", PlanningAannemer.MailHtml("Beste,\r\n\r\na <b>\nc"));
}
