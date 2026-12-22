using System.Text.Json;
using BOCore;
using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;
using ServiceCore.Translators;

namespace ServiceCore.Issues;

public class ConstructionIssueService : IConstructionIssueService
{
    private readonly cpmRunningContext _db;
    public ConstructionIssueService(cpmRunningContext db) { _db = db; }

    public Task<List<ConstructionIssueCategory>> GetCategories() => _db.ConstructionIssueCategory.OrderBy(x => x.Name).ToListAsync();
    public Task<List<Units>> GetProjectUnits(int projectId) => _db.Units.Where(x => x.ProjectId == projectId).OrderBy(x => x.Name).ToListAsync();

    public Task<int> CountOpen(IEnumerable<int> projectIds) =>
        _db.ConstructionIssue.CountAsync(x => projectIds.Contains(x.ProjectId) && x.Status != (int)ConstructionIssueStatus.Closed);

    public Task<ConstructionIssue?> GetById(int projectId, int id) =>
        _db.ConstructionIssue
            .Include(x => x.Category)
            .Include(x => x.Unit)
            .Include(x => x.ConstructionIssueHistory)
            .Include(x => x.ConstructionIssueMedia)
            .Include(x => x.ConstructionIssueNotification)
            .FirstOrDefaultAsync(x => x.ProjectId == projectId && x.Id == id);

    public async Task<List<ConstructionIssue>> Search(int projectId, ConstructionIssueFilterBO f)
    {
        var q = _db.ConstructionIssue.Include(x => x.Category).Include(x => x.Unit).Where(x => x.ProjectId == projectId);
        if (f.Status.HasValue) q = q.Where(x => x.Status == f.Status.Value);
        if (f.UnitId.HasValue) q = q.Where(x => x.UnitId == f.UnitId.Value);
        if (f.CategoryId.HasValue) q = q.Where(x => x.CategoryId == f.CategoryId.Value);
        if (f.ResponsiblePartyType.HasValue) q = q.Where(x => x.ResponsiblePartyType == f.ResponsiblePartyType.Value);
        if (f.ResponsiblePartyId.HasValue) q = q.Where(x => x.ResponsiblePartyId == f.ResponsiblePartyId.Value);
        if (f.Priority.HasValue) q = q.Where(x => x.Priority == f.Priority.Value);
        if (f.Phase.HasValue) q = q.Where(x => x.IssuePhase == f.Phase.Value);
        if (f.Type.HasValue) q = q.Where(x => x.IssueType == f.Type.Value);
        if (f.Sent.HasValue)
            q = f.Sent.Value ? q.Where(x => x.LastSentDate != null) : q.Where(x => x.LastSentDate == null);
        if (f.Overdue == true) q = q.Where(x => x.DueDate.HasValue && x.DueDate < DateOnly.FromDateTime(DateTime.Today) && x.Status != (int)ConstructionIssueStatus.Closed);
        if (!string.IsNullOrWhiteSpace(f.Text)) q = q.Where(x => x.Title.Contains(f.Text) || x.LocationText.Contains(f.Text) || (x.Description ?? "").Contains(f.Text));
        return await q.OrderBy(x => x.Status).ThenBy(x => x.DueDate).ThenByDescending(x => x.CreatedDate).ToListAsync();
    }

    public async Task<ConstructionIssue> Create(int projectId, ConstructionIssueUpsertBO dto, string? userId)
    {
        var entity = new ConstructionIssue { ProjectId = projectId, CreatedByUserId = userId, CreatedDate = DateTime.UtcNow };
        var createTranslate = ConstructionIssueTranslator.TranslateBOToEntity(entity, dto);
        if (createTranslate != ErrorCode.Success)
            throw new InvalidOperationException($"ConstructionIssue translation failed: {createTranslate}");
        entity.LastUpdatedByUserId = userId;
        entity.LastUpdatedDate = DateTime.UtcNow;
        entity.PuntNr = (await _db.ConstructionIssue.Where(x => x.ProjectId == projectId).MaxAsync(x => x.PuntNr) ?? 0) + 1;
        _db.ConstructionIssue.Add(entity);
        await _db.SaveChangesAsync();
        await AddHistory(entity.Id, (int)ConstructionIssueHistoryAction.Created, userId, null, JsonSerializer.Serialize(BuildIssueHistorySnapshot(entity)), "Punt aangemaakt");
        return entity;
    }

