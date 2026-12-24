using DALCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ServiceCore.IncomingInvoices;
using Xunit;

/// <summary>Leren per dossier: rekening en btw-code die een leverancier gewoonlijk krijgt in het dossier van één facturatiebedrijf.</summary>
public class BoekingsGeschiedenisTests
{
    private class TestDb : cpmRunningContext
    {
        private readonly string _name;
        public TestDb(string name) { _name = name; }
        protected override void OnConfiguring(DbContextOptionsBuilder b)
            => b.UseInMemoryDatabase(_name).ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
    }

    private static OctopusBoekingsRegel Regel(int issuer, int? company, int rekening, string code, int dag, int nr = 1) => new()
    {
        IssuerCompanyId = issuer, CompanyId = company, OctopusExternalId = $"1_A1_{dag}", LineNr = nr,
        DocumentDate = new DateOnly(2026, 1, dag), AccountKey = rekening, VatCodeKey = code, BaseAmount = 100m, VatAmount = 0m, UpdatedAt = DateTime.UtcNow
    };

    [Fact]
    public async Task KiestMeestGebruikteRekeningEnCodes_EnnietVanEenAnderDossier()
    {
        var db = new TestDb(Guid.NewGuid().ToString());
        db.AddRange(Regel(4, 10, 604010, "DMC21", 1), Regel(4, 10, 604010, "DMC21", 2), Regel(4, 10, 604020, "A21", 3),
                    Regel(5, 10, 611000, "XX", 4), Regel(4, 11, 999999, "ZZ", 5));
        db.SaveChanges();

        var h = await BoekingsGeschiedenisLezer.LeesAsync(db, 4, 10);

        Assert.Equal("604010", h.Rekening);
        Assert.Equal(2, h.RekeningAantal);
        Assert.Equal(new[] { "DMC21", "A21" }, h.BtwCodes);
    }

    [Fact]
    public async Task ZonderLeverancierOfGeschiedenis_IsLeeg()
    {
        var db = new TestDb(Guid.NewGuid().ToString());
        Assert.Equal(0, (await BoekingsGeschiedenisLezer.LeesAsync(db, 4, null)).AantalRegels);
        Assert.Equal(0, (await BoekingsGeschiedenisLezer.LeesAsync(db, 4, 10)).AantalRegels);
    }

    private static readonly BtwCodeOptie[] Codes =
    {
        new("A21", "Aankoop goederen 21%", 21m, 3),
        new("DMC06", "Aankoop Diensten Medecontractant 6%", 6m, 3),
        new("DMC21", "Aankoop Diensten Medecontractant 21%", 21m, 3),
        new("EXTRA", "Aankoop Medecontractant speciaal", 21m, 3),
    };

    [Fact]
    public void Voorstel_GebruiktGeschiedenis_VoorRekeningEnMedecontractantCode()
    {
        var f = new UblFactuur { Nummer = "F1", LeverancierNaam = "Dakwerken Demeyer" };
        f.Regels.Add(new UblRegel("Dakwerk", 1, 100m, 0m, "AE")); f.Netto = 100m;
        var h = new BoekingsGeschiedenis("604010", 7, new[] { "EXTRA", "DMC21" }, 7);

        var v = Assert.Single(PeppolBoekingsVoorstel.Maak(f, Codes, null, h, "BCO"));

        Assert.Equal("604010", v.Rekening);
        Assert.Contains("BCO", v.RekeningReden);
        Assert.Equal("EXTRA", v.BtwCode); // eerste uit de geschiedenis die bestaat en medecontractant is
        Assert.Contains("eerder geboekt", v.BtwReden);
    }

    [Fact]
    public void Voorstel_GeschiedeniscodeDieNietBestaatInHetDossier_WordtGenegeerd()
    {
        var f = new UblFactuur { Nummer = "F1", LeverancierNaam = "X" };
        f.Regels.Add(new UblRegel("Dakwerk", 1, 100m, 0m, "AE")); f.Netto = 100m;
        var h = new BoekingsGeschiedenis("604010", 1, new[] { "BESTAATNIET" }, 1);

        var v = Assert.Single(PeppolBoekingsVoorstel.Maak(f, Codes, null, h));

        Assert.Equal("DMC21", v.BtwCode); // terug naar de 21 %-medecontractantcode
    }
}
