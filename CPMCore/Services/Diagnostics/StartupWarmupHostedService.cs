using DALCore.Models;
using Microsoft.EntityFrameworkCore;

namespace CPMCore.Services.Diagnostics;

/// <summary>Warmt de app op bij het opstarten (15/12/2026): de eerste aanvraag na een start was 3 à 5 keer trager omdat EF het model en de
/// query's pas dan opbouwde en de databaseverbinding pas dan openging. Hier lopen een paar lichte leesopdrachten (Take(1)) van de drukste
/// pagina's vooraf, op de achtergrond. Er wordt niets gewijzigd en niets gemaild; een fout wordt enkel gelogd.</summary>
public sealed class StartupWarmupHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<StartupWarmupHostedService> _log;
    public StartupWarmupHostedService(IServiceScopeFactory scopes, ILogger<StartupWarmupHostedService> log) { _scopes = scopes; _log = log; }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(3), ct); // de app eerst laten opstarten
            var sw = System.Diagnostics.Stopwatch.StartNew();
            using var scope = _scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<cpmRunningContext>();
            // Elke opdracht apart: een mislukte (bv. ontbrekende kolom) mag de rest niet tegenhouden.
            async Task Run(string naam, Func<Task> q) { try { await q(); } catch (Exception ex) when (ex is not OperationCanceledException) { _log.LogDebug(ex, "Opwarmen {Naam} overgeslagen", naam); } }
            await Run("project", () => db.Project.AsNoTracking().Select(p => new { p.ProjectId, p.ProjectName }).Take(1).ToListAsync(ct));
            await Run("punten", () => db.ConstructionIssue.AsNoTracking().Include(x => x.Unit).Where(x => x.ProjectId > 0).Take(1).ToListAsync(ct));
            await Run("puntmedia", () => db.ConstructionIssueMedia.AsNoTracking().Take(1).ToListAsync(ct));
            await Run("puntmeldingen", () => db.ConstructionIssueNotification.AsNoTracking().GroupBy(n => n.IssueId).Select(g => new { g.Key, N = g.Count() }).Take(1).ToListAsync(ct));
            await Run("contracten", () => db.Contract.AsNoTracking().Select(c => new { c.CompanyId, Name = c.Company.BedrijfsNaam }).Distinct().Take(1).ToListAsync(ct));
            await Run("eenheden", () => db.Units.AsNoTracking().Take(1).ToListAsync(ct));
            await Run("plannen", () => db.UnitExecutionPlan.AsNoTracking().Take(1).ToListAsync(ct));
            await Run("gebruikers", () => db.Users.AsNoTracking().Take(1).ToListAsync(ct));
            await Run("wijzigingsopdrachten", () => db.ChangeOrder.AsNoTracking().Take(1).ToListAsync(ct));
            _log.LogInformation("Opwarmen klaar in {Ms} ms", sw.ElapsedMilliseconds);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { _log.LogWarning(ex, "Opwarmen mislukt (niet erg: de app werkt gewoon)"); }
    }
}
