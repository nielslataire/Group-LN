# Planning in de echte app uitproberen (C1, 28/11/2026)

Doel: één keer systematisch doorlopen wat tot nu toe enkel met unit-tests gecontroleerd is. Gebruik een testproject (bv. project 79 of 81). Vink af wat klopt en noteer wat niet klopt (scherm, wat je deed, wat je verwachtte). Vóór je begint: migraties tot en met 170 gedraaid, app herstart, Ctrl+F5.

## 1. Rechten
- [ ] Gebruiker met alleen leesrecht: ziet de planning, geen knoppen om te wijzigen, geen menu "Sjabloon", "Importeren", "Fase", "Taak toevoegen".
- [ ] Gebruiker met schrijfrecht: kan toevoegen, wijzigen, slepen en verwijderen.
- [ ] Gebruiker zonder recht op Planningssjablonen: ziet Instellingen › Planningssjablonen niet.

## 2. Taken en fases
- [ ] Fase en taak toevoegen, naam en duur inline wijzigen; WBS-nummers kloppen.
- [ ] Taak verplaatsen (slepen of menu) en fase inklappen/uitklappen.
- [ ] Taak verwijderen: vraagt bevestiging; voorgangers van andere taken blijven kloppen.
- [ ] Een taak met een onbestaande voorganger (bv. 9.9): er verschijnt een opvallende melding in het midden, geen toast rechtsonder; ze sluit met het kruisje of Esc.

## 3. Voorgangers en rekenregels
- [ ] Voorganger FS, SS, FF, SF met wachttijd: start- en einddatum volgen.
- [ ] Een kring (A wacht op B, B op A) wordt geweigerd met een duidelijke melding.
- [ ] Voorgangers uit een andere planning (`Woning 1:3.2`, `H:1.1`) in het veld Voorgangers.
- [ ] Estafette: de schakelaar "Wacht op dezelfde taak in …" in het taakpaneel; een taak waar je ze niet aanzet wacht niet op de vorige woning.

## 4. Kalender, weer en deadline
- [ ] Weekend en feestdagen tellen niet mee; verlof van het project (Projecten › Weather) verschuift taken.
- [ ] Slecht-weerdagen ("verlet") schuiven buitentaken op; binnentaken niet.
- [ ] Deadline (oplevering/uitvoeringstermijn): de marge of overschrijding staat bovenaan de planning; verleng een taak tot de deadline overschreden wordt en controleer de waarschuwing.
- [ ] Klantdetail: waarschuwing als het project geen weerstation heeft (C3, nog niet gebouwd: noteer of je het mist).

## 5. Sjablonen en projectsjabloon (nieuw sinds 22/11)
- [ ] Projectsjabloon "Appartementsgebouw": "Eén planning voor het gebouw" staat standaard aan; "Woningen per planning" staat er niet.
- [ ] Projectsjabloon "Woning": "Woningen per planning" en "Woningen zelf indelen" zijn er wel.
- [ ] Per betalingsgroep met schijven staat bij "Wat er gebeurt" wat ongemoeid blijft en waarom, met het aantal schijven van de groep en van het sjabloon.
- [ ] Gevelafwerking (pleister, hout, aluminium): per keuze een taak in Gevel en buitenschrijnwerk, in de volgorde stenen gevel, pleister, hout of aluminium.
- [ ] Toepassen met "Vervang": de oude planning verdwijnt en de schijven hangen weer aan de nieuwe taken.

## 5b. Schijven en traject
- [ ] Taak klaar zetten: de vraag of de schijf bereikt is verschijnt; bevestigen markeert de eenheden.
- [ ] Een mijlpaal van één woning volgt enkel de planning van die woning.
- [ ] Een trajectmijlpaal koppelen aan een taak (vanuit de planning) en omgekeerd (vanuit het Traject: C4, nog niet gebouwd: noteer of je het mist).

## 6. Import en uitvoerders
- [ ] MS Project-XML inlezen: koppeling van resources enkel met aannemers met een contract in het project.
- [ ] Uitvoerder kiezen bij een fase en taak (zoekveld); een taak erft van haar fase.
- [ ] Tab "Per aannemer": toont enkel de taken van die aannemer.

## 7. Afdrukken en weergave
- [ ] Afdrukken, tab Globaal (alle plannings), inklappen van fases, Gantt schalen (dag/week/maand).
- [ ] Op een tablet of smal scherm: bruikbaar, niets valt weg.

