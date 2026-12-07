---
title: Een planning importeren uit MS Project
topic: projecten
parent: planning-handleiding
treeOrder: 12
role: Projectleider
device: Desktop
minutes: 6
updated: 2026-12-07
newsTag: Bijgewerkt
screens: planning-index
related: planning-per-aannemer, planning-per-bouwdeel, planning-sjablonen, planning-opbouwen, voorgangers-en-wachttijd-invullen
synonyms: importeren, import, ms project, project xml, xml, mpp, planning overnemen, bestaande planning, aannemer planning, gantt importeren
description: een planning uit MS Project overnemen met fases, taken, duur en voorgangers, zonder alles opnieuw in te typen
intro: |
  Heb je de planning al in MS Project gemaakt, dan hoef je ze niet opnieuw in te typen. Lees het .mpp-bestand of een MS Project-XML in CPM in.
  CPM zet de fases, taken, mijlpalen, duur en voorgangers over en rekent alles opnieuw door met de werkkalender van dit project.
before: |
  Je hebt schrijfrecht op de planning en het bestand uit MS Project: het .mpp-bestand zelf, of een XML (**Bestand › Opslaan als** en dan **XML-indeling (*.xml)**).
faq:
  - q: Kan ik een .mpp-bestand importeren?
    a: Ja. CPM zet het eerst om naar MS Project-XML; dat duurt een paar seconden langer dan een XML. Lukt het niet (een beschadigd bestand, een wachtwoord of een heel oude versie), open het dan in MS Project, kies **Bestand › Opslaan als** en dan **XML-indeling (*.xml)**, en kies dat bestand.
  - q: Kan ik ook uit Excel importeren?
    a: Ja, een Excel-bestand (.xlsx) of een CSV-bestand (.csv) met een regel per taak.
  - q: Wat wordt niet overgenomen?
    a: Kosten en werk (uren) worden genegeerd. Resources worden niet als resource overgenomen, maar je kunt ze koppelen aan een uitvoerder. De kalender uit het bestand (verlof, feestdagen) neemt CPM niet over: CPM rekent met de kalender van het project (Projecten › Weather). Geef daar je verlofdagen in, anders ligt het einde te vroeg. Een duur in uren wordt afgerond naar hele werkdagen. De beperking "zo laat mogelijk" wordt "zo vroeg mogelijk". Een voorganger die niet bestaat of die een kring zou maken, wordt weggelaten. Dat staat per regel bij **Melding** in het voorbeeld.
  - q: Waarom lopen de datums anders dan in MS Project?
    a: CPM rekent alles opnieuw door met de werkkalender van dit project: feestdagen, bouwverlof en weerverlet. De duur en de voorgangers komen mee, de datums volgen daaruit.
  - q: Wat gebeurt er met een voorganger van een fase?
    a: Een fase die op een andere fase wacht, laat haar eerste taak wachten. Een taak die op een hele fase wacht, wacht op alle taken in die fase.
  - q: Kan ik de import ongedaan maken?
    a: Niet met de knop Ongedaan maken. Is het resultaat niet goed, verwijder dan de planning (Instellen › Verwijderen) en importeer opnieuw. Bij **Vervangen** vraagt CPM eerst om bevestiging.
  - q: Waarom lukt het inlezen niet?
    a: Het bestand is geen MS Project-bestand, het is groter dan 10 MB of het heeft meer dan 5000 regels. Bij een .mpp kan ook het omzetten mislukken; bewaar het dan in MS Project als XML. Splits een heel groot bestand eerst op in MS Project.
---
## Een planning importeren

1. Klik naast de tabs op **Importeren**.
2. Sleep het bestand in het venster, of klik op **Bestand kiezen**. **Volgende** blijft grijs tot er een bestand is. Bovenaan zie je in welke van de vijf stappen je zit: **Bestand**, **Controle**, **Uitvoerders**, **Opties** en **Resultaat**.
3. CPM leest het bestand en toont het voorbeeld.
4. Controleer het voorbeeld. Bovenaan staat hoeveel fases, taken, mijlpalen en afhankelijkheden CPM vond. Is er niets om na te kijken, dan staat er één groene regel **Alles kan mee**. Anders staat er hoeveel regels je moet nakijken; alleen die regels krijgen een label **Let op** of **Fout**. Onder **Wat we niet overnemen** klap je open wat CPM weglaat. Met **Fases inklappen** maak je de lijst korter.
5. Heeft het bestand resources (meestal aannemers), klik dan op **Volgende** en koppel ze aan een bedrijf uit je project (zie hieronder). Zonder resources sla je deze stap over.
6. Klik op **Volgende** en kies waar de planning terechtkomt.
7. Kies de startdatum.
8. Klik op **Importeren**. Kies je bij een bestaande planning **Vervangen**, dan heet de knop **Vervangen en importeren** en is ze rood.
9. Het scherm **Resultaat** toont wat er gemaakt is en wat je nog moet doen. Klik op **Naar de planning**, of op **Nog een bestand**.

