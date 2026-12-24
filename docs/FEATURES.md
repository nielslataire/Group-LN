# Features nog uit te werken

Overzicht van wat nog gebouwd moet worden. Nieuwe features krijgen onderaan het volgende nummer.

**Status:** `Idee` → `Uit te werken` → `Klaar om te bouwen` → `In uitvoering` → `Afgewerkt`

| Nr | Feature | Status | Toegevoegd | Details |
|---|---|---|---|---|
| 1 | Werf-app: offline werken op de werf (app, optie 2) | Uit te werken | 01/12/2026 | [Analyse](OFFLINE_ANALYSE.md) |
| 2 | Documentencentrum: facturen via Peppol, goedkeuringsflow, doorsturen naar Octopus | Uit te werken | 01/12/2026 | – |
| 3 | Tijdsregistratie met geofencing: bureel en werven, regie naar facturatie | Uit te werken, **dringend (2027)** | 03/12/2026 | – |
| 4 | Outlook en Mijn taken: koppeling afwerken | Idee | 09/12/2026 | – |
| 5 | Meetstaten, lastenboeken en vorderingsstaten | Idee | 24/12/2026 | – |
| 6 | Bankkoppeling | Idee | 24/12/2026 | – |
| 7 | Kanban-weergave (bord met kolommen per status) | Idee | 24/12/2026 | – |

## Hier hervatten (stand 03/12/2026)

Er is nog niets gebouwd; enkel analyse en afbakening.

**Eerstvolgende stap:** stap 1 uitwerken (feature 3 fase A, manuele tijdsregistratie in CPM). De drie vragen daarvoor zijn beantwoord, zie "Beslist" bij feature 3.

**Acties voor Niels (los van het bouwen)**

- [ ] Sociaal secretariaat: wie valt onder de registratieplicht, vanaf wanneer, wat registreren, privacy (ook privétoestellen)
- [ ] Apple- en Google-ontwikkelaarsaccount op de firma aanvragen (D-U-N-S-nummer)
- [ ] Mac of bouwdienst voor iOS voorzien
- [ ] Afspraak voor wie geen locatie op een privétoestel wil toestaan

## Gezamenlijke basis en volgorde (features 1 en 3)

**Beslist op 03/12/2026:** beide features komen in één app (optie 2, Capacitor) op iPhone en Android. Automatische geofencing kan niet anders.

| Stap | Inhoud | Mandagen (ruwe schatting) |
|---|---|---|
| 1 | Feature 3 fase A: registratie, eerst als webpagina in CPM | 8-12 |
| 2 | Feature 3 fase B: regie-uren en reistijd naar de facturatielijst | 6-9 |
| 3 | App-basis: Capacitor, aanmelden met tokens, API, verspreiding | 5-10 |
| 4 | Feature 3 fase C: automatische geofencing | 7-10 |
| 5 | Feature 1: offline werken, fase 1 tot 3 | 20-32 |
| | **Totaal** | **46-73** |

**Nu al opstarten (doorlooptijd, na te kijken):** Apple-ontwikkelaarsaccount op de firma (vraagt een D-U-N-S-nummer), Google Play-account op de firma, Mac of bouwdienst voor iOS. Beide stores vragen een verantwoording voor locatie op de achtergrond.

---

## 1. Werf-app: offline werken op de werf

**Doel:** op de baan of op de werf zonder verbinding punten bekijken, toevoegen, inspreken en wijzigen. Alles wordt verzonden zodra er weer verbinding is. iPhone en Android.

**Gekozen richting (03/12/2026):** optie 2, een mobile-first webapp in een app-schil (Capacitor). Schermen praten enkel via een API; opslag, camera, verzenden en aanmelden zitten apart in de code. Eerder was optie 1 (PWA) gekozen; feature 3 maakt de app nodig.

**Bestaat al:** installeerbare PWA (`manifest.json`, `sw.js`), mobiele puntenschermen, spraak en rondgang (verwerking op de server).

**Nog uit te werken**

- [ ] Proef op echte toestellen (iPhone en Android): geofencing bij gesloten app, foto's en lange opname in de app-opslag
- [ ] App-basis (stap 3 hierboven)
- [ ] Fase 1 (8-12 mandagen): nieuw punt, foto's, spraakopname, wachtrij en synchroniseren zonder dubbele punten
- [ ] Fase 2 (6-10 mandagen): project vooraf ophalen: punten, details, plannen, pin op plan, contacten
- [ ] Fase 3 (6-10 mandagen): bestaande punten wijzigen en status aanpassen, met conflictmelding
- [ ] Help-artikels bijwerken

