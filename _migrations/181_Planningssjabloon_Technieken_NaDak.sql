-- =============================================
-- 181 (03/12/2026): volgorde van technieken en toestellen in de planningssjablonen "Appartementsgebouw" en "Woning".
--   1. De leidingen (elektriciteit, sanitair en verwarming) starten direct na het dak, tegelijk met de levertermijn van de ramen:
--      ze wachten niet meer op het buitenschrijnwerk. Het pleisterwerk blijft wachten op de ramen en de leidingen.
--   2. "Afwerking elektriciteit" en "Plaatsen verwarmingstoestellen" mogen starten na de chape, dus vóór en tijdens de
--      droogtijd, in plaats van na de vloer- en wandtegels en het parket.
-- Vereist: 180. Idempotent. Verwijdert en vervangt enkel voorgangers in de sjablonen; bestaande planningen wijzigen niet.
-- =============================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRAN;

DECLARE @sj TABLE (Id INT, Naam NVARCHAR(200));
INSERT INTO @sj (Id, Naam)
SELECT MIN(Id), Naam FROM dbo.PlanningSjabloon WHERE Naam IN (N'Appartementsgebouw', N'Woning') GROUP BY Naam;

-- ── 1. Leidingen niet meer na het buitenschrijnwerk (wel nog na het dak)
DELETE g
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code IN (N'LEIDINGEN_ELEKTRA', N'LEIDINGEN_SANITAIR')
JOIN dbo.PlanningSjabloonVoorganger g ON g.TaakId = t.Id AND g.VoorgangerCode = N'BUITENSCHRIJNWERK'
WHERE EXISTS (SELECT 1 FROM dbo.PlanningSjabloonVoorganger d WHERE d.TaakId = t.Id AND d.VoorgangerCode = N'B_DAK');
PRINT N'Leidingen losgemaakt van de ramen: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ── 2. Afwerking elektriciteit en verwarmingstoestellen: na de chape
INSERT INTO dbo.PlanningSjabloonVoorganger (TaakId, VoorgangerCode, Type, WachtDagen)
SELECT t.Id, N'CHAPE', 0, 0
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code IN (N'AFWERKING_ELEKTRA', N'VERWARMINGSTOESTELLEN')
WHERE NOT EXISTS (SELECT 1 FROM dbo.PlanningSjabloonVoorganger g WHERE g.TaakId = t.Id AND g.VoorgangerCode = N'CHAPE');
PRINT N'Na de chape gezet: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

DELETE g
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code IN (N'AFWERKING_ELEKTRA', N'VERWARMINGSTOESTELLEN')
JOIN dbo.PlanningSjabloonVoorganger g ON g.TaakId = t.Id AND g.VoorgangerCode IN (N'TEGELWERK', N'PARKET');
PRINT N'Wachten niet meer op tegels en parket: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT;
PRINT N'KLAAR. Pas het projectsjabloon opnieuw toe om de nieuwe volgorde in een planning te krijgen.';
