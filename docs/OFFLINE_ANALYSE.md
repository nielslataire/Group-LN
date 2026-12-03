# CPMCore offline gebruiken: analyse

1 december 2026. Gebaseerd op de huidige code. Er is niets aan de applicatie gewijzigd.
Alle mandagen zijn ruwe schattingen (bouwen en testen op echte toestellen), geen offerte.

> **Beslist op 03/12/2026:** optie 2 (app-schil met Capacitor), omdat automatische geofencing voor tijdsregistratie ze nodig heeft. De actuele volgorde staat in [FEATURES.md](FEATURES.md).

## 1. Antwoord in het kort

- **Offline werken op de werf kan**, zonder CPM te herschrijven.
- **Heel CPM offline maken is niet zinvol.** Bouw offline enkel voor wat je op de werf doet.
- **Aanbevolen:** een aparte "Werfmodus" binnen de bestaande webapp (PWA), in fases. Eerst nieuwe punten met foto's, dan plannen en puntenlijst raadplegen, daarna wijzigen en status aanpassen.
- **Omvang:** ongeveer 20 tot 32 mandagen voor fase 1 tot 3. Fase 1 alleen: 8 tot 12.

## 2. Waar staat CPM vandaag

| Onderdeel | Toestand | Gevolg voor offline |
|---|---|---|
| PWA (`manifest.json`, `sw.js`, `pwa.js`) | Bestaat al, app is installeerbaar | Goede basis |
| Service worker | Bewaart bewust enkel css/js/iconen, nooit ingelogde pagina's of data. Offline zie je `offline.html` | Moet uitgebreid worden |
| Pagina's | Server-side Razor: 602 views, 122 controllerbestanden, 574 POST-acties | Alles offline betekent die logica een tweede keer bouwen |
| Punten opslaan | `fetch` met formulierdata naar `CreateV2` / `EditV2`, antwoord in JSON | Goed in een wachtrij te zetten |
| Bij mislukt opslaan | Melding "Opslaan mislukt. Controleer je verbinding.", niets wordt lokaal bewaard | Herladen of sluiten = invoer en foto's kwijt |
| Aanmelden | Cookie, 14 dagen glijdend, maximaal 30 dagen; Microsoft/Google | Offline verder werken kan; eerste aanmelding en synchroniseren vragen een geldige sessie |
| Foto's | Publieke URL onder `/pictures/` op de opslagdienst | Vast adres, dus te bewaren; ander domein, dus CORS of een doorgeefroute nodig |
| Plannen | Via CPM zelf (`PlanContent`) | Eenvoudig offline te bewaren |
| Spraak en rondgang | Verwerking op de server via externe AI | Offline opnemen kan, verwerken pas met verbinding |

### Wat nu in de weg zit voor synchroniseren

1. **Dubbele punten.** `CreateV2` herkent een herhaalde verzending niet. Valt de verbinding weg nadat de server bewaarde, dan maakt een nieuwe poging een tweede punt.
2. **Stil overschrijven.** `Update` kijkt niet of iemand anders intussen wijzigde. Een offline wijziging van gisteren zou die van vandaag overschrijven.
3. **Status terugzetten.** `ChangeStatus` controleert de vorige status niet. Een late synchronisatie kan een afgesloten punt weer openzetten.
4. **Puntnummer.** `PuntNr` is "hoogste + 1" bij het opslaan. Offline heeft een punt dus nog geen nummer. In migratie 079 zag ik geen unieke index, dus twee gelijktijdige verzendingen kunnen hetzelfde nummer krijgen.
5. **Datum.** `CreatedDate` is het moment van opslaan op de server, niet het moment van vaststellen op de werf.
6. **Verwijderen** wist de rij volledig. Een toestel ziet dat enkel door de lijst opnieuw op te halen.
7. **Beveiligingstoken en sessie.** Voor het synchroniseren is een vers antiforgery-token nodig. Een verlopen sessie geeft nu een doorverwijzing naar de aanmeldpagina in plaats van een duidelijke fout.

## 3. De mogelijkheden

| | Optie | Wat je offline kunt | Mandagen | Oordeel |
|---|---|---|---|---|
| A | Geen software: 4G-router of tweede operator op de werf, vooraf de punten-PDF afdrukken, foto's met de camera-app en later via Galerij toevoegen | Beperkt, handmatig | 0 | Nu al bruikbaar |
| B | Vangnet: mislukte opslag lokaal bewaren en opnieuw versturen | Een punt niet verliezen, zolang de pagina al open stond | 3 tot 5 | Goede eerste stap |
| C | **Werfmodus in de PWA, enkel invoeren** | Nieuwe punten, foto's, spraakopnames | 8 tot 12 | **Fase 1** |
| D | C + werfpakket per project | Ook punten, plannen, eenheden en aannemers bekijken, pin op plan zetten | +6 tot 10 | **Fase 2** |
| E | D + wijzigen en status | Ook bestaande punten bijwerken, met conflictmelding | +6 tot 10 | Fase 3, na ervaring |
| F | Aparte app (.NET MAUI of Blazor Hybrid) met lokale SQLite | Zoals E, betrouwbaardere opslag en synchronisatie op de achtergrond | 40 tot 70 | Pas als de PWA tekortschiet |
| G | Databasesynchronisatie (Dotmim.Sync, PowerSync) | Tabellen lokaal | Hoog, onzeker | Niet aanbevolen |
| H | Heel CPM offline (herbouw als Blazor WebAssembly of SPA, of een lokale kopie per laptop) | Alles | Meer dan een jaar | Niet doen |