**Open vragen**

- Wat doe je op een werfbezoek, van aankomst tot vertrek?
- Ook laptops of tablets?
- Enkel eigen medewerkers, of ook aannemers?
- Hoe lang ben je maximaal zonder verbinding?

**Los hiervan na te kijken:** `PlanContent` (`ProjectIssuesController.cs`) controleert niet of het gevraagde plan bij het project hoort.

---

## 2. Documentencentrum: Peppol, goedkeuring en Octopus

**Doel:** aankoopfacturen ophalen bij een Peppol access point, intern laten goedkeuren en daarna doorsturen naar Octopus.

**Bestaat al** (nagekeken in de code op 01/12/2026, niet getest)

| Onderdeel | Toestand |
|---|---|
| Overzicht en detail van aankoopfacturen | Aanwezig, nog klassieke layout (niet gl-v2) |
| Aanvoer | Ophalen **uit** Octopus en handmatig opladen |
| Verrijking | Voorstel voor project, contract en boekhouding; controle inhoudingsplicht |
| Statussen | Nieuw, Verrijkt, Vraagt aandacht, Te keuren, Goedgekeurd, Afgekeurd, Geboekt, Betaald, Dubbel, Handmatig |
| Goedkeuren | Status wijzigen, meerdere tegelijk goed- of afkeuren, toewijzen aan een gebruiker. `UpdateStatusAsync` aanvaardt elke statuswijziging, zonder regels over volgorde |
| Ontvangen via Peppol | **Ontbreekt.** `Services/Peppol` bevat enkel verzenden en opzoeken |
| Aankoopfactuur boeken in Octopus | **Niet aangesloten.** `CreateBuySellBookingAsync` bestaat in `OctopusApiClient`, maar ik vond geen aanroep ervan |

**Nog uit te werken**

*Ontvangen via Peppol*

- [ ] Access point kiezen en de ontvangst-API bekijken
- [ ] Facturen en creditnota's ophalen per facturatiebedrijf (automatisch en op knop)
- [ ] UBL en bijlagen bewaren, ontvangst bevestigen
- [ ] Dubbels herkennen, ook tegenover wat nog uit Octopus komt
- [ ] Leverancier koppelen of nieuw aanmaken; bestaande verrijking toepassen
- [ ] Melding bij mislukte ontvangst

*Interne goedkeuringsflow*

- [ ] Stappen en toegelaten statusovergangen vastleggen en afdwingen
- [ ] Wie keurt: per project, leverancier, bedrag of kostensoort; vervanger bij afwezigheid
- [ ] Historiek: wie, wanneer, opmerking
- [ ] Meldingen en herinneringen (e-mail, Mijn taken, dashboard), met aandacht voor de vervaldag
- [ ] Afkeuren en betwisten: wat gebeurt er daarna
- [ ] Rechten per rol en per facturatiebedrijf

*Doorsturen naar Octopus*

- [ ] Goedgekeurde factuur boeken met bijlage (boekjaar, dagboek, rekening, btw-code, analytische gegevens)
- [ ] Leverancier in Octopus aanmaken of koppelen
- [ ] Nooit twee keer boeken; foutmelding en opnieuw proberen
- [ ] Status "Geboekt" en later "Betaald" terugkoppelen
- [ ] Bestaande synchronisatie uit Octopus aanpassen zodat ze geen dubbels maakt

*Schermen*

- [ ] Documentencentrum omzetten naar gl-v2
- [ ] Help-artikels

**Open vragen**

- Welk Peppol access point? Ontvangt Octopus vandaag zelf jullie Peppol-facturen? Dan moet de overstap van ontvangst gepland worden, zodat er niets verloren gaat of dubbel binnenkomt.
- Hoeveel goedkeuringsstappen, en vanaf welk bedrag een tweede goedkeurder?
- Keurt iemand ook op de gsm goed?
- Gaat er automatisch iets naar Octopus na goedkeuring, of drukt de boekhouding op een knop?
- Wat met documenten die niet via Peppol komen (buitenland, particulieren, e-mail)?
- Moet de goedkeuring ook de nacalculatie en het contractbudget bijwerken?

---

## 3. Tijdsregistratie met geofencing

**Doel:** komt een projectleider of medewerker binnen het bereik van een gekende locatie (bureel of werf), dan wordt dat gebruikt voor tijdsregistratie. Voor de verplichte registratie vanaf 2027, een juister urenoverzicht en de facturatie van werven in regie.

