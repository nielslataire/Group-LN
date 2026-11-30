-- =============================================
-- ENKEL LEZEN (30/11/2026): aan welke betalingsschijven kunnen wijzigingsopdrachten 72, 73 en 78 hangen?
-- Wijzigt niets. Resultaat 1: het huidige facturatieplan. Resultaat 2: de schijven van de eenheden van die klant.
--
-- Kind: 1 = voorschot, 2 = tussentijds, 3 = saldo.  TriggerType: 1 = na ondertekening, 2 = bij schijf, 3 = manueel vrijgeven.
-- Een saldo (Kind 3) hangt altijd aan de "laatste schijf" van de betalingsgroep; dat is de schijf met het hoogste Id
-- (kolom SaldoSchijf = JA). Controleer dat dit de voorlopige oplevering is.
-- =============================================
SET NOCOUNT ON;
DECLARE @ids TABLE (Id INT PRIMARY KEY);
INSERT INTO @ids (Id) VALUES (72), (73), (78);

-- 1. Huidig facturatieplan (73 heeft er geen: dan staat er een rij met lege termijnkolommen)
SELECT co.ID AS WO, co.Subject,
       (SELECT SUM(d.Number * d.Price * (1 + d.Commission / 100.0)) FROM dbo.ChangeOrderDetail d WHERE d.ChangeOrderID = co.ID) AS BedragExclBtw,
       t.Id AS TermijnId, t.SortOrder, t.Kind, t.Percentage, t.FixedAmount, t.TriggerType, t.TriggerStageId, s.Name AS AanSchijf, t.ReleasedAt,
       (SELECT COUNT(*) FROM dbo.InvoicesDetails i WHERE i.ChangeOrderPaymentTermId = t.Id) AS Factuurlijnen
FROM dbo.ChangeOrder co
JOIN @ids x ON x.Id = co.ID
LEFT JOIN dbo.ChangeOrderPaymentTerm t ON t.ChangeOrderId = co.ID
LEFT JOIN dbo.InvoicingPaymentStages s ON s.Id = t.TriggerStageId
ORDER BY co.ID, t.SortOrder;

-- 2. De schijven van de eenheden van de klant
SELECT DISTINCT
       co.ID AS WO, u.Name AS Eenheid, g.Id AS GroepId, g.Name AS Betalingsgroep,
       s.Id AS SchijfId, s.Name AS Schijf, s.Percentage,
       CASE WHEN s.Id = (SELECT MAX(l.Id) FROM dbo.InvoicingPaymentStages l WHERE l.GroupId = g.Id) THEN N'JA' ELSE N'' END AS SaldoSchijf,
       CASE WHEN s.Invoicable = 1 THEN N'ja (hele groep)'
            WHEN EXISTS (SELECT 1 FROM dbo.UnitPaymentStageReached r WHERE r.UnitId = u.Id AND r.PaymentStageId = s.Id) THEN N'ja (deze eenheid)'
            ELSE N'' END AS Bereikt,
       CASE WHEN EXISTS (SELECT 1 FROM dbo.InvoicesDetails i WHERE i.LineType = N'Stages' AND i.PaymentStageId = s.Id AND i.UnitId = u.Id)
            THEN N'ja' ELSE N'' END AS AlGefactureerd
FROM dbo.ChangeOrder co
JOIN @ids x ON x.Id = co.ID
JOIN dbo.Units u ON u.ProjectId = co.ProjectId AND u.ClientAccountID = co.ClientAccountID
JOIN dbo.UnitConstructionValue v ON v.UnitId = u.Id AND v.PaymentGroupId IS NOT NULL
JOIN dbo.InvoicingPaymentGroup g ON g.Id = v.PaymentGroupId
JOIN dbo.InvoicingPaymentStages s ON s.GroupId = g.Id
ORDER BY WO, Eenheid, GroepId, SchijfId;
