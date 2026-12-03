-- =============================================
-- 180 (03/12/2026): rendementen en wachttijden (opgave Niels) in de planningssjablonen "Appartementsgebouw" en "Woning".
--   Duur = oppervlakte van de bouwlaag(en) ÷ rendement van één ploeg, afgerond naar boven (zie PlanningSjabloonUitrol.DuurVan).
--     Uitgraven kelder 50 · Kelderwanden 18 (+ 7 wd uitharden) · Metselwerk 30
--     Vloerisolatie 300 (PUR gelijkvloers en isobet verdiepingen samen, + 2 wd) · Vloerverwarming + druktest 140 (nieuwe taak)
--     Chape 230 (+ 30 wd droogtijd en opstoken vóór tegels en parket)
--   Gevelmetselwerk: 25 m² per dag in "Appartementsgebouw" (schatting, niet uit de opgave), zodat het met het snellere metselwerk meeloopt.
--   Een norm die je intussen zelf wijzigde blijft staan: enkel lege normen en de vroegere voorstellen worden vervangen.
--   Normen tellen enkel als de oppervlakte van het gebouw gekend is; anders blijft de vaste duur. De wachttijden tellen altijd.
-- Vereist: 179. Additief en idempotent. Bestaande planningen wijzigen niet.
-- =============================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRAN;

DECLARE @sj TABLE (Id INT, Naam NVARCHAR(200));
INSERT INTO @sj (Id, Naam)
SELECT MIN(Id), Naam FROM dbo.PlanningSjabloon WHERE Naam IN (N'Appartementsgebouw', N'Woning') GROUP BY Naam;

-- ── 1. Nieuwe taak "Vloerverwarming leggen en druktest", tussen de vloerisolatie en de chape
INSERT INTO dbo.PlanningSjabloonTaak (BlokId, Code, Naam, Duur, Volgorde, Estafette, EstafetteWacht)
SELECT t.BlokId, N'VLOERVERWARMING', N'Vloerverwarming leggen en druktest',
       CASE WHEN s.Naam = N'Woning' THEN 3 ELSE 10 END, t.Volgorde + 5, 0, 0
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code = N'ISOLATIE'
WHERE NOT EXISTS (SELECT 1 FROM dbo.PlanningSjabloonTaak e JOIN dbo.PlanningSjabloonBlok eb ON eb.Id = e.BlokId
                  WHERE eb.SjabloonId = s.Id AND e.Code = N'VLOERVERWARMING');
PRINT N'Taak vloerverwarming toegevoegd: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ── 2. Rendementen: code, nieuwe norm, basis (0 = alle bouwlagen samen, 1 = één bouwlaag), vorige voorgestelde norm
DECLARE @n TABLE (Sjabloon NVARCHAR(200), Code NVARCHAR(60), Norm DECIMAL(9,2), Basis TINYINT, Vorige DECIMAL(9,2));
INSERT INTO @n (Sjabloon, Code, Norm, Basis, Vorige)
SELECT s.Naam, n.Code, n.Norm, n.Basis, n.Vorige
FROM @sj s CROSS JOIN (VALUES
    (N'UITGRAVEN_KELDER',    50, 1, 28),
    (N'WANDEN_KELDER',       18, 1, NULL),
    (N'METSELWERK_RUWBOUW',  30, 1, 21),
    (N'ISOLATIE',           300, 0, 190),
    (N'VLOERVERWARMING',    140, 0, NULL),
    (N'CHAPE',              230, 0, 95)) AS n (Code, Norm, Basis, Vorige);
INSERT INTO @n (Sjabloon, Code, Norm, Basis, Vorige) VALUES (N'Appartementsgebouw', N'GEVELMETSELWERK', 25, 0, 20);

UPDATE t SET NormM2PerDag = n.Norm, NormBasis = n.Basis
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id
JOIN @n n ON n.Sjabloon = s.Naam AND n.Code = t.Code
WHERE t.NormM2PerDag IS NULL OR t.NormM2PerDag = n.Vorige;
PRINT N'Normen gezet: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ── 3. Volgorde: de chape wacht op de vloerverwarming in plaats van rechtstreeks op de isolatie
UPDATE g SET VoorgangerCode = N'VLOERVERWARMING'
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code = N'CHAPE'
JOIN dbo.PlanningSjabloonVoorganger g ON g.TaakId = t.Id AND g.VoorgangerCode = N'ISOLATIE';
PRINT N'Chape na de vloerverwarming: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ── 4. Nieuwe voorgangers met wachttijd: taak, voorganger, wachtdagen
DECLARE @v TABLE (Taak NVARCHAR(60), Voorganger NVARCHAR(60), Wacht INT);
INSERT INTO @v (Taak, Voorganger, Wacht) VALUES
 (N'VLOERVERWARMING', N'ISOLATIE',      2),
 (N'PREDALLEN',       N'WANDEN_KELDER', 7);

INSERT INTO dbo.PlanningSjabloonVoorganger (TaakId, VoorgangerCode, Type, WachtDagen)
SELECT t.Id, v.Voorganger, 0, v.Wacht
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id
JOIN @v v ON v.Taak = t.Code
WHERE NOT EXISTS (SELECT 1 FROM dbo.PlanningSjabloonVoorganger g WHERE g.TaakId = t.Id AND g.VoorgangerCode = v.Voorganger)
  AND EXISTS (SELECT 1 FROM dbo.PlanningSjabloonTaak x JOIN dbo.PlanningSjabloonBlok xb ON xb.Id = x.BlokId WHERE xb.SjabloonId = s.Id AND x.Code = v.Voorganger);
PRINT N'Voorgangers toegevoegd: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ── 5. Chape: 30 werkdagen droogtijd en opstoken vóór de vloerafwerking
UPDATE g SET WachtDagen = 30
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code IN (N'TEGELWERK', N'PARKET')
JOIN dbo.PlanningSjabloonVoorganger g ON g.TaakId = t.Id AND g.VoorgangerCode = N'CHAPE' AND g.Type = 0
WHERE g.WachtDagen < 30;
PRINT N'Droogtijd chape op 30: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT;
PRINT N'KLAAR. Pas het projectsjabloon opnieuw toe om de rendementen in een planning te krijgen.';
