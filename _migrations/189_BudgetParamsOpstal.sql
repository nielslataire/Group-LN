-- Migratie 189: recht van opstal als manier om de grond te verwerven (Projecten > Budgetten > Parameters).
-- Alleen kolommen toevoegen; bestaande budgetten blijven Aankoop (VerwervingswijzeGrond = 0).
-- Uitvoeren VOOR de nieuwe versie van CPMCore start. Meermaals uitvoeren mag.

IF COL_LENGTH('dbo.BudgetParams', 'VerwervingswijzeGrond') IS NULL
    ALTER TABLE dbo.BudgetParams ADD VerwervingswijzeGrond INT NOT NULL CONSTRAINT DF_BudgetParams_VerwervingswijzeGrond DEFAULT 0;
IF COL_LENGTH('dbo.BudgetParams', 'OpstalAankoopprijsGrond') IS NULL
    ALTER TABLE dbo.BudgetParams ADD OpstalAankoopprijsGrond DECIMAL(18,2) NULL;
IF COL_LENGTH('dbo.BudgetParams', 'OpstalMaandenTotAankoop') IS NULL
    ALTER TABLE dbo.BudgetParams ADD OpstalMaandenTotAankoop INT NULL;
IF COL_LENGTH('dbo.BudgetParams', 'OpstalCanonPerJaar') IS NULL
    ALTER TABLE dbo.BudgetParams ADD OpstalCanonPerJaar DECIMAL(18,2) NULL;
IF COL_LENGTH('dbo.BudgetParams', 'OpstalVergoedingEenmalig') IS NULL
    ALTER TABLE dbo.BudgetParams ADD OpstalVergoedingEenmalig DECIMAL(18,2) NULL;
IF COL_LENGTH('dbo.BudgetParams', 'OpstalRegistratierechtPerc') IS NULL
    ALTER TABLE dbo.BudgetParams ADD OpstalRegistratierechtPerc DECIMAL(9,6) NULL;
IF COL_LENGTH('dbo.BudgetParams', 'OpstalAktekosten') IS NULL
    ALTER TABLE dbo.BudgetParams ADD OpstalAktekosten DECIMAL(18,2) NULL;
IF COL_LENGTH('dbo.BudgetParams', 'OpstalAandeelTussen') IS NULL
    ALTER TABLE dbo.BudgetParams ADD OpstalAandeelTussen DECIMAL(9,6) NULL;
IF COL_LENGTH('dbo.BudgetParams', 'OpstalMaandenNaAankoop') IS NULL
    ALTER TABLE dbo.BudgetParams ADD OpstalMaandenNaAankoop INT NULL;
