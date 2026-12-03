using System.Globalization;
using System.Net;
using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ServiceCore.Planning;

/// <summary>
/// Bewaakt de opleverdeadlines (E5). De berekening komt uit <see cref="PlanningService.Deadlines"/>; hier wordt de stand bewaard
/// (<see cref="PlanningDeadlineStatus"/>) en krijgt de projectleider één mail per project voor deadlines die nieuw te laat zijn of verder uitliepen.
/// Een krappe marge geeft geen mail. Met de instelling <c>Planning:DeadlineMail</c> = false vertrekt er niets.
/// </summary>
public class PlanningDeadlineService : IPlanningDeadlineService
{
    private static readonly CultureInfo Nl = CultureInfo.GetCultureInfo("nl-BE");

    private readonly cpmRunningContext _db;
    private readonly IPlanningService _planning;
    private readonly IEmailSender _mail;
    private readonly IConfiguration? _config;

    public PlanningDeadlineService(cpmRunningContext db, IPlanningService planning, IEmailSender mail, IConfiguration? config = null)
    {
        _db = db;
        _planning = planning;
        _mail = mail;
        _config = config;
    }

    public async Task<List<int>> TeBewakenProjecten()
    {
        var metPlanning = await _db.BouwPlanning.AsNoTracking().Where(p => p.IsActief).Select(p => p.ProjectId).Distinct().ToListAsync();
        var metStand = await _db.PlanningDeadlineStatus.AsNoTracking().Select(s => s.ProjectId).Distinct().ToListAsync();
        return metPlanning.Union(metStand).OrderBy(i => i).ToList();
    }

    public async Task<List<PlanningDeadline>> Ververs(int projectId)
    {
        var lijst = await _planning.Deadlines(projectId);
        // Het doorrekenen zet datums op de geladen taken; die horen hier niet mee bewaard te worden.
        _db.ChangeTracker.Clear();
        await Bewaar(_db, projectId, lijst);
        return lijst;
    }

    /// <summary>Zet de bewaarde stand van een project gelijk aan de berekende lijst.</summary>
    internal static async Task Bewaar(cpmRunningContext db, int projectId, IReadOnlyList<PlanningDeadline> lijst)
    {
        var bestaand = await db.PlanningDeadlineStatus.Where(s => s.ProjectId == projectId).ToListAsync();
        db.PlanningDeadlineStatus.RemoveRange(bestaand.Where(s => lijst.All(d => d.Sleutel != s.Sleutel)));
        var nu = DateTime.UtcNow;
        foreach (var d in lijst)
        {
            var s = bestaand.FirstOrDefault(x => x.Sleutel == d.Sleutel);
            if (s == null)
            {
                s = new PlanningDeadlineStatus { ProjectId = projectId, Sleutel = d.Sleutel };
                db.PlanningDeadlineStatus.Add(s);
            }
            s.ClientAccountId = d.ClientAccountId;
            s.BouwPlanningId = d.BouwPlanningId;
            s.Naam = Kort(d.Naam, 300)!;
            s.Plannings = Kort(d.Plannings, 1000);
            s.Einde = d.Einde;
            s.Deadline = d.Deadline;
            s.Marge = d.Marge;
            s.Ernst = (byte)d.Ernst;
            s.BerekendOp = nu;
            // Niet meer te laat: een volgende overschrijding is weer nieuw.
            if (d.Ernst != PlanningDeadlineErnst.TeLaat) { s.GemaildMarge = null; s.GemaildDeadline = null; s.GemaildOp = null; }
        }
        await db.SaveChangesAsync();
    }

    private static string? Kort(string? s, int max) => s == null || s.Length <= max ? s : s[..(max - 1)] + "…";

    public async Task<List<PlanningDeadline>> Bewaard(IReadOnlyCollection<int> projectIds)
    {
        if (projectIds.Count == 0) return new();
        var rijen = await _db.PlanningDeadlineStatus.AsNoTracking().Where(s => projectIds.Contains(s.ProjectId)).ToListAsync();
        return rijen.OrderBy(s => s.Marge).Select(Dto).ToList();
    }

    private static PlanningDeadline Dto(PlanningDeadlineStatus s) => new()
    {
        Sleutel = s.Sleutel, ProjectId = s.ProjectId, ClientAccountId = s.ClientAccountId, BouwPlanningId = s.BouwPlanningId,
        Naam = s.Naam, Plannings = s.Plannings, Einde = s.Einde, Deadline = s.Deadline, Marge = s.Marge, Ernst = (PlanningDeadlineErnst)s.Ernst,
    };

