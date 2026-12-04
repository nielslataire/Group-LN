---
title: Een projectsjabloon toepassen op je project
topic: projecten
parent: planning-handleiding
treeOrder: 12
role: Projectleider
device: Desktop · tablet
minutes: 5
updated: 2026-12-04
newsTag: Bijgewerkt
screens: planning-index, instellingen-projectsjablonen, instellingen-projectsjablonen-bewerken
related: planning-sjablonen, schijvensjablonen-beheren, planning-schijven-koppelen
synonyms: projectsjabloon, sjabloon, appartementsgebouw, verdiepingen, kelder, hellend dak, plat dak, ai, beschrijving, planning traject schijven, in één keer
description: planning, traject en betalingsschijven in één keer opzetten, aangepast aan het gebouw
intro: |
  Een projectsjabloon bundelt de planning, het traject en de betalingsschijven voor een soort project. Je beantwoordt een paar vragen over het gebouw, en het sjabloon past zich aan.
  Een appartementsgebouw met een plat dak en een kelder krijgt dus andere taken en schijven dan een rijwoning met een hellend dak.
before: |
  Je hebt schrijfrecht op de planning en op de facturatie van projecten. Het project heeft eenheden, en minstens een betalingsgroep. Een beheerder heeft het projectsjabloon al gemaakt onder Instellingen › Sjablonen › Projectsjablonen.
faq:
  - q: Wat als er al een planning is?
    a: Dan blijft die staan. Een eenheid die al een planning heeft, krijgt er geen nieuwe. Enkel eenheden zonder planning krijgen er een.
  - q: En als het project al een traject heeft?
    a: Dan blijft dat traject ongewijzigd. Het projectsjabloon maakt enkel een traject als er nog geen is.
  - q: Wat gebeurt er met betalingsgroepen die al schijven hebben?
    a: Die blijven ongemoeid; bij **Wat er gebeurt** staat per groep hoeveel schijven ze heeft, hoeveel er bereikt of gefactureerd zijn en, als het sjabloon er een ander aantal zou zetten (door kelder, dak of bouwlagen), hoeveel. Wil je de schijven van het sjabloon, verwijder dan eerst de schijven van die groep. Enkel groepen zonder schijven, of met enkel de standaardschijf van 100 %, krijgen de schijven uit het sjabloon. Is er al gefactureerd of bereikt, dan verandert er niets.
  - q: Eén planning of een planning per eenheid?
    a: Bij een projectsjabloon voor een gebouw (met blokken per bouwlaag, zoals het appartementsgebouw) staat **Eén planning voor het gebouw** standaard aan: de werf loopt per bouwlaag, niet per appartement. Bij woningen krijgt elke woning een planning, of je zet er meerdere in één planning met **Woningen per planning** of **Woningen zelf indelen**; die twee opties zie je alleen bij woningen.
  - q: Wat doet de AI precies?
    a: Je beschrijft het gebouw in gewone woorden. De AI kiest uit je projectsjablonen het sjabloon dat het best past en vult de vragen in. Bij een gebouw met één planning past ze daarna ook de taken aan je beschrijving aan. Je ziet wat ze aannam, wat ze nog vraagt en hoeveel werkdagen de planning duurt tegenover de uitvoeringstermijn. Die duur rekent CPM zelf uit, niet de AI. Het is een voorstel: jij kijkt het na voor er iets gebeurt.
  - q: Wat ziet de AI van mijn project?
    a: Enkel de beschrijving die je zelf intikt, de structuur van je projectsjablonen, het aantal eenheden en de uitvoeringstermijn. Geen namen van klanten, aannemers of eenheden, geen adressen en geen bedragen. Vermeld die ook niet in je beschrijving: staat er een e-mailadres, telefoonnummer, adres, bedrag of ondernemingsnummer in, dan stuurt CPM de beschrijving niet door en vraagt het je dat weg te halen. Namen van mensen kan CPM niet herkennen, dus laat die zelf weg.
  - q: De AI is niet beschikbaar. Wat nu?
    a: Vul de vragen zelf in. Alles werkt ook zonder AI.
  - q: Kan ik het later opnieuw toepassen?
    a: Ja. Het projectsjabloon vult dan opnieuw enkel aan wat nog leeg is, bijvoorbeeld voor eenheden die je later toevoegt.
