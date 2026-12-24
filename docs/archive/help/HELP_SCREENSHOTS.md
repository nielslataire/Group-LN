# Gewenste schermafbeeldingen voor de nieuwe help-artikels (samengevoegd)

## SAMENVATTING — stand 06/11/2026 (gecontroleerd tegen `HelpContent/` en `wwwroot/img/help/`)

Bron: dit bestand, `docs/archive/help/HELPCENTRUM_VOORTGANG.md` (o.a. 27/10: 87 afbeeldingen gemaakt) en een controle van elke `![...]`-regel tegen het bestandssysteem. 172 artikels, 185 verwijzingen. De tabellen hieronder blijven het volledige archief; **wat nog moet staat in A tot D**. Alles wat in de tabellen niet in deze samenvatting staat, bestaat al en wordt gebruikt (de rijen "6-werfkaart", "6-units", "6-voorstel", "w4 verzekeringen" zijn achterhaald: bestanden zijn gemaakt, soms onder een ander stapnummer: `dashboard-lezen/4-werfkaart`, `marktproject-bekijken/5-units`, `project-factureren/5-voorstel`).

### A. Artikel verwijst al naar een afbeelding die niet bestaat: 4 van de 10 nog open (06/11/2026: 6 gemaakt)
**Gemaakt op 06/11/2026** (Playwright, eigen profiel, enkel gelezen, niets opgeslagen; namen, e-mails, projecten en onderwerpen vervangen door fictieve; elk beeld bekeken): `mijn-taken-inbox/2-mails`, `mijn-taken-vandaag/nieuwe-afspraak`, `mijn-taken-week/nieuwe-afspraak`, `mijn-taken-vandaag/koppelen`, `mijn-taken-week/koppelen` (zelfde popover als bij Vandaag: er staat in de testdata geen afspraak met projectlabel; in de week toont het blok dan dus geen label), `instellingen/outlook-sync-bekijken/1-lijst`.

**Nog open (4):**
| artikel | bestand | waarom nog niet |
|---|---|---|
| dashboard-boekhouding-lezen | `aan-de-slag/dashboard-boekhouding-lezen/1-kerncijfers.png`, `3-inkomende-facturen.png`, `5-klaar-om-te-factureren.png` | het dashboardtype staat per gebruiker in de database; het account van Niels is Projectleider. Omzetten naar Boekhouding verandert zijn gegevens: eerst akkoord vragen, daarna terugzetten |
| mijn-profiel-bijwerken | `aan-de-slag/mijn-profiel-bijwerken/4-outlook.png` | het artikel toont de knop "Koppeling aanzetten" (uit-toestand); de koppeling staat voor Niels aan. Uitzetten wist mogelijk zijn sync-staat |

### B. Niet gemaakt omdat de testdata de toestand niet had (4 + 1 aanvulling), `![...]`-regel staat nog niet in het artikel
| artikel | wat er nodig is |
|---|---|
| traject-synchroniseren-met-sjabloon | stap 2: een traject dat afwijkt van zijn sjabloon, dan de modal Sync met sjabloon |
| document-ondertekening | een contractdocument in de map Contracten, venster Ter ondertekening sturen |
| document-revisie-uploaden | een revisie ter goedkeuring, kaart Revisies |
| offerte-gunnen | een offerte met prijsvergelijking, sectie Prijsvergelijking |
| coordinatie-factureren | de filterrij "Factureren t/m" (enkel bij een project met schijven + regie); de bestaande `1-selectiebalk.png` toont ze niet |

### C. Artikels zonder één afbeelding die op de lijst ontbreken (nieuw sinds 27/10, rijen toegevoegd onderaan)
- Verkoop (45): `te-koop-overzicht`, `verkoopinstellingen-aanpassen`, `eenheid-berekenen`. Pagina's nooit in de browser gezien (zie docs/voortgang/VERKOOP_VOORTGANG.md): eerst testen, dan pas fotograferen.
- Nog te beslissen of ze een afbeelding nodig hebben (alle zonder `![...]`): contacten-CRM (`contacten-overzicht`, `contact-toevoegen`, `contact-opvolgen`, `contactenlijsten-en-export`), facturen (`factuur-bewerken`, `factuur-verzenden`, `factuur-nummeren-en-verzenden`, `terugkerende-facturen-beheren`/`-instellen`, `terugkerende-factuur-aanmaken`, `klant-aanmaken-vanuit-factuur`), `mijn-taken-overzicht`, `deadlines-overzicht`, `trajectsjablonen-overzicht`/`trajectsjabloon-bewerken`, `gebruikers-overzicht` en de overige beheerpagina's onder `instellingen/` (~35 artikels zonder afbeelding: bouwindexen, activiteiten, vacatures, blog, rollen, e-mailtemplates, enz.), `marktanalyse/` (3), `punten-verslagen/` (8, `punt-met-spraakbericht` en `punten-lijst-overzicht` hadden ooit afbeeldingen via een oude toestand).

### D. Verouderd of te vervangen
- `budget/budget-nieuw/1-nieuw-budget.png`, `2-nieuwe-versie.png` en `budget/budget-overzicht/1-overzicht.png`: tonen het oude scherm, worden door geen artikel meer gebruikt. Nieuwe opnames van de modal Nieuw budget, het overzicht en `budgetten-vergelijken` zijn nodig (zie HELPCENTRUM_VOORTGANG 14/10); daarna de oude bestanden verwijderen.
- `budget/budget-stap-verkoop/1-prijscodes.png`: toont `€ 2 500` met spatie, de view toont nu punten (`€ 2.500`).
- `budget-stap-resultaat` (PDF/Excel-sectie) en `budget-pdf-opmaken`: PDF-opmaakpagina is nieuw sinds de opnames, controleer of `1-pdf-menu` en `3-klaar` nog kloppen.
- Maak de lijst "Bestaande artikels waarvan de afbeelding ontbreekt" (verzekeringen) niet opnieuw af: die 9 bestanden bestaan.

### D2. Recht van opstal (15/12/2026, nog niet gebouwd in de browser getest)
- `budget/budget-stap-parameters`: kaarten "Grond verwerven" en "Recht van opstal" (stap 7, Verwervingswijze = Recht van opstal). Route: Projecten › Budgetten › stap 7. Uitsnede: beide kaarten. Anonimiseren: nee. Verwijzing staat nog niet in het artikel.
- `budget/budget-stap-resultaat`: kaart "Scenario's grondverwerving" (stap 9). Uitsnede: de kaart. Anonimiseren: nee. Verwijzing staat nog niet in het artikel.
- `budget/budget-pdf-opmaken`: de scenariokeuze voor de bankversie. Uitsnede: de kaart "Scenario voor de bank". Verwijzing staat nog niet in het artikel.

### E. Open punten rond de opnames zelf
- De eigen facturerende bedrijven (BCO, Group LN, Home-Estate, Coördinatie) staan herkenbaar op de afbeeldingen van Instellingen › Bedrijven: Niels moet beslissen of dat mag.
- Voor elke nieuwe batch: Niels logt in (nieuw automatiseringsprofiel), cookie `gl_v2_preview=1`, migraties van de recente pagina's moeten gedraaid zijn (o.a. 115 Verkoop, 127 Dashboard Boekhouding, 133 terugkerende facturen), app herstart.
- Totaal nog te maken: **4 (A) + 5 (B) + 3 (C, Verkoop, minstens 3) + 3 (D, nieuwe budgetopnames)** ≈ 15 afbeeldingen, plus de nog te beslissen artikels uit C.

---

Volg het Playwright-recept in CPMCore/DESIGN.md ("Schermafbeeldingen maken"): eigen profiel, Niels logt in, cookie `gl_v2_preview=1`, uitsnijden tot de kaart/sectie, echte namen vervangen. Daarna de `![...]`-regel als eerste regel van de stap in het artikel zetten.

# Screenshots te maken (code w1)

