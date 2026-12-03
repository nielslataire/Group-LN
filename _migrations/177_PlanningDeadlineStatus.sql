-- =============================================
-- 177 (01/12/2026): deadlinewaarschuwingen van de planning (E5).
--   PlanningDeadlineStatus: de laatst berekende waarschuwing per project of koper (enkel zolang de deadline krap of overschreden is),
--   voor het dashboard, en wat de projectleider al per e-mail kreeg.
-- Additief en idempotent. Draaien voor de app start.
-- =============================================
SET NOCOUNT ON;
IF OBJECT_ID(N'dbo.PlanningDeadlineStatus', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PlanningDeadlineStatus
    (
        Id               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PlanningDeadlineStatus PRIMARY KEY,
        ProjectId        INT            NOT NULL,
        Sleutel          NVARCHAR(40)   NOT NULL,
        ClientAccountId  INT            NULL,
        BouwPlanningId   INT            NULL,
        Naam             NVARCHAR(300)  NOT NULL,
        Plannings        NVARCHAR(1000) NULL,
        Einde            DATE           NOT NULL,
        Deadline         DATE           NOT NULL,
        Marge            INT            NOT NULL,
        Ernst            TINYINT        NOT NULL,
        BerekendOp       DATETIME2(0)   NOT NULL,
        GemaildMarge     INT            NULL,
        GemaildDeadline  DATE           NULL,
        GemaildOp        DATETIME2(0)   NULL
    );
    CREATE UNIQUE INDEX UX_PlanningDeadlineStatus_Project_Sleutel ON dbo.PlanningDeadlineStatus (ProjectId, Sleutel);
    PRINT N'Tabel PlanningDeadlineStatus aangemaakt.';
END
PRINT N'KLAAR.';
