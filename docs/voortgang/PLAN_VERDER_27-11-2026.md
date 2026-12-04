# Plan verder: planning, traject en betalingsschijven (stand 27/11/2026)

Doel van dit document: één plek met alles wat nog open staat, in een volgorde waarin we kunnen werken. Het is samengesteld uit alle secties van `PLANNING_VOORTGANG.md` (dat bestand blijft het logboek; dit is de to-dolijst). Werkwijze: per punt een korte branch vanaf `master`, testen, samenvoegen. Een punt is pas "klaar" als de code getest is, de help bijgewerkt is en Niels het in de browser bevestigd heeft.

Legenda: **Wie** = wie het volgende doet (C = Claude bouwt, N = Niels beslist of test, CN = beide). **Staat**: nieuw / gebouwd, niet getest / wacht op Niels.

## Update 28/11/2026
- **A3 gebouwd** (niet in de browser getest): een projectsjabloon voor een gebouw start met "Eén planning voor het gebouw", "Woningen per planning" enkel bij woningen, per betalingsgroep staat wat ongemoeid blijft en waarom, met het verschil in aantal schijven. 190 tests groen.
- **C2 bevestigd** in code en logboek (17/11): estafette per taak kiezen, voorgangers uit andere plannings zichtbaar, blokkerende fouten als `.gl-v2-inline-error`. Enkel laad- en printfouten blijven een toast (bewust).
- **A2 afgerond:** in de triggereditor (Instellingen › Trajectsjablonen) heeft de actie "Verwittig rol", "Verwittig gebruiker" en "Plan herinnering" nu het veld "Wat moet de ontvanger doen? (optioneel)" (parameter `omschrijving`); leeg = de standaardtekst bij de mijlpaalcode. Bij "Maak taak" stond het al. 201 planning-, traject- en triggertests groen.
- **Fase A is hiermee gebouwd.** Wat overblijft is testen door Niels: A1 (gevelafwerking in het toepassen-venster), A2 (testtrigger met `_migrations/testdata/TEST_trigger_rolmail.sql`, teksten in `MijlpaalVerwachting.cs` nalezen) en A3 (de standaard "Eén planning" bij een gebouw).
- **A1 aangepast na de test van Niels (28/11):** het gevelmetselwerk is ook optioneel (keuze "Stenen gevel"), en gevelpleister, hout en aluminium starten pas als de hele bovenbouw af is. Migratie `171_Gevelafwerkingen_na_bovenbouw.sql` vóór de volgende test draaien en het projectsjabloon opnieuw toepassen (Vervang).
- **B3 vervalt** (grond is een aktefactuur, geen schijf, ook voor appartementen). **B4 besloten en gebouwd (28/11):** parkings en bergingen krijgen geen eigen mijlpalen per eenheid (volgen hun hoofdeenheid) en geen eigen taken in de planning. Nog open: een bestaand traject (project 81) opruimen. **C3 gebouwd** (weerstationwaarschuwing op de klantkaart).
- **B1 vervalt, B2 en C4 gebouwd (28/11):** afwerking deels parallel (migratie 172, aanname: tegelwerk en parket parallel, keuken na beide); mijlpaal koppelen aan een taak of fase vanuit het mijlpaalformulier van het Traject (veld "Volgt de planning"). Nog te draaien vóór een deploy: 170 tot en met 176 (176 = projectsjabloon op het project; 175 = alle afwerking per eenheid; 173 = afwerking elektriciteit, sanitaire en verwarmingstoestellen parallel, 174 = duur per eenheid en die taken na de vloerafwerking).
- **E1 gebouwd (28/11):** projectsjabloon kiezen bij het aanmaken van een project of later op de projectpagina; keuze en antwoorden bewaard op het project (migratie 176), traject meteen aangemaakt, planning en schijven blijven een bewuste actie.
- **D3, D4, D5 gebouwd (28/11):** planningsregel op het projectdetail, Excel-export van een planning, import uit Excel of CSV. **Nog open uit D:** D1 werkkalender-paneel (verlof staat al op Projecten › Weather en Instellingen; waarschijnlijk niet meer nodig), D2 fases uit het budget (keuze nodig), D6 slepen van een hele fase en andere verfijningen (browsertest nodig), dashboardkaart. Opruimscript voor het traject van project 81: `_migrations/OPRUIMEN_traject_parkings_bergingen.sql` (eerst tonen, dan uitvoeren).
- **C1:** testlijst in `docs/voortgang/PLANNING_TESTLIJST_C1.md`.