**Waarom niet G:** synchronisatie op tabelniveau omzeilt de regels en rechten in `ServiceCore` (nummering, historiek, status, wie wat mag zien), vraagt een client met lokale database (dus F of H) en bij Dotmim.Sync ook ingrepen op de database bij SmarterASP. PowerSync vraagt een extra dienst om te hosten of te betalen.

**Waarom niet H:** facturatie, budget en nummering horen op één plaats te gebeuren. Offline versies geven conflicten die je niet automatisch kunt oplossen, en op de werf heb je die schermen niet nodig.

### Wanneer toch een aparte app (F)

- Foto's moeten vanzelf verzonden worden terwijl de gsm in je zak zit.
- Je neemt lange rondgangen op met vergrendeld scherm.
- In de praktijk verdwijnt er lokaal bewaarde data.

Extra kosten naast de bouw: een eigen API, aanmelden met tokens, verspreiding naar toestellen (bij Apple een ontwikkelaarsaccount) en twee dingen om te onderhouden. De synchronisatielogica op de server uit fase 1 tot 3 blijft herbruikbaar.

### Richting mobile-first app (iPhone en Android)

"Mobile-first" kan drie dingen betekenen. Het verschil zit vooral in verspreiding en betrouwbaarheid, minder in hoe het eruitziet.

| Route | Wat het is | Mandagen tot en met wijzigen en status | Sterk | Zwak |
|---|---|---|---|---|
| 1. Werf-app als PWA | Eigen mobiel ontworpen webapp binnen CPM, op het beginscherm | 20 tot 32 | Eén codebasis, geen app stores, updates meteen | iPhone: niet verzenden op de achtergrond, opslag minder zeker |
| 2. Dezelfde webapp in een app-schil (Capacitor) | Route 1, verpakt als echte app | 25 tot 42 | Opslag in de app zelf, toegang tot toestelfuncties, hergebruikt de schermen van route 1 | Aanmelden met tokens, app stores, achtergrondverzending vraagt extra werk en testen |
| 3. Native app (.NET MAUI, eventueel Blazor Hybrid) | Aparte app in C# | 40 tot 70 | Meeste controle, past bij .NET-kennis | Alle schermen opnieuw, tweede codebasis |

**Advies:** start met route 1, maar bouw ze zo dat route 2 later kan zonder herschrijven:

- De Werf-app is een zelfstandige webapp die enkel via de JSON-API met CPM praat, zonder Razor-inhoud in de schermen.
- Opslag, camera, microfoon en verzenden zitten elk achter een eigen laagje in de code, zodat je ze later kunt vervangen.
- Aanmelden zit los van de schermen, zodat tokens later de cookie kunnen vervangen.

Kies meteen route 2 of 3 als nu al vaststaat dat foto's verzonden moeten worden met de app gesloten, of dat de app in de stores moet staan. Voor iOS is dan een Apple-ontwikkelaarsaccount (jaarlijkse bijdrage) nodig en een Mac of bouwdienst.

## 4. Welke onderdelen komen in aanmerking

| Onderdeel | Nut op de werf | Moeilijkheid | Advies |
|---|---|---|---|
| Punten toevoegen met foto's | Zeer hoog | Laag tot middel | Fase 1 |
| Spraakbericht en rondgang opnemen | Hoog | Middel (lange opnames testen) | Fase 1, verwerking later |
| Plannen bekijken, pin zetten | Hoog | Middel (grote bestanden) | Fase 2 |
| Puntenlijst en details | Hoog | Laag, enkel lezen | Fase 2 |
| Contactgegevens aannemers en klanten | Middel | Laag | Meenemen in fase 2 |
| Punt wijzigen, status, opmerking | Middel | Middel tot hoog (conflicten) | Fase 3 |
| Werfverslagen | Middel | Hoog (11 POST-acties) | Later bekijken |
| Planning en voortgang raadplegen | Middel | Laag, enkel lezen | Later toevoegen |
| Timer in Mijn taken | Te bepalen | Middel | Enkel als je het mist |
| Facturatie, budget, verkoop, beheer | Laag | Zeer hoog | Online houden |

## 5. Voorgestelde opbouw

