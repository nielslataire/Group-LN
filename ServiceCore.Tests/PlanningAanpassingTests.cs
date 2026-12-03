using System.Text.Json.Nodes;
using DALCore.Models;
using FacadeCore;
using ServiceCore.Planning;
using Xunit;

/// <summary>Een planningssjabloon aanpassen aan één gebouw: weglaten, omvang, volgorde en nieuwe taken.</summary>
public class PlanningAanpassingTests
{
    private static PlanningSjabloonTaak Taak(int id, string code, int duur, string? na = null, decimal? norm = null)
    {
        var t = new PlanningSjabloonTaak { Id = id, Code = code, Naam = code, Duur = duur, Volgorde = id, NormM2PerDag = norm };
        if (na != null) t.Voorgangers.Add(new PlanningSjabloonVoorganger { VoorgangerCode = na });
        return t;
    }

    private static PlanningSjabloon Sjabloon() => new()
    {
        Blokken = { new PlanningSjabloonBlok { Id = 1, Code = "B", Naam = "Werk", Taken = { Taak(1, "A", 10), Taak(2, "B1", 5, "A"), Taak(3, "C", 20, "B1", 50) } } },
    };

    private static readonly SjabloonVariabelen Vars = new(1, Oppervlaktes: new double[] { 1000 });

    private static (List<(string Naam, int Duur)> Taken, int Werkdagen, List<string> Geweigerd) Pas(PlanningAanpassingen a)
    {
        var (s, geweigerd) = PlanningSjabloonAanpasser.Pas(Sjabloon(), a, Vars);
        return (PlanningSjabloonUitrol.Rol(s, Vars).Fases.SelectMany(f => f.Taken).Select(t => (t.Naam, t.Duur)).ToList(),
            PlanningSjabloonProef.Rekenen(s, 1, Vars).Werkdagen, geweigerd);
    }

    [Fact]
    public void Weglaten_houdt_de_keten_gesloten()
    {
        var r = Pas(new() { Taken = { new() { Code = "B1", Weglaten = true } } });
        Assert.Equal(new[] { ("A", 10), ("C", 20) }, r.Taken);
        Assert.Equal(30, r.Werkdagen);   // C wacht nu op A
    }

    [Fact]
    public void Omvang_schaalt_ook_een_taak_met_norm_en_een_eigen_duur_telt_enkel_zonder_norm()
    {
        var r = Pas(new() { Taken = { new() { Code = "C", Omvang = 25, Duur = 99 }, new() { Code = "A", Duur = 3 } } });
        Assert.Equal(new[] { ("A", 3), ("B1", 5), ("C", 5) }, r.Taken);
    }

    [Fact]
    public void Wat_uitstaat_verandert_niets()
        => Assert.Equal(35, Pas(new() { Taken = { new() { Code = "B1", Weglaten = true, Aan = false } }, Nieuw = { new() { Naam = "Zonnepanelen", Blok = "B", Duur = 4 } } }).Werkdagen);

    [Fact]
    public void Een_volgorde_die_een_kring_geeft_wordt_geweigerd()
    {
        var r = Pas(new() { Volgorde = { new() { Code = "A", Voorgangers = { new() { Code = "C" } } } } });
        Assert.Single(r.Geweigerd);
        Assert.Equal(35, r.Werkdagen);
    }

    [Fact]
    public void Een_aangevinkte_nieuwe_taak_komt_tussen_de_andere()
    {
        var r = Pas(new() { Nieuw = { new() { Naam = "Zonnepanelen", Blok = "B", Duur = 4, Aan = true, Voorgangers = { new() { Code = "A" } }, Voor = { "C" } },
            new() { Naam = "Lang", Blok = "B", Duur = 30, Aan = true, Voorgangers = { new() { Code = "A" } }, Voor = { "C" } } } });
        Assert.Empty(r.Geweigerd);
        Assert.Equal(60, r.Werkdagen);   // A 10, dan de langste voor C (30), dan C 20
    }

    [Fact]
    public void Een_volgorde_voor_een_taak_die_haar_voorganger_verliest_komt_niet_door()
    {
        var c = new PlanningAanpassingContext { Taken = { new() { Code = "VLOER", Naam = "Vloerplaat", Duur = "5" }, new() { Code = "METS", Naam = "Metselwerk", Duur = "20", Voorgangers = "VLOER, OPSTORT" } } };
        var v = PlanningAanpassingAiVerwerker.Verwerk(JsonNode.Parse("""
            {"taken":[{"code":"VLOER","weglaten":true,"omvang":100,"duur":null,"reden":"funderingsplaat"}],"volgorde":[{"code":"METS","voorgangers":[{"code":"VORIGE:OPSTORT","type":"FS","wacht":0}],"reden":"x"}]}
            """)!, c);
        Assert.Empty(v.Aanpassingen.Volgorde);
    }

    [Fact]
    public void Van_het_antwoord_van_de_AI_komen_enkel_bekende_taken_en_echte_wijzigingen_door()
    {
        var c = new PlanningAanpassingContext { Taken = { new() { Code = "A", Naam = "Afbraak", Duur = "10" }, new() { Code = "C", Naam = "Chape", Duur = "20", HeeftNorm = true } }, Blokken = { ["B"] = "Werk" } };
        var v = PlanningAanpassingAiVerwerker.Verwerk(JsonNode.Parse("""
            {"taken":[{"code":"a","weglaten":true,"omvang":100,"duur":null,"reden":"niet vermeld"},{"code":"ONBEKEND","weglaten":true,"omvang":100,"duur":null,"reden":""},
                      {"code":"C","weglaten":false,"omvang":100,"duur":7,"reden":"heeft een norm"}],
             "volgorde":[{"code":"C","voorgangers":[{"code":"A","type":"SS","wacht":2}],"reden":"x"},{"code":"A","voorgangers":[],"reden":"niets veranderd"}],
             "nieuw":[{"naam":"Zonnepanelen","blok":"B","duur":4,"voorgangers":[],"voor":["C","WEG"],"reden":"x"}],"aannames":["a"],"vragen":["1","2","3","4"]}
            """)!, c);
        var t = Assert.Single(v.Aanpassingen.Taken);
        Assert.Equal(("A", true), (t.Code, t.Weglaten));
        Assert.Empty(v.Aanpassingen.Volgorde.Where(o => o.Code == "A"));
        // C wachtte niet op de weggelaten taak: haar volgorde komt door, maar uit.
        var o = Assert.Single(v.Aanpassingen.Volgorde);
        Assert.Equal(("Afbraak SS +2 d", false), (o.Na, o.Aan));
        var n = Assert.Single(v.Aanpassingen.Nieuw);
        Assert.False(n.Aan);
        Assert.Equal(new[] { "C" }, n.Voor);
        Assert.Equal(3, v.Vragen.Count);
    }
}