## Fase A. Nu bezig (branch `planning-gevel-mails-voorbeeld`)

| # | Punt | Staat | Wie | Klaar als |
|---|---|---|---|---|
| A1 | Gevelafwerking als projectkeuze (pleister, hout, aluminium; steen altijd eerst, daarna pleister, daarna hout of aluminium) | Gebouwd 27/11, 189 tests groen, migratie 170 gedraaid op de testdatabase (sjablonen Appartementsgebouw en Woning, activiteiten 216/212/213), niet in de browser | N: migratie `170_Planningssjabloon_Gevelafwerkingen.sql` draaien en testen (zie hieronder) | Niels kiest in het toepassen-venster meerdere afwerkingen en ziet de juiste volgorde in de planning |
| A2 | Mails naar Boekhouder en bestuurders, en duidelijke inhoud van alle trigger-mails en -taken | Gebouwd 27/11, gecommit (74ab6a59, c2d49e99, a018ee4d), 10 tests groen. Ontvangers volgen de gebruikersrollen: Boekhouding, Bestuurder en Admin; Projectleider en Verkoper blijven de persoon op het project; Extern niets automatisch. Mail met "Wat moet je doen?" en knop naar het traject; ongeveer 100 standaardteksten per mijlpaalcode | N: de teksten nalezen en een testtrigger laten afgaan met `_migrations/testdata/TEST_trigger_rolmail.sql`; nog te bekijken of de triggereditor het veld `omschrijving` toont | Een testtrigger verstuurt een duidelijke mail naar de juiste gebruikers |
| A3 | Voorbeeld in het toepassen-venster verbeteren: per groep tonen wat ongemoeid blijft en waarom; "Eén planning voor het gebouw" als standaard bij een appartementsgebouw; "Woningen per planning" enkel bij woningen; verschil 13/14 schijven uitleggen | Nieuw | C (N bevestigt de standaard) | Het voorbeeld toont per betalingsgroep wat er gebeurt, en bij een gebouw staat "Eén planning" voorgeselecteerd |

**A1 testen:** migratie 170 draaien, projectsjabloon "Appartementsgebouw" toepassen op een testproject (Kelder, Dak, gevelkeuzes) en controleren dat bij elke gekozen afwerking een taak in Gevel en buitenschrijnwerk staat. Pleister wacht op het gevelmetselwerk; hout en aluminium wachten op metselwerk en pleister (bij een niet gekozen pleister alleen op het metselwerk). De opkuis wacht op alle gekozen afwerkingen. Aannames die Niels mag corrigeren: hout en aluminium lopen parallel (geen volgorde tussen elkaar), duren 20/15/15 werkdagen, activiteit gekoppeld (pleister 216, aluminium 213, hout 212). Het sjabloon "Woning" (verkaveling) krijgt dezelfde drie taken (besluit Niels 27/11): migratie 170 vult beide sjablonen.

## Fase B. Appartementsgebouw afmaken

| # | Punt | Staat | Wie |
|---|---|---|---|
| B1 | Lijst "verkeerde zaken" van het planningssjabloon Appartementsgebouw (duren, volgorde, parallelle taken) verwerken | Niels zei 27/11 "1 done": bevestigen of de lijst al verwerkt is, anders opnieuw aanleveren | N dan C |
| B2 | Afwerking deels parallel (nu 103 werkdagen in serie) | Wacht op B1 | CN |
| B3 | Aparte grondschijf voor appartementen (grondvennootschap, zoals bij verkaveling) in de schijvensjabloon en de projectsjablonen | Nieuw, besluit staat in de sectie "verkaveling met woningen" | C |
| B4 | Stap C parking/berging: traject-mijlpalen per eenheid (nu 250, meeste van parkings/bergingen) en planning | Schijven 30/40/30 zijn klaar (27/11, eenheden nog te koppelen aan de groep, zie onder); traject en planning wachten op keuzes | N dan C |
| B5 | Project 81: de 32 parkings/bergingen koppelen aan de groep "Parkings en bergingen" | Gebruikersactie op pagina Betalingsschijven > Groep bewerken | N |

## Fase C. Bestaande planning: controleren wat nooit afgevinkt werd

