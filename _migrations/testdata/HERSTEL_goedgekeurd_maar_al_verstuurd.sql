-- Herstel: punten die op Goedgekeurd (13) staan maar al naar de aannemer gestuurd zijn (LastSentDate gevuld) -> terug naar Doorgestuurd (10).
-- Stap 1 draait enkel een SELECT: kijk de lijst na. Stap 2 (UPDATE) staat in commentaar; haal die uit commentaar als de lijst klopt.
-- Alleen punten met een aannemer en zonder interne toewijzing; Ikzelf-punten blijven zoals ze zijn.

-- Stap 1: wat zou veranderen?
SELECT i.Id, i.ProjectId, i.PuntNr, i.Title, i.Status, i.LastSentDate
FROM ConstructionIssue i
WHERE i.Status = 13 AND i.LastSentDate IS NOT NULL AND i.AssignedUserId IS NULL
ORDER BY i.ProjectId, i.PuntNr;

/*
-- Stap 2: uitvoeren
BEGIN TRAN;

INSERT INTO ConstructionIssueHistory (IssueId, Action, UserId, Timestamp, OldValueJson, NewValueJson, Comment, IsInternal)
SELECT i.Id, 3, NULL, SYSUTCDATETIME(), '13', '10', 'Hersteld naar Doorgestuurd: was al verstuurd naar de aannemer', 0
FROM ConstructionIssue i
WHERE i.Status = 13 AND i.LastSentDate IS NOT NULL AND i.AssignedUserId IS NULL;

UPDATE ConstructionIssue SET Status = 10
WHERE Status = 13 AND LastSentDate IS NOT NULL AND AssignedUserId IS NULL;

COMMIT;
*/
