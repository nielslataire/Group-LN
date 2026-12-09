---
title: De planning lezen en opvolgen
topic: projecten
parent: planning-handleiding
treeOrder: 7
role: Projectleider
device: Desktop · tablet
minutes: 5
updated: 2026-12-04
newsTag: Nieuw
screens: planning-index
related: planning-handleiding, planning-navigeren, basisplanning-vastleggen, planning-bijhouden-tijdens-de-bouw, planning-problemen-oplossen, slechtweerdagen-registreren
synonyms: planning, deadline, oplevering, marge, kritiek pad, basisplanning, afwijking, verlet, weerverlet, voortgang, ongedaan maken, scrollen, zoomen, overzicht, volledig scherm, lijst breder maken
description: de kop, de deadline, het kritieke pad en de basisplanning begrijpen
intro: |
  Bovenaan de planning zie je wanneer de bouw start en eindigt en of dat past binnen de voorziene oplevering. Hier lees je wat elk cijfer betekent.
before: |
  Je hebt leesrecht op de planning.
faq:
  - q: Waar komt de deadline vandaan?
    a: Ze wordt berekend uit de aanvangsdatum en de uitvoeringstermijn van het project, in werkdagen. Feestdagen, bouwverlof en weerverletdagen schuiven ze op. Je past ze aan bij het project.
  - q: Waarom staat er een waarschuwing over een klant?
    a: Heeft een klant een andere uitvoeringstermijn of aanvangsdatum dan het project, dan rekent CPM voor die klant een eigen oplevering uit. Valt het einde van de planning daarna, dan zie je een waarschuwing.
  - q: Wat als het project geen weerstation heeft?
    a: Dan rekent CPM zonder weerverlet en toont ze een waarschuwing, ook bij de voorziene oplevering op de klantkaart. Kies een weerstation in het projectformulier.
  - q: Kan ik de planning zonder weerverlet bekijken?
    a: Ja. Zet de knop **Verlet** uit. Dat is een simulatie. De keuze wordt bewaard voor het hele project, ook voor je collega's. Zet de knop daarna terug aan, dan telt het verlet weer mee.
  - q: Wat is speling?
    a: Het aantal werkdagen dat een taak mag uitlopen zonder dat het einde van de planning opschuift. Je ziet ze in het paneel van de taak. Een taak zonder speling ligt op het kritieke pad.
---
## Bovenaan: de planningen en de acties

Links staan de planningen van het project als schakelaar: **Hoofdplanning**, een planning per bouwdeel, **Globaal** en **Per aannemer**. Een getal in een knop is het aantal eenheden van die planning. Met **Planning** maak je een nieuwe. Rechts staan **Importeren**, **Sjablonen** (met Sjabloon, Projectsjabloon en Als sjabloon) en het tandwiel **Instellen**.

## De kop

Onder de titel staat bij **Geldt voor** voor welke eenheden de planning geldt, bijvoorbeeld "50 eenheden · 18 appartementen · 14 autostaanplaatsen". Met **alle tonen** zie je ze allemaal. Het vinkje **wijzigingen worden meteen bewaard** zegt dat je niets apart hoeft op te slaan. Naam wijzigen of de planning verwijderen doe je via **⋯** naast de titel.

De kerncijfers staan op één lijn:

- **Start** en **Einde** zijn de eerste en de laatste dag van de planning.
- **Duur** is het aantal werkdagen daartussen, met een balk die toont hoever vandaag in de doorlooptijd zit.
- **Deadline oplevering** is de voorziene oplevering van het project, met daarnaast als groen label hoeveel werkdagen marge er nog is, of als rood label hoeveel te laat.
- **Verletdagen** zijn de weerverletdagen binnen de planning. Is er geen weerstation gekozen, dan staat het vak in goud met **kiezen**: de werkdagen en de deadline rekenen dan zonder weerverlet.
- **Basisplanning** toont de datum waarop je ze vastlegde en hoeveel het einde intussen verschoof.

## Vraagt actie

Volgens de planning is het vandaag later dan wat in CPM staat? Dan verschijnt boven de planning een gouden kader. Daarin staat hoeveel taken voorbij hun einddatum zijn zonder afgevinkt te zijn, en hoeveel schijven volgens de planning bereikt zijn maar nog niet gemarkeerd.

- **Afvinken tot vandaag…** opent een lijst van die taken. Je kiest eerst wat klopt: enkel de aangevinkte taken gaan op 100 %.
- **Markeren…** opent een lijst van de bereikte schijven. Je kiest welke je markeert; ze zijn daarna factureerbaar.

## Wat de kleuren zeggen

Een taak die voorbij haar einddatum is en niet is afgevinkt heeft een gouden gestippeld rondje en een gouden einddatum, en in de grafiek een gouden gearceerde balk. Een taak die vandaag loopt heeft een groen kader in de lijst en een donkergroene balk. Een schijf staat als genummerd muntje aan het einde van de balk, en in goud zodra ze verschuldigd is. Een ingeklapte fase toont in goud hoeveel taken erin niet zijn afgevinkt.

Bij het eerste openen van een planning zijn de fases ingeklapt, behalve wat nu loopt. De tijdlijn opent op vandaag.

## Lijst en grafiek

De lijst staat links en de grafiek rechts, rij voor rij gelijk. De kolomkoppen en de datumbalk blijven staan als je scrolt. Hoe je zoomt, de lijst verbreedt of volledig scherm gebruikt, staat in "Door een grote planning navigeren".

