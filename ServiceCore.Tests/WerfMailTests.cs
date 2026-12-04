using CPMCore.Services;
using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ServiceCore.Tests;

public class WerfMailTests
{
    private sealed class TestDb : cpmRunningContext
    {
        private readonly string _name;
        public TestDb(string name) { _name = name; }
        protected override void OnConfiguring(DbContextOptionsBuilder b)
            => b.UseInMemoryDatabase(_name).ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
    }

    private sealed class Verzender : IEmailSender
    {
        public List<(string Aan, string? ReplyTo)> Verstuurd { get; } = new();
        public Task SendEmailAsync(string toEmail, string subject, string htmlMessage, IEnumerable<EmailAttachment>? attachments = null, string? cc = null, string? bcc = null, string? fromEmail = null, string? replyTo = null)
        { Verstuurd.Add((toEmail, replyTo)); return Task.CompletedTask; }
    }

    private static TestDb Maak(bool werfleiderActief = true)
    {
        var db = new TestDb(Guid.NewGuid().ToString());
        db.Project.Add(new Project { ProjectId = 1, ProjectName = "Residentie", AspNetUserId = "pl-1" });
        db.Users.Add(new Users { Id = 1, UserId = "pl-1", Email = "werfleider@x.be", IsActive = werfleiderActief });
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task Vertrekt_uit_de_mailbox_van_de_werfleider()
    {
        var graph = new FakeGraphIngang();
        var smtp = new Verzender();
        var mail = new WerfMail(Maak(), graph, smtp, NullLogger<WerfMail>.Instance);

        await mail.VerstuurAsync(1, "aannemer@y.be", "Punten", "<p>x</p>");

        Assert.Equal(("werfleider@x.be", "aannemer@y.be", "Punten"), Assert.Single(graph.Mails));
        Assert.Empty(smtp.Verstuurd);
    }

    [Fact]
    public async Task Zonder_actieve_werfleider_gaat_de_mail_via_het_algemene_adres()
    {
        var graph = new FakeGraphIngang();
        var smtp = new Verzender();
        var mail = new WerfMail(Maak(werfleiderActief: false), graph, smtp, NullLogger<WerfMail>.Instance);

        await mail.VerstuurAsync(1, "aannemer@y.be", "Punten", "<p>x</p>");

        Assert.Empty(graph.Mails);
        Assert.Equal(("aannemer@y.be", (string?)null), Assert.Single(smtp.Verstuurd));
    }
}