**Een aparte pagina, niet de bestaande pagina's cachen.** De huidige schermen bevatten servergegenereerde inhoud en een beveiligingstoken die verouderen. De Werfmodus is één pagina die zonder server opstart en haar gegevens uit de opslag van de browser (IndexedDB) leest. De gl-v2-stijl en delen van de camera- en markeercode zijn herbruikbaar; die code hangt nu wel aan de huidige puntenpagina en moet losgemaakt worden.

```
Gsm                                             Server
Werfmodus ──> lokale opslag
                ├─ werfpakket  <──── ophalen ── project: punten, eenheden, plannen, aannemers
                └─ wachtrij    ──── versturen ─> API ──> bestaande ConstructionIssueService
```

**Server**

- Migratie (eerstvolgende vrije nummer, 177 is al in gebruik; enkel toevoegen): unieke `ClientGuid` op punt en foto, `CapturedDate` op punt, in fase 3 een `RowVersion`.
- Kleine JSON-API: werfpakket ophalen, punt versturen, foto per stuk versturen, wijziging versturen, vers token. Een tweede keer versturen van dezelfde `ClientGuid` geeft het bestaande punt terug.
- Duidelijke foutcode bij een verlopen sessie, zodat de wachtrij blijft staan tot je opnieuw aanmeldt.

**Toestel**

- Versturen bij openen van de app, bij herstel van verbinding, om de zoveel tijd en met een knop. De verbinding testen met een echte aanroep: "wel signaal, geen data" herkent de browser niet.
- Altijd zichtbaar: "3 punten nog niet verzonden" en wanneer het werfpakket opgehaald is.
- Foto's op het toestel verkleinen voor ze in de wachtrij gaan.
- Iets pas lokaal wissen nadat de server het bevestigd heeft.

**Conflictregels**

| Actie | Regel |
|---|---|
| Nieuw punt, foto, opmerking | Wordt altijd toegevoegd, geen conflict |
| Status | Enkel toepassen als de status op de server nog dezelfde is als bij het ophalen, anders vragen |
| Velden wijzigen | Versie vergelijken; bij verschil beide tonen en laten kiezen |
| Verwijderen, doorsturen naar aannemer | Enkel online |

## 6. Beperkingen en risico's

- **iPhone verstuurt niet op de achtergrond.** Safari ondersteunt Background Sync niet ([caniuse](https://caniuse.com/background-sync)). De app moet open staan. Op Android kan het wel.
- **Lokale opslag is niet gegarandeerd.** Voor webapps op het beginscherm melden meeste bronnen dat de wisregel van 7 dagen niet geldt, maar ze spreken elkaar tegen over opslaglimieten en wissen ([voorbeeld](https://www.emberblocks.com/blog/offline-web-apps-for-field-teams), [voorbeeld](https://tappwa.com/blog/ios-pwa-limitations-2026)). Ik vond geen officiële Apple-bron. Dus: installeren verplichten, blijvende opslag aanvragen, snel versturen, en dit in fase 1 op jullie toestellen testen.
- **Gegevens op de gsm.** Het werfpakket bevat persoonsgegevens en blijft leesbaar zonder verbinding. Enkel interne gebruikers, enkel gekozen projecten, geen financiële cijfers, wissen bij afmelden, toestelvergrendeling verplicht. Een gedeactiveerde gebruiker verliest offline gegevens pas bij het volgende contact met de server.
- **Vergeten voorbereiden.** Een project dat niet opgehaald is, is offline niet beschikbaar. Haal recent geopende projecten automatisch op.
- **Onderhoud.** Een nieuw veld bij Punten moet voortaan ook in de Werfmodus en de API.
- **Updates.** Een toestel kan met een oudere versie nog items in de wachtrij hebben; de API moet die blijven aanvaarden.

## 7. Aanbevolen volgorde

| Stap | Inhoud | Klaar als |
|---|---|---|
| 0 | Proef van 2 dagen op de gebruikte toestellen: foto's en een opname van 10 minuten lokaal bewaren, app sluiten, dagen later openen | Alles staat er nog |
| 1 | Werfmodus: nieuw punt, foto's, spraakopname, wachtrij, idempotente API | Een punt gemaakt in vliegtuigstand verschijnt één keer in CPM |
| 2 | Werfpakket: lijst, details, plannen, contacten | Een hele rondgang kan zonder verbinding |
| 3 | Wijzigen en status met conflictregels | Twee toestellen op hetzelfde punt verliezen niets |
| 4 | Evaluatie: volstaat de PWA? | Beslissing over F |

Stap 1 vervangt optie B. Kies B apart enkel als de Werfmodus nog maanden moet wachten.

## 8. Nog te beslissen

1. Beslist: iPhone en Android. Ook laptops of tablets?
2. Wat moet echt zonder verbinding: enkel vastleggen, of ook wijzigen en afsluiten?
3. Enkel eigen medewerkers, of ook aannemers via het portaal?
4. Hoe lang ben je maximaal zonder verbinding (uren of dagen)?
5. Welke andere schermen mis je op de werf?
