-- =============================================
-- Eenmalige datacorrectie (30/11/2026): wijzigingsopdrachten 72, 73 en 78 - WIJ factureren de regels aan de klant.
--
-- De nummers hieronder zijn het interne Id van de wijzigingsopdracht (de "coid=" in de URL van het detailscherm),
-- niet het volgnummer in "WO-...-2026-073". Controleer dat in de eerste resultatentabel.
--
-- Wat het zet:
--   ChangeOrderGroup.InvoicedByUs = 1        (elke leveranciersgroep: wij factureren)
--   ChangeOrderDetail.Invoicable  = NULL     (enkel waar die op 0 stond: NULL = factureerbaar, zoals het scherm het bewaart)
--   ChangeOrder.Invoiceable       = 1
-- Het maakt GEEN facturatieplan aan. Zonder termijnen kan een getekende wijzigingsopdracht in een keer gefactureerd worden.
--
-- Gebruik: eerst draaien met @Uitvoeren = 0 (toont voor en na, wijzigt niets). Klopt het, zet dan @Uitvoeren = 1.
-- Het script is opnieuw uitvoerbaar. Loopt er nog een ondertekening, dan stopt het: het veld "factureerbaar" hoort bij de
-- inhoud die ondertekend wordt, een wijziging zou de handtekening van de klant doen weigeren.
-- =============================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
DECLARE @Uitvoeren BIT = 0;   -- <-- 1 = echt wijzigen

DECLARE @ids TABLE (Id INT PRIMARY KEY);
INSERT INTO @ids (Id) VALUES (72), (73), (78);

-- Controle: bestaan ze alle drie, en zijn het wijzigingsopdrachten (geen offertes)?
IF (SELECT COUNT(*) FROM dbo.ChangeOrder co JOIN @ids i ON i.Id = co.ID WHERE co.IsQuote = 0) <> (SELECT COUNT(*) FROM @ids)
BEGIN
    SELECT i.Id, co.ID AS Gevonden, co.IsQuote FROM @ids i LEFT JOIN dbo.ChangeOrder co ON co.ID = i.Id;
    THROW 50001, N'Niet elk nummer is een bestaande wijzigingsopdracht (zie de tabel). Niets gewijzigd.', 1;
END

-- Lopende ondertekening (Status 0 = concept, 1 = wacht op ondertekening).
IF EXISTS (SELECT 1 FROM dbo.SigningCase s JOIN @ids i ON i.Id = s.SourceEntityId WHERE s.DocumentType = N'ChangeOrder' AND s.Status IN (0, 1))
BEGIN
    SELECT s.SourceEntityId AS ChangeOrderId, s.Id AS DossierId, s.Status, s.Title
    FROM dbo.SigningCase s JOIN @ids i ON i.Id = s.SourceEntityId
    WHERE s.DocumentType = N'ChangeOrder' AND s.Status IN (0, 1);
    THROW 50002, N'Er loopt nog een ondertekening (zie de tabel). Trek die eerst in, of wacht tot ze afgerond is. Niets gewijzigd.', 1;
END

BEGIN TRAN;

-- VOOR
SELECT N'voor' AS Moment, co.ID, p.ProjectName, co.NumberYear, co.NumberSeq, co.VersionNo, co.Subject, co.DateAgreement, co.Invoiceable,
       (SELECT COUNT(*) FROM dbo.ChangeOrderGroup g WHERE g.ChangeOrderId = co.ID AND g.InvoicedByUs = 0)                  AS GroepenNietDoorOns,
       (SELECT COUNT(*) FROM dbo.ChangeOrderDetail d WHERE d.ChangeOrderID = co.ID)                                        AS Regels,
       (SELECT COUNT(*) FROM dbo.ChangeOrderDetail d WHERE d.ChangeOrderID = co.ID AND d.Invoicable = 0)                   AS RegelsNietFactureerbaar,
       (SELECT COUNT(*) FROM dbo.ChangeOrderDetail d WHERE d.ChangeOrderID = co.ID AND d.Invoiced = 1)                     AS RegelsAlGefactureerd,
       (SELECT COUNT(*) FROM dbo.ChangeOrderPaymentTerm t WHERE t.ChangeOrderId = co.ID)                                   AS Termijnen
FROM dbo.ChangeOrder co
JOIN @ids i ON i.Id = co.ID
LEFT JOIN dbo.Project p ON p.ProjectID = co.ProjectId
ORDER BY co.ID;

UPDATE g SET g.InvoicedByUs = 1
FROM dbo.ChangeOrderGroup g JOIN @ids i ON i.Id = g.ChangeOrderId
WHERE g.InvoicedByUs = 0;
PRINT CONCAT(N'Leveranciersgroepen aangepast: ', @@ROWCOUNT);

UPDATE d SET d.Invoicable = NULL
FROM dbo.ChangeOrderDetail d JOIN @ids i ON i.Id = d.ChangeOrderID
WHERE d.Invoicable = 0;
PRINT CONCAT(N'Regels aangepast: ', @@ROWCOUNT);

UPDATE co SET co.Invoiceable = 1
FROM dbo.ChangeOrder co JOIN @ids i ON i.Id = co.ID
WHERE co.Invoiceable = 0;
PRINT CONCAT(N'Wijzigingsopdrachten aangepast: ', @@ROWCOUNT);

-- NA
SELECT N'na' AS Moment, co.ID, co.Invoiceable,
       (SELECT COUNT(*) FROM dbo.ChangeOrderGroup g WHERE g.ChangeOrderId = co.ID AND g.InvoicedByUs = 0)                  AS GroepenNietDoorOns,
       (SELECT COUNT(*) FROM dbo.ChangeOrderDetail d WHERE d.ChangeOrderID = co.ID AND d.Invoicable = 0)                   AS RegelsNietFactureerbaar,
       -- De facturatiepagina zoekt het project via het contract: zonder contract verschijnt de wijzigingsopdracht daar niet.
       CASE WHEN co.ContractActivityID IS NULL THEN N'GEEN contract gekoppeld' ELSE N'ok' END                              AS Contract
FROM dbo.ChangeOrder co
JOIN @ids i ON i.Id = co.ID
ORDER BY co.ID;

IF @Uitvoeren = 1
BEGIN
    COMMIT;
    PRINT N'Wijzigingen bewaard.';
END
ELSE
BEGIN
    ROLLBACK;
    PRINT N'Proefrun: niets bewaard. Zet @Uitvoeren = 1 om te wijzigen.';
END