| artikel-slug | stap | pad | route/pagina | uitsnede | anonimiseren |
|---|---|---|---|---|---|
| dashboard-lezen | 1 | CPMCore/wwwroot/img/help/aan-de-slag/dashboard-lezen/1-kerncijfers.png | / (Dashboard projectleider) | KPI-strip met 4 tellers | projectnamen niet zichtbaar, ok |
| dashboard-lezen | 3 | CPMCore/wwwroot/img/help/aan-de-slag/dashboard-lezen/3-snooze-menu.png | / | open Snooze-menu bij een melding | projectnamen in de meldingtekst |
| dashboard-lezen | 5 | CPMCore/wwwroot/img/help/aan-de-slag/dashboard-lezen/5-werfkaart.png | / | één werfkaart met Fysiek/Financieel | projectnaam, gemeente |
| dashboard-lezen | 7 | CPMCore/wwwroot/img/help/aan-de-slag/dashboard-lezen/7-snelacties.png | / (breed scherm) | kaart Snelacties | projectnaam bij Actief project |
| instellingen-vinden | 3 | CPMCore/wwwroot/img/help/instellingen/instellingen-vinden/3-zoeken.png | /Instellingen | zoekbalk met resultaat | geen |
| budget-pdf-opmaken | 1 | CPMCore/wwwroot/img/help/budget/budget-pdf-opmaken/1-pdf-menu.png | Budget stap 9 | menu BUDGET ALS PDF | projectnaam |
| budget-pdf-opmaken | 3 | CPMCore/wwwroot/img/help/budget/budget-pdf-opmaken/3-klaar.png | Projecten/BudgetPdfOpmaken | klaarkaart met Download PDF | projectnaam |
| factuur-bekijken | 1 | CPMCore/wwwroot/img/help/facturatie-wijzigingen/factuur-bekijken/1-balk.png | Invoices/Detail/{id} | titel met labels + balk Wij factureren/Aan/Vervalt/Nog te ontvangen | klantnaam, bedrijfsnaam |
| factuur-bekijken | 3 | CPMCore/wwwroot/img/help/facturatie-wijzigingen/factuur-bekijken/3-lijnen.png | Invoices/Detail/{id} | kaart Factuurlijnen met totalen | klant/omschrijvingen |
| project-factureren | 3 | CPMCore/wwwroot/img/help/facturatie-wijzigingen/project-factureren/3-account-kaart.png | Projecten/InvoicingV2 | één klantkaart met posten en balk Klaar om te factureren | klant- en eenheidsnamen |
| project-factureren | 6 | CPMCore/wwwroot/img/help/facturatie-wijzigingen/project-factureren/6-voorstel.png | Projecten/InvoicingV2 | venster Facturen opmaken | klantnamen |
| betalingsschijven-volgen | 2 | CPMCore/wwwroot/img/help/facturatie-wijzigingen/betalingsschijven-volgen/2-matrix.png | Projecten/PaymentStagesV2 (opnieuw nemen, herwerkt 25/11 naar 68a: tabs, kop op één regel, matrix per bouwlaag, gouden "Vraagt actie") | de tabs, het kader Vraagt actie en de matrix met legende | eenheidsnamen |
| betalingsschijven-volgen | 3 | CPMCore/wwwroot/img/help/facturatie-wijzigingen/betalingsschijven-volgen/3-bereikt-venster.png | idem | venster Schijf bereikt aanduiden | eenheid · klantnamen |
| betalingsgroep-instellen | 3 | CPMCore/wwwroot/img/help/facturatie-wijzigingen/betalingsgroep-instellen/3-schijven.png | Projecten/PaymentGroupEditV2 | kaart Betalingsschijven met totaalbolletje | eenheidsnamen |
| betalingsgroep-instellen | 1 | CPMCore/wwwroot/img/help/facturatie-wijzigingen/betalingsgroep-instellen/1-nieuwe-groep.png | Projecten/PaymentStagesV2 | venster Nieuwe betalingsgroep | projectnamen in de lijst |
| offertes-en-wijzigingen-volgen | 1 | CPMCore/wwwroot/img/help/facturatie-wijzigingen/offertes-en-wijzigingen-volgen/1-kpis-lijst.png | Projecten/ChangeOrdersV2 | opnieuw nemen: KPI-strip + tabel Wijzigingsopdrachten met sorteerpijlen en bladerbalk | klant-, leveranciers- en eenheidsnamen |
| offertes-en-wijzigingen-volgen | 5 | CPMCore/wwwroot/img/help/facturatie-wijzigingen/offertes-en-wijzigingen-volgen/5-nieuw-menu.png | idem | open menu Nieuw | geen |
| bedrijven-beheren | 1 | CPMCore/wwwroot/img/help/instellingen/bedrijven-beheren/1-lijst.png | Instellingen/IssuerCompanies | tabel met rijen | btw-nummers, IBAN |
| bedrijf-bewerken | 2 | CPMCore/wwwroot/img/help/instellingen/bedrijf-bewerken/2-identiteit.png | Instellingen/IssuerCompanies/Edit/{id} | tabbalk + kaart Identiteit | btw-/ondernemingsnummer |
| bankrekening-toevoegen | 2 | CPMCore/wwwroot/img/help/instellingen/bankrekening-toevoegen/2-nieuwe-rekening.png | tab Bankrekeningen | venster Nieuwe bankrekening | IBAN |
| nummerreeks-beheren | 1 | CPMCore/wwwroot/img/help/instellingen/nummerreeks-beheren/1-reeksen.png | tab Facturatie | kaart Nummerreeksen | geen |
| bedrijf-factuurstandaarden | 2 | CPMCore/wwwroot/img/help/instellingen/bedrijf-factuurstandaarden/2-betaaltermijn.png | tab Facturatie | venster Betaaltermijn | geen |
| octopus-koppelen | 1 | CPMCore/wwwroot/img/help/instellingen/octopus-koppelen/1-stappen.png | tab Boekhouding | kaart Octopus-koppeling met 3 stappen | gebruikersnaam, dossiernummer |
| factuurlayout-en-mail-instellen | 2 | CPMCore/wwwroot/img/help/instellingen/factuurlayout-en-mail-instellen/2-mail.png | tab Lay-out & e-mail | kaart E-mail bij factuur | geen |
| uurtarieven-instellen | 2 | CPMCore/wwwroot/img/help/instellingen/uurtarieven-instellen/2-tarief.png | tab Uurtarieven | venster Uurtarief | medewerkersnaam |
| marktproject-bekijken | 3 | CPMCore/wwwroot/img/help/marktanalyse/marktproject-bekijken/3-kerncijfers.png | Marktanalyse/Projectdetail/{id} | strip Kerncijfers | projectnaam is publiek, ok |
| marktproject-bekijken | 6 | CPMCore/wwwroot/img/help/marktanalyse/marktproject-bekijken/6-units.png | idem | kaart Units met uitgeklapte bron | geen |


# Screenshotlijst w2 (klanten en leveranciers, topic projecten)

Pad = `CPMCore/wwwroot/img/help/projecten/<slug>/<n>-<naam>.png`. Nog geen `![...]`-regels in de artikels. Stapnummer = volgorde van de `## `-stappen in het artikel.

| artikel-slug | stap | pad | route/pagina | uitsnede | anonimiseren |
|---|---|---|---|---|---|
| klanten-overzicht | 1 | CPMCore/wwwroot/img/help/projecten/klanten-overzicht/1-lijst.png | /Klanten | tabelkaart met kolomkoppen en 4 rijen | klantnamen, ondernemingsnummers, e-mails |
| klanten-overzicht | 3 | CPMCore/wwwroot/img/help/projecten/klanten-overzicht/3-filters.png | /Klanten, Filters open | zoekveld + filterpaneel Facturatiebedrijf | niets |
| klanten-overzicht | 6 | CPMCore/wwwroot/img/help/projecten/klanten-overzicht/6-verwijderen.png | /Klanten, ⋯ > Verwijderen | bevestigingsvenster Klant verwijderen? | klantnaam |
| klant-bekijken | 2 | CPMCore/wwwroot/img/help/projecten/klant-bekijken/2-kaarten.png | /Klanten/Details/{id} | tabbar + kaarten Identificatie en Adres | naam, adres, e-mail |
| klant-beheren | 2 | CPMCore/wwwroot/img/help/projecten/klant-beheren/2-identificatie.png | /Klanten/Create | kaart Identificatie met Controleren-knop | niets (leeg formulier) |
| klant-beheren | 7 | CPMCore/wwwroot/img/help/projecten/klant-beheren/7-contacten.png | /Klanten/Edit/{id}, tab Contacten | een contactkaart met ster en prullenbak | namen, e-mail, telefoon |
| project-klant-bewerken | 1 | CPMCore/wwwroot/img/help/projecten/project-klant-bewerken/1-tabbladen.png | /Klanten/EditProject?projectid=..&clientid=..&activetab=0 | tabbar met zeven tabbladen | niets |
| project-klant-bewerken | 5 | CPMCore/wwwroot/img/help/projecten/project-klant-bewerken/5-verdeelsleutel.png | idem, tab Mede-eigenaars | balk Aandeel eigenaar 1 + Verdeelsleutel + Gelijk verdelen | namen |
| project-klant-bewerken | 6 | CPMCore/wwwroot/img/help/projecten/project-klant-bewerken/6-facturatie.png | idem, tab Facturatie | kaart Facturatie met Verzenden naar | namen, e-mails |
| leveranciers-overzicht | 1 | CPMCore/wwwroot/img/help/projecten/leveranciers-overzicht/1-lijst.png | /Leveranciers | tabelkaart met INACTIEF-label | namen, nummers, e-mails |
| leveranciers-overzicht | 4 | CPMCore/wwwroot/img/help/projecten/leveranciers-overzicht/4-filters.png | /Leveranciers, Filters open | drie filtervelden + chips | niets |
| leverancier-bekijken | 1 | CPMCore/wwwroot/img/help/projecten/leverancier-bekijken/1-tabbladen.png | /Leveranciers/Details/{id} | titel met labels + tabbar met aantallen | naam |
| leverancier-beheren | 3 | CPMCore/wwwroot/img/help/projecten/leverancier-beheren/3-identificatie.png | /Leveranciers/Create | kaart Identificatie met Controleren | niets |
| leverancier-beheren | 7 | CPMCore/wwwroot/img/help/projecten/leverancier-beheren/7-afdeling.png | /Leveranciers/Edit/{id}, tab Afdelingen | een afdelingskaart | adres, telefoon |
| leverancier-portaal-uitnodigen | 1 | CPMCore/wwwroot/img/help/projecten/leverancier-portaal-uitnodigen/1-uitnodigen.png | /Leveranciers/Details/{id}, tab Contacten | contactkaart met de twee uitnodigknoppen | naam, e-mail |


