-- Migratie 190: betaalgegevens op een binnenkomende factuur, voor het later versturen van betaallijsten.
-- PaymentReference = betalingsmededeling van de leverancier, SupplierIban = zijn rekeningnummer, SupplierReference = zijn/onze referentie (bv. de werf).
-- Gevuld door de Peppol-upload (UBL). Uitvoeren VOOR de nieuwe versie van CPMCore start, anders falen alle pagina's met facturen. Meermaals uitvoeren mag.
IF COL_LENGTH('dbo.IncommingInvoices', 'PaymentReference') IS NULL
    ALTER TABLE dbo.IncommingInvoices ADD PaymentReference NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.IncommingInvoices', 'SupplierIban') IS NULL
    ALTER TABLE dbo.IncommingInvoices ADD SupplierIban NVARCHAR(40) NULL;
IF COL_LENGTH('dbo.IncommingInvoices', 'SupplierReference') IS NULL
    ALTER TABLE dbo.IncommingInvoices ADD SupplierReference NVARCHAR(300) NULL;
