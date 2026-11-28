-- =============================================
-- OPRUIMEN_traject_parkings_bergingen.sql  (GEEN genummerde migratie: eenmalige opruiming van een bestaand traject)
-- Besluit Niels 28/11/2026: parkings en bergingen krijgen geen eigen traject (geen mijlpalen per eenheid); ze volgen hun hoofdeenheid.
-- Nieuwe trajecten doen dat al. Dit script ruimt een BESTAAND traject op (bv. project 81 met 250 mijlpalen, de meeste van parkings en bergingen).
--
-- VEILIG: standaard (@Uitvoeren = 0) toont het script enkel wat het zou verwijderen en wat het laat staan, en draait alles terug.
--         Zet @Uitvoeren = 1 om echt te verwijderen. Maak vooraf een back-up of draai het eerst op een testdatabase.
-- Verwijdert alleen mijlpalen die:
--   * bij een eenheid horen van een andere typegroep dan woning (1) of handelsruimte/commercieel (4), dus parkings en bergingen;
--   * nog niet gestart zijn (status Nog te doen of Niet van toepassing, geen bereikte datum);
--   * niet aan een dossier of een taak hangen en door geen enkele andere mijlpaal als voorwaarde of anker gebruikt worden.
-- Alles wat daar niet aan voldoet blijft staan en wordt gemeld. Raakt niets als het project geen enkele hoofdeenheid heeft.
-- Ruimt ook de geschiedenis, de triggers en hun runs van die mijlpalen op.
-- =============================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
DECLARE @ProjectId INT = 81;      -- <-- het project
DECLARE @Uitvoeren BIT = 0;       -- <-- 0 = enkel tonen (alles wordt teruggedraaid), 1 = echt verwijderen

BEGIN TRAN;

IF NOT EXISTS (SELECT 1 FROM dbo.Units u LEFT JOIN dbo.UnitTypes t ON t.Id = u.TypeId WHERE u.ProjectId = @ProjectId AND (t.GroupId IS NULL OR t.GroupId IN (1, 4)))
BEGIN
    PRINT N'Het project heeft geen hoofdeenheden: niets gewijzigd.';
    ROLLBACK; RETURN;
END

-- Kandidaten: mijlpalen per eenheid van parkings en bergingen
DECLARE @kand TABLE (Id INT PRIMARY KEY, UnitId INT, Code NVARCHAR(100), Reden NVARCHAR(200) NULL);
INSERT INTO @kand (Id, UnitId, Code)
SELECT m.Id, m.UnitId, m.Code
FROM dbo.Mijlpaal m
JOIN dbo.Projecttraject p ON p.Id = m.ProjecttrajectId
JOIN dbo.Units u ON u.Id = m.UnitId
JOIN dbo.UnitTypes t ON t.Id = u.TypeId
WHERE p.ProjectId = @ProjectId AND t.GroupId IS NOT NULL AND t.GroupId NOT IN (1, 4);

-- Wat blijft staan, en waarom
UPDATE k SET Reden = N'al gestart of bereikt' FROM @kand k JOIN dbo.Mijlpaal m ON m.Id = k.Id WHERE m.Status NOT IN (0, 3) OR m.WerkelijkeDatum IS NOT NULL;
UPDATE k SET Reden = N'hangt aan een dossier' FROM @kand k WHERE k.Reden IS NULL AND EXISTS (SELECT 1 FROM dbo.ProjectDossierMijlpaal d WHERE d.MijlpaalId = k.Id);
UPDATE k SET Reden = N'hangt aan een taak' FROM @kand k WHERE k.Reden IS NULL AND EXISTS (SELECT 1 FROM dbo.ProjectTaak x WHERE x.MijlpaalId = k.Id);
UPDATE k SET Reden = N'is voorwaarde of anker van een andere mijlpaal' FROM @kand k WHERE k.Reden IS NULL
  AND (EXISTS (SELECT 1 FROM dbo.MijlpaalAfhankelijkheid a WHERE a.VereistMijlpaalId = k.Id AND a.MijlpaalId NOT IN (SELECT Id FROM @kand WHERE Reden IS NULL))
    OR EXISTS (SELECT 1 FROM dbo.Mijlpaal r WHERE r.RelatiefAnkerMijlpaalId = k.Id AND r.Id NOT IN (SELECT Id FROM @kand WHERE Reden IS NULL)));

SELECT N'Overzicht' AS Wat,
       COUNT(*) AS Kandidaten,
       SUM(CASE WHEN Reden IS NULL THEN 1 ELSE 0 END) AS TeVerwijderen,
       SUM(CASE WHEN Reden IS NOT NULL THEN 1 ELSE 0 END) AS BlijftStaan
FROM @kand;
SELECT N'Blijft staan' AS Wat, Reden, COUNT(*) AS Aantal FROM @kand WHERE Reden IS NOT NULL GROUP BY Reden;
SELECT N'Verwijderen per code (top 15)' AS Wat, TOP15.Code, TOP15.Aantal FROM (SELECT TOP 15 Code, COUNT(*) AS Aantal FROM @kand WHERE Reden IS NULL GROUP BY Code ORDER BY COUNT(*) DESC) TOP15;

DECLARE @weg TABLE (Id INT PRIMARY KEY);
INSERT INTO @weg SELECT Id FROM @kand WHERE Reden IS NULL;

-- Verwijderen, kinderen eerst
DELETE FROM dbo.MijlpaalTriggerRun WHERE MijlpaalId IN (SELECT Id FROM @weg);
DELETE FROM dbo.MijlpaalTrigger WHERE MijlpaalId IN (SELECT Id FROM @weg);
DELETE FROM dbo.MijlpaalHistoriek WHERE MijlpaalId IN (SELECT Id FROM @weg);
DELETE FROM dbo.MijlpaalAfhankelijkheid WHERE MijlpaalId IN (SELECT Id FROM @weg) OR VereistMijlpaalId IN (SELECT Id FROM @weg);
UPDATE dbo.Mijlpaal SET RelatiefAnkerMijlpaalId = NULL WHERE RelatiefAnkerMijlpaalId IN (SELECT Id FROM @weg);
DELETE FROM dbo.Mijlpaal WHERE Id IN (SELECT Id FROM @weg);
PRINT N'Mijlpalen verwijderd: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

IF @Uitvoeren = 1
BEGIN
    COMMIT;
    PRINT N'KLAAR: de mijlpalen van parkings en bergingen zijn verwijderd.';
END
ELSE
BEGIN
    ROLLBACK;
    PRINT N'Enkel getoond: er is niets gewijzigd. Zet @Uitvoeren = 1 om echt te verwijderen.';
END