# Screenshots nodig (w3)

Alle paden onder `CPMCore/wwwroot/img/help/projecten/<slug>/`. Nog geen `![...]`-regel in de artikels; voeg ze toe als eerste regel van de stap zodra het bestand bestaat.

| artikel-slug | stap | pad | route/pagina | uitsnede | anonimiseren |
|---|---|---|---|---|---|
| coordinatie-opvolgen | De kerncijfers lezen | .../coordinatie-opvolgen/2-kerncijfers.png | Projecten/DetailCoordinatie?projectid=X (type Schijven + Regie) | kaartenstrook + tabbladen | projectnaam |
| coordinatie-opvolgen | Het contract instellen | .../coordinatie-opvolgen/3-instellingen.png | idem, tandwiel geopend | zijpaneel Coördinatie-instellingen | namen medewerkers, bedrijfsnaam, adres |
| coordinatie-schijven-regie | Een schijf toevoegen | .../coordinatie-schijven-regie/1-schijven.png | idem | kaart Schijven met voortgangsbalk en tabel | namen |
| coordinatie-schijven-regie | Een prestatie invoeren | .../coordinatie-schijven-regie/2-prestatie-invoeren.png | idem | invoerrij van de kaart Regie | medewerkersnamen |
| coordinatie-factureren | De selectiebalk lezen | .../coordinatie-factureren/1-selectiebalk.png | idem, schijven aangevinkt en Factureren t/m | donkere balk onderaan + filterrij | namen |
| documenten-beheren | Een map of opvolglijst kiezen | .../documenten-beheren/1-mappen.png | Projecten/DetailDocs?projectid=X | mappenpaneel links | geen |
| documenten-beheren | De tabel lezen | .../documenten-beheren/2-tabel.png | idem | toolbar + paar rijen | klant-/leveranciersnamen in chips |
| documenten-beheren | Het detailpaneel openen | .../documenten-beheren/3-paneel.png | idem, document geopend | detailpaneel rechts | namen |
| document-uploaden | De gegevens invullen | .../document-uploaden/1-uploadvenster.png | idem, Uploaden | het uploadvenster | geen |
| document-revisie-uploaden | Een revisie goedkeuren | .../document-revisie-uploaden/1-revisies.png | idem, paneel met revisie ter goedkeuring | kaart Revisies | namen uploader |
| document-delen | Delen met het klantportaal | .../document-delen/1-gedeeld-met.png | idem, paneel | sectie Gedeeld met + Gekoppeld aan | klant- en leveranciersnamen |
| document-aanvragen | Een document aanvragen | .../document-aanvragen/1-aanvraagvenster.png | idem, Document aanvragen | het venster | geen |
| document-ondertekening | Ondertekenaars vastleggen | .../document-ondertekening/1-ondertekenaars.png | idem, map Contracten, venster Ter ondertekening sturen | het venster | namen |
| offerte-gunnen | Prijzen vergelijken | .../offerte-gunnen/1-prijsvergelijking.png | idem, map Offertes, paneel | sectie Prijsvergelijking | leveranciersnamen |
| fotos-beheren | Een sectie kiezen / Het hoofdbeeld | .../fotos-beheren/1-tabs-hoofdbeeld.png | Projecten/DetailPhotos?projectid=X | tabbladen + hoofdbeeldstrook | geen |
| fotos-beheren | Een beeld bekijken en beschrijven | .../fotos-beheren/2-detailpaneel.png | idem, beeld geopend | detailpaneel | geen |
| fotos-beheren | Meerdere beelden tegelijk | .../fotos-beheren/3-selectiebalk.png | idem, beelden aangevinkt | donkere balk | geen |
| foto-uploaden | Via het uploadvenster | .../foto-uploaden/1-uploadvenster.png | idem, Media uploaden | het venster | geen |
| eenheden-beheren | De lijst lezen | .../eenheden-beheren/1-lijst.png | Projecten/DetailUnits?projectid=X | kaartjes + groep Woningen met gekoppelde berging | kopernamen |
| eenheid-koppelen | Koppelen vanuit de lijst | .../eenheid-koppelen/1-koppeldialoog.png | idem, Eenheid koppelen | het dialoogvenster | geen |
| eenheid-bewerken | Het formulier openen | .../eenheid-bewerken/1-sectielijst.png | Projecten/EditUnit?projectid=X&unitid=Y | sectielijst links + eerste sectie | adres |
| eenheid-bewerken | 3. Bedragen | .../eenheid-bewerken/3-bedragen.png | idem | sectie Bedragen met kaart VERKOOPPRIJS | geen |
| slechtweerdagen-registreren | Een dag registreren | .../slechtweerdagen-registreren/1-kalender.png | Projecten/Weather | opnieuw nemen: toolbar (Vorst/regendag, verletdagen) + twee maanden met vorst/regen en wind | geen |


# Schermafbeeldingen te maken (w4)

Pad-prefix: `CPMCore/wwwroot/img/help/<topic>/<slug>/<n>-<naam>.png`. Nooit een volle pagina, enkel het genoemde deel.

| artikel-slug | stap | pad | route / pagina | uitsnede | te anonimiseren |
|---|---|---|---|---|---|
| verslagen-overzicht | 1 | CPMCore/wwwroot/img/help/punten-verslagen/verslagen-overzicht/1-lijst.png | /Projecten/{id}/Verslagen | linkerkaart met segmenten en tabel | aanwezigen, projectnaam |
| verslagen-overzicht | 2 | CPMCore/wwwroot/img/help/punten-verslagen/verslagen-overzicht/2-samenvatting.png | idem | rechterkaart met samenvatting en knoppen | namen aanwezigen |
| traject-volgen | 1 | CPMCore/wwwroot/img/help/traject-dossiers/traject-volgen/1-kerncijfers.png | Projecten/Traject (ProjectTraject/Index) | tabbar met kerncijfers rechts | nee |
| traject-volgen | 2 | CPMCore/wwwroot/img/help/traject-dossiers/traject-volgen/2-tijdlijn.png | idem, tab Tijdlijn | stappenplan, melding en actieve fase | namen verantwoordelijken |
| mijlpaal-toevoegen-of-bewerken | 3 | CPMCore/wwwroot/img/help/traject-dossiers/mijlpaal-toevoegen-of-bewerken/3-formulier.png | Traject, knop Mijlpaal | volledige modal Mijlpaal toevoegen | nee |
| mijlpaal-als-bereikt-aanduiden | 3 | CPMCore/wwwroot/img/help/traject-dossiers/mijlpaal-als-bereikt-aanduiden/3-cel-popover.png | Traject, tab Per eenheid, klik op een cel | popover met Bereikt vandaag | eenheidsnamen |
| traject-synchroniseren-met-sjabloon | 2 | CPMCore/wwwroot/img/help/traject-dossiers/traject-synchroniseren-met-sjabloon/2-voorbeeld.png | Traject, knop Sync met sjabloon | de modal met de groepen | nee |
| mijlpalen-in-bulk-aanpassen | 1 | CPMCore/wwwroot/img/help/traject-dossiers/mijlpalen-in-bulk-aanpassen/1-selectiebalk.png | Traject, tab Mijlpalen met selectie | tabelrijen plus donkere selectiebalk | nee |
| traject-aanmaken-of-verwijderen | 1 | CPMCore/wwwroot/img/help/traject-dossiers/traject-aanmaken-of-verwijderen/1-nog-geen-traject.png | Traject van een project zonder traject | kaart Nog geen traject | nee |
| dossiers-overzicht | 2 | CPMCore/wwwroot/img/help/traject-dossiers/dossiers-overzicht/2-matrix.png | Projecten/Dossiers, tab Nutsaanvragen | kaart Per eenheid | eenheidsnamen, netbeheerder |
| dossiers-overzicht | 4 | CPMCore/wwwroot/img/help/traject-dossiers/dossiers-overzicht/4-nieuw-menu.png | idem, menu Nieuw | het uitgeklapte menu | nee |
| nutsaansluitingen-bulk-aanvragen | 2 | CPMCore/wwwroot/img/help/traject-dossiers/nutsaansluitingen-bulk-aanvragen/2-eenheden.png | Dossiers, Nieuw, Bulk per eenheid | sectie Type en eenheden | eenheidsnamen |
| ander-dossier-toevoegen | 2 | CPMCore/wwwroot/img/help/traject-dossiers/ander-dossier-toevoegen/2-tegels.png | Dossiers, Nieuw, Ander dossier | de typetegels | nee |
| dossier-opvolgen | 1 | CPMCore/wwwroot/img/help/traject-dossiers/dossier-opvolgen/1-stappenbalk.png | Projecten/Dossiers/Details/{id} van een nutsaansluiting | stappenbalk met knop volgende stap | klantnaam in Kosten |
| dossier-opvolgen | 4 | CPMCore/wwwroot/img/help/traject-dossiers/dossier-opvolgen/4-checklist.png | idem | kaart Keuring & overdracht | nee |
| dossier-opvolgen | 7 | CPMCore/wwwroot/img/help/traject-dossiers/dossier-opvolgen/7-gekoppeld.png | idem | kaart Gekoppeld | nee |
| nutsaansluiting-aanvragen | 2 | CPMCore/wwwroot/img/help/traject-dossiers/nutsaansluiting-aanvragen/2-werkstroom.png | Dossiers/Nuts/Nieuw of Bewerken | kaart Werkstroom plus de statuskaart rechts | nee |


