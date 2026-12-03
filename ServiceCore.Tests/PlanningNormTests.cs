using DALCore.Models;
using ServiceCore.Planning;
using Xunit;

/// <summary>Normen (m² per werkdag) bij een planningssjabloon (migratie 178).</summary>
public class PlanningNormTests
{
    private static PlanningSjabloon Sjabloon() => new()
    {
        Blokken =
        {
            new PlanningSjabloonBlok { Id = 1, Code = "RUW", Naam = "Ruwbouw", Volgorde = 1, Herhaling = 2, Taken =
            {
                new PlanningSjabloonTaak { Id = 1, Code = "METSELWERK", Naam = "Metselwerk", Duur = 20, NormM2PerDag = 20, Volgorde = 1 },
            } },
            new PlanningSjabloonBlok { Id = 2, Code = "AF", Naam = "Afwerking", Volgorde = 2, Taken =
            {
                new PlanningSjabloonTaak { Id = 2, Code = "DAK", Naam = "Dak", Duur = 10, NormM2PerDag = 50, NormBasis = 1, Volgorde = 1 },
                new PlanningSjabloonTaak { Id = 3, Code = "PLEISTER", Naam = "Pleister", Duur = 36, DuurPerEenheid = 2, NormM2PerDag = 50, Volgorde = 2 },
                new PlanningSjabloonTaak { Id = 4, Code = "LIFT", Naam = "Lift", Duur = 15, Volgorde = 3 },
            } },
        },
    };

    private static List<int> Duren(SjabloonVariabelen v) => PlanningSjabloonUitrol.Rol(Sjabloon(), v).Fases.SelectMany(f => f.Taken).Select(t => t.Duur).ToList();

    [Fact]
    public void Met_oppervlaktes_telt_de_norm_per_bouwlaag_grondoppervlak_of_het_hele_gebouw()
        // Metselwerk per laag (400 en 300 m²), dak op de grootste laag, pleister op alles samen, lift zonder norm.
        => Assert.Equal(new[] { 20, 15, 8, 14, 15 }, Duren(new SjabloonVariabelen(2, Eenheden: 4, Oppervlaktes: new double[] { 400, 300 })));

    [Fact]
    public void Zonder_oppervlaktes_blijft_de_duur_zoals_voorheen()
        => Assert.Equal(new[] { 20, 20, 10, 8, 15 }, Duren(new SjabloonVariabelen(2, Eenheden: 4)));
}
