# Punten snel ingeven op plan (werf, iPhone en iPad)

Opgemaakt 09/12/2026 na een grilling-sessie met Niels. Bouwt voort op [PUNTEN_VOORTGANG.md](PUNTEN_VOORTGANG.md) en [../OFFLINE_ANALYSE.md](../OFFLINE_ANALYSE.md). Issues: zie parent-issue in `nielslataire/Group-LN`.

## Doel
Punten op de werf sneller ingeven op een plan, op gsm en tablet, later ook offline. Nu: tik op het plan opent het volledige zijpaneel, zoomen kan enkel met +/-, pins zijn 18 px, pin verplaatsen kan enkel via Bewerken, mislukt opslaan = invoer kwijt.

## Beslissingen
| # | Beslissing |
|---|---|
| Q1 | Pin eerst, details daarna. Tik zet de pin en opent een kleine bottom sheet. Zijpaneel blijft voor "Meer" en bewerken. Geldt ook op desktop. |
| Q2 | Titel blijft **verplicht**. |
| Q3 | Nieuw punt neemt de laatst gebruikte aannemer en het laatst gebruikte lot over (zichtbare chip om te wissen). |
| Q4 | Enkel interne medewerkers. Aannemersportaal buiten scope. |
| Q5 | Sheet schrijft vanaf dag één naar een lokale wachtrij-interface (voorlopig synchroon), met adapters voor opslag, camera, verzenden. |
| Q6/Q26 | Testtoestellen: iPhone en iPad. Android enkel als PWA in Chrome, geen eigen testronde. |
| Q7 | Titel snel: chips met eerdere titels van het project, dicteren via iOS-toetsenbord, eigen spraakknop enkel online (offline verborgen), of intikken. |
| Q8 | Reeksmodus is standaard: opslaan zet de sheet klaar voor het volgende punt, plan/zoom/lot/aannemer blijven. "Klaar" sluit. Geen aparte "Opslaan & volgende". |
| Q9 | Pin sleepbaar met loupe zolang de sheet open is. Bestaande pins versleep je met lang indrukken. |
| Q10 | Offline v1: vastleggen (punt, foto, opmerking) + plan/lijst bekijken via werfpakket. Wijzigen en status blijven online. Verwijderen en doorsturen altijd online. |
| Q11 | Max 1 werkdag offline, 1 tot 3 projecten per toestel, recent geopende projecten automatisch ophalen, zichtbare teller "N punten nog niet verzonden". |
| Q12 | Offline label "Nieuw 1, 2, 3", na sync het echte P-nummer ("Nieuw 2 is nu P-087"). |
| Q13/19/24 | Geen Mac, geen betaald Apple-account in deze fase. Eerst PWA op het beginscherm + proef van 2 dagen. Capacitor/Apple-account/cloudbuild pas als de proef faalt of geofencing (FEATURES.md, feature 3) het afdwingt. Adapters houden die stap klein. |
| Q14 | Plannen als PDF bewaren en tonen met pdf.js met resolutiegrens (bv. 4096 px), meten met het zwaarste plan in fase A. Pas bij falen: op het toestel vooraf renderen. |
| Q15/20/21/25 | Pin blijft op zijn planversie, banner "nieuwere versie beschikbaar". Overzetten enkel online, enkel niet-afgesloten punten: (a) 2 of 3 herkenningspunten, of (b) "1 op 1 overnemen" als paginamaten gelijk zijn (ca. 0,5%). Altijd voorbeeld met overlay-schuifregelaar; Niels bevestigt. Oude pin blijft in de historiek. |
| Q16 | Foto's op het toestel verkleinen (max 2048 px, JPEG ~80%). Punt wordt eerst bevestigd, foto's volgen apart met herhaling en status per foto. Markeren blijft. |
| Q17 | Pin-kaart onderaan: foto, opmerking (ook offline), verplaatsen, status (online), openen. Filters: status, aannemer, "alleen mijn concepten". Clusteren pas bij > 150 pins per pagina. |
| Q18/22 | Vergrendelen na 5 min achtergrond, Face ID met toestelcode als terugval. Lokale gegevens wissen enkel bij bewuste afmelding (pas na verzenden) of uitschakelen door de beheerder, nooit bij een verlopen sessie. Geen cijfers in het werfpakket. "Niet verwerkt"-lijst voor items zonder bestaand punt. |
| Q23 | Pins 28 px gsm / 36 px iPad met raakzone 44 px. Op gsm vult het plan het scherm, plannenlijst in een bottom sheet. |

