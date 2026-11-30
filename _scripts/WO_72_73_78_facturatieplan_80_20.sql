-- =============================================
-- Eenmalige datacorrectie (30/11/2026): facturatieplan van wijzigingsopdrachten 72, 73 en 78.
--   72: 80 % bij schijf 319  ·  20 % saldo
--   73: 80 % bij schijf 379  ·  20 % saldo
--   78: 80 % bij schijf 319  ·  20 % saldo
-- Het saldo hangt, zoals in CPM, aan de laatste schijf van de betalingsgroep (geen vaste schijf).
-- Bestaande termijnen van deze drie worden vervangen.
--
-- Let op: de ondertekende PDF toont het facturatieplan van op het moment van ondertekenen. Dit script wijzigt dat document niet.
--
-- Eerst WO_72_73_78_facturatie_door_ons.sql (met @Uitvoeren = 1) draaien.
-- Daarna dit script: eerst met @Uitvoeren = 0 (toont het resultaat, bewaart niets), dan met @Uitvoeren = 1.
-- =============================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
DECLARE @Uitvoeren BIT = 0;   -- <-- 1 = echt wijzigen

DECLARE @plan TABLE (Id INT PRIMARY KEY, SchijfId INT NOT NULL);
INSERT INTO @plan (Id, SchijfId) VALUES (72, 319), (73, 379), (78, 319);

-- Controle 1: bestaan, zijn wijzigingsopdracht en worden door ons gefactureerd.
IF (SELECT COUNT(*) FROM dbo.ChangeOrder co JOIN @plan p ON p.Id = co.ID WHERE co.IsQuote = 0 AND co.Invoiceable = 1) <> (SELECT COUNT(*) FROM @plan)
BEGIN
    SELECT p.Id, co.ID AS Gevonden, co.IsQuote, co.Invoiceable FROM @plan p LEFT JOIN dbo.ChangeOrder co ON co.ID = p.Id;
    THROW 50001, N'Niet elke wijzigingsopdracht staat op "wij factureren". Draai eerst WO_72_73_78_facturatie_door_ons.sql met @Uitvoeren = 1. Niets gewijzigd.', 1;
END

-- Controle 2: de schijf hoort bij een betalingsgroep van een eenheid van die klant in dat project.
IF EXISTS (
    SELECT 1 FROM @plan p
    JOIN dbo.ChangeOrder co ON co.ID = p.Id
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Units u
        JOIN dbo.UnitConstructionValue v ON v.UnitId = u.Id
        JOIN dbo.InvoicingPaymentStages s ON s.GroupId = v.PaymentGroupId
        WHERE u.ProjectId = co.ProjectId AND u.ClientAccountID = co.ClientAccountID AND s.Id = p.SchijfId))
BEGIN
    SELECT p.Id AS WO, p.SchijfId, s.Name AS Schijf, s.GroupId FROM @plan p LEFT JOIN dbo.InvoicingPaymentStages s ON s.Id = p.SchijfId;
    THROW 50002, N'Een schijf hoort niet bij de eenheden van de klant van die wijzigingsopdracht (zie de tabel). Niets gewijzigd.', 1;
END

-- Controle 3: nog niets gefactureerd.
IF EXISTS (SELECT 1 FROM dbo.InvoicesDetails i JOIN dbo.ChangeOrderPaymentTerm t ON t.Id = i.ChangeOrderPaymentTermId JOIN @plan p ON p.Id = t.ChangeOrderId)
   OR EXISTS (SELECT 1 FROM dbo.InvoicesDetails i JOIN dbo.ChangeOrderDetail d ON d.ID = i.ChangeOrderDetailId JOIN @plan p ON p.Id = d.ChangeOrderID)
   OR EXISTS (SELECT 1 FROM dbo.ChangeOrderDetail d JOIN @plan p ON p.Id = d.ChangeOrderID WHERE d.Invoiced = 1)
    THROW 50003, N'Er is al (een deel van) een van deze wijzigingsopdrachten gefactureerd. Niets gewijzigd.', 1;

BEGIN TRAN;

DELETE t FROM dbo.ChangeOrderPaymentTerm t JOIN @plan p ON p.Id = t.ChangeOrderId;
PRINT CONCAT(N'Oude termijnen verwijderd: ', @@ROWCOUNT);

-- Voorschot (Kind 1), bij schijf (TriggerType 2)
INSERT INTO dbo.ChangeOrderPaymentTerm (ChangeOrderId, Kind, Percentage, FixedAmount, TriggerType, TriggerStageId, ReleasedAt, SortOrder, CreatedAt)
SELECT p.Id, 1, 80, NULL, 2, p.SchijfId, NULL, 0, GETDATE() FROM @plan p;

-- Saldo (Kind 3), bij de laatste schijf (TriggerType 2 zonder schijf)
INSERT INTO dbo.ChangeOrderPaymentTerm (ChangeOrderId, Kind, Percentage, FixedAmount, TriggerType, TriggerStageId, ReleasedAt, SortOrder, CreatedAt)
SELECT p.Id, 3, 20, NULL, 2, NULL, NULL, 1, GETDATE() FROM @plan p;

-- Resultaat: per termijn de schijf waar ze aan hangt (voor het saldo: de laatste schijf van elke betalingsgroep van de klant).
SELECT DISTINCT co.ID AS WO, co.Subject,
       CASE t.Kind WHEN 1 THEN N'Voorschot' WHEN 3 THEN N'Saldo' ELSE N'Tussentijds' END AS Termijn,
       t.Percentage,
       CAST((SELECT SUM(d.Number * d.Price * (1 + d.Commission / 100.0)) FROM dbo.ChangeOrderDetail d WHERE d.ChangeOrderID = co.ID) * t.Percentage / 100.0 AS DECIMAL(18,2)) AS BedragExclBtw,
       s.Id AS SchijfId, s.Name AS Schijf, u.Name AS Eenheid,
       CASE WHEN s.Invoicable = 1 OR EXISTS (SELECT 1 FROM dbo.UnitPaymentStageReached r WHERE r.UnitId = u.Id AND r.PaymentStageId = s.Id)
            THEN N'ja' ELSE N'nee' END AS SchijfBereikt
FROM @plan p
JOIN dbo.ChangeOrder co ON co.ID = p.Id
JOIN dbo.ChangeOrderPaymentTerm t ON t.ChangeOrderId = co.ID
JOIN dbo.Units u ON u.ProjectId = co.ProjectId AND u.ClientAccountID = co.ClientAccountID
JOIN dbo.UnitConstructionValue v ON v.UnitId = u.Id AND v.PaymentGroupId IS NOT NULL
JOIN dbo.InvoicingPaymentStages s ON s.GroupId = v.PaymentGroupId
 AND s.Id = ISNULL(t.TriggerStageId, (SELECT MAX(l.Id) FROM dbo.InvoicingPaymentStages l WHERE l.GroupId = v.PaymentGroupId))
ORDER BY WO, Percentage DESC, Eenheid;

IF @Uitvoeren = 1
BEGIN
    COMMIT;
    PRINT N'Facturatieplan bewaard.';
END
ELSE
BEGIN
    ROLLBACK;
    PRINT N'Proefrun: niets bewaard. Zet @Uitvoeren = 1 om te wijzigen.';
END
