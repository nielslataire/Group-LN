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