## Bestaande artikels waarvan de afbeelding ontbreekt (verwezen in de markdown, bestand bestaat niet)
| artikel | bestand |
|---|---|
| attesten-aannemers-opvragen | `wwwroot/img/help/projecten/attesten-aannemers-opvragen/1-tabel.png`, `2-selectie.png`, `3-vastleggen.png` |
| verzekering-toevoegen | `.../verzekering-toevoegen/1-type.png`, `2-looptijd.png` |
| verzekeringen-overzicht | `.../verzekeringen-overzicht/1-totalen.png`, `2-aandachtspunten.png`, `3-polissen.png`, `4-tijdlijn.png` |

# Screenshots te maken (Outlook-sync, ticket #6)

| artikel-slug | stap | pad | route/pagina | uitsnede | anonimiseren |
|---|---|---|---|---|---|
| mijn-profiel-bijwerken | 4 | CPMCore/wwwroot/img/help/aan-de-slag/mijn-profiel-bijwerken/4-outlook.png | /Account/MijnProfiel (tabblad Profiel) | kaart Outlook, aan en uit | geen |
| mijn-taken-inbox | 2 | CPMCore/wwwroot/img/help/aan-de-slag/mijn-taken-inbox/2-mails.png | /MijnTaken/Inbox | blok Mails met enkele mails en een verzonden sectie | afzenders, onderwerpen, klant- en projectnamen |
| outlook-sync-bekijken | 1 | CPMCore/wwwroot/img/help/instellingen/outlook-sync-bekijken/1-lijst.png | /UserAdmin/OutlookSync | lijst met enkele gebruikers | namen en e-mailadressen |
| mijn-taken-vandaag | 4 | CPMCore/wwwroot/img/help/aan-de-slag/mijn-taken-vandaag/koppelen.png | /MijnTaken (Vandaag) | popover van een afspraak met de knop Koppel aan een project | projectnamen, titel van de afspraak |
| mijn-taken-week | 4 | CPMCore/wwwroot/img/help/aan-de-slag/mijn-taken-week/koppelen.png | /MijnTaken/Week | afspraak met projectlabel in het blok | projectnamen, titel van de afspraak |

# Dashboard Boekhouding (punt 1a)

| artikel-slug | stap | pad | route/pagina | uitsnede | anonimiseren |
|---|---|---|---|---|---|
| dashboard-boekhouding-lezen | 1 | CPMCore/wwwroot/img/help/aan-de-slag/dashboard-boekhouding-lezen/1-kerncijfers.png | / (dashboardtype Boekhouding) | KPI-strip met 4 kaarten | bedragen mogen blijven |
| dashboard-boekhouding-lezen | 3 | CPMCore/wwwroot/img/help/aan-de-slag/dashboard-boekhouding-lezen/3-inkomende-facturen.png | / | kaart Inkomende facturen, tabblad Te goedkeuren | leveranciers- en projectnamen |
| dashboard-boekhouding-lezen | 5 | CPMCore/wwwroot/img/help/aan-de-slag/dashboard-boekhouding-lezen/5-klaar-om-te-factureren.png | / | kaart Klaar om te factureren met proforma's en schijven | klantnamen, projectnamen |
| mijn-taken-vandaag | 5 | CPMCore/wwwroot/img/help/aan-de-slag/mijn-taken-vandaag/nieuwe-afspraak.png | /MijnTaken (Vandaag) | modal Nieuwe afspraak, met een soort gekozen, een project, uren, een plaats en een paar gekozen deelnemers (chips) | projectnamen, namen en e-mailadressen |
| mijn-taken-week | 5 | CPMCore/wwwroot/img/help/aan-de-slag/mijn-taken-week/nieuwe-afspraak.png | /MijnTaken/Week | modal Nieuwe afspraak, met een soort, project, uren en deelnemers | projectnamen |

# Verkoop (punt 45) — nog nooit gefotografeerd

Eerst in de browser testen (zie docs/voortgang/VERKOOP_VOORTGANG.md), migratie 115 vóór gebruik. Pad-prefix `CPMCore/wwwroot/img/help/projecten/<slug>/`. Voeg de `![...]`-regel daarna toe als eerste regel van de stap.

| artikel-slug | stap | pad | route/pagina | uitsnede | anonimiseren |
|---|---|---|---|---|---|
| te-koop-overzicht | De lijst lezen | CPMCore/wwwroot/img/help/projecten/te-koop-overzicht/1-lijst.png | Projecten/DetailSales?projectid=X | tabs, zoekveld en tabel met statussen | koper-, optant- en makelaarsnamen |
| te-koop-overzicht | Meerdere eenheden tegelijk aanpassen | CPMCore/wwwroot/img/help/projecten/te-koop-overzicht/2-selectiebalk.png | idem, eenheden aangevinkt | donkere selectiebalk | niets |
| verkoopinstellingen-aanpassen | Financieel / Kosten koper | CPMCore/wwwroot/img/help/projecten/verkoopinstellingen-aanpassen/1-financieel.png | Projecten/SalesSettings?projectid=X | kaarten Financieel en Kosten koper met voorbeeld | niets |
| verkoopinstellingen-aanpassen | Website | CPMCore/wwwroot/img/help/projecten/verkoopinstellingen-aanpassen/2-website.png | idem | kaart Website (titel en tekst) | niets |
| eenheid-berekenen | Een eenheid kiezen / Het resultaat lezen | CPMCore/wwwroot/img/help/projecten/eenheid-berekenen/1-resultaat.png | Projecten/SalesCalculate?projectid=X&unitid=Y | grond en bouw, kosten koper en vergelijking met budget | adres, kopernaam |
# Offerte en wijzigingsopdracht op alle schermbreedtes (punt 28r)

Opnemen op een venster van ongeveer 1024 px breed en een open offerte in concept met minstens twee regels (project 68, OF-VC-2026-002 bestaat al).

| artikel-slug | stap | pad | route/pagina | uitsnede | anonimiseren |
|---|---|---|---|---|---|
| wijzigingsopdracht-opmaken | Werken op een kleiner scherm | CPMCore/wwwroot/img/help/facturatie-wijzigingen/wijzigingsopdracht-opmaken/regels-tablet.png | Projecten/ChangeOrderDetailV2, venster 1024 px breed | kaart Regels met twee regels in de vorm met twee lijnen | klant- en projectnaam staan niet in de uitsnede |
| wijzigingsopdracht-opmaken | Werken op een kleiner scherm | CPMCore/wwwroot/img/help/facturatie-wijzigingen/wijzigingsopdracht-opmaken/actiebalk-meer-acties.png | idem, onderaan | actiebalk met het menu Meer acties open (Omzetten en Verwijderen) | geen |

