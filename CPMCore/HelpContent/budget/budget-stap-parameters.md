---
title: De percentages, de grondkost en de marges instellen
topic: budget
parent: eerste-budget
treeOrder: 7
treeLabel: Stap 7 · Parameters
role: Projectleider
device: Desktop · tablet
minutes: 8
updated: 2026-12-15
newsTag: Bijgewerkt
screens: budget-stap-7
synonyms: stap 7, parameters, recht van opstal, opstal, canon, grond verwerven, erelonen, architect, ingenieur, decennale, grondkost, aankoop grond, registratierechten, notaris, financiering, breyne, straight loan, onvoorzien, marge, makelaarscommissie
description: erelonen, verzekeringen, grondkost, financiering, marges en verkoopkosten
related: eerste-budget, budget-stap-activiteiten, budget-stap-verkoop, budget-meldingen
intro: |
  In stap 7 stel je de kosten in die geen bouwwerk zijn. Dat zijn erelonen, verzekeringen, de aankoop van de grond, de financiering en de
  marges. De meeste zijn percentages van de bouwkost uit stap 6.
before: |
  Stap 6 is ingevuld. De percentages rekenen op de bouwkost uit die stap.
faq:
  - q: Waar komen de standaardpercentages vandaan?
    a: Uit Instellingen, bij Bouwkost %. Je kunt ze hier voor dit budget aanpassen. Een leeg veld of een veld met 0 volgt de standaard.
  - q: Waarom staat EPB niet bij de erelonen?
    a: EPB, veiligheidscoördinatie en ventilatieverslaggeving staan als activiteit onder Lot 0 Algemeen in stap 6.
  - q: Wanneer kies ik Recht van opstal?
    a: Als je op de grond bouwt zonder ze eerst te kopen. De grondeigenaar verkoopt het grondaandeel per eenheid aan de kopers. Wat na x maanden nog niet verkocht is, koop je aan een vaste prijs.
  - q: Waarom is er geen grondmarge bij een recht van opstal?
    a: De grond is niet van jou. Je neemt enkel marge op de bouw.
  - q: Wat als ik meerdere stukken grond koop?
    a: Voeg voor elke akte een regel toe bij Aankopen. Elke akte krijgt eigen notariskosten.
  - q: Waarom krijg ik een waarschuwing bij een percentage?
    a: Het wijkt meer dan 50 % af van de standaard in Instellingen. Controleer of het klopt.
---
## De bouwkost en het totaal bekijken

![Erelonen, verzekeringen en andere percentages](/img/help/budget/budget-stap-parameters/1-erelonen-verzekeringen.png)

Bovenaan staan vier blokken: **Bouwkost activiteiten** (de basis voor de percentages), **Aantal eenheden**, **Liften** en **Totaal parameters**.
Onder elk percentage staat het bedrag in euro, bijvoorbeeld **= € 99.715**.

## Erelonen en verzekeringen invullen

1. Controleer de percentages bij **Erelonen & studies**: projectcoördinatie, architect, ingenieur, opmeting en sondering.
2. Controleer bij **Verzekeringen** de **Decennale gesloten ruwbouw** en de **ABR + plaatsbeschrijving**.
3. Pas een percentage aan als dit budget afwijkt van de standaard.

De decennale is de verzekering uit de Wet Peeters. Die schrijft een verzekering van 10 jaar verplicht voor. Een decennale van 0 % geeft een waarschuwing.

## Infrastructuur, liften en publiciteit invullen

Bij **Infrastructuur & liften** vul je een vast bedrag in voor de **Infrastructuur** en een bedrag **Lift per stuk**. Het aantal liften komt uit stap 1.
**Publiciteit** is een percentage van de totale verkoopprijs.

## De grond verwerven: aankoop of recht van opstal

Bovenaan de grond kies je bij **Verwervingswijze** tussen **Aankoop** en **Recht van opstal**. Bij een aankoop verandert er niets.

Bij een **recht van opstal** bouw je op grond die van de eigenaar blijft. Er verschijnt een kaart **Recht van opstal** met deze velden:

- **Aankoop na (x)**: het aantal maanden tot je de nog niet verkochte grond moet aankopen.
- **Aankoopprijs na x maanden**: de vaste prijs voor het hele perceel. Die verschilt van de gewone aankoopprijs.
- **Canon per jaar** en **Eenmalige vergoeding**: wat je aan de grondeigenaar betaalt. Laat je ze leeg, dan is er geen canon of vergoeding. De canon wordt niet geïndexeerd en loopt tot de aankoop.
- **Registratierecht opstalrecht**: een percentage op de canon over x maanden plus de eenmalige vergoeding. Laat je het leeg, dan is het 0 %. [VRAAG: welk registratierecht geldt voor de vestiging van een opstalrecht en wie berekent het?]
- **Aktekosten opstalrecht**: een bedrag in totaal, exclusief btw. CPM telt er 21 % btw bij.
- **Tussenscenario: niet tijdig verkocht**: het aandeel van de grond dat na x maanden nog aangekocht wordt. Standaard 50 %.
- **Financiering na aankoop**: het aantal maanden dat het aangekochte deel nog gefinancierd wordt. Leeg volgt de looptijd van de straight loan grond.

