-- =============================================
-- Migratie: 193_OctopusBoekingsRegel
-- Datum: 2026-12-24
-- Omschrijving: boekingsregels (rekening + btw-code) van aankoopboekingen uit Octopus, per facturatiebedrijf (= dossier = rekeningstelsel).
--   De Octopus-synchronisatie vult de tabel; CPM leert eruit welke rekening en btw-code een leverancier gewoonlijk krijgt.
--   Strikt additief + idempotent. Draaien VOOR de app start.
-- =============================================
IF OBJECT_ID('dbo.OctopusBoekingsRegel', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OctopusBoekingsRegel (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OctopusBoekingsRegel PRIMARY KEY,
        IssuerCompanyId INT NOT NULL,
        OctopusExternalId NVARCHAR(100) NOT NULL,
        LineNr INT NOT NULL,
        SupplierRelationKey INT NULL,
        CompanyId INT NULL,
        DocumentDate DATE NOT NULL,
        AccountKey INT NOT NULL,
        VatCodeKey NVARCHAR(20) NULL,
        BaseAmount DECIMAL(18,2) NOT NULL,
        VatAmount DECIMAL(18,2) NOT NULL,
        Comment NVARCHAR(300) NULL,
        UpdatedAt DATETIME2 NOT NULL
    );
    CREATE UNIQUE INDEX UX_OctopusBoekingsRegel_Boeking ON dbo.OctopusBoekingsRegel (IssuerCompanyId, OctopusExternalId, LineNr);
    CREATE INDEX IX_OctopusBoekingsRegel_Leverancier ON dbo.OctopusBoekingsRegel (IssuerCompanyId, CompanyId);
    PRINT 'Tabel OctopusBoekingsRegel aangemaakt.';
END
ELSE PRINT 'Tabel OctopusBoekingsRegel bestaat al, overgeslagen.';
GO