**Bestaat al** (nagekeken in de code op 03/12/2026, niet getest)

| Onderdeel | Toestand |
|---|---|
| Regie-uren (`ProjectRegieUur`) | Datum, aantal uren, verplaatsing en km, omschrijving, factuurkoppeling, tarief bij facturatie |
| Uurtarieven | Per project en gebruiker (`ProjectHourlyRate`), en per facturatiebedrijf |
| Outlook | Regie-uur goedkeuren vanuit een afspraak |
| Timer in Mijn taken (`TaakTijd`) | Start en einde per taak |
| Coördinaten van werven of bureel | Niet gevonden op project of facturatiebedrijf |
| Arbeidstijd per dag (begin, einde, pauze) | Niet gevonden |

**Belangrijk voor de techniek:** een webapp (PWA) kan niet op de achtergrond merken dat je een locatie binnenkomt. Automatische geofencing vraagt de app-schil (Capacitor, optie 2 uit feature 1) met toestemming voor locatie op de achtergrond. iOS zou het aantal bewaakte locaties per app beperken tot 20 (tweedehands bron, na te kijken); de app bewaakt dan de dichtstbijzijnde.

**Wettelijk kader (stand volgens zoekresultaten van 03/12/2026, na te kijken bij het sociaal secretariaat)**

- De verplichting is volgens die bronnen **nog geen wet**. Het voorontwerp mikt op 1 januari 2027, met uitstel tot 1 april 2027 voor wie nog geen geschikt systeem heeft.
- Een prikklok of locatiebepaling zou niet verplicht zijn.
- Leidinggevenden, reizend personeel en telewerkers zouden buiten de plicht vallen. Na te gaan wie bij ons daaronder valt.
- Locatiegegevens vallen onder de GDPR: duidelijk doel, werknemers informeren, bewaartermijn, niet meer verzamelen dan nodig. Na te gaan: arbeidsreglement, cao 39 en 81, effectbeoordeling (DPIA).

**Uitgangspunten (voorstel)**

- Geofencing **stelt voor**, de medewerker bevestigt. Niets gaat automatisch naar een factuur.
- Enkel binnenkomen en verlaten van gekende locaties bewaren, geen route of spoor.
- Altijd ook manueel registreren kunnen, en locatie kunnen uitzetten.
- Arbeidstijd (wettelijk) en regie-uren (facturatie) zijn aparte gegevens; het tweede wordt uit het eerste voorgesteld.

**Referenties (nagezocht 09/12/2026, vooral info van de aanbieders zelf, niet getest)**

| App | Wat bruikbaar is |
|---|---|
| Jibble | Automatisch in- en uitklokken bij de zonegrens, straal ± 300 m, vraagt locatie "Altijd" + meldingen, op Android batterijbesparing uit, registraties offline bewaard en later gesynchroniseerd. Beste referentie voor het automatische gedrag |
| EasyHours (BE) | Zone tekenen per werf (voorbeeld 250 m), herinneringen bij aankomst en vertrek, GPS-export |
| Libaro (BE) | Registratie start automatisch bij aankomst op de werf, onderaannemers dienen uren in ter goedkeuring, gekoppeld aan facturatie. Dichtst bij fase B |
| tijdregistratie-systeem.be | Zone (± 150 m) enkel gecontroleerd op het moment van inklokken, geen automatische registratie |
| busybusy, Connecteam | Manueel inklokken met GPS-stempel, resp. route volgen tijdens het werk (niet wat we willen) |
| Done-it (Antwerpen), Bouwsoft | Geofencing niet bevestigd; nog na te kijken |

**Aanpak voor betrouwbare geofencing (app-schil, fase C)**

Mogelijk, maar nooit perfect: het besturingssysteem bepaalt de timing.

- Het OS bewaakt de zones (regio-monitoring), geen eigen GPS-lus. Dat is betrouwbaarder en verbruikt weinig batterij. Vraagt een native plugin.
- Zones minstens 100-150 m, liefst 200-300 m, straal per locatie instelbaar. Meldingen kunnen minuten te laat komen.
- iOS: locatie "Altijd" vereist; max. 20 zones (na te kijken), dus enkel de dichtstbijzijnde bewaken en de lijst verversen. Android ± 100 zones, maar fabrikanten (Samsung, Xiaomi, Huawei) doden apps op de achtergrond.
- Bij openen of tik altijd controleren: ben ik nu in een zone, en klopt dat met de laatste melding? Zo worden gemiste meldingen opgevangen.
- Medewerker bevestigt (al beslist), met een korte drempel van enkele minuten tegen heen-en-weer op de zonegrens.
- Scherm dat uitlegt waarom "Altijd" nodig is, plus controle op de instellingen en melding als locatie uit staat of de app weggeveegd is.
- Gebeurtenissen bewaren met tijdstip en nauwkeurigheid, ook offline.
- Vroeg testen op echte toestellen, met meerdere Android-merken. Verwachting: niveau van Jibble en EasyHours, met af en toe een late of gemiste melding die de manuele correctie opvangt.

