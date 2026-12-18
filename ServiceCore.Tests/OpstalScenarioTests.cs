using System.Linq;
using DALCore.Models;
using ServiceCore.Budget;
using Xunit;

/// <summary>Recht van opstal als grondverwerving: scenario's A (klassiek), B (alles tijdig verkocht), T (tussen) en C (niets tijdig verkocht).</summary>
public class OpstalScenarioTests
{
    private static BudgetParams Params(int wijze = 1) => new()
    {
        VerwervingswijzeGrond   = wijze,
        AankoopprijsGrond       = 300_000m,   // gewone aankoopprijs (scenario A)
        OpstalAankoopprijsGrond = 400_000m,   // vaste prijs na x maanden: verschilt van de gewone prijs
        OpstalMaandenTotAankoop = 24,
        OpstalCanonPerJaar      = 12_000m,
        OpstalVergoedingEenmalig = 10_000m,
        OpstalRegistratierechtPerc = 0.02m,
        OpstalAktekosten        = 2_000m,
        RegistratierechtenPerc  = 0.12m,
        AktekostenPerAkte       = 1_500m,
        StraightloanGrondPerc   = 0.05m,
        StraightloanGrondMaanden = 12,
        OpstalMaandenNaAankoop  = 6,
    };

    private static BOCore.Budget.BudgetResultaatBO Bereken(BudgetParams p, string scenario)
        => BudgetBerekeningService.BouwResultaat(new BudgetBerekeningService.BerekenBasis { BudgetVersieId = 1, AantalEenheden = 4, AantalWoonComm = 4, TotaalBouw = 1_000_000m, PctBasis = 1_000_000m, P = p }, scenario);

    private static decimal Post(BOCore.Budget.BudgetResultaatBO r, string begin)
        => r.Grond.Concat(r.Financiering).Where(k => (k.Omschrijving ?? "").StartsWith(begin)).Sum(k => k.Bedrag);

    private static VerkoopResultaat Verkoop()
    {
        // 700.000 verkoop (klassiek 300.000 grond + 400.000 bouw), 3 % commissie, geen overige kosten
        var sam = new BOCore.Budget.BudgetVerkoopSamenvattingBO { TotaalAanbevolenVraagprijs = 700_000m, AantalEenheden = 1 };
        var voorstel = new BOCore.Budget.BudgetVerkoopVoorstelBO { Grondwaarde = 300_000m, Bouwwaarde = 400_000m };
        return VerkoopResultaat.Bereken(sam, voorstel, new System.Collections.Generic.List<BudgetVerkoopLijn>(), 0.03m, 0m, 0m);
    }

    [Fact]
    public void Winst_OpstalPrijsRechtstreeksAanEigenaar_RestVerschuiftNaarBouw()
    {
        var p = Params();
        p.OpstalAankoopprijsGrond = 250_000m;   // opstalprijs 250.000 tegenover 300.000 klassiek
        var v = Verkoop();

        // B: 250.000 grond rechtstreeks, 450.000 bouw via het project; commissie op de volledige verkoop (btw op het grondaandeel van 250.000)
        var b = OpstalScenario.Winst(p, "B", 100_000m, v);
        Assert.Equal(700_000m, b.TotaalVerkoop);
        Assert.Equal(250_000m, b.RechtstreeksAanEigenaar);
        Assert.Equal(450_000m, b.ViaProject);
        Assert.Equal(22_575m, b.Verkoopkosten);
        Assert.Equal(450_000m - 22_575m - 100_000m, b.Resultaat);

        // A en C verkopen identiek (klassieke verdeling 300.000 / 400.000), alles via het project
        var a = OpstalScenario.Winst(p, "A", 0m, v);
        var c = OpstalScenario.Winst(p, "C", 0m, v);
        foreach (var x in new[] { a, c })
        {
            Assert.Equal(0m, x.RechtstreeksAanEigenaar);
            Assert.Equal(700_000m, x.ViaProject);
            Assert.Equal(22_890m, x.Verkoopkosten);
        }

        // Tussen (50 %): de helft verkocht als A (klassiek), de helft als B (opstalprijs rechtstreeks)
        var t = OpstalScenario.Winst(p, "T", 0m, v);
        Assert.Equal(125_000m, t.RechtstreeksAanEigenaar);
        Assert.Equal(575_000m, t.ViaProject);
        Assert.Equal(22_732.5m, t.Verkoopkosten);
    }

    [Fact]
    public void Zonder_opstal_is_er_enkel_scenario_A_en_blijft_de_aankoop_zoals_voorheen()
    {
        var p = Params(wijze: 0);
        Assert.Equal(new[] { "A" }, OpstalScenario.Beschikbaar(p));
        Assert.Equal("A", OpstalScenario.Actief(p));
        var r = Bereken(p, "B");   // zonder opstal wordt elk scenario A
        Assert.Equal(300_000m, Post(r, "Aankoopprijs grond"));
        Assert.Equal(36_000m, Post(r, "Registratierechten"));
        Assert.Equal(0m, Post(r, "Canon"));
    }