## Planning (bouwplanning), handleiding van 15/11/2026

De `![...]`-regels staan al in de artikels. Maak de opnames met het Playwright-recept uit `DESIGN.md` op een project met een volledige planning (aanmaken via de planningspagina zelf). Planning is een nieuwe pagina: neem op 1440 × 900 en snij uit tot de genoemde kaart of het paneel.

| artikel-slug | stap | pad | route/pagina | uitsnede | anonimiseren |
|---|---|---|---|---|---|
| planning-handleiding | De planning controleren | CPMCore/wwwroot/img/help/projecten/planning-handleiding/1-planning-overzicht.png | Projecten/{id}/Planning, project met een volledige planning, Kritiek pad aan | kaart met werkbalk, lijst en grafiek (zonder topbalk) | projectnaam staat niet in de uitsnede |
| planning-voorbereiden | De startdatum en de uitvoeringstermijn invullen | CPMCore/wwwroot/img/help/projecten/planning-voorbereiden/1-tabblad-planning.png | Projecten/Core/EditV2, tabblad Planning | sectiekaart Planning | geen |
| taak-datums-en-verantwoordelijke | Een beperking kiezen | CPMCore/wwwroot/img/help/projecten/taak-datums-en-verantwoordelijke/1-taakpaneel.png | Planning, klik op een taak | het zijpaneel (rechts) volledig | naam van de verantwoordelijke vervangen door een fictieve |
| taak-datums-en-verantwoordelijke | Een mijlpaal uit het Traject koppelen | CPMCore/wwwroot/img/help/projecten/taak-datums-en-verantwoordelijke/2-koppeling-traject.png | Planning, klik op een taak, keuze Koppeling met trajectmijlpaal open (project met een Traject) | onderste deel van het zijpaneel met de keuzelijst open | geen |
| planning-navigeren | De schaal kiezen | CPMCore/wwwroot/img/help/projecten/planning-navigeren/1-schaal-alles.png | Planning, schaal Alles | kaart met werkbalk, lijst en grafiek | projectnaam staat niet in de uitsnede |
| planning-navigeren | De lijst breder of smaller maken | CPMCore/wwwroot/img/help/projecten/planning-navigeren/2-lijstbreedte.png | Planning, lijst gesleept naar ongeveer 320 px en naar ongeveer 640 px (twee opnames naast elkaar) | lijst en begin van de grafiek | geen |
| basisplanning-vastleggen | De afwijkingen bekijken | CPMCore/wwwroot/img/help/projecten/basisplanning-vastleggen/1-basisplanning-aan.png | Planning, na Basis vastleggen en een wijziging die taken liet opschuiven, Basisplanning aan | lijst met de kolom Einde en de grafiek | geen |
| planning-voortgang-budget | Een fase koppelen aan een lot | CPMCore/wwwroot/img/help/projecten/planning-voortgang-budget/1-fasepaneel-lot.png | Planning, klik op een fase | het zijpaneel (rechts) volledig | geen |
| project-leverancier-facturen | De cijfers bovenaan | CPMCore/wwwroot/img/help/projecten/project-leverancier-facturen/1-overzicht.png | Projecten/DetailContract, tabblad Facturen, leverancier met facturen en een korting die vervalt | de vier cijfers, de kaart Vraagt actie en het begin van de tabel | leveranciersnaam, factuurnummers en bedragen vervangen door fictieve |
| project-leverancier-gegevens | De bedrijfsgegevens lezen | CPMCore/wwwroot/img/help/projecten/project-leverancier-gegevens/1-leverancier.png | Projecten/DetailContract, tabblad Leverancier | blauwe balk, kaart Bedrijfsgegevens en kaart Contactpersonen | bedrijfsnaam, ondernemingsnummer, adres en contactpersonen vervangen door fictieve |
| project-leverancier-portaaltoegang | Iemand uitnodigen | CPMCore/wwwroot/img/help/projecten/project-leverancier-portaaltoegang/1-personen.png | Projecten/DetailContract, tabblad Portaaltoegang, minstens één uitgenodigd en één niet uitgenodigd contact | kaart Personen met toegang | namen en e-mailadressen vervangen door fictieve |
| planning-per-bouwdeel | Wachten op dezelfde taak in de vorige woning | CPMCore/wwwroot/img/help/projecten/planning-per-bouwdeel/estafette-schakelaar.png | Projecten › Planning, tab Woning 2, taakpaneel | Zijpaneel met veld Voorgangers en de schakelaar | ja |
| planning-per-bouwdeel | Een voorganger zoeken in de lijst | CPMCore/wwwroot/img/help/projecten/planning-per-bouwdeel/kies-voorganger.png | Projecten › Planning, taakpaneel met geopende keuzelijst | Zijpaneel met zoekveld en lijst | ja |
| planning-sjablonen | Een sjabloon toepassen | CPMCore/wwwroot/img/help/projecten/planning-sjablonen/1-toepassen.png | Projecten › Planning, knop Sjabloon, modal met drie woningen aangevinkt | modal (opnieuw nemen, herwerkt 24/11 naar 59g: twee kolommen met "Wat er gebeurt" rechts; liefst een tweede opname na "Laat de AI een voorstel doen" met blauwe AI-labels, 59h) | namen vervangen door fictieve |
| planning-sjablonen | Een sjabloon bewerken | CPMCore/wwwroot/img/help/projecten/planning-sjablonen/3-bewerken.png | Instellingen › Sjablonen › Planning › een sjabloon openen, twee blokken met taken, voorbeeld en controle rechts | hele pagina onder de kop | namen vervangen door fictieve; opnieuw nemen na de herwerking van 24/11/2026 (tweede regel per taak met Komt voor, Bouwstaat en Activiteit, gouden balk) |
| schijvensjablonen-beheren | De editor van een schijvensjabloon (opnieuw nemen, herwerkt 24/11 naar 66b "jouw scherm": tabs, tweede regel WACHT OP met bouwstaat en gestart/voltooid, grijze rij) | CPMCore/wwwroot/img/help/instellingen/schijvensjablonen-beheren/1-editor.png | Instellingen › Sjablonen › Schijven › een sjabloon openen met vier schijven, één per verdieping en één vast 5 %, bij minstens één een bouwstaat gekozen en één zonder | hele pagina onder de kop | namen vervangen door fictieve |
| betalingsgroep-instellen | Sjabloon toepassen (modal met voorstel; opnieuw nemen, herwerkt 25/11 naar 68c: twee kolommen met vergelijking) | CPMCore/wwwroot/img/help/facturatie-wijzigingen/betalingsgroep-instellen/5-sjabloon.png | Projecten › Betalingsschijven › Groep bewerken, knop Sjabloon toepassen, een sjabloon gekozen | modal | namen vervangen door fictieve |
| projectsjabloon-toepassen | Projectsjabloon toepassen (vragen en voorbeeld) | CPMCore/wwwroot/img/help/projecten/projectsjabloon-toepassen/1-toepassen.png | Projecten › Planning, knop Projectsjabloon, een sjabloon gekozen en de vragen ingevuld, het voorbeeld zichtbaar | modal (opnieuw nemen: nu met bouwlagen en terrassen of luifels per bouwlaag) | namen vervangen door fictieve |
| planning-sjablonen | De lijst met sjablonen | CPMCore/wwwroot/img/help/projecten/planning-sjablonen/2-lijst.png | Instellingen › Sjablonen › Planning, minstens drie sjablonen, één menu ⋯ open | kaart met lijst | namen van projecten en medewerkers vervangen door fictieve |
| planning-sjablonen | Voorganger kiezen | CPMCore/wwwroot/img/help/projecten/planning-sjablonen/4-voorganger.png | Sjabloon bewerken, klik op + voorganger | modal | namen vervangen door fictieve |
| planning-sjablonen | Proefdraaien | CPMCore/wwwroot/img/help/projecten/planning-sjablonen/5-proefdraaien.png | Sjabloon bewerken, rechterkolom met 3 woningen, 2 verdiepingen en Kelder Zonder | rechterkolom (opnieuw nemen: nu met kelderkeuze) | namen vervangen door fictieve |
| planning-per-bouwdeel | Alle plannings samen bekijken | CPMCore/wwwroot/img/help/projecten/planning-per-bouwdeel/globaal-overzicht.png | Projecten › Planning, tab Globaal (project met hoofdplanning en drie woningen) | Tabs en Gantt met de groepen per planning | ja |
| planning-importeren-ms-project | Het voorbeeld van de import met aandachtspunten | CPMCore/wwwroot/img/help/projecten/planning-importeren-ms-project/2-controle.png | Projecten › Planning › Importeren, stap Controle (testbestand met afgeronde duren en een ontbrekende voorganger) | Modal met stappen, tellers en voorbeeldtabel | nee |
| planning-importeren-ms-project | De opties van de import | CPMCore/wwwroot/img/help/projecten/planning-importeren-ms-project/3-opties.png | Projecten › Planning › Importeren, stap Opties | Modal met doelplanning en startdatum | ja |
| planning-importeren-ms-project | Uitvoerders koppelen | CPMCore/wwwroot/img/help/projecten/planning-importeren-ms-project/3-uitvoerders.png | Projecten › Planning › Importeren, stap Uitvoerders | Modal met de lijst resources en bedrijven | ja |
| planning-per-aannemer | 1 | CPMCore/wwwroot/img/help/projecten/planning-per-aannemer/1-per-aannemer.png | Projecten › Planning, Per aannemer (opnieuw nemen, herwerkt 24/11 naar 59e: Gantt per aannemer) met twee aannemers gekozen en Geen uitvoerder | de kaart met toolbar en Gantt | ja (aannemernamen) |
| planning-per-aannemer | 2 | CPMCore/wwwroot/img/help/projecten/planning-per-aannemer/2-selectielijst.png | Dezelfde pagina, het veld Aannemers geopend | het veld met de open selectielijst | ja (aannemernamen) |
| planning-per-aannemer | 3 | CPMCore/wwwroot/img/help/projecten/planning-per-aannemer/3-een-rij-per-aannemer.png | Dezelfde pagina, 1 rij per aannemer (59f), schaal Alles | de kaart met de rijen en de gouden zone | ja (aannemernamen) |
| planning-schijven-koppelen | Koppeling in het taakpaneel | CPMCore/wwwroot/img/help/projecten/planning-schijven-koppelen/1-koppeling.png | Projecten › Planning, taakpaneel | het veld Koppeling met schijf | nee |
| planning-schijven-koppelen | Groen label | CPMCore/wwwroot/img/help/projecten/planning-schijven-koppelen/2-bereikt.png | Projecten › Planning, rij met label "bereikt, markeren?" | de rij en het aandachtsblok | nee |
| planning-op-je-gsm | Week: wat moet er nu gebeuren | CPMCore/wwwroot/img/help/projecten/planning-op-je-gsm/1-week.png | Projecten/Planning op gsm-breedte (390 px), weergave Week, project met een te late taak en een taak van vandaag | van de planningkeuze tot en met "Volgende week" | projectnaam en taaknamen vervangen door fictieve |
| planning-op-je-gsm | Lijst: fases openklappen | CPMCore/wwwroot/img/help/projecten/planning-op-je-gsm/2-lijst.png | Projecten/Planning op gsm-breedte, weergave Lijst, één fase open | de werkbalk en twee fases | projectnaam en taaknamen vervangen door fictieve |
| planning-op-je-gsm | Een taak openen | CPMCore/wwwroot/img/help/projecten/planning-op-je-gsm/3-taakblad.png | Projecten/Planning op gsm-breedte, tik op een open taak | het geopende blad onderaan | projectnaam en taaknamen vervangen door fictieve |
| schijvensjablonen-beheren | De lijst met schijvensjablonen | CPMCore/wwwroot/img/help/instellingen/schijvensjablonen-beheren/2-lijst.png | Instellingen › Sjablonen › Schijven, minstens drie sjablonen, één in een projectsjabloon, één menu ⋯ open | tabs en kaart met lijst | namen van medewerkers vervangen door fictieve |
| projectsjablonen-beheren | De lijst met projectsjablonen | CPMCore/wwwroot/img/help/instellingen/projectsjablonen-beheren/1-lijst.png | Instellingen › Sjablonen › Projectsjablonen, minstens twee sjablonen met alle drie de onderdelen | tabs en kaart met lijst | namen van medewerkers vervangen door fictieve |
| projectsjablonen-beheren | De editor van een projectsjabloon | CPMCore/wwwroot/img/help/instellingen/projectsjablonen-beheren/2-editor.png | Instellingen › Sjablonen › Projectsjablonen › een sjabloon openen met alle drie de onderdelen en de gouden melding over niet-passende codes | hele pagina onder de kop | namen van medewerkers vervangen door fictieve |
| planning-sjablonen | De lijst met sjablonen (opnieuw nemen: nu met de tabs Sjablonen bovenaan) | CPMCore/wwwroot/img/help/projecten/planning-sjablonen/2-lijst.png | Instellingen › Sjablonen › Planning | tabs en kaart met lijst | opnieuw nemen |
| wijzigingsopdracht-opmaken | Zien wat de klant met de link deed | CPMCore/wwwroot/img/help/facturatie-wijzigingen/wijzigingsopdracht-opmaken/ondertekening-activiteit.png | Projecten › Offertes & wijzigingen › een verzonden wijzigingsopdracht met twee eigenaars, één die de link geopend heeft en één niet | de kaart Ondertekening in de zijkolom | namen en e-mailadressen vervangen door fictieve |
| bouwstaten-beheren | De lijst met bouwstaten per groep | CPMCore/wwwroot/img/help/instellingen/bouwstaten-beheren/1-lijst.png | Instellingen › Automatisatie › Bouwstaten | kaarten met lijst, eerste twee groepen | geen |
| bouwstaten-beheren | De editor van een bouwstaat | CPMCore/wwwroot/img/help/instellingen/bouwstaten-beheren/2-editor.png | Instellingen › Bouwstaten › een bouwstaat openen | hele kaart | geen |
| trajectsjablonen-overzicht | De lijst met trajectsjablonen (nieuw, 67a) | CPMCore/wwwroot/img/help/instellingen/trajectsjablonen-overzicht/1-lijst.png | Instellingen › Sjablonen › Traject, minstens drie sjablonen, één standaard en één in een projectsjabloon | tabs en kaart met lijst | namen van medewerkers vervangen door fictieve |
| planning-lezen-en-opvolgen | De planning met de nieuwe kop, het kader Vraagt actie en de gouden taken (59i) | CPMCore/wwwroot/img/help/projecten/planning-lezen-en-opvolgen/1-kop-en-vraagt-actie.png | Projecten › Planning van een project met 50 eenheden waarvan taken voorbij hun einddatum zijn, kader Vraagt actie zichtbaar | boven de lijst en de Gantt | namen vervangen door fictieve |
| project-factureren | aktefacturen | CPMCore/wwwroot/img/help/facturatie-wijzigingen/project-factureren/aktefacturen-knop.png | Projecten > Facturatie, klantkaart met knop "Aktefacturen klaarzetten" | kaartkop + voorstelmodal met grond-, kosten- en werkenfactuur | klantnamen |
| bedrijf-factuurstandaarden | aktefacturen | CPMCore/wwwroot/img/help/instellingen/bedrijf-factuurstandaarden/aktefacturen.png | Instellingen > Bedrijven > een bedrijf bewerken > tab Facturatie | het blok "Aktefacturen" (btw-code en betaaltermijn grond en kosten, termijn werken) | bedrijfsnaam |
| projectsjabloon-toepassen | woningen starten en groepen | CPMCore/wwwroot/img/help/projecten/projectsjabloon-toepassen/1-toepassen.png | Projecten › Planning › Sjablonen › Projectsjabloon, sjabloon "Verkaveling met wegenis", Per eenheid gekozen | opnieuw nemen: nu met het veld "Woningen per planning" en de vraag "Start van de woningen" | namen vervangen door fictieve |
| projectsjabloon-toepassen | 4 · blok Gevelafwerking | CPMCore/wwwroot/img/help/projecten/projectsjabloon-toepassen/04-gevelafwerking.png | Projecten › Planning › Sjablonen › Projectsjabloon toepassen (Appartementsgebouw) | enkel het blok Gevelafwerking met twee gekozen knoppen | geen persoonsgegevens |
| verzekering-toevoegen | 3 · tienjarige zonder VO-datum | CPMCore/wwwroot/img/help/projecten/verzekering-toevoegen/3-tienjarige-start-bij-vo.png | Projecten › Verzekeringen › Verzekering toevoegen, type Tienjarige, schakelaar "Start bij de voorlopige oplevering" aan, bij een project zonder VO-datum | kaart "Looptijd en premie" met de hint "nog niet bepaald: de polis start automatisch…" en Duur 10 jaar | projectnaam |
| verzekeringen-overzicht | 4 · tijdlijn met tienjarige | CPMCore/wwwroot/img/help/projecten/verzekeringen-overzicht/4-tijdlijn.png | Projecten › Verzekeringen, kaart "Dekking in de tijd" met een tienjarige polis | opnieuw nemen: met de rij Tienjarige (balk van 10 jaar); evt. een tweede opname van een rij zonder balk ("start bij VO · datum nog niet bepaald") | projectnaam, maatschappijen |
| verzekeringen-overzicht | 3 · polissen met status Start bij VO | CPMCore/wwwroot/img/help/projecten/verzekeringen-overzicht/3-polissen.png | Projecten › Verzekeringen, kaart "Polissen van het project" | opnieuw nemen: met een tienjarige polis met status "Start bij VO" | projectnaam, maatschappijen, polisnummers |
| planning-afdrukken | 1 | CPMCore/wwwroot/img/help/projecten/planning-afdrukken/1-venster.png | Projecten › Planning, knop Afdrukken (planning met meerdere fases) | het venster met instellingen en voorbeeld | ja (project- en bedrijfsnaam) |
| planning-afdrukken | 1b · downloaden (nog niet in het artikel) | CPMCore/wwwroot/img/help/projecten/planning-afdrukken/3-download.png | Planning › Afdrukken › Download PDF, voortgangsscherm | het venster met de animatie | ja (projectnaam) |
| planning-deadlinewaarschuwingen | 1 | CPMCore/wwwroot/img/help/projecten/planning-deadlinewaarschuwingen/1-dashboard.png | Dashboard projectleider, paneel Meldingen met een planningsmelding | het meldingenpaneel | ja (projectnaam, klantnaam) |
| dashboard-lezen | 1 | CPMCore/wwwroot/img/help/aan-de-slag/dashboard-lezen/1-kerncijfers.png | / (Dashboard projectleider) | opnieuw nemen: KPI Achterstallig telt taken | projectnamen onder Achterstallig |
| dashboard-lezen | 4 | CPMCore/wwwroot/img/help/aan-de-slag/dashboard-lezen/4-werfkaart.png | / | opnieuw nemen: werfkaart met planningsregel | projectnaam, gemeente |
| dashboard-lezen | 5 | CPMCore/wwwroot/img/help/aan-de-slag/dashboard-lezen/5-planningsregel.png | / | onderkant van één werfkaart: Fysiek met streepje, einde → deadline, chip, tijdsbalk | projectnaam |
| projecten-algemeen | 3 | CPMCore/wwwroot/img/help/projecten/projecten-algemeen/3-termijnlijn.png | /Projecten | twee of drie kaarten met de planningsregel | projectnamen, gemeente |
| projecten-algemeen | 2 | CPMCore/wwwroot/img/help/projecten/projecten-algemeen/2-projectkaarten.png | /Projecten | opnieuw nemen: kaarten met termijnlijn | projectnamen, gemeente |
| projectsjabloon-toepassen | 9 | CPMCore/wwwroot/img/help/projecten/projectsjabloon-toepassen/9-aanpassen.png | /Projects/{id}/Planning > Projectsjabloon | blok Planning aanpassen met een voorstel | projectnaam |
| planning-sjablonen | 7 | (zelfde afbeelding als de taakrij in de editor) | /Instellingen/PlanningSjabloonAdmin/Edit | opnieuw nemen: taakrij met het veld Norm | geen |
| planning-afdrukken | resultaat | CPMCore/wwwroot/img/help/projecten/planning-afdrukken/2-blad.png | Projecten › Planning › Afdrukken, blad 1 van de PDF (A3 liggend) | het hele blad | ja (project-, bedrijfs- en adresgegevens) |
| planning-grafiek-slepen | 1 | CPMCore/wwwroot/img/help/projecten/planning-grafiek-slepen/1-verschuiven.png | Projecten › Planning | stuk grafiek met een balk die versleept wordt en het label | taaknamen mogen blijven, projectnaam vervangen |
| planning-grafiek-slepen | 3 | CPMCore/wwwroot/img/help/projecten/planning-grafiek-slepen/2-fase.png | Projecten › Planning | een fase tijdens het slepen met haar taken | taaknamen mogen blijven, projectnaam vervangen |
| voorgangers-en-wachttijd-invullen | 1 | CPMCore/wwwroot/img/help/projecten/voorgangers-en-wachttijd-invullen/1-trekken.png | Projecten › Planning | twee balken, de bolletjes, de stippellijn en het label | taaknamen mogen blijven, projectnaam vervangen |
| voorgangers-en-wachttijd-invullen | 2 | CPMCore/wwwroot/img/help/projecten/voorgangers-en-wachttijd-invullen/2-pijl.png | Projecten › Planning | het venster Voorganger | taaknamen mogen blijven, projectnaam vervangen |

