-- =============================================
-- 183 (08/12/2026): vorige versies van de bouwplanning.
--   Vóór elke bewaarde wijziging aan de planning van een project bewaart CPM de stand van dat moment (alle fases, taken
--   en voorgangers van alle plannings van het project, als JSON). Opeenvolgende wijzigingen van dezelfde gebruiker binnen
--   30 minuten vormen één versie; importeren, een sjabloon toepassen, verwijderen en terugzetten maken altijd een versie.
--   Per project blijven de laatste 150 versies bewaard.
-- Vereist: 144 (ProjectPlanning). Additief en idempotent. Zonder deze tabel werkt de planning gewoon, maar zonder versies.
-- =============================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.PlanningVersie', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PlanningVersie
    (
        Id               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PlanningVersie PRIMARY KEY,
        ProjectId        INT NOT NULL CONSTRAINT FK_PlanningVersie_Project REFERENCES dbo.Project (ProjectId),
        CreatedDate      DATETIME2 NOT NULL,
        UserId           NVARCHAR(450) NULL,
        -- wat er daarna gebeurde, bv. "taakToevoegen" of "importeren"
        Aanleiding       NVARCHAR(40) NULL,
        AantalTaken      INT NOT NULL CONSTRAINT DF_PlanningVersie_AantalTaken DEFAULT (0),
        Einde            DATE NULL,
        Momentopname     NVARCHAR(MAX) NOT NULL,
        -- laatst bijgewerkt (een versie groeit mee zolang dezelfde gebruiker blijft wijzigen)
        LaatstGewijzigd  DATETIME2 NOT NULL
    );
    CREATE INDEX IX_PlanningVersie_Project ON dbo.PlanningVersie (ProjectId, CreatedDate DESC);
END
