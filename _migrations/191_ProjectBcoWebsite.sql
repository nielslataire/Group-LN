-- =============================================
-- Migratie: 191_ProjectBcoWebsite
-- Datum: 2026-12-22
-- Omschrijving: BCO-specifieke website-inhoud per project voor de nieuwe BCO-site (WWWBCO.Core, ontwerp "bco-website-pakket").
--   De projectgegevens zelf (naam, ligging, architect, oplevering, foto's, status) komen uit de bestaande Project-tabellen;
--   hier staat enkel wat BCO extra nodig heeft of anders wil tonen dan Group LN.
--   ProjectBcoWebsite : 1 rij per project - type, korte zin, eigen titel/beschrijving voor zoekmachines, werffase, opdracht, verhaal,
--                       eigen BCO-tekst, verkooplink, volgorde op de startpagina.
--   ProjectBcoVerloop : n rijen per werf - verloop per fase (periode, tekst, tot 2 foto's).
--   Strikt additief + idempotent. Geen rij = de site valt terug op de projectgegevens en laat het blok weg.
-- =============================================
IF OBJECT_ID('dbo.ProjectBcoWebsite', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ProjectBcoWebsite] (
        [ProjectId]      INT            NOT NULL,
        [BcoType]        NVARCHAR(20)   NULL,   -- nieuwbouw | meergezins | verkaveling | verbouwing
        [Omvang]         NVARCHAR(100)  NULL,   -- eigen tekst, zoals '9 woningen'; leeg = de site telt de eenheden zelf (appartementen/woningen)
        [KorteZin]       NVARCHAR(200)  NULL,   -- hoogstens 120 tekens in het ontwerp
        [SeoTitle]       NVARCHAR(120)  NULL,   -- hoogstens 60 tekens
        [SeoDescription] NVARCHAR(300)  NULL,   -- hoogstens 155 tekens
        [Fase]           TINYINT        NULL,   -- werf: 1 Grondwerk .. 6 Oplevering
        [StartWerken]    DATE           NULL,   -- werf: enkel maand en jaar tonen
        [Opdracht]       NVARCHAR(MAX)  NULL,   -- werf: "Wat we hier bouwen"
        [VerhaalTitel]   NVARCHAR(200)  NULL,   -- realisatie: verhaal onder de foto's
        [VerhaalTekst]   NVARCHAR(MAX)  NULL,
        [BcoTekst]       NVARCHAR(MAX)  NULL,   -- eigen tekst over het bouwen (niet die van Group LN)
        [VerkoopLink]    NVARCHAR(300)  NULL,   -- werf: pagina bij Group LN
        [HomeVolgorde]   INT            NULL,   -- uitgekozen voor de startpagina (1 = eerste)
        [UpdatedOn]      DATETIME2(0)   NOT NULL CONSTRAINT DF_ProjectBcoWebsite_UpdatedOn DEFAULT SYSDATETIME(),
        CONSTRAINT PK_ProjectBcoWebsite PRIMARY KEY CLUSTERED ([ProjectId]),
        CONSTRAINT FK_ProjectBcoWebsite_Project FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Project]([ProjectID]) ON DELETE CASCADE,
        CONSTRAINT CK_ProjectBcoWebsite_Fase CHECK ([Fase] IS NULL OR [Fase] BETWEEN 1 AND 6)
    );
    PRINT 'Tabel ProjectBcoWebsite aangemaakt.';
END
ELSE PRINT 'Tabel ProjectBcoWebsite bestaat al, overgeslagen.';
GO

IF OBJECT_ID('dbo.ProjectBcoVerloop', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ProjectBcoVerloop] (
        [Id]        INT IDENTITY(1,1) NOT NULL,
        [ProjectId] INT            NOT NULL,
        [Fase]      TINYINT        NOT NULL,
        [Periode]   NVARCHAR(100)  NULL,
        [Tekst]     NVARCHAR(MAX)  NULL,
        [Foto1]     NVARCHAR(260)  NULL,
        [Foto2]     NVARCHAR(260)  NULL,
        CONSTRAINT PK_ProjectBcoVerloop PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT FK_ProjectBcoVerloop_Project FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Project]([ProjectID]) ON DELETE CASCADE,
        CONSTRAINT CK_ProjectBcoVerloop_Fase CHECK ([Fase] BETWEEN 1 AND 6)
    );
    CREATE INDEX IX_ProjectBcoVerloop_ProjectId ON [dbo].[ProjectBcoVerloop]([ProjectId], [Fase]);
    PRINT 'Tabel ProjectBcoVerloop aangemaakt.';
END
ELSE PRINT 'Tabel ProjectBcoVerloop bestaat al, overgeslagen.';
GO

-- Voorstel voor het type van de 28 opgeleverde projecten van BCO (uit HUIDIGE-SITE.md van het ontwerp); Niels controleert in CPMCore.
-- Enkel invullen waar nog geen rij bestaat.
;WITH t(Slug, BcoType) AS (SELECT * FROM (VALUES
  ('verkaveling-ketenhoekstraat-merelbeke','verkaveling'),('parkdomein-kervijn-mariakerke-gent','verbouwing'),
  ('wonnegaarde-otegem','meergezins'),('sportstraat-merelbeke','nieuwbouw'),('locanda-maldegem','meergezins'),
  ('elisabeth-maldegem','meergezins'),('zuidleie-beernem','meergezins'),('de-vlaschaard-avelgem','meergezins'),
  ('t-karveel-blankenberge','meergezins'),('il-gallo-de-haan','verbouwing'),('de-vos-wenduine','meergezins'),
  ('woonproject-nieuwstraat-mechelen','nieuwbouw'),('de-broderie-gits','meergezins'),('muelenaers-westrozebeke','meergezins'),
  ('palude-zulte','meergezins'),('floreale-gentbrugge','meergezins'),('casa-matta-gent','meergezins'),
  ('normandie-de-haan','meergezins'),('zonneweelde-oostende','meergezins'),('res-riethalm-wondelgem','meergezins'),
  ('o-trevo-drongen','meergezins'),('nymphea-gent','meergezins'),('rietgracht-wondelgem','meergezins'),
  ('plaatsmolen-meulebeke','meergezins'),('savoie-blankenberge','meergezins'),('plettinck-meulebeke','meergezins'),
  ('de-sterre-meulebeke','meergezins'),('stijnen-oostende','meergezins'),
  ('verkaveling-keerstraat-vlekkem','nieuwbouw')) v(Slug, BcoType))
INSERT INTO dbo.ProjectBcoWebsite (ProjectId, BcoType)
SELECT p.ProjectID, t.BcoType
FROM t JOIN dbo.Project p ON p.Slug = t.Slug
WHERE NOT EXISTS (SELECT 1 FROM dbo.ProjectBcoWebsite w WHERE w.ProjectId = p.ProjectID);
PRINT 'Voorgesteld type ingevuld waar nog geen rij bestond.';
GO
