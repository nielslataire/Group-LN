---
title: Een factuur van een leverancier toevoegen of aanpassen
topic: projecten
role: Projectleider
device: Desktop · tablet
minutes: 6
updated: 2026-12-11
screens: nacalculatie-factuur
synonyms: dubbele factuur, bestaat al, inkomende factuur, factuur inlezen, creditnota, eindvordering, vordering, vervaldatum, factuurregels, meerwerk
newsTag: Nieuw
description: factuur inlezen of ingeven, verdelen over activiteiten en laten controleren
related: borg-op-een-factuur, extra-inhouding-op-een-factuur, nacalculatie-lezen
intro: |
  Je legt een factuur van een leverancier vast en verdeelt ze over de activiteiten van het project. Zo komt ze in de nacalculatie.
  Rechts zie je altijd hoe de factuur zich verhoudt tot het contract.
before: |
  Een factuur met contract hoort bij een bestaand contract van het project. Een factuur zonder contract kies je met een leverancier.
faq:
  - q: Wat doet Factuur inlezen (PDF)?
    a: Je sleept de pdf in het vak bovenaan. Het factuurnummer, de datum en het bedrag worden ingevuld. De leverancier kies je zelf. Controleer altijd wat is ingevuld.
  - q: Waarom kan ik de vervaldatum niet aanpassen?
    a: Bij een factuur met contract rekenen we de vervaldatum uit de betaaltermijn van het contract. Zonder contract of zonder betaaltermijn vul je ze zelf in.
  - q: Wat is het verschil tussen Vordering, Eindvordering en Creditnota?
    a: Een Eindvordering is de laatste afrekeningsfactuur van het contract. De andere facturen van het contract zijn gewone Vorderingen. Een Creditnota telt negatief in de nacalculatie.
  - q: Waarom zegt de balk onderaan dat het niet klopt?
    a: De som van de regels is niet gelijk aan het factuurbedrag. Pas de regels of het bedrag aan. Opslaan lukt pas als ze gelijk zijn.
  - q: Kan ik een factuur zonder regels opslaan?
    a: Nee. Elke factuur heeft minstens één factuurregel, en samen zijn de regels gelijk aan het factuurbedrag.
  - q: Waarom verandert het saldo in de contractkaart niet?
    a: Het saldo rekent met het ingevulde Factuurbedrag. Is dat nog leeg, dan gebruiken we de som van de regels. Vul eerst het bedrag in.
  - q: Hoe wordt de korting contant berekend?
    a: Als het percentage van de korting op het factuurbedrag, zonder btw. De kaart Te betalen toont de datum waarvoor je moet betalen en hoeveel dagen er nog zijn. Is de datum voorbij, dan staat er termijn verstreken en tellen we de korting niet meer mee.
  - q: Waarom staat er geen korting op de kaart Te betalen?
    a: Het contract heeft geen korting contant, of je hebt nog geen factuurdatum of factuurbedrag ingevuld. Bij een factuur zonder contract moet je Korting contant zelf aanzetten en een percentage en aantal dagen invullen.
  - q: Wordt de korting contant bij een factuur zonder contract bewaard?
    a: Ja, het percentage en het aantal dagen worden bij de factuur bewaard. Kies je later toch een contract, dan telt de korting uit het contract en verdwijnt je eigen korting.
  - q: Wat is Opslaan en nieuwe?
    a: Je bewaart de factuur en krijgt meteen een leeg formulier voor dezelfde leverancier. Handig als je er meerdere na elkaar ingeeft. Bij een bestaande factuur staat die knop er niet.
---
## Een factuur starten

1. Open **Nacalculatie** en kies **Toevoegen** en dan **Inkomende factuur**. Of kies **Factuur inlezen (PDF)** als je de pdf hebt.
2. Kies bij **Contract** of de factuur **Met contract** of **Zonder contract** is.
3. Kies het **Welk contract** of de **Leverancier**.

## De gegevens invullen

![De algemene gegevens van een factuur met contract](/img/help/projecten/factuur-van-leverancier-toevoegen/1-algemene-info.png)

1. Vul het **Factuurnummer** in en kies het **Type**: **Vordering**, **Eindvordering** of **Creditnota**.
2. Kies de **Factuurdatum**. De **Vervaldatum** wordt berekend als er een contract is.
3. Vul het **Factuurbedrag** in, zonder btw.
4. Zet zo nodig de **Borg** en de **Extra inhouding** aan of uit. Zie de gerelateerde artikels.

## De contractkaart rechts lezen

![De contractkaart naast het formulier](/img/help/projecten/factuur-van-leverancier-toevoegen/5-contractkaart.png)

Zodra je een contract kiest, verschijnt rechts de contractkaart. Ze rekent mee terwijl je het **Factuurbedrag** typt.

1. De balk **Gefactureerd incl. deze factuur** toont wat eerder gefactureerd is en wat deze factuur erbij brengt, ten opzichte van het contract.
2. **Saldo na deze factuur** is het contractbedrag min wat eerder gefactureerd is en min deze factuur. Een creditnota telt negatief, dus het saldo gaat dan omhoog.
3. Bij **Borg**, **Korting contant** en **Betaaltermijn** zie je de afspraken uit het contract en wat dat voor deze factuur betekent.

