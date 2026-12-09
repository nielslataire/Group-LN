-- =============================================
-- 185 (09/12/2026): bestaande grond- en aktekostenfacturen het lijntype AkteGrond / AkteKosten geven.
--   Sinds de knop "Aktefacturen klaarzetten" krijgen de lijnen van die facturen LineType 'AkteGrond' (grondwaarde) of
--   'AkteKosten' (kosten van akte en landmeter). Het coördinatiescherm slaat facturen met dat type over (ze horen niet
--   bij de coördinatie en stonden er als "hangt aan geen schijf"). Facturen van vóór die knop hebben dat type niet.
-- Herkenning (enkel lijnen zonder bruikbaar type, en nooit een factuur die al aan een schijf/prestatie van de coördinatie hangt):
--   - grond:  de factuur staat als grondfactuur op een eenheid (Units.LandValueInvoiceId), of de beschrijving begint met
--             'Voor de aankoop van de grond van', of een lijn begint met 'Grondwaarde'.
--   - kosten: de beschrijving begint met 'Kosten van akte en landmeter', of een lijn is 'Aandeel kosten basisakte',
--             'Aandeel kosten verkavelingsakte' of 'Landmetingskosten'.
-- Eerst de SELECT (voorbeeld) bekijken, dan pas laten uitvoeren. Idempotent: tweede keer raakt niets meer.
-- =============================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Voorbeeld: welke lijnen worden aangepast?
SELECT d.Id AS LijnId, d.InvoiceId, i.PublicId, i.ProjectId, d.LineType AS HuidigType, d.Text,
       CASE
           WHEN EXISTS (SELECT 1 FROM dbo.Units u WHERE u.LandValueInvoiceId = d.InvoiceId)
                OR i.HeaderDescription LIKE N'Voor de aankoop van de grond van%'
                OR d.Text LIKE N'Grondwaarde%' THEN N'AkteGrond'
           ELSE N'AkteKosten'
       END AS NieuwType
FROM dbo.InvoicesDetails d
JOIN dbo.Invoices i ON i.Id = d.InvoiceId
WHERE (d.LineType IS NULL OR d.LineType NOT IN (N'AkteGrond', N'AkteKosten', N'ChangeOrders', N'ChangeOrderTerm', N'Stages'))
  AND (   EXISTS (SELECT 1 FROM dbo.Units u WHERE u.LandValueInvoiceId = d.InvoiceId)
       OR i.HeaderDescription LIKE N'Voor de aankoop van de grond van%'
       OR i.HeaderDescription LIKE N'Kosten van akte en landmeter%'
       OR d.Text LIKE N'Grondwaarde%'
       OR d.Text LIKE N'Aandeel kosten basisakte%'
       OR d.Text LIKE N'Aandeel kosten verkavelingsakte%'
       OR d.Text LIKE N'Landmetingskosten%')
ORDER BY d.InvoiceId, d.Id;

BEGIN TRAN;

UPDATE d
SET d.LineType = CASE
        WHEN EXISTS (SELECT 1 FROM dbo.Units u WHERE u.LandValueInvoiceId = d.InvoiceId)
             OR i.HeaderDescription LIKE N'Voor de aankoop van de grond van%'
             OR d.Text LIKE N'Grondwaarde%' THEN N'AkteGrond'
        ELSE N'AkteKosten'
    END
FROM dbo.InvoicesDetails d
JOIN dbo.Invoices i ON i.Id = d.InvoiceId
WHERE (d.LineType IS NULL OR d.LineType NOT IN (N'AkteGrond', N'AkteKosten', N'ChangeOrders', N'ChangeOrderTerm', N'Stages'))
  AND (   EXISTS (SELECT 1 FROM dbo.Units u WHERE u.LandValueInvoiceId = d.InvoiceId)
       OR i.HeaderDescription LIKE N'Voor de aankoop van de grond van%'
       OR i.HeaderDescription LIKE N'Kosten van akte en landmeter%'
       OR d.Text LIKE N'Grondwaarde%'
       OR d.Text LIKE N'Aandeel kosten basisakte%'
       OR d.Text LIKE N'Aandeel kosten verkavelingsakte%'
       OR d.Text LIKE N'Landmetingskosten%');

PRINT CONCAT(@@ROWCOUNT, N' factuurlijnen aangepast.');

-- Handmatig aangeduid door Niels (09/12/2026): deze facturen (Invoices.Id) zijn aktekosten, ook als de tekst niet herkend werd.
UPDATE dbo.InvoicesDetails
SET LineType = N'AkteKosten'
WHERE InvoiceId IN (1135, 1136, 1200)
  AND (LineType IS NULL OR LineType <> N'AkteKosten');

PRINT CONCAT(@@ROWCOUNT, N' lijnen van facturen 1135, 1136 en 1200 als aktekosten gemarkeerd.');

COMMIT TRAN;