    public async Task<ConstructionIssue?> Update(int projectId, int id, ConstructionIssueUpsertBO dto, string? userId)
    {
        var entity = await _db.ConstructionIssue.FirstOrDefaultAsync(x => x.ProjectId == projectId && x.Id == id);
        if (entity == null) return null;
        var old = JsonSerializer.Serialize(BuildIssueHistorySnapshot(entity));
        var createTranslate = ConstructionIssueTranslator.TranslateBOToEntity(entity, dto);
        if (createTranslate != ErrorCode.Success)
            throw new InvalidOperationException($"ConstructionIssue translation failed: {createTranslate}");
        entity.LastUpdatedByUserId = userId;
        entity.LastUpdatedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await AddHistory(id, (int)ConstructionIssueHistoryAction.Updated, userId, old, JsonSerializer.Serialize(BuildIssueHistorySnapshot(entity)), "Punt geupdate");
        return entity;
    }

    public async Task<bool> ChangeStatus(int projectId, int id, int newStatus, string? optionalComment, string? userId, DateOnly? plannedDate = null)
    {
        var entity = await _db.ConstructionIssue.FirstOrDefaultAsync(x => x.ProjectId == projectId && x.Id == id);
        if (entity == null) return false;
        var old = entity.Status;
        entity.Status = newStatus;
        entity.LastUpdatedByUserId = userId;
        entity.LastUpdatedDate = DateTime.UtcNow;
        if (newStatus == (int)ConstructionIssueStatus.Resolved) entity.ResolvedDate = DateTime.UtcNow;
        if (newStatus == (int)ConstructionIssueStatus.Closed) entity.ClosedDate = DateTime.UtcNow;
        if (newStatus == (int)ConstructionIssueStatus.InProgress) entity.PlannedDate = plannedDate;
        if (old == (int)ConstructionIssueStatus.OnHold && newStatus != (int)ConstructionIssueStatus.OnHold) ResumeDeadline(entity);
        await _db.SaveChangesAsync();
        await AddHistory(id, (int)ConstructionIssueHistoryAction.StatusChanged, userId, old.ToString(), newStatus.ToString(), optionalComment);
        return true;
    }

    // ── In de wacht (design-handoff 40o): de deadline loopt niet door zolang het punt wacht ──────────────
    private static void ResumeDeadline(ConstructionIssue entity)
    {
        if (entity.OnHoldSince.HasValue && entity.DueDate.HasValue)
        {
            var days = (int)Math.Max(0, (DateTime.UtcNow.Date - entity.OnHoldSince.Value.Date).TotalDays);
            entity.DueDate = entity.DueDate.Value.AddDays(days);
        }
        entity.OnHoldSince = null;
        entity.OnHoldReason = null;
        entity.FollowUpDate = null;
    }

    public async Task<bool> PutOnHold(int projectId, int id, string? reason, DateOnly? followUp, string? userId)
    {
        var entity = await _db.ConstructionIssue.FirstOrDefaultAsync(x => x.ProjectId == projectId && x.Id == id);
        if (entity == null) return false;
        var old = entity.Status;
        if (old != (int)ConstructionIssueStatus.OnHold) entity.OnHoldSince = DateTime.UtcNow;
        entity.Status = (int)ConstructionIssueStatus.OnHold;
        entity.OnHoldReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        entity.FollowUpDate = followUp;
        entity.LastUpdatedByUserId = userId;
        entity.LastUpdatedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await AddHistory(id, (int)ConstructionIssueHistoryAction.StatusChanged, userId, old.ToString(), entity.Status.ToString(),
            (entity.OnHoldReason ?? "") + (followUp.HasValue ? " · opvolgen " + followUp.Value.ToString("dd/MM") : ""));
        return true;
    }