    public async Task<int> Mail(int projectId)
    {
        if (string.Equals(_config?["Planning:DeadlineMail"], "false", StringComparison.OrdinalIgnoreCase)) return 0;

        var rijen = await _db.PlanningDeadlineStatus.Where(s => s.ProjectId == projectId && s.Ernst == (byte)PlanningDeadlineErnst.TeLaat).ToListAsync();
        // Nieuw te laat, verder uitgelopen, of de deadline zelf is gewijzigd.
        var nieuw = rijen.Where(s => s.GemaildMarge == null || s.Marge < s.GemaildMarge || s.GemaildDeadline != s.Deadline).OrderBy(s => s.Marge).ToList();
        if (nieuw.Count == 0) return 0;

        var project = await _db.Project.AsNoTracking().FirstOrDefaultAsync(p => p.ProjectId == projectId);
        if (project == null || string.IsNullOrWhiteSpace(project.AspNetUserId)) return 0;
        var adres = await _db.Users.AsNoTracking().Where(u => u.UserId == project.AspNetUserId && u.IsActive).Select(u => u.Email).FirstOrDefaultAsync();
        if (string.IsNullOrWhiteSpace(adres)) return 0;

        var naam = project.ProjectName ?? "";
        var onderwerp = nieuw.Count == 1
            ? $"Planning te laat: {naam}"
            : $"Planning te laat: {naam} ({nieuw.Count} deadlines)";
        await _mail.SendEmailAsync(adres.Trim(), onderwerp, Inhoud(naam, nieuw.Select(Dto).ToList(), Link(_config?["App:BaseUrl"], projectId)));

        // Pas na een geslaagde verzending onthouden.
        var nu = DateTime.UtcNow;
        foreach (var s in nieuw) { s.GemaildMarge = s.Marge; s.GemaildDeadline = s.Deadline; s.GemaildOp = nu; }
        await _db.SaveChangesAsync();
        return nieuw.Count;
    }

    internal static string? Link(string? baseUrl, int projectId)
        => string.IsNullOrWhiteSpace(baseUrl) ? null : $"{baseUrl.TrimEnd('/')}/Projects/{projectId}/Planning";

    internal static string Inhoud(string projectNaam, IReadOnlyList<PlanningDeadline> lijst, string? link)
    {
        var rijen = string.Concat(lijst.Select(d =>
        {
            var wie = d.ClientAccountId == null ? "Project" : d.Naam;
            var welke = string.IsNullOrWhiteSpace(d.Plannings) ? "" : $"<div style=\"color:#8892a4;font-size:12px\">{WebUtility.HtmlEncode(d.Plannings)}</div>";
            return $"""
                <tr>
                  <td style="padding:8px 12px 8px 0;border-top:1px solid #e5e7eb;vertical-align:top"><strong>{WebUtility.HtmlEncode(wie)}</strong>{welke}</td>
                  <td style="padding:8px 12px 8px 0;border-top:1px solid #e5e7eb;vertical-align:top">{d.Deadline.ToString("dd/MM/yyyy", Nl)}</td>
                  <td style="padding:8px 12px 8px 0;border-top:1px solid #e5e7eb;vertical-align:top">{d.Einde.ToString("dd/MM/yyyy", Nl)}</td>
                  <td style="padding:8px 0;border-top:1px solid #e5e7eb;vertical-align:top;color:#8B2A2A;font-weight:600">{-d.Marge} {(d.Marge == -1 ? "werkdag" : "werkdagen")}</td>
                </tr>
                """;
        }));
        var knop = link == null ? "" : $"""
              <p style="margin:20px 0 4px"><a href="{WebUtility.HtmlEncode(link)}" style="background:#0a5a3b;color:#fff;text-decoration:none;padding:10px 18px;border-radius:8px;display:inline-block;font-weight:600">Open de planning</a></p>
            """;
        return $"""
            <div style="font-family:'Segoe UI',Helvetica,Arial,sans-serif;color:#1f2937;max-width:600px">
              <p style="color:#8892a4;font-size:12px;margin:0 0 4px">Deadlinewaarschuwing</p>
              <h2 style="color:#0a5a3b;margin:0 0 14px">{WebUtility.HtmlEncode(projectNaam)}</h2>
              <p style="margin:0 0 14px">Volgens de planning valt het einde na de voorziene oplevering.</p>
              <div style="background:#eef6f1;border-left:4px solid #0a5a3b;padding:10px 14px;margin:0 0 14px">
                <div style="font-weight:600;margin-bottom:4px">Wat moet je doen?</div>
                <div>Kijk in de planning welke taken het einde bepalen en pas de volgorde of de duur aan. Klopt de deadline niet, pas dan de uitvoeringstermijn of de aanvangsdatum aan.</div>
              </div>
              <table style="border-collapse:collapse;font-size:14px;width:100%">
                <tr style="color:#8892a4;text-align:left">
                  <th style="font-weight:400;padding:0 12px 4px 0">Voor</th><th style="font-weight:400;padding:0 12px 4px 0">Deadline</th><th style="font-weight:400;padding:0 12px 4px 0">Einde</th><th style="font-weight:400;padding:0 0 4px">Te laat</th>
                </tr>
                {rijen}
              </table>
            {knop}
              <p style="color:#8892a4;font-size:12px;margin-top:18px">Automatisch bericht van de planning in CPM, omdat je projectleider bent van dit project. Je krijgt opnieuw een mail als het einde verder uitloopt.</p>
            </div>
            """;
    }
}
