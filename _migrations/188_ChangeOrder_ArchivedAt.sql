-- Migratie 188: offertes en wijzigingsopdrachten met status "verlopen" kunnen gearchiveerd worden.
-- ArchivedAt leeg = gewoon zichtbaar. Uitvoeren VOOR de nieuwe versie van CPMCore start. Meermaals uitvoeren mag.
IF COL_LENGTH('dbo.ChangeOrder', 'ArchivedAt') IS NULL
    ALTER TABLE dbo.ChangeOrder ADD ArchivedAt DATETIME2 NULL;
