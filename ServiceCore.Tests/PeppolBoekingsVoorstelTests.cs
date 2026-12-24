using ServiceCore.IncomingInvoices;
using Xunit;

/// <summary>Voorstel voor rekening en btw-code bij het boeken van een Peppol-factuur.</summary>
public class PeppolBoekingsVoorstelTests
{
    private static readonly BtwCodeOptie[] Codes =
    {
        new("V21", "Verkoop 21%", 21m, 1),
        new("A21", "Aankoop goederen 21%", 21m, 3),
        new("A06", "Aankoop 6%", 6m, 3),
        new("A00", "Aankoop vrijgesteld 0%", 0m, 3),
        new("MC", "Aankoop medecontractant", 0m, 3),
        new("DMC06", "Aankoop Diensten Medecontractant 6%", 6m, 3),
        new("DMC21", "Aankoop Diensten Medecontractant 21%", 21m, 3),
    };

    private static UblFactuur Factuur(params UblRegel[] regels)
    {
        var f = new UblFactuur { Nummer = "F1", LeverancierNaam = "Dakwerken Demeyer BV" };
        f.Regels.AddRange(regels);
        f.Netto = regels.Sum(r => r.Netto);
        return f;
    }

    [Fact]
    public void Verlegging_KrijgtMedecontractantCode_ZonderBtw()
    {
        var f = Factuur(new UblRegel("Dakwerk", 1, 100m, 0m, "AE"));
        var v = Assert.Single(PeppolBoekingsVoorstel.Maak(f, Codes, null));
        Assert.Equal("DMC21", v.BtwCode);
        Assert.Equal(0m, v.Btw);
    }

    [Fact]
    public void Btw21_KiestAankoopCodeEnNietVerkoop()
    {
        var f = Factuur(new UblRegel("Hout", 1, 100m, 21m, "S")); f.Btw = 21m;
        var v = Assert.Single(PeppolBoekingsVoorstel.Maak(f, Codes, null));
        Assert.Equal("A21", v.BtwCode);
        Assert.Equal(21m, v.Btw);
    }

    [Fact]
    public void RegelsMetVerschillendPercentage_WordenGesplitst()
    {
        var f = Factuur(new UblRegel("Hout", 1, 100m, 21m, "S"), new UblRegel("Isolatie", 1, 50m, 6m, "S"), new UblRegel("Meer hout", 1, 20m, 21m, "S"));
        var v = PeppolBoekingsVoorstel.Maak(f, Codes, null);
        Assert.Equal(2, v.Count);
        Assert.Equal(120m, v.First(x => x.Percentage == 21m).Netto);
    }

    [Fact]
    public void Geheugen_WintVanHeuristiek()
    {
        var g = new LeverancierBoekingsGeheugen { Rekening = "611000" };
        g.Btw[PeppolBoekingsVoorstel.Sleutel("S", 21m)] = "A00";
        var f = Factuur(new UblRegel("Hout", 1, 100m, 21m, "S"));
        var v = Assert.Single(PeppolBoekingsVoorstel.Maak(f, Codes, g));
        Assert.Equal("611000", v.Rekening);
        Assert.Equal("A00", v.BtwCode);
    }

    [Fact]
    public void Geheugen_MetOnbestaandeCode_ValtTerugOpHeuristiek()
    {
        var g = new LeverancierBoekingsGeheugen();
        g.Btw[PeppolBoekingsVoorstel.Sleutel("S", 21m)] = "BESTAATNIET";
        var f = Factuur(new UblRegel("Hout", 1, 100m, 21m, "S"));
        Assert.Equal("A21", PeppolBoekingsVoorstel.Maak(f, Codes, g)[0].BtwCode);
    }

    [Fact]
    public void GeenPassendeCode_GeeftNull_EnTerugvalRekening()
    {
        var f = Factuur(new UblRegel("Iets", 1, 10m, 12m, "S"));
        var v = Assert.Single(PeppolBoekingsVoorstel.Maak(f, Codes, null));
        Assert.Null(v.BtwCode);
        Assert.Equal(PeppolBoekingsVoorstel.TerugvalRekening, v.Rekening);
    }

    [Fact]
    public void AfrondingsverschilMetLeveranciersBtw_WordtOpGrootsteRegelGezet()
    {
        var f = Factuur(new UblRegel("A", 1, 33.33m, 21m, "S"), new UblRegel("B", 1, 33.33m, 6m, "S")); f.Btw = 9.01m;
        var v = PeppolBoekingsVoorstel.Maak(f, Codes, null);
        Assert.Equal(9.01m, v.Sum(x => x.Btw));
    }

    [Fact]
    public void GeheugenJson_RondeTrip()
    {
        var g = new LeverancierBoekingsGeheugen { Rekening = "604100" }; g.Btw["S21"] = "A21";
        var terug = LeverancierBoekingsGeheugen.FromJson(g.ToJson());
        Assert.Equal("A21", terug!.Btw["S21"]);
        Assert.Null(LeverancierBoekingsGeheugen.FromJson("kapot{"));
    }
}

public class EffectiefPercentageTests
{
    [Theory]
    [InlineData("DMC21", "Aankoop Diensten Medecontractant", 0, 21)]
    [InlineData("DMC06", "Aankoop Diensten Medecontractant", 0, 6)]
    [InlineData("X", "Medecontractant 21%", 0, 21)]
    [InlineData("A21", "Aankoop", 21, 21)]
    [InlineData("MC", "Medecontractant", 0, 0)]
    public void LeestPercentageUitCodeOfOmschrijving(string code, string omschrijving, int basis, int verwacht)
        => Assert.Equal((decimal)verwacht, PeppolBoekingsVoorstel.EffectiefPercentage(new BtwCodeOptie(code, omschrijving, basis, 3)));

    [Fact]
    public void Verlegging_KiestCodeVan21_AlsBasispercentageOveralNulIs()
    {
        var codes = new BtwCodeOptie[] { new("DMC06", "Aankoop Diensten Medecontractant", 0m, 3), new("DMC21", "Aankoop Diensten Medecontractant", 0m, 3) };
        var f = new UblFactuur { Nummer = "F1", LeverancierNaam = "X" };
        f.Regels.Add(new UblRegel("Dakwerk", 1, 100m, 0m, "AE")); f.Netto = 100m;
        Assert.Equal("DMC21", Assert.Single(PeppolBoekingsVoorstel.Maak(f, codes, null)).BtwCode);
    }
}
