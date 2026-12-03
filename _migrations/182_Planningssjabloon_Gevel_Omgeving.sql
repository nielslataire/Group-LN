-- =============================================
-- 182 (03/12/2026): gevelafwerking en omgevingswerken in de planningssjablonen "Appartementsgebouw" en "Woning".
--   1. Gevelbepleistering, houten en aluminium gevelbekleding starten pas na het plaatsen van de ramen (en nog altijd na
--      de bovenbouw). Binnen wacht niets op die werken.
--   2. De omgevingswerken starten nooit vóór het einde van die gevelafwerkingen (en nog altijd na de chape).
--   Een gevelafwerking die niet gekozen is, valt bij het toepassen vanzelf weg.
-- Vereist: 181. Additief en idempotent. Bestaande planningen wijzigen niet.
-- =============================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRAN;

DECLARE @sj TABLE (Id INT, Naam NVARCHAR(200));
INSERT INTO @sj (Id, Naam)
SELECT MIN(Id), Naam FROM dbo.PlanningSjabloon WHERE Naam IN (N'Appartementsgebouw', N'Woning') GROUP BY Naam;

DECLARE @v TABLE (Taak NVARCHAR(60), Voorganger NVARCHAR(60));
INSERT INTO @v (Taak, Voorganger) VALUES
 (N'GEVELBEPLEISTERING',  N'BUITENSCHRIJNWERK'),
 (N'GEVELBEKLEDING_HOUT', N'BUITENSCHRIJNWERK'),
 (N'GEVELBEKLEDING_ALU',  N'BUITENSCHRIJNWERK'),
 (N'OMGEVINGSWERKEN',     N'GEVELBEPLEISTERING'),
 (N'OMGEVINGSWERKEN',     N'GEVELBEKLEDING_HOUT'),
 (N'OMGEVINGSWERKEN',     N'GEVELBEKLEDING_ALU');

INSERT INTO dbo.PlanningSjabloonVoorganger (TaakId, VoorgangerCode, Type, WachtDagen)
SELECT t.Id, v.Voorganger, 0, 0
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id
JOIN @v v ON v.Taak = t.Code
WHERE NOT EXISTS (SELECT 1 FROM dbo.PlanningSjabloonVoorganger g WHERE g.TaakId = t.Id AND g.VoorgangerCode = v.Voorganger)
  AND EXISTS (SELECT 1 FROM dbo.PlanningSjabloonTaak x JOIN dbo.PlanningSjabloonBlok xb ON xb.Id = x.BlokId WHERE xb.SjabloonId = s.Id AND x.Code = v.Voorganger);
PRINT N'Voorgangers toegevoegd: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT;
PRINT N'KLAAR. Pas het projectsjabloon opnieuw toe om de nieuwe volgorde in een planning te krijgen.';
