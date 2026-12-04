---
title: Voorgangers en wachttijd invullen
topic: projecten
parent: planning-handleiding
treeOrder: 4
role: Projectleider
device: Desktop · tablet
minutes: 6
updated: 2026-12-04
newsTag: Bijgewerkt
screens: planning-index
related: planning-handleiding, planning-opbouwen, planning-grafiek-slepen, taak-datums-en-verantwoordelijke, planning-problemen-oplossen
synonyms: voorganger trekken, pijl, pijl verwijderen, koppelen, ontkoppelen, bolletje, voorganger, afhankelijkheid, wachttijd, overlap, FS, SS, FF, SF, droogtijd, kritiek pad, beperking
description: taken koppelen door te trekken of te typen, een pijl wijzigen en wachttijd instellen
intro: |
  Een voorganger is een taak die eerst klaar of gestart moet zijn voor een andere taak kan beginnen. Daardoor schuift de planning vanzelf mee als iets uitloopt. Je koppelt taken in de grafiek of in de lijst.
before: |
  Je hebt schrijfrecht op de planning.
faq:
  - q: Waarom zie ik geen pijlen?
    a: Bij de schaal Alles vallen de pijlen weg als een lange planning te dicht op elkaar staat. Kies Dag, Week of Maand. Een ingeklapte fase toont de pijlen van haar taken ook niet.
  - q: Pijlen lopen over elkaar. Welke klik ik aan?
    a: De pijl onder de muis wordt dikker. Controleer in het venster de zin met beide taken voor je iets wijzigt.
  - q: Kan ik een fase koppelen door te trekken?
    a: Nee. Trekken kan enkel tussen taken en mijlpalen. Open de taak, klik op + Voorganger en kies de fase.
  - q: Wat doet een negatieve wachttijd?
    a: Dan mag de taak vroeger beginnen. Bij 5.1FS-2d start de taak twee werkdagen eerder dan na het einde van 5.1, dus met een overlap.
  - q: Wat als ik een cyclus maak?
    a: CPM weigert dat en toont welke taken op elkaar zouden wachten. Er wordt niets bewaard.
  - q: Wat is een beperking?
    a: Een beperking dwingt een datum af, bijvoorbeeld Moet beginnen op. Zo een taak schuift niet mee met haar voorgangers. Niet later dan geeft enkel een waarschuwing.
  - q: Wat betekenen FS, SS, FF en SF precies?
    a: Het zegt hoe twee taken aan elkaar hangen. FS (einde naar begin): de volgende taak start pas als de vorige klaar is; dit is de standaard en CPM toont het niet. SS (begin naar begin): beide taken starten samen. FF (einde naar einde): beide taken eindigen samen, de latere kan dus niet vroeger klaar zijn dan de andere. SF (begin naar einde): de taak kan pas eindigen nadat een andere gestart is; dit komt zelden voor. Een wachttijd zoals +3d betekent 3 werkdagen later, −2d betekent 2 werkdagen eerder.
  - q: Wanneer gebruik ik SS, FF of SF?
    a: SS als twee taken samen starten, zoals leidingen en vloerverwarming. FF als ze samen eindigen, zoals een afwerking die niet langer mag duren dan de ruwbouw. SF komt zelden voor. De meeste voorgangers zijn FS.
  - q: Hoe zie ik waarom een taak op een bepaalde dag start?
    a: Open de taak. Bovenaan staat "start bepaald door" met de voorganger die het laatst klaar is.
  - q: Kan ik naar een fase verwijzen?
    a: Ja. Typ het nummer van de fase. De taak wacht dan op alle taken in die fase.
---
## Twee taken koppelen in de grafiek

![Een stippellijn van het bolletje van de ene balk naar een andere taak, met het label bij de muis](/img/help/projecten/voorgangers-en-wachttijd-invullen/1-trekken.png)

1. Ga met de muis over de taak die eerst komt. Voor en na de balk verschijnt een bolletje.
2. Sleep het **rechtse** bolletje naar de taak die **erna** begint. Sleep het **linkse** bolletje naar de taak die **samen** met deze begint.
3. Laat los op de rij van die taak, in de grafiek of in de lijst.

Het label bij de muis zegt wat er gaat gebeuren. Een rood kader betekent dat het niet kan. Dat is zo bij een fase, bij een taak die al zo wacht en bij een kring. Sleep je tot aan de rand, dan schuift de planning mee. Met **Esc** stop je.

De nieuwe voorganger komt bij de voorgangers die de taak al had. Wachtte ze al op die taak, dan verandert enkel het soort. De wachttijd blijft dan.

Soms sluit de taak niet aan. Dan is ze vastgepind of heeft ze **Niet eerder beginnen dan**. CPM meldt dat. Zet de beperking op **Zo vroeg mogelijk** om aan te sluiten.

