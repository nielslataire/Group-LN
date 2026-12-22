using DALCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using ServiceCore.IncomingInvoices;
using Xunit;

/// <summary>Een project zonder bouwheer wordt toch voorgesteld (met een blokkade-reden), zodat de pipeline kan waarschuwen.</summary>
public class ProjectMatchingBouwheerTests
{
    private class TestDb : cpmRunningContext
    {
        private readonly string _name;
        public TestDb(string name) { _name = name; }
        protected override void OnConfiguring(DbContextOptionsBuilder b)
            => b.UseInMemoryDatabase(_name).ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
    }

    [Fact]
    public async Task ProjectZonderBouwheer_MetAdresMatch_WordtGetoondMetReden()
    {
        var db = new TestDb(Guid.NewGuid().ToString());
        db.PostalCode.Add(new PostalCode { PostcodeId = 1, Postcode = "8553", Gemeente = "OTEGEM" });
        db.Project.Add(new Project { ProjectId = 60, ProjectName = "Wonnegaarde", Street = "Zwevegemstraat", PostalCodeId = 1, IssuerCompanyIdBuilder = null });
        db.SaveChanges();
        var svc = new ProjectMatchingService(db, NullLogger<ProjectMatchingService>.Instance);

        var r = await svc.FindMatchesAsync("Referentie Zwevegemstraat - Otegem", issuerCompanyId: 5);

        var m = Assert.Single(r);
        Assert.Equal(60, m.ProjectId);
        Assert.Equal("MissingIssuerCompanyRelation", m.BlockReason);
        Assert.False(m.AllowedByFilter);
    }

    [Fact]
    public async Task ProjectVanAndereBouwheer_MetZwakkeMatch_BlijftVerborgen()
    {
        var db = new TestDb(Guid.NewGuid().ToString());
        db.PostalCode.Add(new PostalCode { PostcodeId = 1, Postcode = "8553", Gemeente = "OTEGEM" });
        db.Project.Add(new Project { ProjectId = 60, ProjectName = "Wonnegaarde", Street = "Zwevegemstraat", PostalCodeId = 1, IssuerCompanyIdBuilder = 9 });
        db.SaveChanges();
        var svc = new ProjectMatchingService(db, NullLogger<ProjectMatchingService>.Instance);

        Assert.Empty(await svc.FindMatchesAsync("Referentie Zwevegemstraat - Otegem", issuerCompanyId: 5));
    }
}