    public async Task<bool> AddMessage(int projectId, int id, string text, bool isInternal, string? userId)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;
        if (!await _db.ConstructionIssue.AnyAsync(x => x.ProjectId == projectId && x.Id == id)) return false;
        _db.ConstructionIssueHistory.Add(new ConstructionIssueHistory
        {
            IssueId = id, Action = (int)ConstructionIssueHistoryAction.CommentAdded, UserId = userId, Timestamp = DateTime.UtcNow,
            Comment = text.Trim(), IsInternal = isInternal
        });
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignResponsible(int projectId, int id, int type, int? responsiblePartyId, string? otherName, string? otherEmail, string? userId)
    {
        var entity = await _db.ConstructionIssue.FirstOrDefaultAsync(x => x.ProjectId == projectId && x.Id == id);
        if (entity == null) return false;
        entity.ResponsiblePartyType = type;
        if (type != (int)ConstructionIssueResponsiblePartyType.Internal) entity.AssignedUserId = null;
        entity.ResponsiblePartyId = responsiblePartyId;
        entity.ResponsibleOtherName = otherName;
        entity.ResponsibleOtherEmail = otherEmail;
        entity.LastUpdatedByUserId = userId;
        entity.LastUpdatedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await AddHistory(id, (int)ConstructionIssueHistoryAction.Assigned, userId, null, JsonSerializer.Serialize(new { type, responsiblePartyId, otherName, otherEmail }), "Verantwoordelijke geupdate");
        return true;
    }

    public async Task<int> BulkUpdate(int projectId, ConstructionIssueBulkUpdateBO dto, string? userId)
    {
        var ids = dto.IssueIds?.Distinct().ToList() ?? new List<int>();
        if (!ids.Any()) return 0;

        var issues = await _db.ConstructionIssue.Where(x => x.ProjectId == projectId && ids.Contains(x.Id)).ToListAsync();
        foreach (var issue in issues)
        {
            var old = JsonSerializer.Serialize(BuildIssueHistorySnapshot(issue));
            if (dto.ResponsiblePartyType.HasValue) issue.ResponsiblePartyType = dto.ResponsiblePartyType.Value;
            if (dto.ResponsiblePartyType.HasValue && dto.ResponsiblePartyType.Value != (int)ConstructionIssueResponsiblePartyType.Internal) issue.AssignedUserId = null;
            if (dto.ResponsiblePartyType.HasValue || dto.ResponsiblePartyId.HasValue || dto.ResponsibleOtherName != null || dto.ResponsibleOtherEmail != null)
            {
                issue.ResponsiblePartyId = dto.ResponsiblePartyId;
                issue.ResponsibleOtherName = dto.ResponsibleOtherName;
                issue.ResponsibleOtherEmail = dto.ResponsibleOtherEmail;
            }
            if (dto.Status.HasValue) issue.Status = dto.Status.Value;
            if (dto.Status.HasValue && dto.Status.Value == (int)ConstructionIssueStatus.InProgress && dto.PlannedDate.HasValue) issue.PlannedDate = dto.PlannedDate;
            if (dto.DueDate.HasValue) issue.DueDate = dto.DueDate;
            if (dto.Priority.HasValue) issue.Priority = dto.Priority.Value;
            if (dto.IssueType.HasValue) issue.IssueType = dto.IssueType.Value;
            if (dto.IssuePhase.HasValue) issue.IssuePhase = dto.IssuePhase.Value;
            if (dto.CategoryId.HasValue) issue.CategoryId = dto.CategoryId.Value;
            issue.LastUpdatedByUserId = userId;
            issue.LastUpdatedDate = DateTime.UtcNow;
            await AddHistory(issue.Id, (int)ConstructionIssueHistoryAction.Updated, userId, old, JsonSerializer.Serialize(BuildIssueHistorySnapshot(issue)), "Bulk update");
        }

        await _db.SaveChangesAsync();
        return issues.Count;
    }

    public async Task<List<ConstructionIssueMedia>> GetMedia(int projectId, int issueId)
    {
        return await _db.ConstructionIssueMedia
            .Where(x => x.IssueId == issueId && x.Issue.ProjectId == projectId)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();
    }

