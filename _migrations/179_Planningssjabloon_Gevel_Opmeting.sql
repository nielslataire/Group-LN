-- =============================================
-- 179 (03/12/2026): bouwregels in de planningssjablonen "Appartementsgebouw" en "Woning".
--   1. Gevelmetselwerk: start zoals vroeger na het metselwerk van de eerste bouwlaag, maar eindigt nu ten vroegste
--      5 werkdagen NA het metselwerk van de bovenste bouwlaag (voorganger METSELWERK_RUWBOUW, type 2 = einde-einde).
--      In "Appartementsgebouw" krijgt het ook een norm (20 m² vloeroppervlakte per werkdag, alle bouwlagen samen),
--      zodat de duur meegroeit met het gebouw. Zonder oppervlaktes blijft de vaste duur en start het later.
--   2. Nieuwe taak "Opmeting buitenschrijnwerk" (1 dag, na het gevelmetselwerk; zonder stenen gevel na het metselwerk
--      van de bovenste bouwlaag).
--      "Plaatsen buitenschrijnwerk en glas" start ten vroegste 40 werkdagen (8 weken) na die opmeting, en nog altijd na het dak.
--   3. Dorpels komen enkel op het gelijkvloers: ze volgen na het metselwerk van de eerste bouwlaag.
--   4. Droogtijd: "Vloeren en wandtegels" en "Parket" starten ten vroegste 25 werkdagen (minimum 5 weken) na de chape.
--   5. Omgevingswerken (met de rioleringsaanleg buiten) starten na de chape, terwijl de rest van de afwerking loopt.
--      De opkuis wacht daarom zelf op de volledige afwerking.
--   De leidingen starten al na dak + buitenschrijnwerk (wind- en waterdicht): daar verandert niets.
-- Vereist: 170 en 178. Additief en idempotent. Bestaande planningen wijzigen niet.
-- =============================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRAN;

DECLARE @sj TABLE (Id INT, Naam NVARCHAR(200));
INSERT INTO @sj (Id, Naam)
SELECT MIN(Id), Naam FROM dbo.PlanningSjabloon WHERE Naam IN (N'Appartementsgebouw', N'Woning') GROUP BY Naam;

-- ── 2a. Taak "Opmeting buitenschrijnwerk", vlak vóór het plaatsen, in hetzelfde blok
INSERT INTO dbo.PlanningSjabloonTaak (BlokId, Code, Naam, Duur, Volgorde, Estafette, EstafetteWacht)
SELECT t.BlokId, N'OPMETING_BUITENSCHRIJNWERK', N'Opmeting buitenschrijnwerk', 1, t.Volgorde - 5, 0, 0
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code = N'BUITENSCHRIJNWERK'
WHERE NOT EXISTS (SELECT 1 FROM dbo.PlanningSjabloonTaak e JOIN dbo.PlanningSjabloonBlok eb ON eb.Id = e.BlokId
                  WHERE eb.SjabloonId = s.Id AND e.Code = N'OPMETING_BUITENSCHRIJNWERK');
PRINT N'Taak opmeting toegevoegd: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ── Voorgangers: taak, voorganger, type (0 = einde-begin, 2 = einde-einde), wachtdagen
DECLARE @v TABLE (Taak NVARCHAR(60), Voorganger NVARCHAR(60), Type TINYINT, Wacht INT);
INSERT INTO @v (Taak, Voorganger, Type, Wacht) VALUES
 (N'GEVELMETSELWERK',            N'METSELWERK_RUWBOUW',         2, 5),
 (N'OPMETING_BUITENSCHRIJNWERK', N'METSELWERK_RUWBOUW',         0, 0),
 (N'OPMETING_BUITENSCHRIJNWERK', N'GEVELMETSELWERK',            0, 0),
 (N'OPMETING_BUITENSCHRIJNWERK', N'DORPELS',                    0, 0),
 (N'BUITENSCHRIJNWERK',          N'OPMETING_BUITENSCHRIJNWERK', 0, 40);

INSERT INTO dbo.PlanningSjabloonVoorganger (TaakId, VoorgangerCode, Type, WachtDagen)
SELECT t.Id, v.Voorganger, v.Type, v.Wacht
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id
JOIN @v v ON v.Taak = t.Code
WHERE NOT EXISTS (SELECT 1 FROM dbo.PlanningSjabloonVoorganger g WHERE g.TaakId = t.Id AND g.VoorgangerCode = v.Voorganger);
PRINT N'Voorgangers toegevoegd: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ── 3. Dorpels: na het metselwerk van de eerste bouwlaag in plaats van de bovenste
UPDATE g SET VoorgangerCode = N'EERSTE:METSELWERK_RUWBOUW'
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code = N'DORPELS'
JOIN dbo.PlanningSjabloonVoorganger g ON g.TaakId = t.Id AND g.VoorgangerCode = N'METSELWERK_RUWBOUW';
PRINT N'Dorpels aangepast: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ── 4. Minimum 25 werkdagen tussen chape en vloerafwerking (een langere wachttijd blijft staan)
UPDATE g SET WachtDagen = 25
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code IN (N'TEGELWERK', N'PARKET')
JOIN dbo.PlanningSjabloonVoorganger g ON g.TaakId = t.Id AND g.VoorgangerCode = N'CHAPE' AND g.Type = 0
WHERE g.WachtDagen < 25;
PRINT N'Droogtijd chape gezet: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ── 5. Omgevingswerken na de chape; de opkuis wacht op de afwerking én de omgevingswerken
UPDATE g SET VoorgangerCode = N'CHAPE'
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code = N'OMGEVINGSWERKEN'
JOIN dbo.PlanningSjabloonVoorganger g ON g.TaakId = t.Id AND g.VoorgangerCode = N'B_AFWERKING';
PRINT N'Omgevingswerken na de chape: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

INSERT INTO dbo.PlanningSjabloonVoorganger (TaakId, VoorgangerCode, Type, WachtDagen)
SELECT t.Id, N'B_AFWERKING', 0, 0
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code = N'OPKUIS'
WHERE NOT EXISTS (SELECT 1 FROM dbo.PlanningSjabloonVoorganger g WHERE g.TaakId = t.Id AND g.VoorgangerCode = N'B_AFWERKING');
PRINT N'Opkuis wacht op de afwerking: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ── 1b. Norm voor het gevelmetselwerk (enkel Appartementsgebouw, enkel als er nog geen staat)
UPDATE t SET NormM2PerDag = 20, NormBasis = 0
FROM @sj s
JOIN dbo.PlanningSjabloonBlok b ON b.SjabloonId = s.Id
JOIN dbo.PlanningSjabloonTaak t ON t.BlokId = b.Id AND t.Code = N'GEVELMETSELWERK'
WHERE s.Naam = N'Appartementsgebouw' AND t.NormM2PerDag IS NULL;
PRINT N'Norm gevelmetselwerk gezet: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT;
PRINT N'KLAAR. Pas het projectsjabloon opnieuw toe om de nieuwe regels in een planning te krijgen.';
