# Features nog uit te werken

Overzicht van wat nog gebouwd moet worden. Nieuwe features krijgen onderaan het volgende nummer.

**Status:** `Idee` → `Uit te werken` → `Klaar om te bouwen` → `In uitvoering` → `Afgewerkt`

| Nr | Feature | Status | Toegevoegd | Details |
|---|---|---|---|---|
| 1 | Werf-app: offline werken op de werf (PWA) | Uit te werken | 01/12/2026 | [Analyse](OFFLINE_ANALYSE.md) |
| 2 | Documentencentrum: facturen via Peppol, goedkeuringsflow, doorsturen naar Octopus | Uit te werken | 01/12/2026 | – |
| 3 | Tijdsregistratie met geofencing: bureel en werven, regie naar facturatie | Uit te werken, **dringend (2027)** | 03/12/2026 | – |

---

## 1. Werf-app: offline werken op de werf

**Doel:** op de baan of op de werf zonder verbinding punten bekijken, toevoegen, inspreken en wijzigen. Alles wordt verzonden zodra er weer verbinding is. iPhone en Android.

**Gekozen richting:** optie 1, een mobile-first webapp (PWA) binnen CPM. Zo gebouwd dat ze later in een app-schil (Capacitor) kan: schermen praten enkel via een API, en opslag, camera, verzenden en aanmelden zitten apart in de code.

**Bestaat al:** installeerbare PWA (`manifest.json`, `sw.js`), mobiele puntenschermen, spraak en rondgang (verwerking op de server).

**Nog uit te werken**

- [ ] Proef van 2 dagen op de gebruikte toestellen: blijven foto's en een lange opname lokaal bewaard?
- [ ] Fase 1 (8-12 mandagen): nieuw punt, foto's, spraakopname, wachtrij en synchroniseren zonder dubbele punten
- [ ] Fase 2 (6-10 mandagen): project vooraf ophalen: punten, details, plannen, pin op plan, contacten
- [ ] Fase 3 (6-10 mandagen): bestaande punten wijzigen en status aanpassen, met conflictmelding
- [ ] Evaluatie: volstaat de PWA, of toch de app-schil?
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

**Nog uit te werken**

- [ ] Juridisch nakijken: wie valt onder de plicht, wat moet geregistreerd worden, privacy
- [ ] Fase A (8-12 mandagen): registratie begin, einde en pauze, manueel en met één tik bij openen van de app (voorstel van de dichtstbijzijnde locatie); dag- en weekoverzicht, correcties met historiek, export
- [ ] Locaties beheren: bureel en werven met adres, coördinaten en straal
- [ ] Fase B (4-7 mandagen): voorstel regie-uren uit de registratie, verplaatsing en km, goedkeuren, naar facturatie; geen dubbels met Outlook en timer
- [ ] Fase C (12-20 mandagen, inclusief app-schil): automatische geofencing met meldingen, offline wachtrij, testen op iPhone en Android
- [ ] Help-artikels en informatie voor medewerkers

**Open vragen**

- Voor wie: enkel projectleiders, of alle medewerkers? Ook arbeiders of onderaannemers?
- Wat gebeurt nu voor tijdsregistratie en lonen (sociaal secretariaat, ander pakket)? Moet CPM daarheen exporteren?
- Toestel van de zaak of privé?
- Telt verplaatsing als werktijd, en wat rekenen jullie in regie aan?
- Afronding bij regie (per kwartier, minimum per bezoek)?
- Wie keurt uren goed, en ziet een leidinggevende waar iemand is?
- Is Checkinatwork op jullie werven van toepassing?