## Ontwerp punt 70 (10/12/2026)
Bron: `design-handoff/Menu en toast design updates - CRM Punten op plan.html` (70a overzicht, 70b/c computer, 70d nieuw punt, 70e iPad, 70f gsm). Het ontwerp gaat voor op de beslissingen hierboven waar ze verschillen.

Keuzes van Niels bij het ontwerp:
1. Kamer/zone: knopjes met de laatst gebruikte zones. Automatisch herkennen uit de PDF pas later proberen.
2. Laatst gebruikte aannemer staat vooraf aangeduid, een tik zet hem op "Later".
3. Twee knoppen "Nog één" en "Bewaren" (vervangt de standaard reeksmodus van Q8).

Ontbreekt in het ontwerp, door Claude zelf in dezelfde stijl: Foto en Opmerking op de pin-kaart, eerder gebruikte titels als knopjes onder het titelveld, verplaatsen met vergrootglas, project zonder plannen, gekozen foto's in het formulier, iPad rechtop.
Later een ontwerp van Niels nodig: pins overzetten naar een nieuwe planversie, en de offline toestanden. Bij twijfel vragen.

Volgorde: (1) nieuwe indeling (#25), (2) nieuw punt (#19), (3) pin-kaart (#20), (4) versiebanner samen met overzetten (#24).

**Stand 10/12:** stap 1 gebouwd op branch `punten-plan-70`; gebuild en in headless Edge met nagebootste gegevens bekeken (computer en gsm-breedte), niet in de echte app of op een toestel getest. De pin-kaart is nog de eenvoudige versie rechtsboven.

**Stap 2 gebouwd (10/12, #19):** snel formulier `_PuntSnelV2.cshtml` + `gl-v2-punt-snel.js/.css` (kaart / zijpaneel / blad), versleepbare nieuwe pin met vergrootglas, titelknopjes, laatst gebruikte aannemer, "Nog één", foto's verkleind tot 2048 px, versturen via `adapters` (later de offline wachtrij). Gebuild; opslaan en "Nog één" getest in headless Edge met nagebootste server, niet in de echte app of op een toestel. Afwijking van het ontwerp: op een plan van een eenheid ligt de eenheid vast (de server weigert een andere eenheid). Het oude zijpaneel blijft voor bewerken en voor een project zonder plan. Markeren op foto's zit niet in het snelle formulier.

**Stap 3 gebouwd (10/12, #20):** pin-kaart `gl-v2-punt-kaart.js/.css` (naast de pin / rechts / blad) met Foto, Opmerking (altijd intern), Status… (zelfde overgangen als de detailpagina, reden bij Afgewezen en In de wacht), verplaatsen met bevestiging, vorig/volgend, Openen. Serveracties `StatusV2`, `RemarkV2`, `AddMediaV2`. Filters zaten al in stap 1; clusteren van pins uitgesteld. Gebuild en in headless Edge met nagebootste server getest, niet in de echte app of op een toestel.

**Stap 4 gebouwd (10/12, #24, ontwerp 70g-j):** versiebanner (goud op een oude versie, blauw op de nieuwste met punten achter), elk plan staat één keer in de lijst en opent op de versie met de punten, venster `gl-v2-punt-overzetten.js/.css` (1 op 1 of 2-3 herkenningspunten, voorbeeld met schuiflijn/doorzicht, Ongedaan maken). Serveracties `TransferPinsV2` / `UndoTransferV2`; geen migratie, de oude plaats staat in de historiek (nieuwe actie `PlanTransferred` = 10). Per pagina van het plan. Op de iPad tik je het herkenningspunt en sleep je het bij met de loep (de loep verschijnt niet al bij de eerste aanraking). Getest in headless Edge met nagebootste server, niet in de echte app of op een toestel.

## Fasen
| Fase | Inhoud | Online/offline | Schatting |
|---|---|---|---|
| A | Viewer: pinch/slepen/dubbeltik, grotere pins en raakzones, resolutiegrens, pin verslepen, gsm-indeling | online | 3-4 d |
| B | Bottom sheet, reeksmodus, laatst gebruikte aannemer/lot, titelchips, dicteerhint, spraak online | online | 3-4 d |
| C | Pin-kaart met snelle acties, filters | online | 2-3 d |
| D0 | Proef van 2 dagen PWA-opslag op iPhone/iPad (mens) | offline | 2 d |
| D | Lokale wachtrij, `ClientGuid`, `CapturedDate`, idempotente API, label "Nieuw n", foto-upload apart, teller, Face ID/vergrendeling | offline | 5-8 d |
| E | Werfpakket (plannen + punten + contacten), "Niet verwerkt", afmelden/wissen | offline | 6-10 d |
| P | Planversies: banner + overzetten (herkenningspunten of 1 op 1, overlay) | online | 4-6 d |

Schattingen zijn ruw. D en E vallen samen met OFFLINE fase 1 en 2 uit FEATURES.md.

## Uitvoeringsdefaults
1. Migratie (eerstvolgend vrij nummer, enkel toevoegen, hand-gedraaid, idempotent): `ClientGuid` (uniek) op punt en foto, `CapturedDate` op punt, planversie-overzetting.
2. Dezelfde `ClientGuid` bij versturen geeft het bestaande punt terug.
3. Per fase een testlijst op toestel (iPhone, iPad, zwaar plan).
4. Branch per fase. Bestaand zijpaneel en legacy pagina's blijven werken.

## Open voor later
Wijzigen en status offline met conflictregels (OFFLINE fase 3), verslagen offline, Capacitor/geofencing.

---

## START HIER: overdracht naar een andere pc (09/12/2026)

**Branch:** `fix-inhoudingsplicht-naam` op origin bevat alles (planning, promobadge, aktefacturen, Punten werf fase A). `punten-werf-a` is erin samengevoegd. Niets staat in `master`: eerst de migraties draaien, dan pas samenvoegen (een deploy met code die nog niet bestaande kolommen verwacht, breekt de site).

**Issues** in `nielslataire/Group-LN`: parent #17, sub-issues #18 (A), #19 (B), #20 (C), #21 (D0 proef, mens), #22 (D), #23 (E), #24 (P). Blokkeringen: B na A, C na B, D na B en D0, E na D, P na A.

**Stand**
| Fase | Stand |
|---|---|
| A (#18) | **Gebouwd en gebuild, niet getest op toestel.** Zie hieronder. |
| B (#19) | Volgende stap. |
| C, D0, D, E, P | Open. D0 is een taak voor Niels (proef 2 dagen PWA-opslag op iPhone en iPad). |

**Wat fase A bevat** (`gl-v2-punt-planviewer.js/.css`, `gl-v2-projecten-punten-plan.js/.css`, `PlanV2.cshtml`, `ProjectIssuesController.V2.cs`)
- Pinch-zoom met twee vingers (CSS-schaal tijdens het gebaar, één herrender bij loslaten, focuspunt blijft onder de vingers).
- Resolutiegrens op het canvas: `MAX_SIDE = 4096`, `MAX_PIXELS = 12e6` bovenaan de viewer. Bijstellen na meting op het zwaarste plan.
- Pins 28 px (gsm) / 36 px (iPad) met raakzone van 44 px (`pointer: coarse`).
- Pin verslepen met lang indrukken (420 ms), op touch 56 px boven de vinger. Opslaan via `POST Projects/{id}/Issues/MovePinV2/{id}` (enkel x, y, pagina). Afgesloten punten zijn niet verplaatsbaar.
- Gsm (< 768 px): plan vult het scherm, plannenlijst in een bottom sheet (`#pp-list-toggle`).

**Bewust niet gebouwd:** dubbeltik-zoom (botst met tik = pin plaatsen; zou elke plaatsing 250 ms vertragen). Zoomen kan met pinch en knoppen.

**Eerst te doen op de andere pc**
1. `git pull` en `git switch fix-inhoudingsplicht-naam`.
2. Migraties draaien (nog niet gedaan): `_migrations/183_PlanningVersie.sql`, `184_ProjectWebsitePromo.sql`, `185_AkteFacturen_LineType.sql` (bekijk eerst de SELECT in 185).
3. App starten op https en fase A testen op iPad en iPhone: pinch, pin slepen, plannenlijst op smal scherm, zwaar A0-plan.
4. Daarna fase B (#19): bottom sheet, reeksmodus, titelchips, laatst gebruikte aannemer en lot.

**Werkafspraken:** zie PUNTEN_VOORTGANG.md (Dutch UI, gl-v2 klassenprefix, page-CSS laadt vóór shell.css, `[hidden]` guarden, schemawijzigingen als hand-gedraaide idempotente SQL). Build: `dotnet build CPMCore/CPMCore.csproj`, enkel `error CS|RZ` tellen. Claude-memory staat lokaal en gaat niet mee: dit document is de bron.

**Niet gecommit:** `WWWCOPRO/App_Data/app-error.txt` (runtime-log).