Resultaat: noteer afwijkingen hieronder of in `PLANNING_VOORTGANG.md`.

## 8. Afdrukken (30/11/2026)
- [ ] Venster Afdrukken: animatie in het voorbeeldkader tijdens het laden.
- [ ] Download PDF: voortgangsscherm, daarna het bestand en de knoppen Opnieuw downloaden en Terug naar de afdruk (ook in de geïnstalleerde app en op een tablet).
- [ ] Groot logo zonder bedrijfsnaam op elk blad; lettertypes juist.
- [ ] Vaste schaal Week: geen bladen zonder balken.
- [ ] A4 staand, eigen marges, eigen periode, enkel fases, tab Globaal.
- [ ] Projectsjabloon opnieuw toepassen met Vervang: pleisterwerk = 2 dagen × aantal appartementen.

## 9. Deadlinewaarschuwingen (01/12/2026)
Eerst migratie `177_PlanningDeadlineStatus.sql` draaien.
- [ ] Maak een planning te laat (korte uitvoeringstermijn of lange taak): dashboard projectleider toont de melding bij Actie vereist, belletje telt mee, Bekijk opent de planning.
- [ ] Marge 10 werkdagen of minder: melding bij Op te lossen.
- [ ] Snooze op een planningsmelding, ook bij te laat.
- [ ] Projectdetail: melding onder de planningsregel.
- [ ] Koper met eigen uitvoeringstermijn en een woning met eigen planning: de melding noemt de koper en zijn planning.
- [ ] Project op Opgeleverd of Stopgezet: geen melding meer (na een wijziging of de dagelijkse controle).
- [ ] Mail (zet lokaal `Planning:DeadlineMail` op true, of test op de server): één mail per project aan de projectleider, knop Open de planning werkt; geen tweede mail zonder wijziging.

## 10. Dashboard projectleider (design 1d, 01/12/2026)
- [ ] Elke werfkaart: einde → deadline, chip in de juiste kleur, tijdsbalk met vandaag en deadline (vergelijk met de planning zelf).
- [ ] Project zonder planning: "Planning maken"; zonder uitvoeringstermijn: "Deadline instellen". Beide links werken, de rest van de kaart opent het project.
- [ ] Fysiek: gouden streepje en "op schema" of "loopt x % achter"; zijn die percentages geloofwaardig?
- [ ] KPI Achterstallig: aantal en projecten kloppen; klik opent de planning.
- [ ] Rangschikken: standaard minste marge eerst; eigen volgorde slepen en bewaren; naam en opleverdatum; keuze blijft na herladen.
- [ ] Speldje losmaken werkt nog op de kaart.
- [ ] Meldingen: planning te laat staat bovenaan in rood.
- [ ] Projectenlijst: kaarten zijn nog aanklikbaar en tonen de termijnlijn, ook na "Laad meer" en bij eigen projecten; laadt de lijst vlot?
- [ ] Gsm en tablet: kaart en keuzemenu.
- [ ] Laadt het dashboard vlot (elke planning wordt doorgerekend)?

## 11. AI-voorstel bij het projectsjabloon (E2, 01/12/2026)
- [ ] Planning › Projectsjabloon: beschrijf een echt project en vraag het voorstel; sjabloon, bouwlagen, kelder, dak en terrassen kloppen.
- [ ] De controle van de duur verschijnt onder het voorstel.
- [ ] Probeer enkele echte beschrijvingen; noteer wat fout gaat.

## 12. Planning aanpassen aan een beschrijving (01/12/2026)
Eerst migratie `178_PlanningSjabloonTaak_Norm.sql` draaien.
- [ ] Instellingen › Planningssjablonen › Appartementsgebouw: **kijk de normen na**; wijzig er een, bewaar en open opnieuw.
- [ ] Projectsjabloon op een testproject, gebouw met één planning: het blok verschijnt met een oppervlakte per bouwlaag.
- [ ] Oppervlakte aanpassen (bv. verdieping onder het dak kleiner) verandert de duren in "Alle taken met hun duur".
- [ ] Beschrijving invullen en "Pas de planning aan" : teller loopt, voorstel verschijnt.
- [ ] Vinkjes aan en uit: duur bovenaan rekent mee. Volgorde en nieuwe taken staan uit.
- [ ] Toepassen: de planning heeft de duren, weggelaten taken ontbreken, aangevinkte nieuwe taken staan erin.
- [ ] Het sjabloon zelf is ongewijzigd.
- [ ] Zonder voorstel toepassen: planning zoals vroeger (vaste duren).
- [ ] Hertest 01/12: oppervlaktes verschillen per verdieping; na "Pas de planning aan" staan kelder, dak en gevel zoals in je tekst; vloerplaat blijft; geen nieuwe taken voor dak, gevel of parking.

