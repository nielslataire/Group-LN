using DALCore.Models;

namespace ServiceCore.Issues;

/// <summary>
/// "Het meest specifieke schema wint" voor de herinnering werfpunten: een schema voor een aannemer gaat voor op een schema
/// voor een project, een combinatie van beide op elk van de twee, en alle drie op het algemene schema.
/// </summary>
public static class IssueScheduleScope
{
    /// <summary>
    /// True als een ander actief schema specifieker is voor deze aannemer op dit project: het huidige schema
    /// stuurt dan geen herinnering, ook niet als dat andere schema zelf geen herinneringen heeft.
    /// </summary>
    public static bool IsCoveredByMoreSpecific(
        IEnumerable<IssueNotificationSchedule> schedules,
        int? currentSupplierId,
        int? currentProjectId,
        int supplierId,
        int projectId)
    {
        var currentRank = Rank(currentSupplierId, currentProjectId);
        return schedules.Any(s => s.IsActive
            && Rank(s.SupplierId, s.ProjectId) > currentRank
            && (s.SupplierId == null || s.SupplierId == supplierId)
            && (s.ProjectId == null || s.ProjectId == projectId));
    }

    private static int Rank(int? supplierId, int? projectId)
        => (supplierId.HasValue ? 2 : 0) + (projectId.HasValue ? 1 : 0);
}