**Nog uit te werken**

- [ ] Juridisch nakijken: wie valt onder de plicht, wat moet geregistreerd worden, privacy
- [ ] Fase A (8-12 mandagen): registratie begin, einde en pauze, manueel en met één tik bij openen van de app (voorstel van de dichtstbijzijnde locatie); dag- en weekoverzicht, correcties met historiek, export
- [ ] Locaties beheren: bureel en werven met adres, coördinaten en straal
- [ ] Fase B (6-9 mandagen): voorstel regie-uren uit de registratie, reistijd (rekenregels hierboven) en km, naar de selectielijst waar de opsteller van de factuur controleert; geen dubbels met Outlook en timer
- [ ] Fase C (7-10 mandagen, bovenop de app-basis): automatische geofencing met meldingen, offline wachtrij, testen op iPhone en Android
- [ ] Help-artikels en informatie voor medewerkers
- [ ] Functiepagina's van EasyHours en Libaro lezen en nagaan welke schermen we kunnen overnemen; Done-it nakijken (geofencing, API, prijs)

**Beslist (03/12/2026)**

- Voor **alle medewerkers**; toestellen van de zaak én privé.
- Geofencing werkt **automatisch**; enkel binnenkomen en verlaten bewaren. Manueel registreren kan altijd.
- Geen export naar loonverwerking nu; enkel facturatie van regie-uren bij regieprojecten.
- Facturatie altijd vanuit een **lijst waarin je selecteert** wat gefactureerd wordt. Per coördinatieproject bestaat zo'n selectie al (`DetailCoordinatieV2`, `MakeCoordInvoice`); fase B voedt die lijst.

- Facturatielijst **per project** volstaat (bestaat al).
- **Controle** gebeurt door wie in het project de factuur opmaakt; dat kan iedereen zijn. Geen aparte goedkeuringsstap.
- Regie wordt gerekend **per begonnen kwartier, per bezoek** (twee bezoeken van 20 minuten = 2 x 30 min = 1 uur). De gemeten tijd blijft apart bewaard; afronden gebeurt op de regielijn.
- **Reistijd wordt ook aangerekend.** Nieuw: de instellingen tonen al een berekende reistijd, maar in de coördinatiecontroller vond ik geen aanrekening ervan, enkel van km. Hoort bij fase B.
- **Verplaatsing wordt aangerekend** volgens de regietarieven van het project (km en prijs per km).

**Rekenregels reistijd (beslist 03/12/2026)**

1. Tegen het **uurtarief** van de persoon.
2. Minstens de **berekende reistijd** van het project; was de gemeten tijd langer, dan de gemeten tijd.
3. **Samentellen** met de tijd van het bezoek, daarna afronden per begonnen kwartier.
4. Elk project wordt gerekend **vanaf het bureel** naar de werf, ook bij twee werven na elkaar. Extra tijd bovenop het normale traject wordt erbij geteld.

Voorbeeld, bevestigd op 03/12/2026 (berekende reistijd heen en terug 50 min, 40 min op de werf; km komen daarbovenop): normaal verkeer 40 + 50 = 90 min = 1u30. Gemeten 60 min onderweg: 40 + 60 = 100 min = 1u45.

Aandachtspunt: de werkelijke reistijd is enkel te meten tussen verlaten van het bureel en aankomen op de werf (en terug). Vertrekt iemand van thuis of van een andere werf, dan geldt de berekende tijd, tenzij manueel aangepast.

**Open vragen**

- Zijn "werven in regie" altijd coördinatieprojecten van het type Regie of Gemengd?
- Ziet een leidinggevende waar iemand is?
- Privé-toestellen: wat als iemand geen locatie op de achtergrond toestaat (manueel, toestel van de zaak, vergoeding)?
- Is Checkinatwork op jullie werven van toepassing?

---

## 4. Outlook en Mijn taken: koppeling afwerken

**Doel:** de koppeling tussen Outlook en de module Mijn taken is nog niet helemaal uitgewerkt en afgewerkt. Eerst nagaan wat er ontbreekt, dan afbakenen.