## Opnamereeks planning, 04/12/2026
Gemaakt met Playwright (eigen profiel, project 81 = testproject, bewaaropdrachten geblokkeerd, voorbeeldgegevens enkel in de pagina): 30 beelden onder img/help/projecten/ (planning-handleiding/1-planning-overzicht, planning-navigeren/1-schaal-alles, planning-navigeren/2-lijstbreedte, planning-grafiek-slepen/1-verschuiven, planning-grafiek-slepen/2-fase, voorgangers-en-wachttijd-invullen/1-trekken, voorgangers-en-wachttijd-invullen/2-pijl, taak-datums-en-verantwoordelijke/1-taakpaneel, taak-datums-en-verantwoordelijke/2-koppeling-traject, planning-voortgang-budget/1-fasepaneel-lot, planning-schijven-koppelen/1-koppeling, planning-schijven-koppelen/2-bereikt, basisplanning-vastleggen/1-basisplanning-aan, planning-per-aannemer/1-per-aannemer, planning-per-aannemer/2-selectielijst, planning-per-aannemer/3-een-rij-per-aannemer, planning-afdrukken/1-venster, planning-afdrukken/2-blad, planning-op-je-gsm/1-week, planning-op-je-gsm/2-lijst, planning-op-je-gsm/3-taakblad, planning-sjablonen/2-lijst, planning-sjablonen/3-bewerken, planning-sjablonen/4-voorganger, planning-sjablonen/5-proefdraaien, planning-voorbereiden/1-tabblad-planning, projectsjabloon-toepassen/1-toepassen, planning-importeren-ms-project/2-controle, planning-importeren-ms-project/3-opties, planning-importeren-ms-project/3-uitvoerders). De overeenkomstige rijen hierboven zijn daarmee afgehandeld.