## 14. Een hele fase slepen (03/12/2026, branch planning-d6-fase-slepen)
- [ ] Sleep een fasebalk naar rechts: de balken erin bewegen mee; na loslaten starten de taken het getoonde aantal werkdagen later.
- [ ] Sleep naar links tot voorbij een voorganger buiten de fase: de melding noemt de echte startdatum.
- [ ] Deelfase slepen; fase met afgeronde taken (die blijven staan).
- [ ] Ongedaan maken zet alles in één keer terug. Esc tijdens het slepen annuleert.
- [ ] Pijltjes links en rechts op een fasebalk. Klikken zonder slepen opent nog altijd de fase.

- [ ] Hertest: de fasebalk is over de hele rijhoogte te grijpen; ernaast slepen verschuift nog altijd de kalender.
- [ ] Taak verschuiven, duur trekken, voortgang, afvinken, naam en duur in de lijst: meteen zichtbaar, pil "Opslaan en doorrekenen" onderaan, daarna schuiven de opvolgers.
- [ ] Twee keer snel na elkaar slepen: geen melding "Planning herladen".
- [ ] Sleep een fase en een taak vóór hun voorganger: de balk blijft op de grens staan, het label zegt waarop ze wacht, en na het bewaren verspringt er niets.
- [ ] Netwerk uit (of server stoppen) en slepen: de balk springt terug met een melding.

## 13. Knop Toepassen, bouwregels en rendementen (03/12/2026)
Script 179 is gedraaid. Draai nog `180_Planningssjabloon_Rendementen.sql` en herstart de app.
- [ ] Projectsjabloon met "Bestaande planning eerst verwijderen": Toepassen toont de bevestiging; **Annuleren** laat de knop bruikbaar.
- [ ] Na toepassen het venster opnieuw openen: de knop heet weer **Toepassen**.
- [ ] Zelfde voor de andere vensters van de planning: sjabloon toepassen, sjabloon bewaren, afvinken/toewijzen.
- [ ] Toepassen met voorstel (project 81): metselwerk per verdieping 13 tot 17 dagen, chape 8, vloerverwarming ongeveer 13, einde rond 401 werkdagen (termijn 420).
- [ ] Opmeting buitenschrijnwerk na het gevelmetselwerk; ramen 40 werkdagen later.
- [ ] Omgevingswerken starten na de chape; opkuis na alle afwerking.
- [ ] Na script 181: leidingen starten direct na het dak (tijdens de wachttijd van de ramen), pleisterwerk na de ramen, afwerking elektriciteit en verwarmingstoestellen na de chape.
- [ ] Na script 182: gevelpleister/hout/aluminium na de ramen; omgevingswerken pas na het einde ervan; pleisterwerk wacht er niet op.
- [ ] Verkaveling, planning per woning: metselwerk volgt de oppervlakte van de woning; een woning zonder oppervlakte houdt de vaste duren.
- [ ] Melding "Geen feestdagen en bouwverlof voor 2028"; na invullen bij Verlofdagen verdwijnt ze en schuift de planning.
- [ ] Afdruk met schaal Week: geen bijna lege bladen; zonder verlofdagen een rode regel in de voet.