Een gouden rand en het woordje **verschoven** tonen wat net is opgeschoven door je laatste wijziging. De gouden lijn is vandaag, de rode streeplijn de deadline van het project.

## Verlet

De knop **Verlet** is aan als weerverletdagen als niet-werkdag meetellen. Zet je haar uit, dan rekent CPM zonder verlet en schuift het einde vooruit. Zo zie je hoeveel een slechte winter kost. Het is een simulatie, geen definitieve keuze. Zet de knop daarna weer aan.

## Het kritieke pad

Zet **Kritiek pad** aan. De taken zonder speling worden rood gearceerd en krijgen een **K**. Schuift zo een taak op, dan schuift het einde van de planning mee. Bij een fase staat de **K** als minstens een van haar taken kritiek is. Bij een taak zie je in haar paneel hoeveel werkdagen speling ze heeft. Een afgeronde taak is nooit kritiek.

## Exporteren naar Excel

Klik op de knop **Exporteren** (het icoon met het pijltje, naast **Sjablonen**) en kies **Naar Excel**. Je krijgt een Excel-bestand (A3 liggend) met de fases en taken van de planning die je bekijkt: WBS, naam, duur, start, einde, voorgangers, uitvoerder, voortgang, speling en of de taak kritiek is, met bovenaan de kop van de planning. De knop zie je als de planning taken heeft.

## Exporteren naar MS Project

Klik op de knop **Exporteren** en kies **Naar MS Project**. Je krijgt een XML-bestand dat MS Project rechtstreeks opent: kies in MS Project **Bestand › Openen** en dan het bestand. Wil je een .mpp, kies dan **Bestand › Opslaan als** en het type **Project (*.mpp)**. CPM kan zelf geen .mpp maken; dat formaat is niet openbaar.

Mee gaan: de fases en taken met duur, voorgangers (soort en wachttijd), voortgang, beperkingen, deadlines, notities, de basisplanning en de uitvoerder (als resource). De kalender bevat de weekends, feestdagen, het bouwverlof en de verletdagen als die meetellen, zodat MS Project dezelfde datums uitrekent. Een taak zonder voorganger in deze planning krijgt "Niet eerder beginnen dan" op haar startdatum, zodat ze op haar plaats blijft. Een voorganger in een andere planning gaat niet mee.

## Een wijziging ongedaan maken

Na elke wijziging toont de melding linksonder wat er verschoven is, bijvoorbeeld "7 andere taken verschoven, einde +4 werkdagen". Klik op **Ongedaan maken** om terug te gaan. Daarna kun je **Opnieuw** kiezen. De melding verdwijnt na enkele seconden. Daarna draai je de laatste wijziging nog terug met **Ctrl+Z**.

## Terug naar een vorige versie

Vóór elke wijziging bewaart CPM hoe de planning eruitzag. Klik op **⋯** naast de titel van de planning en kies **Vorige versies** (op de gsm: **Meer › Vorige versies**). Bovenaan staat **Nu**, de huidige planning. Daaronder de versies per dag, met wie daarna wijzigde, het aantal taken, het einde en het verschil met nu (bijvoorbeeld "7 weken vroeger · 1 taak minder"). Klik op **Terugzetten**: op de computer bevestig je in de rij zelf, op de gsm in een blad. Daarna verschijnt een melding met **Ongedaan maken**. Met **Oudere versies laden** zie je de rest.

- Wijzigingen van dezelfde persoon binnen een half uur vormen één versie. Importeren, een sjabloon toepassen, verwijderen en de basis vastleggen maken altijd een nieuwe versie.
- Terugzetten geldt voor alle plannings van het project: de tabbladen zelf (naam, startdatum en woningen) en hun fases, taken, voorgangers, uitvoerders en voortgang. Een planning die intussen verwijderd is, komt volledig terug. Een planning die pas later gemaakt is, verdwijnt. De hoofdplanning blijft altijd.
- Koppelingen met betalingsschijven gaan niet mee terug; kijk die na als je een verwijderde planning terugzet.
- Ook terugzetten maakt eerst een versie. Je kunt het dus zelf weer terugdraaien, of meteen met **Ongedaan maken**.
- Per project blijven de laatste 150 versies bewaard.
- Mag je een planning verwijderen, dan kan je ook een versie verwijderen met het vuilbakje naast **Terugzetten**. CPM vraagt eerst om bevestiging. De planning zelf verandert daar niet door.

Boven de planning staan korte meldingen met een knop. **Invullen** brengt je naar de verlofdagen of naar het project. **Tonen** klapt de aandachtspunten open.

## De basisplanning

Klik op **Basis vastleggen** om de huidige planning als basis te bewaren. Zet daarna **Basisplanning** aan om de afwijkingen te zien. Lees "Een basisplanning vastleggen en afwijkingen volgen".

## Aandachtspunten

Bovenaan de planning staat één regel met het aantal aandachtspunten, bijvoorbeeld een einde na de deadline of een taak zonder voorganger. Klik op **Tonen** om ze te lezen. Klik daarna op **Toon taak** om naar de rij te gaan.

Blijft er minder dan 10 werkdagen marge over, dan staat dat ook bij de aandachtspunten. Lees "Waarschuwingen over de opleverdeadline" voor de meldingen op je dashboard en per e-mail.