| # | Punt | Staat | Wie |
|---|---|---|---|
| C1 | Planning in de echte app uitproberen: rechten, taken, voorgangers, weerverlet, deadline, klantwaarschuwing | Nooit systematisch gedaan | N (C maakt een testlijst) |
| C2 | Controleren of de feedback van 16/11 gebouwd is: estafette per taak kiezen en voorgangers uit een ander bouwdeel zichtbaar; opvallende foutmelding (`.gl-v2-inline-error`) in plaats van een toast | Onzeker: in het logboek als "nog niet gebouwd" genoteerd | C onderzoekt, dan bouwen |
| C3 | Klantdetail: waarschuwing bij een ontbrekend weerstation | Nieuw | C |
| C4 | Mijlpaal koppelen aan een taak vanuit de mijlpaalmodal van het Traject | Nieuw | C |

## Fase D. Planning uitbreiden (oorspronkelijk plan, fase 2 tot 4)

| # | Punt | Wie |
|---|---|---|
| D1 | Werkkalender-paneel (bedrijfsdagen lezen en projecteigen dagen) | C |
| D2 | "Fases uit het budget" in de lege staat van de planning | C |
| D3 | Dashboard- en Projectdetail-kaart voor de planning | C |
| D4 | Export: Excel en PDF A3 in Documentlayout-stijl (design 59d) | C |
| D5 | Import uit Excel/CSV (MS Project-XML bestaat al) | C |
| D6 | Fase 4 rest: een hele fase slepen, afhankelijkheid trekken, selectiebalk met meerdere rijen, samenvoegen bij een conflict, tablet- en gsm-verfijning | C |

## Fase E. Sjablonen en AI

| # | Punt | Wie |
|---|---|---|
| E1 | Projectsjabloon kiezen bij het aanmaken van een project en bewaren op het project (eigen kolom voor het gekozen sjabloon) | CN (ontwerp eerst) |
| E2 | De AI-aanroep van het projectsjabloon echt testen met een sleutel en een echte beschrijving | N levert sleutel, C test |
| E3 | AI-uitbreidingen: voorstel per projectfase (traject bij start, schijven bij verkoop, planning bij uitvoering), patches op een sjabloon (route B), leeg schema (route C), voorstel opslaan; ook de gevelkeuze in het AI-voorstel | C |
| E4 | AI in de sjablooneditor (stap 5) | C |
| E5 | Deadlinewaarschuwingen (stap 6) | C |

## Fase F. Later (besluit Niels: niet nu)

B te bevestigen schijven en boekhoudlijst · D poorten · E marge en kritieke weg · F aannemer via activiteit (de gevelafwerkingstaken hebben nog geen activiteit) · G AI-duren naar eenheden, bouwlagen en gebouwgrootte, op basis van de historiek van afgewerkte projecten.

## Fase G. Afsluiten en opruimen (doorlopend)

| # | Punt | Wie |
|---|---|---|
| G1 | Alle help-screenshots in één batch met Playwright nemen volgens `docs/archive/help/HELP_SCREENSHOTS.md` (o.a. toepassen-venster, aktefacturen, bouwstaten, gevelafwerking) | C |
| G2 | Facturatietests van Niels (instellingen Aktefacturen, werkenfactuur-termijn, geen extra vermelding): Niels zei 27/11 klaar | N bevestigd |
| G3 | Migratielijst bijhouden: wat moet gedraaid zijn vóór een deploy. Nu nog te draaien: **170 en 171** (171 = gevel na de bovenbouw, 28/11). Gedraaid: 166 t/m 169 | CN |
| G4 | De uitgebreide tests in de browser bij elke afgewerkte fase; veel is nu alleen met unit-tests gecontroleerd | N |
| G5 | Branch-hygiëne: `master` is de stabiele lijn, per taak een korte branch; `layout-experiment` verwijderen als back-up niet meer nodig is | CN |

## Beslissingen die ik van Niels nodig heb

1. A1: kloppen de aannames (hout en aluminium parallel, duren, geen activiteit)? Moet het sjabloon "Woning" ook een gevelkeuze krijgen?
2. A3: akkoord dat bij een appartementsgebouw standaard "Eén planning" voorgeselecteerd staat?
3. B1: is de lijst "verkeerde zaken" verwerkt, of moet ik hem nog krijgen?
4. B4: eigen compromis/akte/oplevering per parking en berging of niet, en wel of niet in de planning?
5. Welke fase na A: B (appartementen afmaken) of C (bestaande planning controleren)? Mijn advies: eerst C1 en C2, omdat die nooit afgevinkt zijn en de basis van alles zijn.