## De factuurregels verdelen

![De factuurregels met type, omschrijving en bedrag](/img/help/projecten/factuur-van-leverancier-toevoegen/2-factuurregels.png)

1. Kies bij **Factuurregels** een activiteit en klik op **Toevoegen**. Je kan geen activiteit kiezen voor je een leverancier of contract hebt gekozen.
2. Kies per regel het type:
   - **Contract**: telt mee bij gecontracteerd tegenover gefactureerd.
   - **Meerwerk klant**: wordt doorgerekend aan de klant. Kies eventueel ook de wijzigingsopdracht.
   - **Meerwerk algemeen**: kost voor het project, niet doorgerekend.
   - **Geen contract**: enkel als de factuur geen contract heeft.
3. Vul de **Omschrijving** en het **Bedrag** in.
4. Onderaan de pagina zie je of de regels gelijk zijn aan het factuurbedrag. Daarnaast staat wat je netto moet betalen.

## Opslaan

![De balk onderaan met de controle van de som en wat je netto betaalt](/img/help/projecten/factuur-van-leverancier-toevoegen/3-actiebalk.png)

1. Kies **Factuur opslaan**, of **Opslaan en nieuwe**.
2. De factuur staat nu in de nacalculatie en telt mee bij **Gefactureerd**.

## Als de factuur al lijkt te bestaan

Bij het opslaan van een nieuwe factuur kijkt CPM of er bij dezelfde leverancier al een factuur staat met hetzelfde **Factuurnummer**, of met hetzelfde bedrag op dezelfde factuurdatum. Ook facturen van andere projecten tellen mee.

1. Is dat zo, dan zie je het venster **Deze factuur lijkt al te bestaan**, met de gevonden factuur en het project.
2. Kies **Annuleren** om terug te gaan naar het formulier. Er is dan niets opgeslagen.
3. Is het toch een andere factuur, kies dan **Toch opslaan**.

## Als opslaan niet lukt

![Het foutoverzicht bovenaan het factuurformulier](/img/help/projecten/factuur-van-leverancier-toevoegen/9-foutoverzicht.png)

Bovenaan het formulier verschijnt dan een rood overzicht. Er is nog niets opgeslagen. Klik op een fout om naar het veld te gaan.

- Je hebt geen contract of leverancier gekozen.
- De factuurdatum of het factuurbedrag ontbreekt.
- Er is geen factuurregel. Voeg er minstens één toe.
- De som van de factuurregels is niet gelijk aan het factuurbedrag. In de fout staan beide bedragen.

Dit geldt ook als je een bestaande factuur aanpast.

## Zien wat je moet betalen

![De kaart Te betalen met borg en korting contant](/img/help/projecten/factuur-van-leverancier-toevoegen/6-te-betalen.png)

Rechts onder de contractkaart staat de kaart **Te betalen**. Ze rekent mee terwijl je typt.

1. Bovenaan staat het **Factuurbedrag**, zonder btw.
2. Daaronder trek je de **Extra inhouding** en de **Borg** af, als je die hebt ingevuld. Wat overblijft is **Te betalen**.
3. Heeft het contract een korting contant, dan zie je onder **Korting contant** hoeveel dagen je nog hebt.
4. Daaronder staat het bedrag van de korting en de datum waarvoor je moet betalen. De laatste regel is **Te betalen met korting**.

De korting wordt berekend op het factuurbedrag. De borg en de extra inhouding veranderen dat niet.

## Een factuur zonder contract

![Het infokader bij een factuur zonder contract](/img/help/projecten/factuur-van-leverancier-toevoegen/4-zonder-contract.png)

Rechts verschijnt geen contractkaart maar een infokader. Er is dan geen betaaltermijn, geen borg en geen korting uit een contract. Vervaldatum, eventuele borg en eventuele korting vul je zelf in. De factuur telt niet mee bij gecontracteerd.

De kaart **Te betalen** staat er wel. Ze telt de borg, de extra inhouding en de korting mee die jij invult. De korting zet je aan onder **Korting contant**, met een percentage en een aantal dagen. We bewaren de korting bij de factuur. Als je de factuur later opent, staat ze er nog.

![De schakelrij Korting contant bij een factuur zonder contract](/img/help/projecten/factuur-van-leverancier-toevoegen/7-korting-zonder-contract.png)

![De kaart Te betalen bij een factuur zonder contract](/img/help/projecten/factuur-van-leverancier-toevoegen/8-te-betalen-zonder-contract.png)

## Een bestaande factuur aanpassen

Open de factuur vanuit de nacalculatie. Je ziet hetzelfde formulier. De contractkaart telt de factuur zelf niet dubbel mee.

## Let op
Een factuur inlezen vult de leverancier niet in. Dat doen we bewust niet, omdat een fout daar ver doorwerkt.