---
## Een projectsjabloon toepassen

1. Open **Projecten › Planning** en kies **Sjablonen › Projectsjabloon**. Er opent een eigen scherm. Links staan de stappen onder elkaar, rechts **Wat er gebeurt**, dat meteen meeverandert. Bovenaan toont de stappenbalk wat je al koos; klik op een stap om erheen te gaan. Niets wordt bewaard tot je op **Toepassen** klikt.
2. Wil je hulp, beschrijf dan het gebouw bij stap 1 en klik op **Laat de AI een voorstel doen**. De AI vult eerst het sjabloon en de keuzes in. Wat ze invulde, staat blauw met het label **AI**. Met **Ongedaan maken** zet je alles terug. Bij een gebouw met één planning past ze daarna vanzelf de taken aan; dat duurt langer en je ziet het resultaat bij stap 5.
3. Kies bij stap 2 het projectsjabloon dat bij je project past. Elke kaart toont wat erin zit: het aantal fases van de planning en het traject, en het aantal schijven.
4. Beantwoord bij stap 3 en 4 de vragen over het gebouw:
   - het aantal **bouwlagen** met de knoppen − en + (gelijkvloers + verdiepingen: gelijkvloers + 2 verdiepingen = 3)
   - bij welke afdek **terrassen of luifels** komen (knoppen GV, 1, 2 …; leeg = geen)
   - welke **gevelafwerkingen** er komen (blok **Gevelafwerking**, enkel zichtbaar als het planningssjabloon ze kent): **Stenen gevel**, **Gevelpleister**, **Houten bekleding** en/of **Aluminium bekleding**. Alles is optioneel, je kan er meerdere kiezen of geen; de stenen gevel staat standaard aangevinkt. De stenen gevel loopt mee met de bovenbouw. De gevelpleister en de houten of aluminium bekleding starten pas als de bovenbouw af is, eerst de pleister en daarna de bekleding.
   - of er een **kelder** is (**Met kelder** of **Zonder**)
   - of het **dak** plat of hellend is, of **Geen keuze**
   - of het **één planning voor het gebouw** is (een gebouw met appartementen) of **per eenheid**, met erbij hoeveel eenheden nog geen planning hebben. Bij een appartementsgebouw is één planning de standaard: de werf loopt per bouwlaag, niet per appartement
   - bij **per eenheid**: het veld **Woningen per planning**. Laat je het leeg, dan krijgt elke woning een eigen planning. Vul je bv. 7 in bij 14 woningen, dan komt er één planning voor lot 1 tot 7 en één voor lot 8 tot 14. Die planning (bv. "Lot 01 t/m Lot 07") bevat de taken van één woning en geldt voor alle woningen van de groep. Pas de duur van de taken daarna aan als een groep meer tijd nodig heeft
   - wil je zelf bepalen welke woningen samen in een planning komen? Kies **Woningen zelf indelen**. Je ziet dan elke woning met een nummer: woningen met hetzelfde nummer delen één planning. Het nummer bepaalt ook de volgorde van de estafette. De knop "Terug naar vast aantal per planning" zet de keuze weer uit
   - heeft het project al een planning en wil je opnieuw beginnen? Dan staat er, enkel voor wie het recht Verwijderen op Planning heeft, een schakelaar **Bestaande planning eerst verwijderen**. Het voorbeeld rechts toont wat er verdwijnt. Na je bevestiging gaan alle plannings van de woningen en de fases en taken van de hoofdplanning weg, met hun voortgang, en komt de nieuwe planning ervoor in de plaats. Dit kan je niet ongedaan maken. Het traject en de schijven blijven staan
   - bij één planning: of ze **in de hoofdplanning** komt. Dat kan enkel als de hoofdplanning nog leeg is. Is ze niet leeg, of zet je dit uit, dan komt er een aparte planning naast de hoofdplanning