## Voorgestelde volgorde

A2 en A3 afwerken → C1/C2 (controle) → B1 tot B4 (appartementsgebouw) → E1 (projectsjabloon bij aanmaken) → D (uitbreiding) → G1 (screenshots) → F.

## Update 30/11/2026
- **D4 (PDF-deel) gebouwd:** planning afdrukken met voorbeeld (design 59d). Wacht op test door Niels in de app.
- Eerste afdruk in de app door Niels; opmerkingen verwerkt (logo, geen lege bladen, animaties). Wacht op hertest.
- Gelijst voor hertest: afdruk (alle punten hierboven) en "dagen per eenheid" na opnieuw toepassen met Vervang. Daarna committen.
- Daarna nog te bouwen: E5 deadlinewaarschuwingen, planningskaart op het dashboard, D2, D6, E2–E4, G1 (helpafbeeldingen), G5 (samenvoegen met master).

## Update 01/12/2026
- Het werk van 30/11 is door Niels gecommit en gepusht ("19").
- **E5 gebouwd** (niet in de app getest, nog niet gecommit): deadlinewaarschuwingen. **Migratie 177 draaien vóór de app start.** Testpunten: zie sectie 9 van `PLANNING_TESTLIJST_C1.md`.
- Daarna: planningskaart op het dashboard, D2, D6, E2–E4, G1, G5.
- **D3 dashboard gebouwd** (design 1d "CRM Dashboards per rol", niet in de app getest, niet gecommit). Testpunten: sectie 10 van `PLANNING_TESTLIJST_C1.md`.
- Daarna: D2, D6, E2–E4, G1, G5.
- **E2 gedaan:** AI-voorstel hersteld en met echte aanroepen getest; Niels test nog de knop in de app met eigen beschrijvingen. E3: ook de gevelkeuze.
- **Planning aanpassen aan een beschrijving** gebouwd (niet in de browser getest). **Migraties 177 en 178 draaien vóór de app start.** Testpunten: sectie 12 van `PLANNING_TESTLIJST_C1.md`.

## Update 03/12/2026 – stand na de test van Niels
- Planning aanpassen aan een beschrijving werkt in de app. Na de bouwregels en rendementen (migraties 179 t/m 182, gedraaid) komt project 81 op **353 werkdagen** (meting Niels; termijn 420). "Het begint te gaan, nog niet ideaal."
- **Planning verfijnen gebeurt later** (besluit Niels). Open daarvoor: rendement gevelmetselwerk (nu 25, schatting), aantal ploegen als keuze, rendementen bij woningen nakijken, blijft Rioleringen in de onderbouw.
- Nog niet gecommit. Verlofdagen 2028 en 2029 zijn nog niet ingevuld.
- Open om te bouwen: D2 (fases uit het budget, keuze nodig), D6, E3 (voorstel per projectfase, patches, leeg schema, voorstel opslaan), E4, G1 (helpafbeeldingen), G5 (samenvoegen met master).
- Vóór een deploy: migraties tot en met 182 op de doeldatabase. Let op E5: bij de eerste controle op de server gaat er per project dat al te laat is een mail naar de projectleider (instelling `Planning:DeadlineMail`).

## Update 03/12/2026 (einde sessie)
- Gecommit in vier stappen en samengevoegd in `master` (14 commits voor op origin, nog te pushen door Niels).
- **D6 deel 1, een hele fase slepen:** gebouwd op branch `planning-d6-fase-slepen`, 611 tests (2 gekende fouten), CPMCore bouwt. Niet gecommit, niet in de browser getest (testlijst sectie 14).
- Volgende: voorgangers trekken (D6 deel 2). Open blijft: rest van D6, D2, E3, E4, G1; verlofdagen 2028/2029; planning later verfijnen.
- Logboek en details: onderaan `PLANNING_VOORTGANG.md`.

## Update 04/12/2026
- **D6 volledig gebouwd** (hele fase slepen, voorgangers trekken, selectiebalk, samenvoegen, tablet); testen door Niels: testlijst secties 14 tot 16.
- **D2 geschrapt** (Niels: niet nodig). **Planning verfijnen** geen apart punt meer: tijdens het gebruik.
- Open: E3 en E4 (AI uitbreiden, Niels beslist na uitleg), venster Sjabloon toepassen herwerken tot een scherm (Niels, later), resterende helpafbeeldingen.