## Een koppeling wijzigen of weghalen

![Het venster Voorganger met het soort, de wachttijd en de knop Verwijderen](/img/help/projecten/voorgangers-en-wachttijd-invullen/2-pijl.png)

1. Ga met de muis over de pijl tussen de twee taken. Ze wordt dikker.
2. Klik op de pijl. Het venster **Voorganger** opent.
3. Het venster zegt in één zin wat er gebeurt en toont het met twee balkjes. Kies het **Soort** of zet de **Wachttijd in werkdagen** met **−** en **+**.
4. Klik op **Opslaan**.

Wil je het verband weghalen, klik dan op **Verwijderen** en bevestig. Beide taken blijven bestaan. De taak kan daarna vroeger komen te staan.

## Koppelen op een tablet

1. Tik bij de taak die eerst komt op **⋯**.
2. Kies **Voorganger trekken**. De bolletjes blijven aan de balk staan.
3. Sleep een bolletje met je vinger naar de andere taak.

Tik ergens anders om de bolletjes weer te verbergen. Tik op een pijl om het venster **Voorganger** te openen.

## Voorgangers kiezen in het paneel

![Het veld Voorgangers in het paneel met de lijst eronder](/img/help/projecten/voorgangers-en-wachttijd-invullen/3-kiezer.png)

1. Open de taak en klik bij **Voorgangers** op **+ Voorganger**.
2. Zoek op naam of nummer en vink de taken aan. Met **Enter** neem je de eerste in de lijst.
3. Klik op **Klaar**.
4. Klik op een blokje om het soort of de wachttijd te wijzigen, en daarna op **Toepassen**. Met het kruisje haal je de voorganger weg.
5. Klik op **Opslaan**. Pas dan wordt je keuze bewaard.

Typ je liever, gebruik dan het veld **Of typ** onder de lijst.

## Voorgangers typen in de lijst

1. Klik in de lijst op de kolom **Voorgangers** van de taak.
2. Typ de nieuwe waarde en druk op **Enter**.
3. De melding linksonder toont hoeveel andere taken zijn verschoven.

Je typt het nummer van de voorganger, daarna eventueel het soort en de wachttijd. Meerdere voorgangers scheid je met een puntkomma.

| Je typt | Betekenis |
|---|---|
| **5.1** | Start na het einde van taak 5.1 |
| **5.1SS** | Start tegelijk met het begin van 5.1 |
| **5.1FF** | Eindigt tegelijk met het einde van 5.1 |
| **5.1SF** | Eindigt tegelijk met het begin van 5.1 |
| **5.1FS+3d** | Start drie werkdagen na het einde van 5.1, bijvoorbeeld voor droogtijd |
| **5.1FS-2d** | Start twee werkdagen eerder, dus een overlap |
| **2.8; 3.4** | Wacht op twee taken. De laatste bepaalt de start |

Zonder soort neemt CPM **FS**. De taak start dan de werkdag na het einde van de voorganger.

## De soorten

In het venster **Voorganger** en in de lijst zijn dit dezelfde vier soorten.

| Soort in het venster | In de lijst | Wanneer |
|---|---|---|
| **Begint na het einde (FS)** | 5.1 | De gewone volgorde. De meeste koppelingen zijn zo. |
| **Begint samen met de start (SS)** | 5.1SS | Beide taken mogen samen starten. |
| **Eindigt samen met het einde (FF)** | 5.1FF | De taak is niet vroeger klaar dan haar voorganger. |
| **Eindigt bij de start (SF)** | 5.1SF | Zelden nodig. De taak loopt tot de voorganger start. |

Een positieve wachttijd schuift de taak later, bijvoorbeeld voor droogtijd. Een negatieve wachttijd laat de taken overlappen.

## De pijlen lezen

De pijlen zie je op **Dag**, **Week** en **Maand**. Een pijl vertrekt bij de voorganger en wijst naar de taak die wacht. Met **Kritiek pad** aan zijn de pijlen op het kritieke pad rood. Voorgangers uit een andere planning staan niet als pijl in de grafiek. Je ziet ze wel in de kolom **Voorgangers**.

Wijzig je een voorganger, dan schuiven de taken erachter mee. Een taak die vastgepind is of al een werkelijke start heeft, schuift niet mee.

## Een datum afdwingen

Open de taak en kies bij **Beperking** bijvoorbeeld **Niet eerder beginnen dan** en een datum. Een taak met **Moet beginnen op** is vastgepind en krijgt een punaise.

## Let op

Een taak zonder voorganger start op de eerste projectdag. CPM toont daarvoor een aandachtspunt. Haal je de laatste voorganger van een taak weg, controleer dan waar ze terechtkomt.