    public async Task<ConstructionIssueMedia?> AddMedia(int projectId, int issueId, string fileId, int mediaType, string? userId)
    {
        var exists = await _db.ConstructionIssue.AnyAsync(x => x.ProjectId == projectId && x.Id == issueId);
        if (!exists) return null;

        var entity = new ConstructionIssueMedia
        {
            IssueId = issueId,
            FileId = fileId,
            MediaType = mediaType,
            CreatedByUserId = userId,
            CreatedDate = DateTime.UtcNow
        };
        _db.ConstructionIssueMedia.Add(entity);
        await _db.SaveChangesAsync();
        await AddHistory(issueId, (int)ConstructionIssueHistoryAction.AttachmentAdded, userId, null, JsonSerializer.Serialize(BuildMediaHistorySnapshot(entity)), "Bijlage toegevoegd");
        return entity;
    }

    public async Task<bool> DeleteMedia(int projectId, int issueId, int mediaId, string? userId)
    {
        var media = await _db.ConstructionIssueMedia.FirstOrDefaultAsync(x => x.Id == mediaId && x.IssueId == issueId && x.Issue.ProjectId == projectId);
        if (media == null) return false;
        _db.ConstructionIssueMedia.Remove(media);
        await _db.SaveChangesAsync();
        await AddHistory(issueId, (int)ConstructionIssueHistoryAction.AttachmentRemoved, userId, JsonSerializer.Serialize(BuildMediaHistorySnapshot(media)), null, "Bijlage verwijderd");
        return true;
    }

    public async Task<bool> Delete(int projectId, int issueId, string? userId)
    {
        var issue = await _db.ConstructionIssue.FirstOrDefaultAsync(x => x.ProjectId == projectId && x.Id == issueId);
        if (issue == null) return false;

        var reportItems = await _db.ConstructionIssueReportItem.Where(x => x.IssueId == issueId).ToListAsync();
        var notifications = await _db.ConstructionIssueNotification.Where(x => x.IssueId == issueId).ToListAsync();
        var media = await _db.ConstructionIssueMedia.Where(x => x.IssueId == issueId).ToListAsync();
        var history = await _db.ConstructionIssueHistory.Where(x => x.IssueId == issueId).ToListAsync();
        var verslagPunten = await _db.WerfverslagPunt.Where(x => x.IssueId == issueId).ToListAsync();
        if (verslagPunten.Count > 0) _db.WerfverslagPunt.RemoveRange(verslagPunten);

        if (reportItems.Count > 0) _db.ConstructionIssueReportItem.RemoveRange(reportItems);
        if (notifications.Count > 0) _db.ConstructionIssueNotification.RemoveRange(notifications);
        if (media.Count > 0) _db.ConstructionIssueMedia.RemoveRange(media);
        if (history.Count > 0) _db.ConstructionIssueHistory.RemoveRange(history);

        _db.ConstructionIssue.Remove(issue);
        await _db.SaveChangesAsync();
        return true;
    }

    public Task<List<ConstructionIssueNotification>> GetNotifications(int projectId, int issueId)
    {
        return _db.ConstructionIssueNotification
            .Where(x => x.IssueId == issueId && x.Issue.ProjectId == projectId)
            .OrderByDescending(x => x.SentDate)
            .ToListAsync();
    }

    private static object BuildIssueHistorySnapshot(ConstructionIssue issue)
    {
        return new
        {
            issue.Id,
            issue.ProjectId,
            issue.Title,
            issue.Description,
            issue.LocationText,
            issue.CategoryId,
            issue.BuildingPart,
            issue.RoomOrZone,
            issue.UnitId,
            issue.IssueType,
            issue.IssuePhase,
            issue.Priority,
            issue.Status,
            issue.ResponsiblePartyType,
            issue.ResponsiblePartyId,
            issue.ResponsibleOtherName,
            issue.ResponsibleOtherEmail,
            issue.DueDate,
            issue.ResolvedDate,
            issue.ClosedDate,
            issue.PlanDocumentId,
            issue.PlanPageNumber,
            issue.PlanXnormalized,
            issue.PlanYnormalized,
            issue.LastSentDate
        };
    }

