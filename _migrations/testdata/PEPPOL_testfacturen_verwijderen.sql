-- ============================================================================================
-- PEPPOL_testfacturen_verwijderen.sql
-- Verwijdert ALLE facturen die via de UBL-upload (Documentencentrum, Source = 'PeppolUbl') zijn ingelezen,
-- met hun bijlagen (PDF en xml), verrijking, waarschuwingen en inhoudingen, plus de onthouden
-- boekingskeuzes per leverancier (InvoiceSupplierRule met RuleType 'PeppolBoeking').
--
-- Raakt enkel CPM. Een boeking in het Octopus-testdossier blijft staan: verwijder die daar zelf.
-- Handmatig of via de Peppol-upload aangemaakte facturen van andere bronnen blijven onaangeroerd.
--
-- Eén factuur verwijderen kan ook in CPM zelf: Documentencentrum > document > "Document verwijderen".
-- Enkel bepaalde facturen? Zet hieronder @alleen op een lijst van Ids, anders NULL voor alles.
-- ============================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @alleen TABLE (Id int PRIMARY KEY);
-- INSERT INTO @alleen (Id) VALUES (123), (124);   -- <- haal de streepjes weg om enkel deze te verwijderen

DECLARE @doel TABLE (Id int PRIMARY KEY);
INSERT INTO @doel (Id)
SELECT i.Id FROM dbo.IncommingInvoices i
WHERE i.Source = N'PeppolUbl' AND (NOT EXISTS (SELECT 1 FROM @alleen) OR i.Id IN (SELECT Id FROM @alleen));

-- Voorbeeld van wat er weggaat (kijk dit na voor je de rest laat lopen):
SELECT i.Id, i.SupplierName, i.ExternalId AS Factuurnummer, i.Date, i.Price, i.OctopusBookingStatus, i.OctopusJournalKey, i.OctopusDocumentSequenceNr
FROM dbo.IncommingInvoices i WHERE i.Id IN (SELECT Id FROM @doel) ORDER BY i.Id;

BEGIN TRAN;
DELETE FROM dbo.IncommingInvoiceInhoudingAfhandeling WHERE InhoudingId IN (SELECT h.Id FROM dbo.IncommingInvoiceInhouding h WHERE h.IncommingInvoiceId IN (SELECT Id FROM @doel));
DELETE FROM dbo.IncommingInvoiceInhouding WHERE IncommingInvoiceId IN (SELECT Id FROM @doel);
DELETE FROM dbo.IncomingInvoiceAttachments WHERE IncomingInvoiceId IN (SELECT Id FROM @doel);
DELETE FROM dbo.IncomingInvoiceEnrichment WHERE IncomingInvoiceId IN (SELECT Id FROM @doel);
DELETE FROM dbo.IncomingInvoiceWarning WHERE IncomingInvoiceId IN (SELECT Id FROM @doel);
DELETE FROM dbo.IncommingInvoiceDetail WHERE IncommingInvoiceID IN (SELECT Id FROM @doel);
-- De controle van de inhoudingsplicht blijft als bewijs bestaan, maar hangt niet meer aan de factuur.
UPDATE dbo.SupplierRetainmentCheck SET IncomingInvoiceId = NULL WHERE IncomingInvoiceId IN (SELECT Id FROM @doel);
DELETE FROM dbo.IncommingInvoices WHERE Id IN (SELECT Id FROM @doel);

-- Onthouden keuzes (rekening en btw-code per leverancier) alleen wissen als alles verwijderd wordt.
IF NOT EXISTS (SELECT 1 FROM @alleen)
    DELETE FROM dbo.InvoiceSupplierRule WHERE RuleType = N'PeppolBoeking';
COMMIT;
PRINT 'Peppol-testfacturen verwijderd.';
