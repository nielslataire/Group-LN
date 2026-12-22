-- Alleen lezen. Toont de volledige historiek van één punt, ook de regels die de tijdlijn in de app verbergt.
-- Pas @IssueId aan: het Id uit de URL (…/Issues/Details/109), NIET het P-nummer (P-028 is het PuntNr).
DECLARE @IssueId int = 109;

-- 0) Controle: in welke database zit je en welke punten bestaan er? (de laatste 15)
SELECT DB_NAME() AS Databank, COUNT(*) AS AantalPunten, MAX(PuntNr) AS HoogstePuntNr, MAX(Id) AS HoogsteId FROM ConstructionIssue;
SELECT TOP 15 Id, ProjectId, PuntNr, Title, Status FROM ConstructionIssue ORDER BY Id DESC;

-- 1) Het punt zelf
SELECT i.Id, i.ProjectId, i.PuntNr, i.Title, i.Status, i.LastSentDate, i.LastUpdatedDate, i.LastUpdatedByUserId,
       i.ResponsiblePartyId, i.AssignedUserId, i.DoNotAutoNotify
FROM ConstructionIssue i
WHERE i.Id = @IssueId;

-- 2) Alle historiekregels (Action: 0 aangemaakt, 1 gewijzigd, 2 toegewezen, 3 status gewijzigd, 4/5 bijlage, 6 bericht, 7 prioriteit, 8 doorgestuurd)
SELECT i.ProjectId, h.IssueId, h.Timestamp, h.Action, h.UserId, h.Comment, h.OldValueJson, h.NewValueJson
FROM ConstructionIssueHistory h
JOIN ConstructionIssue i ON i.Id = h.IssueId
WHERE i.Id = @IssueId
ORDER BY h.IssueId, h.Timestamp;

-- 3) Verstuurde mails voor dit punt
SELECT n.IssueId, n.SentDate, n.RecipientEmail, n.IsReminder, n.SentByUserId
FROM ConstructionIssueNotification n
JOIN ConstructionIssue i ON i.Id = n.IssueId
WHERE i.Id = @IssueId
ORDER BY n.SentDate;