    private static object BuildMediaHistorySnapshot(ConstructionIssueMedia media)
    {
        return new
        {
            media.Id,
            media.IssueId,
            media.FileId,
            media.MediaType,
            media.CreatedByUserId,
            media.CreatedDate
        };
    }

    // ── Pins overzetten naar een nieuwe planversie (design-handoff 70h-j) ──────────────────────────────
    private sealed record PinPlace(int Plan, int Page, decimal? X, decimal? Y);

    public async Task<List<int>> TransferPins(int projectId, int fromPlanId, int toPlanId, IReadOnlyList<PinTransferItem> items, string comment, string? userId)
    {
        var ids = items.Select(i => i.Id).ToList();
        var issues = await _db.ConstructionIssue.Where(x => x.ProjectId == projectId && x.PlanDocumentId == fromPlanId && ids.Contains(x.Id)).ToListAsync();
        var moved = new List<int>();
        foreach (var issue in issues)
        {
            // afgesloten punten blijven op de oude versie
            if (issue.Status == (int)ConstructionIssueStatus.Closed || issue.Status == (int)ConstructionIssueStatus.Resolved) continue;
            var item = items.First(i => i.Id == issue.Id);
            var before = new PinPlace(fromPlanId, issue.PlanPageNumber ?? 1, issue.PlanXnormalized, issue.PlanYnormalized);
            var after = new PinPlace(toPlanId, item.Page, item.X, item.Y);
            Place(issue, after, userId);
            AddTransferHistory(issue.Id, before, after, comment, userId);
            moved.Add(issue.Id);
        }
        await _db.SaveChangesAsync();
        return moved;
    }

    public async Task<List<int>> UndoPinTransfer(int projectId, int fromPlanId, int toPlanId, IReadOnlyList<int> issueIds, string? userId)
    {
        var issues = await _db.ConstructionIssue.Where(x => x.ProjectId == projectId && x.PlanDocumentId == toPlanId && issueIds.Contains(x.Id)).ToListAsync();
        var ids = issues.Select(i => i.Id).ToList();
        var history = await _db.ConstructionIssueHistory.AsNoTracking()
            .Where(h => ids.Contains(h.IssueId) && h.Action == (int)ConstructionIssueHistoryAction.PlanTransferred)
            .OrderByDescending(h => h.Id).ToListAsync();
        var restored = new List<int>();
        foreach (var issue in issues)
        {
            var last = history.FirstOrDefault(h => h.IssueId == issue.Id);
            var before = string.IsNullOrEmpty(last?.OldValueJson) ? null : System.Text.Json.JsonSerializer.Deserialize<PinPlace>(last!.OldValueJson);
            if (before == null || before.Plan != fromPlanId) continue;
            var now = new PinPlace(toPlanId, issue.PlanPageNumber ?? 1, issue.PlanXnormalized, issue.PlanYnormalized);
            Place(issue, before, userId);
            AddTransferHistory(issue.Id, now, before, "Overzetten ongedaan gemaakt", userId);
            restored.Add(issue.Id);
        }
        await _db.SaveChangesAsync();
        return restored;
    }

    private static void Place(ConstructionIssue issue, PinPlace place, string? userId)
    {
        issue.PlanDocumentId = place.Plan;
        issue.PlanPageNumber = place.Page;
        issue.PlanXnormalized = place.X;
        issue.PlanYnormalized = place.Y;
        issue.LastUpdatedByUserId = userId;
        issue.LastUpdatedDate = DateTime.UtcNow;
    }

    private void AddTransferHistory(int issueId, PinPlace before, PinPlace after, string comment, string? userId) =>
        _db.ConstructionIssueHistory.Add(new ConstructionIssueHistory
        {
            IssueId = issueId, Action = (int)ConstructionIssueHistoryAction.PlanTransferred, UserId = userId, Timestamp = DateTime.UtcNow, IsInternal = true,
            OldValueJson = System.Text.Json.JsonSerializer.Serialize(before), NewValueJson = System.Text.Json.JsonSerializer.Serialize(after), Comment = comment
        });