5. Lees rechts bij **Wat er gebeurt** wat CPM gaat doen. De kaart **Planning** toont bij een gebouw met één planning het aantal werkdagen tegenover de termijn; wat te lang is, staat rood. Bij **Schijven** staat **niet toegepast** met de reden als de betalingsgroepen al schijven hebben. Onderaan het scherm staat wat **Toepassen** maakt.
6. Klik op **Toepassen**.

![Het scherm Projectsjabloon toepassen met de stappen en rechts Wat er gebeurt](/img/help/projecten/projectsjabloon-toepassen/1-toepassen.png)

Op een tablet die je rechtop houdt en op een gsm zie je één stap per keer, met **Vorige** en **Volgende**. Onderaan staat een samenvatting; tik op **Details** om alles te zien.

Heeft het sjabloon ook een planning voor het project zelf, bijvoorbeeld de wegenis bij een verkaveling, dan verschijnt bij stap 4 de vraag **Start van de woningen**. Daar kies je of de woningen meteen starten of pas na een stap van de wegenis (fundering, nutsvoorzieningen, verharding of voorlopige oplevering). Het sjabloon stelt zelf een keuze voor. Het voorstel rechts toont de startdatum die daaruit volgt, en je kan die later per planning nog aanpassen.

## De keuze staat op het project

Het gekozen projectsjabloon en je antwoorden (bouwlagen, kelder, dak, terrassen, gevelafwerkingen, één planning of per eenheid) bewaart CPM op het project: bij het aanmaken van het project, via de projectpagina, of zodra je het sjabloon toepast. Open je dit scherm later opnieuw, dan staan het sjabloon en de antwoorden al ingevuld. Wijzig je ze, dan verandert er niets aan een bestaande planning of bestaande schijven tot je zelf opnieuw toepast.

## Wat het sjabloon aanpast

- **Planning:** blokken voor kelder of voor een hellend of plat dak komen enkel in de planning als ze bij het gebouw passen. De ruwbouw wordt herhaald per bouwlaag (gelijkvloers, 1ste verdieping, 2de verdieping …); blokken voor terrassen of luifels komen enkel bij de gekozen afdekken.
- **Schijven:** een schijf als de ruwbouw wordt onderverdeeld per bouwlaag ("... gelijkvloers", "... 1ste verdieping"). Schijven die enkel bij een kelder of een bepaald dak horen, komen enkel voor als het gebouw dat heeft.
- **Traject:** het traject wordt aangemaakt. Mijlpalen met dezelfde code als een taak in de planning volgen die taak.

## Let op

- Controleer wat de AI voorstelt. Zij kan een kelder of dak niet afleiden als je het niet vermeldt, en laat het dan leeg.
- Er wordt enkel aangevuld. Wil je een bestaande planning of bestaande schijven vervangen, doe dat dan met **Sjabloon** op de planningpagina of met **Sjabloon toepassen** in de betalingsgroep.
- Zijn de percentages van het schijvensjabloon samen geen 100 %, dan worden er geen schijven toegepast en staat dat in de melding.

## De planning aanpassen aan je gebouw

![Stap 5 met de oppervlaktes, de aannames en de vraag van de AI](/img/help/projecten/projectsjabloon-toepassen/9-aanpassen.png)

Bij een appartementsgebouw met **Eén planning voor het gebouw** kan de planning zich aanpassen aan wat je beschrijft.