Op een tablet die rechtop staat, opent het importvenster als een blad van onderen. De velden zijn groter, zodat je ze makkelijk aantikt.

![Het voorbeeld van de import met aandachtspunten](/img/help/projecten/planning-importeren-ms-project/2-controle.png)

## Een Excel- of CSV-bestand importeren

Naast MS Project-XML kan je ook een Excel-bestand (.xlsx) of een CSV-bestand (.csv) kiezen. Zet bovenaan een kopregel met minstens de kolom **Taak** (of **Naam**). Andere kolommen die CPM herkent: **WBS**, **Duur** (werkdagen), **Start**, **Einde**, **Voorgangers**, **Niveau**, **Soort** (fase, taak of mijlpaal), **Uitvoerder** en **Notitie**. Zonder WBS-kolom volgt de indeling uit de kolom Niveau of uit de inspringing van de naam; een regel met onderliggende regels is een fase. Voorgangers zijn WBS-nummers gescheiden door een puntkomma, eventueel met type en wachttijd: **1.2**, **1.2SS+2**, **3.1FS-1**. De start- en einddatum zijn enkel ter info: CPM rekent ze zelf uit. De rest van de stappen is gelijk aan de import uit MS Project. Het bestand van **Exporteren naar Excel** kan je zo ook weer inlezen.

## Uitvoerders koppelen

Heeft je MS Project-bestand resources, dan toont CPM bovenaan hoeveel er al gekoppeld zijn, met een balk, en toont het standaard enkel wat nog te koppelen is. Met **Gekoppeld** en **Alle** bekijk je de rest; zoeken kan op de naam van de resource.

![Resources uit het bestand koppelen aan een bedrijf](/img/help/projecten/planning-importeren-ms-project/3-uitvoerders.png)

- Kies bij elke resource de **aannemer**. Je kiest enkel uit de leveranciers van dit project, met hun contractstand erbij; tik in het veld om te zoeken op naam. Kies je **Niet koppelen**, dan komt de naam in de notitie van de taak. Onderaan staat hoeveel namen naar de notitie gaan.
- CPM stelt zelf een koppeling voor op basis van de naam, bijvoorbeeld "Dakw. Demeyer" aan Demeyer Dakwerken. Controleer die voorstellen.
- Een resource die je niet koppelt, komt als tekst in de notitie van de taak ("Uitvoerder (uit MS Project): …"). Je koppelt ze later zelf, zodra de aannemer is aangesteld.
- Het bedrijf staat daarna als **Uitvoerder** bij de taak. Taken zonder eigen uitvoerder nemen die van hun fase over.
- Ook het veld **Uitvoerder (aannemer)** bij een fase of taak is een keuzelijst met zoekveld en bevat enkel aannemers met een contract in dit project. Staat een aannemer er niet bij, maak dan eerst een contract voor hem aan in het project.

## Waar komt de planning terecht?

- **Nieuwe planning.** Geef de planning een naam en kies eventueel de woningen of gebouwen waar ze voor geldt. De eenheden staan per betalingsgroep en verdieping: klik op een verdieping om haar eenheden te zien, of vink de hele verdieping aan. Dit is de standaard. Heb je maar één woning gekozen, dan neemt CPM haar naam over.
- **In de hoofdplanning** (of **In** de naam van de planning die je bekijkt). De import komt achteraan, of vervangt de fases en taken. Kies je **Vervangen**, dan toont een rode melding hoeveel fases en taken verdwijnen; je kan dit niet ongedaan maken. Voor de hoofdplanning staat **Geldt voor: blijft zoals het is**; met **Wijzigen** kies je zelf eenheden.

![De opties van de import](/img/help/projecten/planning-importeren-ms-project/3-opties.png)

## Welke startdatum?

- **Zoals in het bestand.** De planning start op de startdatum van het project in MS Project.
- **Nieuwe startdatum.** Alle taken schuiven mee. Vastgepinde taken blijven staan. CPM past de werkkalender van het project toe. Het datumveld staat in de keuzekaart zelf.
- **Startdatum behouden.** Alleen bij een bestaande planning: haar startdatum blijft zoals ze is.

## Wat CPM overneemt

Fases (samenvattingstaken), taken, mijlpalen, duur, voorgangers met hun soort (FS, SS, FF, SF) en wachttijd, beperkingen zoals "niet eerder beginnen dan", deadlines, de basisplanning, werkelijke datums, voortgang en notities.

Na het importeren open je de planning en kijk je de duur en de voorgangers na. De lijst met aandachtspunten van de planning toont wat nog niet klopt.