Bij een recht van opstal rekent CPM vier scenario's door:

| Scenario | Wat telt mee |
|---|---|
| **A · Klassieke aankoop** | Je koopt de grond meteen aan de gewone aankoopprijs, zoals bij een aankoop. |
| **B · Alles tijdig verkocht** | Canon, vergoeding, registratierecht en aktekosten van het opstalrecht. Geen aankoop en geen financiering van de grond. |
| **Tussenscenario** | Zoals B, plus de aankoop van het aandeel dat niet verkocht is: de aankoopprijs na x maanden, registratierechten, notaris en rente. |
| **C · Niets tijdig verkocht** | Zoals B, plus de aankoop van de hele grond. |

Het budget rekent met scenario B. Op stap 9 en in de interne PDF zie je alle scenario's naast elkaar. Bij een recht van opstal geldt er geen grondmarge.

## De grondkost invullen

![De kaart Grondkost](/img/help/budget/budget-stap-parameters/2-grondkost.png)

Bij een recht van opstal is deze kaart de gewone aankoop, die enkel voor scenario A telt.

1. Vul bij **Aankopen** een regel in per akte: een **Omschrijving**, de **Datum akte** en de **Aankoopprijs**.
2. Klik op **Toevoegen** voor een volgende akte. Met het icoon naast een regel kopieer of verwijder je ze.
3. Vul de **Registratierechten** in, als percentage van de totale aankoopprijs.
4. Vul de **Aktekosten per akte** in, exclusief btw. CPM vermenigvuldigt ze met het aantal akten.

De **Notaris — ereloon** berekent CPM zelf, volgens de wettelijke schaal plus 21 % btw. Je past het niet aan.
Rechts staat de **Berekening** met de totale grondkost en de grondkost per eenheid. Die kost telt mee in de totale kostprijs en in de grondwaarde in stap 8.
Is de aankoopprijs leeg, dan krijg je een waarschuwing.

## De financiering invullen

![Financiering, marges en verkoopkosten](/img/help/budget/budget-stap-parameters/3-financiering-marges.png)

Bij **Financiering** vul je per lening het percentage en de looptijd in maanden in:

- **Wet Breyne**
- **Straight loan gebouw**
- **Straight loan grond**

Vul ook de **Onvoorzien** in, als percentage. Een lening zonder aantal maanden is een fout.
**Wet Breyne** is de kost die de bank aanrekent voor het stellen van een bankwaarborg van 100 %. Een **straight loan** is een lening van de bank om de grond of het bouwwerk te financieren.
De kost van de **Wet Breyne** rekent op de bouwkost plus de erelonen en studies, samen maal 1,1. Zo dekt de waarborg ook de erelonen.
De **straight loan voor het gebouw** rekent op de bouwkost en telt maar de helft van de looptijd. Het krediet wordt namelijk geleidelijk opgenomen, dus er is gemiddeld maar de helft van het bedrag uitgeleend. Bij 18 maanden rekent CPM dus met 9 maanden rente.
De straight loan voor de grond rekent op de aankoopprijs van de grond, over de volledige looptijd.

## De marges invullen

Bij **Verkoop — marges** vul je drie percentages in:

- **Doelmarge op bouwkost**: de winst op de bouw, netto na verkoopkosten.
- **Marge op grondkost**: de winst op de grond, netto na verkoopkosten.
- **Waarde 2e grondzone**: de waarde van de tweede grondzone tegenover de eerste. CPM gebruikt ze om de grondkost te verdelen over de eenheden. Laat je ze leeg, dan rekent CPM met 20 %.

Een leeg veld volgt de standaard. Onder elk percentage staat het bedrag.

Op de financiering (Wet Breyne en de straight loans) neemt CPM geen marge. De financiering zit tegen kostprijs in de verkoopwaarde en alleen de overige kosten krijgen de marge.

## De verkoopkosten invullen

Bij **Verkoopkosten** vul je de **Makelaarscommissie** in, als percentage van de verkoopprijs per eenheid. De **Btw op commissie** staat vast op 21 %.
Vul bij **Overige verkoopkosten** een bedrag in voor zaken zoals een EPC of een keuring, per project.

Het kader rechts legt de btw uit. Op het grondaandeel is de btw niet aftrekbaar. Ze telt dus mee als kost. Op het bouwaandeel is ze aftrekbaar. Dan telt alleen de commissie zonder btw mee.
De verdeling tussen grond en bouw komt uit stap 8.

## Resultaat

CPM rekent de bedragen meteen uit. Klik onderaan op **Opslaan & volgende: Verkoop**.

## Let op

- Een percentage dat meer dan 50 % afwijkt van Instellingen geeft een waarschuwing.
- Een lening zonder aantal maanden is een fout. Je kunt dan niet afronden.
