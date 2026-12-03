using FacadeCore;

namespace CPMCore.Services;

/// <summary>De planningscijfers voor de werfkaarten (dashboard van de projectleider en de projectenlijst).</summary>
public static class PlanningKaartLader
{
    /// <summary>Raakt één planning niet doorgerekend, dan krijgen de andere projecten toch hun cijfers; dat ene project houdt de oude voetregel.</summary>
    public static async Task<Dictionary<int, PlanningDashboardProject>> Laad(IPlanningService planning, IReadOnlyCollection<int> projectIds, ILogger log)
    {
        try { return (await planning.Dashboard(projectIds)).ToDictionary(k => k.ProjectId); }
        catch (Exception ex) { log.LogWarning(ex, "Planningscijfers in één keer laden mislukt; per project opnieuw."); }

        var uit = new Dictionary<int, PlanningDashboardProject>();
        foreach (var id in projectIds)
        {
            try
            {
                foreach (var kaart in await planning.Dashboard(new[] { id })) uit[kaart.ProjectId] = kaart;
            }
            catch (Exception ex) { log.LogWarning(ex, "Planning van project {ProjectId} kon niet geladen worden.", id); }
        }
        return uit;
    }
}
