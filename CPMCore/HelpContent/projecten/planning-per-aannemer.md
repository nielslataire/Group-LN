---
title: De planning per aannemer bekijken
topic: projecten
parent: planning-handleiding
treeOrder: 13
role: Projectleider
device: Desktop
minutes: 3
updated: 2026-12-04
newsTag: Nieuw
screens: planning-index
related: planning-importeren-ms-project, planning-per-bouwdeel, planning-opbouwen
synonyms: aannemer, uitvoerder, planning per aannemer, wie werkt wanneer, onderaannemer, afdrukken planning, gantt per aannemer, voorgaande taken, uitvoerder toewijzen, 1 rij per aannemer, gelijktijdig
description: per aannemer zien welke taken hij wanneer moet uitvoeren, over alle plannings heen, en dit afdrukken
intro: |
  Welke taken moet welke aannemer wanneer uitvoeren? **Per aannemer** is dezelfde planning als de bouwplanning, maar gegroepeerd per uitvoerder, uit alle plannings van het project, als Gantt met start en einde.
before: |
  Bij de fases of taken van de planning staat een **Uitvoerder (aannemer)**. Een taak zonder eigen uitvoerder neemt die van haar fase over.
faq:
  - q: Waarom staat een aannemer er niet bij?
    a: Er is geen fase of taak waar hij als uitvoerder bij staat. Kies hem bij de fase of taak, of koppel hem bij het importeren van een MS Project-planning. Je kunt alleen aannemers kiezen die een contract in dit project hebben.
  - q: Wat staat er onder "Geen uitvoerder"?
    a: De taken waarvoor nog geen aannemer is gekozen. Je ziet de eerste acht, de rest staat achter "alles tonen". Dit scherm is ook de snelste plek om uitvoerders toe te wijzen: met **Toewijzen…** kies je meerdere taken tegelijk, met **Kiezen** één taak.
  - q: Kan ik hier iets wijzigen?
    a: Ja, het toewijzen van een uitvoerder. Dat past de bouwplanning aan. De rest van de taak wijzig je in de planning zelf.
  - q: Wat betekent een gestippelde balk met een pijl?
    a: Een voorgaande taak van een andere aannemer. Zo zie je waarom een aannemer moet wachten, bijvoorbeeld op de ruwbouw van iemand anders. Zet **Taken van anderen ervoor** uit als je ze niet wil zien.
  - q: Wat betekenen de chips bij een aannemer?
    a: **contract getekend** (groen), **niet getekend** (goud) of **geen contract** (rood) in dit project.
---
## Per aannemer bekijken

1. Open **Projecten › Planning** en klik bovenaan op **Per aannemer**. Met de knop van een planning, zoals **Hoofdplanning**, keer je terug.
2. Elke aannemer is een groep met zijn aantal taken, periode en contractstand. Daaronder staan zijn taken, met de fase onder de naam. Een taak is klaar (donkergroen), bezig (gouden kader) of gepland (lichtgroen). Taken zonder uitvoerder zijn grijs. Een gouden lijn toont vandaag.
3. Klik op het veld **Aannemers** om te kiezen wie je ziet. Bovenaan staan de aannemers met taken in deze planning, daaronder de andere leveranciers van het project (grijs, 0 taken). Je kan zoeken, **Alles** of **Geen** kiezen en afsluiten met **Tonen**.

   ![De selectielijst van het veld Aannemers](/img/help/projecten/planning-per-aannemer/2-selectielijst.png)
4. Kies de schaal **Dag**, **Week**, **Maand** of **Alles**. Met **Vanaf vandaag** verberg je wat voorbij is.
5. Klik op het printericoon **Afdrukken** om de lijst van de gekozen aannemers af te drukken of als PDF te bewaren.

## Eén rij per aannemer

Kies **1 rij per aannemer** om te zien wie wanneer op de werf staat over het hele project. Elk blok is een reeks aaneensluitende taken van die aannemer; klik op een blok om zijn taken in **Per taak** te zien. Naast de naam staat in welke fase hij start, hoeveel blokken hij heeft en wanneer het volgende begint. Een gouden zone toont waar drie of meer aannemers tegelijk werken.

![Eén rij per aannemer](/img/help/projecten/planning-per-aannemer/3-een-rij-per-aannemer.png)

![Planning per aannemer](/img/help/projecten/planning-per-aannemer/1-per-aannemer.png)

De datums volgen uit de planning. Verschuift de planning, dan verschuift dit overzicht mee.

## De planning naar een aannemer sturen

![Het venster om de planning naar een aannemer te sturen, met het adres, het bericht en de knop Pdf bekijken](/img/help/projecten/planning-per-aannemer/4-versturen.png)

1. Klik bij **Per aannemer** op **Sturen naar aannemer**.
2. Kies de **Aannemer**.
3. Controleer het veld **Aan**. CPM vult de contactpersoon van zijn contract in. Klik op een ander adres eronder om het toe te voegen.
4. Pas het **Onderwerp** en het **Bericht** aan als je wilt.
5. Klik op **Pdf bekijken** om na te kijken wat hij krijgt.
6. Klik op **Versturen**.

De pdf toont enkel zijn taken en de fases waarin ze zitten. Met de eerste schakelaar staan ook de taken van anderen erbij waarop hij wacht. Ze beginnen met **Vooraf** en tonen geen naam van die partij. Het kritieke pad, de basisplanning, de deadline en de schijven gaan niet mee.

De mail vertrekt vanuit de mailbox van de werfleider. Lukt dat niet, dan vanuit het algemene adres. Versturen kun je niet terugdraaien. CPM houdt geen lijst bij van wat je verstuurde.
