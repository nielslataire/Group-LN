# Peppol-testopstelling: checklist voor Niels

Bijgewerkt 24/12/2026. Vink af met [x]. Meld bij elke stap wat er misging (foutmelding of screenshot).

## A. Voorbereiden
- [x] Migratie `_migrations/193_OctopusBoekingsRegel.sql` gedraaid (vóór app-start)
- [x] Migratie `_migrations/190_IncommingInvoices_Betaalgegevens.sql` gedraaid (anders falen alle factuurpagina's)
- [x] Migratie `_migrations/189_BudgetParamsOpstal.sql` gedraaid (opstal, los van Peppol)
- [x] Hele solution opnieuw gebouwd en app herstart
- [x] Browser hard ververst (Ctrl+F5)
- [x] Bij project 60 (Wonnegaarde) de bouwheer (facturatiebedrijf) ingevuld

## B. Inlezen
- [x] Oud testdocument verwijderd via Documentencentrum > document > "Document verwijderen"
- [x] Xml (en eventueel pdf) opgeladen zonder facturatiebedrijf te kiezen
- [x] Onder het veld staat "Facturatiebedrijf uit het bestand: BCO" en het veld staat op BCO
- [x] Document opent: type Factuur, leverancier Dakwerken Demeyer, bedragen, PDF als bijlage

## C. Controle op het document
- [x] Betalingsmededeling, rekeningnummer leverancier en referentie staan er
- [ ] Factuurlijnen staan er (geen "UBL-lijnen generiek")
- [x] Verrijking: project Wonnegaarde voorgesteld, met waarschuwing als de bouwheer ontbreekt
- [x] Contractvoorstel toont aannemer + contractnaam/activiteit (Dakwerken Demeyer · Dakbedekking - Plat dak - EPDM)
- [x] Is een leverancier onbekend: waarschuwing "staat nog niet in CPM", niets automatisch aangemaakt

## D. Boeken in het Octopus-testdossier
- [ ] Secret `PeppolTest:DossierNumber` ingesteld als het testlogin meerdere dossiers heeft
- [x] "Boeken in testdossier": voorstel nagekeken (dagboek, rekening, btw-code)
- [x] Geboekt; foutmelding van Octopus genoteerd als het mislukt
- [x] In Octopus nagekeken: boeking, bijlage (PDF), leverancier (relatie)

## E. Opruimen
- [ ] In Octopus de testboeking zelf verwijderd (CPM kan dat niet)
- [ ] In CPM "Boeking vergeten" en/of "Document verwijderen" geprobeerd
- [ ] Bulk: `_migrations/testdata/PEPPOL_testfacturen_verwijderen.sql` eerst enkel de preview bekeken

## F. Leren per dossier (nieuw 24/12)
- [x] Documentencentrum > Sync Octopus > BCO + vroege datum (bv. 01/01/2025) > **Enkel boekingsgeschiedenis ophalen** (1 van 48 oproepen per dag, maakt geen facturen aan)
- [x] Tabel OctopusBoekingsRegel gevuld voor BCO (SELECT COUNT(*) ...)
- [x] Boekpagina toont voor Dakwerken Demeyer 'Zoals eerder geboekt ... in het dossier van BCO'

## Later (nog niet gebouwd)
- [ ] Knop "Leverancier aanmaken" op het document (formulier vooraf ingevuld)
- [ ] Controle btw-codes tegen het echte testdossier
- [ ] Betaallijsten gebruiken de opgeslagen betaalreferentie
- [ ] UBL-type 386 (voorschot) afhandelen
- [ ] Factuurlijnen compleet tonen (aantal, eenheid, prijs, btw) uit de opgeslagen UBL
- Bewust niet: betalingstermijn/betaalwijze naar Octopus (gebeurt vanuit CPM); API-limieten niet bewaken

## Overdracht (24/12/2026) — hernemen op een andere pc
Stand: A–D klaar en getest in Octopus-testdossier 4414 (boeking + PDF + relatie met adres/BIC/contact/BV/standaardrekening). Alles opgeruimd (E klaar).
Laatste wijziging, nog NIET getest in Octopus: vennootschapsvorm wordt uit de leveranciersnaam gehaald en apart als `corporationType` gestuurd; de naam in Octopus is dan zonder "Bv" (`PeppolTestBoekingService.ZonderVennootschapsvorm`).

Nog te doen (in volgorde van belang):
- [ ] Factuurlijnen compleet tonen: aantal, eenheid, prijs per eenheid, btw uit de opgeslagen UBL-xml. Nu bewaart `IncommingInvoiceDetail` enkel omschrijving + bedrag; weergave in `InvoiceEnrichmentPipelineService.BuildDisplayLines`. Parser (`UblInvoiceParser`) heeft Aantal/BtwPercentage al, eenheid en prijs per eenheid nog niet. Lijnen staan ook dubbel op de pagina (oude "Detaillijnen" + nieuwe "Factuurlijnen").
- [ ] Knop "Leverancier aanmaken" op het document (formulier vooraf ingevuld; nooit automatisch aanmaken)
- [ ] Controle btw-codes tegen het echte testdossier
- [ ] Betaallijsten gebruiken de opgeslagen betaalreferentie
- [ ] UBL-type 386 (voorschot) afhandelen
- [ ] Helpscreenshots noteren in `docs/archive/help/HELP_SCREENSHOTS.md` (Peppol-inlezen, boekpagina)

Bewust niet: betalingstermijn/betaalwijze naar Octopus (gebeurt vanuit CPM), API-limieten bewaken, relatienummers vooraf koppelen (gebeurt bij eerste boeking).

Praktisch: niets van deze feature is gecommit (zie `git status`). Commit/push eerst als je op een andere pc verder wil. Migraties 189, 190, 193 zijn op de gedeelde db gedraaid. Testlogin staat enkel in user-secrets (`PeppolTest:Username/Password`) en moet op de andere pc opnieuw ingesteld worden.