    public async Task AddHistory(int issueId, int action, string? userId, string? oldValueJson, string? newValueJson, string? comment)
    {
        _db.ConstructionIssueHistory.Add(new ConstructionIssueHistory
        {
            IssueId = issueId,
            Action = action,
            UserId = userId,
            Timestamp = DateTime.UtcNow,
            OldValueJson = oldValueJson,
            NewValueJson = newValueJson,
            Comment = comment
        });
        await _db.SaveChangesAsync();
    }

    public async Task<List<WarningBO>> GetContractorCommentMeldingen(IEnumerable<int> projectIds, int daysBack = 7)
    {
        var projectIdList = projectIds.ToList();
        if (!projectIdList.Any()) return new List<WarningBO>();

        var cutoff = DateTime.UtcNow.AddDays(-daysBack);

        // Aannemer-gebruikers: Users.Id zit in UserCompanyAccess.UserId
        var contractorIntIds = await _db.UserCompanyAccess
            .AsNoTracking()
            .Select(a => a.UserId)
            .Distinct()
            .ToListAsync();

        if (!contractorIntIds.Any()) return new List<WarningBO>();

        // Haal hun string UserId's op (gebruikt in ConstructionIssueHistory.UserId)
        var contractorUsers = await _db.Users
            .AsNoTracking()
            .Where(u => contractorIntIds.Contains(u.Id) && u.UserId != null)
            .Select(u => new { u.UserId, u.Voornaam, u.Familienaam })
            .ToListAsync();

        var contractorStringIdSet = contractorUsers.Select(u => u.UserId!).ToHashSet();
        if (!contractorStringIdSet.Any()) return new List<WarningBO>();

        // Punten voor deze projecten
        var issues = await _db.ConstructionIssue
            .AsNoTracking()
            .Where(i => projectIdList.Contains(i.ProjectId))
            .Select(i => new { i.Id, i.ProjectId, i.Title })
            .ToListAsync();

        var issueIds = issues.Select(i => i.Id).ToList();
        if (!issueIds.Any()) return new List<WarningBO>();

        // Recente commentaren van aannemers
        var recentComments = await _db.ConstructionIssueHistory
            .AsNoTracking()
            .Where(h => issueIds.Contains(h.IssueId)
                     && h.Action == (int)ConstructionIssueHistoryAction.CommentAdded
                     && h.Timestamp >= cutoff
                     && h.UserId != null
                     && contractorStringIdSet.Contains(h.UserId))
            .OrderByDescending(h => h.Timestamp)
            .ToListAsync();

        if (!recentComments.Any()) return new List<WarningBO>();

        // Projectnamen ophalen
        var projectNames = await _db.Project
            .AsNoTracking()
            .Where(p => projectIdList.Contains(p.ProjectId))
            .Select(p => new { p.ProjectId, p.ProjectName })
            .ToDictionaryAsync(p => p.ProjectId, p => p.ProjectName ?? $"Project {p.ProjectId}");

        // Naam van commentaarauteur opzoeken
        var userNameMap = contractorUsers
            .Where(u => u.UserId != null)
            .ToDictionary(u => u.UserId!, u => $"{u.Voornaam} {u.Familienaam}".Trim());

        var issueLookup = issues.ToDictionary(i => i.Id);

        // Één melding per punt met de meest recente opmerking
        return recentComments
            .GroupBy(h => h.IssueId)
            .Select(g =>
            {
                var latest = g.First();
                var issue = issueLookup.TryGetValue(g.Key, out var iss) ? iss : null;
                var authorName = latest.UserId != null && userNameMap.TryGetValue(latest.UserId, out var n) ? n : "Aannemer";
                var projectId = issue?.ProjectId ?? 0;
                var issueTitle = issue?.Title ?? "punt";
                var projectName = projectNames.TryGetValue(projectId, out var pn) ? pn : $"Project {projectId}";
                return new WarningBO
                {
                    ID = g.Key,
                    ProjectId = projectId,
                    Display = $"{authorName} plaatste een opmerking op \"{issueTitle}\" ({projectName})",
                    Type = "info",
                    Category = "aannemercommentaar"
                };
            })
            .ToList();
    }
}