    [Fact]
    public void Opstal_heeft_vier_scenarios_en_B_is_het_actieve()
    {
        var p = Params();
        Assert.Equal(new[] { "A", "B", "T", "C" }, OpstalScenario.Beschikbaar(p));
        Assert.Equal("B", OpstalScenario.Actief(p));
    }

    [Fact]
    public void B_alles_tijdig_verkocht_heeft_canon_en_opstalkosten_maar_geen_aankoop_en_geen_grondfinanciering()
    {
        var r = Bereken(Params(), "B");
        Assert.Equal(24_000m, Post(r, "Canon recht van opstal"));            // 12.000 per jaar x 24 maanden
        Assert.Equal(10_000m, Post(r, "Opstalvergoeding"));
        Assert.Equal(680m, Post(r, "Registratierecht opstalrecht"));         // 2 % x (24.000 + 10.000)
        Assert.Equal(2_420m, Post(r, "Notaris: aktekosten opstalrecht"));    // 2.000 + 21 % btw
        Assert.Equal(0m, Post(r, "Aankoopprijs grond"));
        Assert.Equal(0m, Post(r, "Registratierechten"));
        Assert.Equal(0m, Post(r, "Straight loan grond"));
    }

    [Fact]
    public void C_niets_verkocht_koopt_alles_aan_de_vaste_opstalprijs_met_rechten_notaris_en_rente()
    {
        var r = Bereken(Params(), "C");
        Assert.Equal(400_000m, Post(r, "Aankoopprijs grond"));               // niet de gewone 300.000
        Assert.Equal(48_000m, Post(r, "Registratierechten"));                // 12 % x 400.000
        Assert.Equal(NotarisTarief.EerelonInclBtw(400_000m), Post(r, "Notariskosten (ereloon)"));
        Assert.Equal(1_815m, Post(r, "Notaris: aktekosten en uitgaven"));    // 1.500 + 21 % btw
        Assert.Equal(10_000m, Post(r, "Straight loan grond"));               // 400.000 x 5 % x 6/12
        Assert.Equal(24_000m, Post(r, "Canon recht van opstal"));            // canon loopt tot de aankoop: ook in C
    }

    [Fact]
    public void Tussenscenario_koopt_enkel_het_aandeel_dat_niet_verkocht_is()
    {
        var p = Params(); p.OpstalAandeelTussen = 0.5m;
        var r = Bereken(p, "T");
        Assert.Equal(200_000m, Post(r, "Aankoopprijs grond"));
        Assert.Equal(24_000m, Post(r, "Registratierechten"));
        Assert.Equal(5_000m, Post(r, "Straight loan grond"));
    }

    [Fact]
    public void Kostprijs_stijgt_van_B_via_tussen_naar_C()
    {
        var p = Params();
        var b = Bereken(p, "B").TotaalKosten; var t = Bereken(p, "T").TotaalKosten; var c = Bereken(p, "C").TotaalKosten;
        Assert.True(b < t && t < c);
    }

    [Fact]
    public void Geen_canon_en_geen_vergoeding_geeft_geen_registratierecht_op_de_opstal()
    {
        var p = Params(); p.OpstalCanonPerJaar = null; p.OpstalVergoedingEenmalig = null;
        var r = Bereken(p, "B");
        Assert.Equal(0m, Post(r, "Canon"));
        Assert.Equal(0m, Post(r, "Registratierecht opstalrecht"));
        Assert.Equal(2_420m, Post(r, "Notaris: aktekosten opstalrecht"));    // de aktekosten blijven
    }

    [Fact]
    public void Scenario_A_bij_opstal_rekent_de_klassieke_aankoop_zonder_opstalposten()
    {
        var r = Bereken(Params(), "A");
        Assert.Equal(300_000m, Post(r, "Aankoopprijs grond"));
        Assert.Equal(0m, Post(r, "Canon"));
        Assert.Equal(0m, Post(r, "Registratierecht opstalrecht"));
    }

    [Fact]
    public void Opstalaankopen_verdelen_de_vaste_prijs_in_de_verhouding_van_de_akten()
    {
        var p = Params(); p.GrondAankopenJson = "[{\"o\":\"A\",\"p\":100000},{\"o\":\"B\",\"p\":300000}]";
        var delen = OpstalScenario.OpstalAankopen(p, 1m);
        Assert.Equal(2, delen.Count);
        Assert.Equal(100_000m, delen[0].P);
        Assert.Equal(300_000m, delen[1].P);
    }

    [Fact]
    public void Onbekend_scenario_wordt_B_bij_opstal_en_A_zonder()
    {
        Assert.Equal("B", OpstalScenario.Normaliseer("x", Params()));
        Assert.Equal("A", OpstalScenario.Normaliseer("C", Params(wijze: 0)));
    }
}