**Bestaat al** (uit het geheugen van 26/10/2026, niet opnieuw nagekeken in de code)

| Onderdeel | Toestand |
|---|---|
| Outlook-agenda in Mijn taken | `GraphCalendarService` leest de agenda, enkel lezen, in Vandaag en Week |
| Graph-rechten | `Calendars.Read` (Application) met admin consent; `ApplicationAccessPolicy` nog **niet** ingesteld |
| Terugschrijven van taakblokken naar Outlook | Niet gebouwd (zou `Calendars.ReadWrite` vragen) |
| Regie-uur goedkeuren vanuit een Outlook-afspraak | Aanwezig (zie feature 3) |
| Mijn taken zelf (Vandaag, Week, Inbox, Overzicht, timer) | Gebouwd 26/10/2026, niet browser-getest, migratie 120 |
| Help-artikels | Aanwezig voor Vandaag, Week, Inbox en Outlook-sync |

**Nog uit te werken**

- [ ] Nagaan wat er concreet ontbreekt of niet werkt (door Niels aan te vullen)
- [ ] Mijn taken en de Outlook-koppeling in de browser testen
- [ ] Beslissen of taken en blokken naar Outlook terugschrijven (en dan `Calendars.ReadWrite`)
- [ ] `ApplicationAccessPolicy` instellen vóór live (zelfde als de mailtoegang)
- [ ] Help-artikels bijwerken

**Open vragen**

- Wat werkt vandaag niet of voelt onaf aan?
- Moet de koppeling in één richting (Outlook naar taken) blijven, of in twee richtingen?
- Moeten Outlook-afspraken taken kunnen worden, en omgekeerd?

---

## 5. Meetstaten, lastenboeken en vorderingsstaten

**Doel:** per project een lastenboek en meetstaat (posten met hoeveelheid en eenheidsprijs) opmaken, en de vordering per post bijhouden om vorderingsstaten en facturatie op te baseren.

**Aanleiding:** Bouwflow heeft dit in zijn Business-pakket (vergelijking van 24/12/2026, enkel op basis van derde-partij-lijsten). Niels plant dit voor later.

**Bestaat al (uit het geheugen, niet nagekeken in de code):** de budgetwizard, betalingsschijven, offertes en wijzigingen en nacalculatie. Die dekken dit niet: ze werken niet met posten, hoeveelheden en vordering per post.

**Nog uit te werken**

- [ ] Afbakenen: lastenboek, meetstaat en vorderingsstaat, en hoe ze zich verhouden tot de budgetwizard, offertes en betalingsschijven
- [ ] Nagaan welke bestaande onderdelen herbruikt kunnen worden
- [ ] Beslissen wat de vorderingsstaat voedt: facturatie, betalingsschijven, nacalculatie

---

## 6. Bankkoppeling

**Doel:** banktransacties automatisch inlezen en koppelen aan facturen (verkoop en aankoop), zodat "Betaald" niet manueel moet.

**Aanleiding:** Bouwflow heeft een bank- en boekhoudkoppeling in het basispakket (vergelijking van 24/12/2026). Niels plant dit voor later.

**Bestaat al (uit het geheugen, niet nagekeken in de code):** koppeling met Octopus en Peppol. Een rechtstreekse bankkoppeling is er niet.

**Nog uit te werken**

- [ ] Nagaan wat Octopus zelf al aan bankkoppeling doet, om dubbel werk te vermijden
- [ ] Kiezen tussen een PSD2-aanbieder, CODA-bestanden of de bankkoppeling van Octopus
- [ ] Afbakenen: enkel inlezen en voorstellen, of ook betalingen starten

---

## 7. Kanban-weergave

**Doel:** een bord met kolommen per status, waarop kaartjes staan die je naar een andere kolom sleept. Een alternatieve weergave naast de lijst, zonder nieuwe functionaliteit.

**Aanleiding:** Bouwflow heeft Kanban-borden (vergelijking van 24/12/2026). De statussen bestaan bij ons al.

**Mogelijke plaatsen (uit het geheugen, niet nagekeken in de code)**

- Verkoop: pijplijn van lead tot akte, waarschijnlijk de meest nuttige plek
- Punten op de werf: Open, In behandeling, Opgelost
- Mijn taken
- Projecten per fase

**Nog uit te werken**

- [ ] Kiezen waar het eerst komt (voorstel: Verkoop)
- [ ] Nagaan of statuswijziging door slepen dezelfde regels volgt als de bestaande statuswijziging
- [ ] Werking op tablet en gsm (slepen met aanraking)