1. Beschrijf het gebouw bij stap 1: bouwlagen, dak, fundering, ruwbouw, gevel, technieken en wat er niet bij hoort (bijvoorbeeld "geen schilderwerken in de appartementen").
2. Kijk de **bruto vloeroppervlakte per bouwlaag** na. CPM telt per verdieping de oppervlaktes van de appartementen op (verdieping 0 is het gelijkvloers) en doet er 15 % bij voor gemene delen en muren. Bergingen en parkings tellen niet mee. Heeft een bouwlaag geen enkele eenheid met een oppervlakte, bijvoorbeeld omdat de verdiepingen niet ingevuld zijn, dan verdeelt CPM het totaal gelijk. Met deze cijfers en de normen van het planningssjabloon rekent CPM de duren.
3. Klik bij stap 1 op **Laat de AI een voorstel doen**. Na de keuzes past de AI de taken aan. Wijzig je daarna het sjabloon, de bouwlagen, de kelder, het dak, de gevel of de terrassen, dan vervallen die wijzigingen: klik bij stap 5 op **Pas de taken opnieuw aan**. Een andere oppervlakte rekent CPM gewoon opnieuw uit, zonder AI.
4. Ga de wijzigingen na. Bij elke regel staat de reden. Taken die wegvallen of minder werk zijn, staan aangevinkt: vink uit wat niet klopt.
5. Onder **Andere volgorde** en **Niet in het sjabloon** (werk uit je beschrijving zonder taak) staat niets aangevinkt. Vink zelf aan wat je wil, en kijk meteen wat het met de duur doet. Wordt de planning plots veel korter, controleer dan of de volgorde bouwtechnisch klopt.
6. Stelt de AI een vraag, typ dan je antwoord eronder en klik op **Opnieuw vragen**. Kijk rechts naar het aantal werkdagen tegenover de termijn. **Alle taken met hun duur** toont elke taak, met de gewijzigde gemarkeerd.
7. Klik op **Toepassen**. Het sjabloon zelf blijft ongewijzigd.

De AI beslist welke taken wegvallen, hoeveel van het werk een taak omvat en wat anders van volgorde moet. De duren en de einddatum rekent CPM zelf. Haar cijfers voor werk zonder norm zijn een schatting: kijk ze na. Kies je een ander sjabloon, een ander aantal bouwlagen of verlaat je het scherm, dan vraag je het voorstel opnieuw.

## Bouwregels in de planning van een gebouw

In de sjablonen **Appartementsgebouw** en **Woning** zitten deze regels. Je kan ze wijzigen bij de planningssjablonen.

Bij een planning per woning of per groep woningen rekenen de normen met de oppervlakte van die woningen: met 15 % erbij voor de muren en gelijk verdeeld over de bouwlagen. Mist een woning haar oppervlakte, dan gelden de vaste duren van het sjabloon.

- Het gevelmetselwerk start na het metselwerk van het gelijkvloers en eindigt ten vroegste 5 werkdagen na het metselwerk van de bovenste bouwlaag.
- Dorpels komen enkel op het gelijkvloers.
- De ramen worden opgemeten na het gevelmetselwerk. Het buitenschrijnwerk wordt ten vroegste 40 werkdagen (8 weken) later geplaatst.
- De leidingen starten direct na het dak, tegelijk met de levertermijn van de ramen. Het pleisterwerk start na de ramen.
- Afwerking elektriciteit en verwarmingstoestellen kunnen starten na de chape, vóór de tegels en het parket.
- Gevelpleister, houten en aluminium gevelbekleding komen na de ramen. Binnen wacht er niets op. De omgevingswerken starten pas als ze klaar zijn.
- Kelderwanden harden 7 werkdagen uit. Na de vloerisolatie wacht de vloerverwarming 2 werkdagen.
- Na de chape zijn er 30 werkdagen droogtijd en opstoken vóór tegels en parket.
- De omgevingswerken, met de riolering buiten, starten na de chape terwijl de afwerking loopt.
