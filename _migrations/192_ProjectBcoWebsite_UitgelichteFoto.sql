-- =============================================
-- Migratie: 192_ProjectBcoWebsite_UitgelichteFoto
-- Datum: 2026-12-22
-- Omschrijving: kolom UitgelichteFoto op ProjectBcoWebsite (bestandsnaam van een projectfoto) voor de grote foto's op de startpagina,
--   Over BCO en Contact van bouwenconstructie.be. Leeg = de site kiest zelf de tweede foto van het project.
--   Voorziet ook de kolom Omvang voor het geval migratie 191 draaide vóór die kolom in het script stond.
--   Strikt additief + idempotent.
-- =============================================
IF OBJECT_ID('dbo.ProjectBcoWebsite', 'U') IS NOT NULL AND COL_LENGTH('dbo.ProjectBcoWebsite', 'Omvang') IS NULL
BEGIN
    ALTER TABLE dbo.ProjectBcoWebsite ADD Omvang NVARCHAR(100) NULL;
    PRINT 'Kolom Omvang toegevoegd.';
END
ELSE PRINT 'Kolom Omvang bestaat al (of tabel ontbreekt), overgeslagen.';
GO

IF OBJECT_ID('dbo.ProjectBcoWebsite', 'U') IS NOT NULL AND COL_LENGTH('dbo.ProjectBcoWebsite', 'UitgelichteFoto') IS NULL
BEGIN
    ALTER TABLE dbo.ProjectBcoWebsite ADD UitgelichteFoto NVARCHAR(260) NULL;
    PRINT 'Kolom UitgelichteFoto toegevoegd.';
END
ELSE PRINT 'Kolom UitgelichteFoto bestaat al (of tabel ontbreekt), overgeslagen.';
GO
