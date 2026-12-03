-- =============================================
-- 178 (01/12/2026): norm per planningstaak (m² vloeroppervlakte per werkdag), voor het AI-voorstel uit een beschrijving.
--   1. Kolommen PlanningSjabloonTaak.NormM2PerDag (nullable) en NormBasis (0 = alle bouwlagen samen, 1 = één bouwlaag).
--      Een norm telt enkel als de oppervlakte van het gebouw meegegeven wordt; anders blijft de vaste duur (of "dagen per eenheid") gelden.
--   2. EERSTE VOORSTEL van normen in het sjabloon "Appartementsgebouw", afgeleid uit de huidige duren met als voorbeeld project 81
--      (18 appartementen, samen 1481 m², + 15 % gemene delen = 1703 m² bruto, 4 bouwlagen van ongeveer 426 m²). NA TE KIJKEN door Niels.
--      Wordt enkel gezet zolang geen enkele taak van het sjabloon een norm heeft.
-- Vereist: 174. Additief en idempotent. Draaien voor de app start.
-- =============================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF COL_LENGTH(N'dbo.PlanningSjabloonTaak', N'NormM2PerDag') IS NULL
    ALTER TABLE dbo.PlanningSjabloonTaak ADD NormM2PerDag DECIMAL(9,2) NULL;
IF COL_LENGTH(N'dbo.PlanningSjabloonTaak', N'NormBasis') IS NULL
    ALTER TABLE dbo.PlanningSjabloonTaak ADD NormBasis TINYINT NOT NULL CONSTRAINT DF_PlanningSjabloonTaak_NormBasis DEFAULT 0;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRAN;

DECLARE @s INT;
SELECT @s = MIN(Id) FROM dbo.PlanningSjabloon WHERE Naam = N'Appartementsgebouw';
IF @s IS NULL
BEGIN
    PRINT N'Sjabloon "Appartementsgebouw" niet gevonden: enkel de kolommen toegevoegd.';
    ROLLBACK; RETURN;
END
IF EXISTS (SELECT 1 FROM dbo.PlanningSjabloonTaak t JOIN dbo.PlanningSjabloonBlok b ON b.Id = t.BlokId WHERE b.SjabloonId = @s AND t.NormM2PerDag IS NOT NULL)
BEGIN
    PRINT N'Het sjabloon heeft al normen: niets gewijzigd.';
    ROLLBACK; RETURN;
END

DECLARE @norm TABLE (Code NVARCHAR(60), Norm DECIMAL(9,2), Basis TINYINT);
INSERT INTO @norm (Code, Norm, Basis) VALUES
    -- per bouwlaag (of grondoppervlak)
    (N'UITGRAVEN_KELDER', 28, 1), (N'FUNDERINGEN', 28, 1), (N'RIOLERING', 43, 1), (N'VLOERPLAAT_KELDER', 85, 1),
    (N'VLOERPLAAT_GLVL', 85, 1), (N'PREDALLEN', 105, 1), (N'OPSTORT', 140, 1), (N'METSELWERK_RUWBOUW', 21, 1), (N'GIPSBLOKKEN', 43, 1),
    (N'PREDALLEN_DAK', 105, 1), (N'OPSTORT_DAK', 140, 1), (N'HELLINGSSCHAPE', 85, 1), (N'DAKBEDEKKING_PLAT', 28, 1),
    (N'DAKSTRUCTUUR', 28, 1), (N'DAKBEDEKKING_HELLEND', 43, 1),
    -- alle bouwlagen samen
    (N'LEIDINGEN_ELEKTRA', 68, 0), (N'LEIDINGEN_SANITAIR', 68, 0), (N'PLEISTER', 47, 0), (N'ISOLATIE', 190, 0), (N'CHAPE', 95, 0),
    (N'TEGELWERK', 47, 0), (N'PARKET', 95, 0), (N'SCHILDERWERK', 47, 0);

UPDATE t SET NormM2PerDag = n.Norm, NormBasis = n.Basis
FROM dbo.PlanningSjabloonTaak t JOIN dbo.PlanningSjabloonBlok b ON b.Id = t.BlokId JOIN @norm n ON n.Code = t.Code
WHERE b.SjabloonId = @s;
PRINT N'Normen gezet: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));
COMMIT;
PRINT N'KLAAR. Kijk de normen na bij Instellingen > Planningssjablonen > Appartementsgebouw.';
