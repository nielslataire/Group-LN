-- =============================================
-- Migratie: 186_Contract_PidAttestNodig
-- Datum: 2026-12-10
-- Omschrijving: Per contract aangeven of er PID-attesten nodig zijn (schuifknop "PID-attesten nodig").
--   Contract.PidAttestNodig : 1 = nodig (standaard, ook voor bestaande contracten), 0 = geen melding en "niet nodig" op de contractpagina.
--   Strikt additief + idempotent. Uitvoeren VOOR de nieuwe versie van CPMCore start.
-- =============================================
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Contract') AND name = 'PidAttestNodig')
BEGIN
    ALTER TABLE [dbo].[Contract] ADD
        [PidAttestNodig] BIT NOT NULL CONSTRAINT DF_Contract_PidAttestNodig DEFAULT 1;
END
