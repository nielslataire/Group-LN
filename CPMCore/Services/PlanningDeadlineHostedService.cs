using FacadeCore;

namespace CPMCore.Services;

/// <summary>
/// Dagelijkse controle van de opleverdeadlines (E5): per project met een planning de waarschuwingen herberekenen, bewaren
/// en de projectleider mailen. Zo komen ook wijzigingen buiten de planning (verletdagen, uitvoeringstermijn, kopers) mee.
/// </summary>
public class PlanningDeadlineHostedService : BackgroundService
{
    private static readonly TimeSpan InitialDelay = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan PollInterval = TimeSpan.FromHours(24);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PlanningDeadlineHostedService> _logger;

    public PlanningDeadlineHostedService(IServiceScopeFactory scopeFactory, ILogger<PlanningDeadlineHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(InitialDelay, stoppingToken);
        while (!stoppingToken.IsCancellationRequested)
        {
            await RunAsync(stoppingToken);
            await Task.Delay(PollInterval, stoppingToken);
        }
    }

    private async Task RunAsync(CancellationToken ct)
    {
        try
        {
            List<int> ids;
            using (var scope = _scopeFactory.CreateScope())
                ids = await scope.ServiceProvider.GetRequiredService<IPlanningDeadlineService>().TeBewakenProjecten();

            int waarschuwingen = 0, gemaild = 0, mislukt = 0;
            foreach (var id in ids)
            {
                if (ct.IsCancellationRequested) break;
                try
                {
                    // Elk project in een eigen scope, zodat de change tracker vrijkomt.
                    using var scope = _scopeFactory.CreateScope();
                    var svc = scope.ServiceProvider.GetRequiredService<IPlanningDeadlineService>();
                    waarschuwingen += (await svc.Ververs(id)).Count;
                    gemaild += await svc.Mail(id);
                }
                catch (Exception ex)
                {
                    mislukt++;
                    _logger.LogError(ex, "Deadlinecontrole van de planning mislukt voor project {ProjectId}.", id);
                }
            }
            _logger.LogInformation("Deadlinecontrole planning: {Projecten} projecten, {Waarschuwingen} waarschuwingen, {Gemaild} gemeld per mail, {Mislukt} mislukt.",
                ids.Count, waarschuwingen, gemaild, mislukt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fout tijdens de deadlinecontrole van de planning.");
        }
    }
}
