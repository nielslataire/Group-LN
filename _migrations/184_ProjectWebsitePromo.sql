-- =============================================
-- Migratie: 184_ProjectWebsitePromo
-- Datum: 2026-12-08
-- Omschrijving: Promobadge op de publieke projectpagina's (WWWCOPRO, design-handoff "Promobadge - toepassing").
--   Eén badge per project, getoond als zegel (op een beeld), lint (bij tekst/prijs) of pill (in kaarten en de prijslijst).
--   ProjectWebsite.PromoActive          : badge aan/uit.
--   ProjectWebsite.PromoFrom / PromoUntil : optionele periode (datum, inclusief); leeg = geen grens.
--   ProjectWebsite.PromoTone            : goud | groen | wit.
--   ProjectWebsite.PromoTilt            : zegel 8 graden gekanteld.
--   ProjectWebsite.PromoValue           : groot getal, bv. "6%".
--   ProjectWebsite.PromoShort           : korte tekst voor zegel en pill, bv. "btw".
--   ProjectWebsite.PromoTitle           : langere titel voor het lint, bv. "btw op de woning".
--   ProjectWebsite.PromoSubtitle        : kleine regel eronder, bv. "onder voorwaarden".
--   ProjectWebsite.PromoInfoTitle / PromoInfoText / PromoInfoLinkText : infovenster achter de i-knop.
--   ProjectWebsite.PromoPriceNote       : zin naast de pill onder de prijslijst.
--   ProjectWebsite.PromoPlacesJson      : waar de badge staat: {"listSeal":true,"listText":true,"detailSeal":true,"detailRibbon":true,"detailPriceList":true}.
--   ProjectWebsite.PromoExplainTitle / PromoExplainText / PromoExplainNote / PromoExplainCta : uitlegblok "Actie" op de projectpagina.
--   ProjectWebsitePromoCondition        : voorwaarden in het uitlegblok (titel + tekst) met volgorde.
--   Het uitlegblok is een sorteerbaar blok (sleutel "promo") in ProjectWebsite.BlocksJson; hiervoor is geen kolom nodig.
--   Strikt additief + idempotent.
-- =============================================
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ProjectWebsite') AND name = 'PromoActive')
BEGIN
    ALTER TABLE [dbo].[ProjectWebsite] ADD
        [PromoActive]       BIT            NOT NULL CONSTRAINT DF_ProjectWebsite_PromoActive DEFAULT 0,
        [PromoFrom]         DATE           NULL,
        [PromoUntil]        DATE           NULL,
        [PromoTone]         VARCHAR(10)    NULL,
        [PromoTilt]         BIT            NOT NULL CONSTRAINT DF_ProjectWebsite_PromoTilt DEFAULT 1,
        [PromoValue]        NVARCHAR(12)   NULL,
        [PromoShort]        NVARCHAR(30)   NULL,
        [PromoTitle]        NVARCHAR(60)   NULL,
        [PromoSubtitle]     NVARCHAR(80)   NULL,
        [PromoInfoTitle]    NVARCHAR(120)  NULL,
        [PromoInfoText]     NVARCHAR(1500) NULL,
        [PromoInfoLinkText] NVARCHAR(60)   NULL,
        [PromoPriceNote]    NVARCHAR(250)  NULL,
        [PromoPlacesJson]   NVARCHAR(400)  NULL,
        [PromoExplainTitle] NVARCHAR(200)  NULL,
        [PromoExplainText]  NVARCHAR(1500) NULL,
        [PromoExplainNote]  NVARCHAR(400)  NULL,
        [PromoExplainCta]   NVARCHAR(60)   NULL;
    PRINT 'Promobadge-kolommen toegevoegd aan ProjectWebsite.';
END
ELSE PRINT 'Promobadge-kolommen bestaan al, overgeslagen.';
GO

IF OBJECT_ID('dbo.ProjectWebsitePromoCondition', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ProjectWebsitePromoCondition] (
        [Id]         INT IDENTITY(1,1) NOT NULL,
        [ProjectId]  INT            NOT NULL,
        [Title]      NVARCHAR(120)  NOT NULL,
        [Text]       NVARCHAR(500)  NULL,
        [SortOrder]  INT            NOT NULL CONSTRAINT DF_ProjectWebsitePromoCondition_Sort DEFAULT 0,
        CONSTRAINT PK_ProjectWebsitePromoCondition PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT FK_ProjectWebsitePromoCondition_Project FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Project]([ProjectID]) ON DELETE CASCADE
    );
    CREATE NONCLUSTERED INDEX [IX_ProjectWebsitePromoCondition_Project_Sort] ON [dbo].[ProjectWebsitePromoCondition]([ProjectId], [SortOrder]);
    PRINT 'Tabel ProjectWebsitePromoCondition aangemaakt.';
END
ELSE PRINT 'Tabel ProjectWebsitePromoCondition bestaat al, overgeslagen.';
GO
