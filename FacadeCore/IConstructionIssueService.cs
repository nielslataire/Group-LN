using DALCore.Models;
using BOCore;

namespace FacadeCore;

/// <summary>Nieuwe plaats van een pin op een nieuwere versie van een plan.</summary>
public sealed record PinTransferItem(int Id, int Page, decimal X, decimal Y);

public interface IConstructionIssueService
{
    Task<ConstructionIssue?> GetById(int projectId, int id);
    Task<List<ConstructionIssue>> Search(int projectId, ConstructionIssueFilterBO filters);
    Task<ConstructionIssue> Create(int projectId, ConstructionIssueUpsertBO dto, string? userId);
    Task<ConstructionIssue?> Update(int projectId, int id, ConstructionIssueUpsertBO dto, string? userId);
    Task<bool> ChangeStatus(int projectId, int id, int newStatus, string? optionalComment, string? userId, DateOnly? plannedDate = null);
    /// <summary>Zet het punt "In de wacht": de deadline pauzeert, optioneel met reden en opvolgdatum.</summary>
    Task<bool> PutOnHold(int projectId, int id, string? reason, DateOnly? followUp, string? userId);
    /// <summary>Bericht in de historiek (intern of zichtbaar voor de aannemer).</summary>
    Task<bool> AddMessage(int projectId, int id, string text, bool isInternal, string? userId);
    /// <summary>Zet open punten van een planversie over naar een andere versie; de oude plaats blijft in de historiek. Geeft de overgezette punt-id's terug.</summary>
    Task<List<int>> TransferPins(int projectId, int fromPlanId, int toPlanId, IReadOnlyList<PinTransferItem> items, string comment, string? userId);
    /// <summary>Zet net overgezette punten terug op hun vorige versie en plaats (uit de historiek).</summary>
    Task<List<int>> UndoPinTransfer(int projectId, int fromPlanId, int toPlanId, IReadOnlyList<int> issueIds, string? userId);
    Task<bool> AssignResponsible(int projectId, int id, int responsiblePartyType, int? responsiblePartyId, string? otherName, string? otherEmail, string? userId);
    Task AddHistory(int issueId, int action, string? userId, string? oldValueJson, string? newValueJson, string? comment);
    Task<int> BulkUpdate(int projectId, ConstructionIssueBulkUpdateBO dto, string? userId);
    Task<List<ConstructionIssueMedia>> GetMedia(int projectId, int issueId);
    Task<ConstructionIssueMedia?> AddMedia(int projectId, int issueId, string fileId, int mediaType, string? userId);
    Task<bool> DeleteMedia(int projectId, int issueId, int mediaId, string? userId);
    Task<bool> Delete(int projectId, int issueId, string? userId);
    Task<List<ConstructionIssueNotification>> GetNotifications(int projectId, int issueId);
    Task<List<ConstructionIssueCategory>> GetCategories();
    Task<List<Units>> GetProjectUnits(int projectId);
    Task<List<WarningBO>> GetContractorCommentMeldingen(IEnumerable<int> projectIds, int daysBack = 7);

    /// <summary>Aantal niet-gesloten punten over de opgegeven projecten (voor dashboard-KPI's).</summary>
    Task<int> CountOpen(IEnumerable<int> projectIds);
}