---
title: De planning afdrukken of als PDF bewaren
topic: projecten
parent: planning-handleiding
treeOrder: 16
role: Projectleider
device: Desktop · tablet
minutes: 3
updated: 2026-12-07
newsTag: Nieuw
screens: planning-index
related: planning-lezen-en-opvolgen, planning-per-aannemer, planning-per-bouwdeel
synonyms: afdrukken, printen, pdf, planning printen, gantt afdrukken, A3, A4, afdrukvoorbeeld, planning voor de werfvergadering, planning naar klant, MS Project afdrukken
description: de planning met Gantt afdrukken of als PDF bewaren, met een voorbeeld per blad
intro: |
  Je drukt de planning af zoals je ze wil tonen: op A3 of A4, de hele periode of een stuk ervan, alle taken of enkel de fases. Rechts zie je meteen hoe elk blad eruitziet.
before: |
  Je mag de planning bekijken. Je hebt geen schrijfrecht nodig.
faq:
  - q: Mijn planning staat op meerdere bladen. Hoe krijg ik ze op één blad?
    a: Zet **Schaal** op **Passend**, kies **A3** en **Liggend**, en laat **Regels verkleinen tot één blad** aan. Heeft de planning zo veel regels dat ze niet meer leesbaar zouden zijn, dan verdeelt CPM ze toch over meerdere bladen. Kies dan **Enkel fases** of een kortere periode.
  - q: Waarom zijn er bij Week of Dag minder bladen dan ik verwacht?
    a: CPM slaat bladen over waarop geen enkele balk zou staan. Bij een vaste schaal loopt de afdruk ook niet door tot aan de deadline; de datum van de deadline staat bij de kerngegevens, en de lijn zie je als ze binnen de periode van een blad valt. Met Passend staat de deadline altijd op het blad.
  - q: Waarom zie ik geen kolom Afw. of geen basisplanning?
    a: Die komen er pas als je in de planning een basis hebt vastgelegd. Verletdagen staan enkel in de legende als er verletdagen zijn.
  - q: Waarom zijn er kolommen verdwenen?
    a: Er moet genoeg plaats overblijven voor de Gantt. Passen niet alle kolommen, dan laat CPM er enkele weg en zegt welke. Kies A3 of Liggend, of zet zelf kolommen uit.
  - q: Wat is het verschil tussen Passend en Dag, Week of Maand?
    a: Passend zet de hele periode op de breedte van één blad. Bij Dag, Week en Maand blijft de schaal vast, zoals in MS Project. Een lange planning loopt dan over meerdere bladen naast elkaar, tot hoogstens 20. Op elk van die bladen staan enkel de regels met een balk in de periode van dat blad.
  - q: Waarom staat er onderaan een rode regel over verlofdagen?
    a: Voor een jaar van de planning zijn nog geen feestdagen en bouwverlof ingevuld. De data staan dan te vroeg. Vul ze in bij Instellingen en dan Verlofdagen, en druk opnieuw af.
  - q: Welke planning druk ik af?
    a: De planning die op het scherm open staat. Open je **Globaal**, dan druk je alle plannings samen af. Voor een lijst per aannemer gebruik je de knop Afdrukken in **Per aannemer**.
  - q: Onthoudt CPM mijn keuzes?
    a: Ja, in je eigen browser. De periode begint telkens opnieuw op Hele project.
---
## De planning afdrukken

1. Open **Projecten › Planning** en kies de planning die je wil afdrukken.
2. Klik boven de Gantt op het printericoon **Afdrukken**. Op een gsm kies je **Meer › Afdrukken**.

   ![Het venster Planning afdrukken met links de instellingen en rechts het voorbeeld](/img/help/projecten/planning-afdrukken/1-venster.png)
3. De instellingen staan in drie groepen: **Pagina**, **Inhoud** en **Tonen**. Kies bij **Pagina** het **Papier**, de **Richting**, de **Schaal** en de **Marges** (Normaal, Smal of Eigen).
4. Kies bij **Inhoud** de **Periode** (Hele project, 3 maanden of Eigen met twee datums), het **Detail** (Alle taken of Enkel fases, met de mijlpalen) en de kolommen naast de taaknaam. Elke kolom is een knop met een vinkje als ze aan staat. De kolom **Afw.** komt vanzelf mee met de basisplanning.
5. Zet bij **Tonen** aan of uit wat op het blad moet: kerngegevens, legende, voorgangerpijlen, voortgang, kritiek pad, basisplanning (met de kolom afwijking), verlof en verlet, vandaag, deadline en de uitvoerder bij de balk.
6. Blader rechts door de bladen. Terwijl het voorbeeld gemaakt wordt, zie je een animatie in dat kader. Met **Vergroten** bekijk je een blad op ware grootte. Passen er te veel regels op één blad, dan staat boven het voorbeeld een melding met een voorstel, bijvoorbeeld **Enkel fases** kiezen voor één blad. Onderaan links staat wat je koos, zoals "A3 liggend · 2 bladen".
7. Klik op **Download PDF** om het bestand te bewaren. Je ziet de voortgang en daarna **De PDF is gedownload**, met **Opnieuw downloaden** en **Terug naar de afdruk**. Met **Afdrukken** open je de PDF om ze van daaruit naar de printer te sturen.

![Een afgedrukte planning op A3 liggend](/img/help/projecten/planning-afdrukken/2-blad.png)

## De marges instellen

Bij **Marges** staat **Normaal** op 18 mm links en rechts. **Smal** zet ze op 7 mm, zodat er meer plaats is voor de planning. Met **Eigen** vul je zelf **Boven**, **Onder**, **Links** en **Rechts** in, van 3 tot 40 mm. Links en rechts tellen vanaf de rand van het blad. Boven en onder is het wit tussen de groene band en de kop of de voet. Heel wat printers drukken niet tot tegen de rand: kies bij smalle marges in het afdrukvenster van je browser "aanpassen aan pagina" als de randen wegvallen.

## Wat op het blad staat

Bovenaan van elk blad staan het logo van het bedrijf, de projectnaam en de naam van de planning. Op het eerste blad volgen de start, het geplande einde, de duur, de deadline van de oplevering, de basisplanning, het aantal verletdagen en de periode op dat blad. Is de planning te laat, dan staat de deadline in het rood. Daaronder staat de takenlijst met de Gantt, dan de legende. In de voet staan het bedrijf, het aantal regels, de afdrukdatum met je naam en het bladnummer. Een kritieke taak is donkerrood en krijgt een **K**.
