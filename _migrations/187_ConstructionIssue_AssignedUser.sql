-- Punten voor jezelf ("Ikzelf"): wie intern het punt opvolgt (Users.Id). Leeg = punt voor een aannemer of nog niemand.
-- Uitvoeren VOOR de nieuwe versie van CPMCore start. Meermaals uitvoeren mag.
IF COL_LENGTH('dbo.ConstructionIssue', 'AssignedUserId') IS NULL
    ALTER TABLE dbo.ConstructionIssue ADD AssignedUserId INT NULL;