## 15. Voorgangers trekken (04/12/2026, branch planning-d6-voorgangers-trekken)
Herstart de app en ververs met Ctrl+F5. Geen script nodig.
- [ ] Met de muis over een taak: een bolletje voor en na de balk. Niet bij een fase, niet in het globale overzicht.
- [ ] Rechtse bolletje naar een andere taak: de pijl staat er meteen, de taak schuift na de voorganger, onderaan "Opslaan en doorrekenen".
- [ ] Linkse bolletje: "begint samen met"; in de kolom Voorgangers staat bv. 1.1SS.
- [ ] Loslaten op de rij in de lijst werkt ook.
- [ ] Rood kader: op een fase, op een taak die al wacht, of als er een kring zou ontstaan.
- [ ] Tot aan de onder- of rechterrand slepen: de planning schuift mee.
- [ ] Esc of loslaten naast de rijen: niets verandert.
- [ ] Een taak die je eerder versleept hebt (Niet eerder beginnen dan) en later staat: melding waarom ze niet aansluit.
- [ ] Ongedaan maken haalt de nieuwe voorganger weer weg.
- [ ] Verlengen aan de rechterrand en verschuiven werken nog zoals voordien.
- [ ] Pijlen staan op Dag, Week en Maand, en zijn op alle drie aanklikbaar. Is Maand niet te druk?
- [ ] Muis op een pijl: ze wordt dikker. Klik: venster **Voorganger** met de juiste zin, soort en wachttijd.
- [ ] Soort en wachttijd wijzigen en opslaan: de kolom Voorgangers en de data volgen. Probeer ook FF en een negatieve wachttijd.
- [ ] **Verwijderen**: eerst de bevestiging. Annuleren brengt je terug in het venster; bevestigen haalt de pijl weg; Ongedaan maken zet ze terug.
- [ ] Pijlen die over elkaar lopen: klopt de zin in het venster met de pijl die je bedoelde?
- [ ] Tablet: ⋯ › **Voorganger trekken**, bolletje met de vinger naar een andere taak slepen; op een pijl tikken opent het venster.

## 16. Meerdere rijen, samenvoegen en tablet (04/12/2026, branch planning-d6-rest)
Herstart de app en ververs met Ctrl+F5. Geen script nodig.
- [ ] Vakje vooraan bij een rij; Shift neemt een reeks mee; vakje bij WBS neemt alles; Esc wist.
- [ ] Voltooid, 50 %, Volgens schema: meteen zichtbaar, en Ongedaan maken zet alles in een keer terug.
- [ ] Omhoog, Omlaag, Inspringen, Uitspringen met meerdere rijen: de volgorde onderling blijft.
- [ ] Verschuiven +5 en -3; een afgeronde taak blijft staan.
- [ ] Uitvoerder op een fase: de taken erin nemen hem over. Controleer in Per aannemer.
- [ ] In nieuwe fase: de fase komt op de plaats van de eerste rij; Ongedaan maken verwijdert ze weer.
- [ ] Verwijderen: eerst de bevestiging; Annuleren doet niets.
- [ ] Samenvoegen: open dezelfde planning in twee browservensters. Wijzig in A taak 1, daarna in B taak 2: B krijgt het venster, "Geen conflict", Samenvoegen houdt beide.
- [ ] Zelfde taak in beide: keuze Hun waarde of De jouwe; probeer ze alle twee, en ook Hun versie bekijken.
- [ ] A verwijdert een taak, B wijzigt ze: enkel Hun waarde.
- [ ] Tablet (of venster 1000 breed): smalle lijst, knop Lijst uitklappen, rand verslepen met de vinger, vakjes zichtbaar.
- [ ] Tablet liggend: de snelknoppen rechts staan wit op groen (ook op andere pagina's).

## 17. Mailen naar de aannemer, fiche en alleen lezen (04/12/2026, branch planning-d6-rest)
Herstart de app en ververs met Ctrl+F5. Geen script nodig.
**Let op: Versturen mailt echt, ook vanaf je eigen pc. Vervang het ingevulde adres eerst door je eigen adres.**
- [ ] Per aannemer › Sturen naar aannemer: de juiste aannemer, en bij Aan de contactpersoon van het contract.
- [ ] Pdf bekijken: enkel zijn taken en fases; "Vooraf: ..." zonder naam van de andere partij; geen kritiek pad, deadline of schijven.
- [ ] Beide schakelaars veranderen de pdf.
- [ ] Versturen naar je eigen adres: mail komt aan van de werfleider (of het algemene adres), met de pdf.
- [ ] Een ongeldig adres geeft een melding en verstuurt niets.
- [ ] Muis even op een balk: het kaartje klopt; weg bij klikken, slepen en scrollen.
- [ ] Met een gebruiker zonder schrijfrecht: label ALLEEN LEZEN, geen knop Sturen naar aannemer.