Nog open voor planning: planning-sjablonen/1-toepassen (venster Sjabloon toepassen staat scheef, eerst herstellen), projectsjabloon-toepassen/9-aanpassen (vraagt een echt AI-voorstel), planning-per-bouwdeel/globaal-overzicht (project 81 heeft enkel een hoofdplanning), planning-deadlinewaarschuwingen/1-dashboard (vraagt een melding op het dashboard).
| planning-meerdere-taken | 1 | CPMCore/wwwroot/img/help/projecten/planning-meerdere-taken/1-selectiebalk.png | Projecten › Planning, drie rijen aangevinkt | lijst met vakjes en de selectiebalk | testproject |
| factuur-van-leverancier-toevoegen | 9 | CPMCore/wwwroot/img/help/projecten/factuur-van-leverancier-toevoegen/9-foutoverzicht.png | Nacalculatie > Toevoegen > Inkomende factuur, opslaan met regels die niet gelijk zijn | foutoverzicht bovenaan het formulier | testproject |
| planning-per-aannemer | 4 | CPMCore/wwwroot/img/help/projecten/planning-per-aannemer/4-versturen.png | Projecten › Planning › Per aannemer › Sturen naar aannemer | het venster | echte adressen en namen vervangen |
| voorgangers-en-wachttijd-invullen | 3 | CPMCore/wwwroot/img/help/projecten/voorgangers-en-wachttijd-invullen/3-kiezer.png | Projecten › Planning › taak openen › + Voorganger | het veld met de blokjes en de lijst | echte namen vervangen |
| voorgangers-en-wachttijd-invullen | 2 | CPMCore/wwwroot/img/help/projecten/voorgangers-en-wachttijd-invullen/2-pijl.png | Projecten › Planning › pijl aanklikken | opnieuw nemen: balkjes en stapper | echte namen vervangen |
| planning-schijven-koppelen | 1 | CPMCore/wwwroot/img/help/projecten/planning-schijven-koppelen/1-koppeling.png | Projecten › Planning › taak openen | opnieuw nemen: blokjes en + Schijf | echte namen vervangen |
| planning-per-aannemer | 1 | CPMCore/wwwroot/img/help/projecten/planning-per-aannemer/1-per-aannemer.png | Projecten › Planning › Per aannemer | opnieuw nemen: nieuwe kolommen (69b), ook 2 en 3 | echte namen vervangen |
| planning (alle artikels) | - | CPMCore/wwwroot/img/help/projecten/ | Projecten › Planning | opnieuw nemen na punt 69: hoofdscherm, werkbalk, zijpanelen | echte namen vervangen |
| planning-meerdere-taken | 1 | CPMCore/wwwroot/img/help/projecten/planning-meerdere-taken/1-selectiebalk.png | Projecten › Planning › rijen aanvinken | de balk met groepslabels | echte namen vervangen |
| planning-meerdere-taken | 2 | CPMCore/wwwroot/img/help/projecten/planning-meerdere-taken/2-verschuiven.png | Projecten › Planning › rijen aanvinken › Verschuiven… | het venster met gevolg | echte namen vervangen |
| planning-opbouwen | 3 | CPMCore/wwwroot/img/help/projecten/planning-opbouwen/3-rijmenu.png | Projecten › Planning › rechtsklik op een taak | het menu | echte namen vervangen |
| planning-sjablonen | 1 | CPMCore/wwwroot/img/help/projecten/planning-sjablonen/1-toepassen.png | Projecten › Planning › Sjablonen › Sjabloon | opnieuw nemen: tabel per verdieping | echte namen vervangen |
| projectsjabloon-toepassen | 1 | CPMCore/wwwroot/img/help/projecten/projectsjabloon-toepassen/1-toepassen.png | Projecten › Planning › Sjablonen › Projectsjabloon | opnieuw nemen: eigen scherm | echte namen vervangen |
| projectsjabloon-toepassen | 9 | CPMCore/wwwroot/img/help/projecten/projectsjabloon-toepassen/9-aanpassen.png | zelfde scherm, stap 5 na een AI-voorstel | opnieuw nemen (echte AI-aanroep of nagebootst) | echte namen vervangen |
| planning-importeren-ms-project | 2 | CPMCore/wwwroot/img/help/projecten/planning-importeren-ms-project/2-controle.png | Projecten › Planning › Importeren, stap Controle | opnieuw nemen (69c) | echte namen vervangen |
| planning-importeren-ms-project | 3 | CPMCore/wwwroot/img/help/projecten/planning-importeren-ms-project/3-opties.png | Projecten › Planning › Importeren, stap Opties | opnieuw nemen (69c) | echte namen vervangen |
| planning-afdrukken | 1 | CPMCore/wwwroot/img/help/projecten/planning-afdrukken/1-instellingen.png | Projecten › Planning › Afdrukken | opnieuw nemen (69f) | echte namen vervangen |
| planning-navigeren | tablet | CPMCore/wwwroot/img/help/projecten/planning-navigeren/tablet.png | Planning op een tablet (1180×820) | nieuw (69j/69k) | echte namen vervangen |
| planning-op-je-gsm | lang | CPMCore/wwwroot/img/help/projecten/planning-op-je-gsm/lang-drukken.png | Gsm: menu na lang drukken (390×844) | nieuw (69m) | echte namen vervangen |

