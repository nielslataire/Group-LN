using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;

namespace CPMCore.Services;

public class WerfMail : IWerfMail
{
    private readonly cpmRunningContext _db;
    private readonly IGraphIngang _graph;
    private readonly IEmailSender _email;
    private readonly ILogger<WerfMail> _logger;

    public WerfMail(cpmRunningContext db, IGraphIngang graph, IEmailSender email, ILogger<WerfMail> logger)
    {
        _db = db;
        _graph = graph;
        _email = email;
        _logger = logger;
    }

    public async Task<string?> WerfleiderEmailAsync(int projectId, CancellationToken ct = default)
    {
        var email = await (
            from p in _db.Project
            where p.ProjectId == projectId
            join u in _db.Users on p.AspNetUserId equals u.UserId
            where u.IsActive == true
            select u.Email).FirstOrDefaultAsync(ct);
        return string.IsNullOrWhiteSpace(email) ? null : email.Trim();
    }

    public async Task<bool> TryVanWerfleiderAsync(int projectId, string to, string subject, string html,
        IEnumerable<EmailAttachment>? attachments = null, CancellationToken ct = default)
    {
        var werfleider = await WerfleiderEmailAsync(projectId, ct);
        if (werfleider == null)
        {
            _logger.LogWarning("Werfmail voor project {ProjectId}: geen actieve werfleider met e-mailadres, het algemene adres wordt gebruikt.", projectId);
            return false;
        }

        if (await _graph.TrySendMailAsync(werfleider, to, subject, html, attachments, ct))
            return true;

        _logger.LogWarning("Werfmail voor project {ProjectId} kon niet vanuit {Werfleider} vertrekken, het algemene adres wordt gebruikt.", projectId, werfleider);
        return false;
    }

    public async Task VerstuurAsync(int projectId, string to, string subject, string html,
        IEnumerable<EmailAttachment>? attachments = null, CancellationToken ct = default)
    {
        if (await TryVanWerfleiderAsync(projectId, to, subject, html, attachments, ct))
            return;

        await _email.SendEmailAsync(to, subject, html, attachments, replyTo: await WerfleiderEmailAsync(projectId, ct));
    }
}