## Opnamereeks planning na punt 69, 07/12/2026
Gemaakt met Playwright op een eigen instantie (poort 7047), project 81 (testproject, fictieve namen), bewaaropdrachten geblokkeerd, voorbeeldgegevens enkel in de pagina. **Afgehandeld (30 beelden onder img/help/projecten/):** planning-handleiding/1-planning-overzicht, planning-navigeren/1-schaal-alles, 2-lijstbreedte en tablet, planning-grafiek-slepen/1-verschuiven en 2-fase, voorgangers-en-wachttijd-invullen/1-trekken en 2-pijl, taak-datums-en-verantwoordelijke/1-taakpaneel en 2-koppeling-traject, planning-voortgang-budget/1-fasepaneel-lot, planning-schijven-koppelen/1-koppeling en 2-bereikt, basisplanning-vastleggen/1-basisplanning-aan, planning-per-aannemer/1, 2, 3 en 4-versturen, planning-afdrukken/1-venster en 2-blad, planning-op-je-gsm/1-week, 2-lijst, 3-taakblad en lang-drukken, planning-meerdere-taken/1-selectiebalk en 2-verschuiven, planning-opbouwen/3-rijmenu, planning-importeren-ms-project/2-controle, 3-uitvoerders en 3-opties.

**Nog open:** planning-sjablonen/1 tot 5 en projectsjabloon-toepassen/1 (het projectsjabloon is nu een eigen scherm met zes stappen, geen venster meer; de beelden moeten per stap opnieuw), planning-voorbereiden/1-tabblad-planning, planning-per-bouwdeel/* (project 81 heeft enkel een hoofdplanning), planning-deadlinewaarschuwingen/1-dashboard, dashboard-lezen/4 en 5, projecten-algemeen/3. De gsm-beelden Tijdlijn, Aannemer en Selecteren en een staande tablet zijn nog niet genomen.

## Punten op plan, nieuwe indeling (punt 70), 10/12/2026

| Artikel | Stap | Pad | Route/pagina | Uitsnede | Anonimiseren |
|---|---|---|---|---|---|
| punt-toevoegen-en-op-plan-aanduiden | Werken op de pagina Op plan | CPMCore/wwwroot/img/help/punten-verslagen/punt-toevoegen-en-op-plan-aanduiden/5-op-plan.png | Projects/{id}/Issues/Plan | hele pagina, met enkele pins | namen van aannemers en project |
| punt-toevoegen-en-op-plan-aanduiden | Een ander plan kiezen | CPMCore/wwwroot/img/help/punten-verslagen/punt-toevoegen-en-op-plan-aanduiden/6-plannen.png | Projects/{id}/Issues/Plan, plannenlijst open | paneel links met plan ernaast | namen van project |
| project-leveranciers-overzicht | De lijst lezen | CPMCore/wwwroot/img/help/projecten/project-leveranciers-overzicht/1-lijst.png | Projecten/DetailContracts?projectid={id} | opnieuw nemen: tabel met meldingsicoon naast enkele leveranciers | namen van leveranciers en project |
| punt-toevoegen-en-op-plan-aanduiden | Snel een punt ingeven op het plan | CPMCore/wwwroot/img/help/punten-verslagen/punt-toevoegen-en-op-plan-aanduiden/7-snel-punt.png | Projects/{id}/Issues/Plan, klik op het plan | formulier met de nieuwe pin ernaast | namen van aannemers en project |
| punt-toevoegen-en-op-plan-aanduiden | Een punt bekijken en bijwerken op het plan | CPMCore/wwwroot/img/help/punten-verslagen/punt-toevoegen-en-op-plan-aanduiden/8-pin-kaart.png | Projects/{id}/Issues/Plan, klik op een pin | kaart naast de pin | namen van aannemers, personen en project |
| punt-toevoegen-en-op-plan-aanduiden | Een nieuwe versie van een plan | CPMCore/wwwroot/img/help/punten-verslagen/punt-toevoegen-en-op-plan-aanduiden/9-overzetten-manier.png | Projects/{id}/Issues/Plan, plan met twee versies, Pins overzetten | venster stap 1 | namen van project |
| punt-toevoegen-en-op-plan-aanduiden | Een nieuwe versie van een plan | CPMCore/wwwroot/img/help/punten-verslagen/punt-toevoegen-en-op-plan-aanduiden/10-overzetten-voorbeeld.png | idem, stap 3 | venster met schuiflijn | namen van project en punten |
| documenten-beheren | De plannen van het project en de eenheden | `CPMCore/wwwroot/img/help/projecten/documenten-beheren/4-plannen.png` | /Projecten/DetailDocs?projectid=…&folder=plannen | mappenpaneel + tabel van de map Plannen | eenheids- en projectnamen |
| punten-lijst-overzicht | De lijst op een tablet | .../punten-lijst-overzicht/2-tablet.png | ProjectsIssues/Index (tabletbreedte 1100) | kop, statusknoppen, groene regel en enkele rijen | namen van aannemers |
| punten-lijst-overzicht | De lijst op een gsm | .../punten-lijst-overzicht/3-gsm.png | ProjectsIssues/Index (gsmbreedte 390) | opnieuw nemen: topbar, secties, zoekregel, statusknoppen en enkele rijen; daarnaast de zoekmodus en het filterblad (hoofdniveau en tweede niveau) | namen van aannemers |

### F. BCO-website per project (22/12/2026, nog niet in de browser getest)
- `projecten/project-bco-website` stap 1: `/img/help/projecten/project-bco-website/1-scherm.png`: scherm Projecten › Bewerken › SEO & website › BCO-website (Projecten/BcoWebsite?projectid=...) met een BCO-project. Uitsnede: de eerste kaarten. Anonimiseren: nee.
