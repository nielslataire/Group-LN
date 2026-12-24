---
title: Een Peppol-factuur van een leverancier inlezen
topic: facturatie-wijzigingen
role: Administratie · Boekhouding
device: Desktop · tablet
minutes: 3
updated: 2026-12-18
newsTag: Nieuw
related: inhoudingsplicht-controleren, project-leverancier-facturen
synonyms: peppol, ubl, xml, e-factuur, elektronische factuur, inkomende factuur, documentencentrum, dubbel, verlegging van heffing
description: een elektronische factuur van een leverancier (xml-bestand) inlezen in het Documentencentrum
intro: |
  Leveranciers sturen steeds vaker een elektronische factuur via Peppol. Dat is een xml-bestand met de PDF erin. Je leest zo'n bestand in het Documentencentrum in, en CPM haalt er zelf alle gegevens uit.
before: |
  Je hebt schrijfrecht op het Documentencentrum. Je hebt het xml-bestand van de leverancier (UBL) bij de hand.
faq:
  - q: Waarom krijg ik de melding dat het document al ingelezen is?
    a: CPM controleert het btw-nummer van de leverancier, het factuurnummer en het type. Bestaat die combinatie al bij hetzelfde facturatiebedrijf, dan maakt CPM geen tweede document en opent het de bestaande factuur.
  - q: Wat als het bestand niet leesbaar is?
    a: Dan staat er een melding dat het geen geldige elektronische factuur is. Vraag de leverancier het bestand opnieuw te sturen.
  - q: Waarom staat er een notitie "Let op" bij het document?
    a: De factuur is gericht aan een ander btw-nummer dan dat van het facturatiebedrijf dat je koos. Controleer of je het juiste bedrijf koos.
  - q: Wat is verlegging van heffing?
    a: De leverancier rekent geen btw aan, ook al is het een Belgische factuur. De btw leg jij zelf in je aangifte. CPM zet dat in de notitie van het document, zodat de boekhouding er rekening mee houdt.
  - q: Waarom kan ik de factuur enkel in een testdossier boeken?
    a: Dit is een testopstelling. CPM boekt enkel in het aparte Octopus-testdossier en weigert elk dossier van een facturatiebedrijf. Zo komt er niets in je echte boekhouding.
  - q: Hoe kies ik de rekening en de btw-code?
    a: CPM stelt ze voor. Bij een leverancier die je al boekte, zijn het dezelfde keuzes als vorige keer. Anders kiest CPM de rekening op basis van de omschrijving en de btw-code op basis van het percentage. Bij verlegging van heffing kiest CPM de code voor medecontractant. Je past alles aan voor je boekt.
  - q: Kan ik een boeking ongedaan maken?
    a: CPM kan dat niet in Octopus. Verwijder de boeking zelf in het testdossier. Klik daarna in CPM op **Boeking vergeten**, zodat je het document opnieuw kan boeken.
  - q: Hoe verwijder ik een ingelezen document?
    a: Klik bij het document op **Document verwijderen**. Het document en de bijlagen verdwijnen uit CPM. Een boeking in het testdossier blijft staan, dat zegt het venster er ook bij.
  - q: Hoe verwijder ik alle ingelezen Peppol-facturen in één keer?
    a: Vraag het script PEPPOL_testfacturen_verwijderen aan de beheerder. Het wist enkel facturen die via de Peppol-upload zijn ingelezen, met hun bijlagen en de onthouden keuzes. Andere documenten blijven staan.
  - q: Hoe wis ik wat CPM over een leverancier onthouden heeft?
    a: Klik bij het document op **Onthouden keuzes leverancier wissen**. De volgende factuur krijgt weer een nieuw voorstel.
  - q: Waar staat de PDF?
    a: De PDF zit in het xml-bestand en staat bij het document als bijlage. Het originele xml-bestand blijft ook bewaard.
---
## Het bestand inlezen

1. Open het **Documentencentrum**.
2. Klik op **Document uploaden**.
3. Sleep het xml-bestand in het vak of klik om het te kiezen.
4. Het **Facturatiebedrijf** hoef je niet te kiezen: CPM leest uit het xml-bestand aan wie de factuur gericht is en zoekt dat bedrijf op btw-nummer. Vindt CPM geen (of meerdere) bedrijven, dan krijg je een melding en kies je het facturatiebedrijf zelf.
5. Klik op **Document uploaden**.

Zodra je een xml-bestand kiest, verdwijnen de velden die je anders zelf invult. Leverancier, nummer, datum, vervaldatum en bedragen komen uit het bestand.

## Wat CPM voor je doet

CPM opent het nieuwe document en toont het zoals een andere inkomende factuur. Het document krijgt:

- de leverancier met btw-nummer, het factuurnummer, de factuurdatum en de vervaldatum
- het bedrag zonder btw, de btw en het totaal
- de PDF van de leverancier als bijlage, naast het originele xml-bestand
- de betalingsmededeling, het rekeningnummer van de leverancier en zijn referentie (bijvoorbeeld de werf). CPM bewaart ze apart, zodat ze later voor betaallijsten gebruikt kunnen worden
- een notitie met eventuele opmerkingen en afwijkingen

CPM start meteen de verrijking: ze zoekt het bijhorende project en contract, ook op de referentie van de leverancier. Hoort de factuur bij een project dat niet meer in uitvoering is, dan stelt CPM het toch voor, met een waarschuwing.

Heeft het gevonden project nog geen bouwheer (facturatiebedrijf), dan stelt CPM het ook voor, met de waarschuwing dat de bouwheer nog ingevuld moet worden. CPM koppelt zo'n project niet vanzelf: vul eerst de bouwheer in bij het project en start daarna **Verrijking starten** opnieuw.

Een creditnota herkent CPM zelf en zet het type op **Creditnota**.

## Boeken in het Octopus-testdossier

1. Open het ingelezen document. Rechts staat het blok **Peppol-factuur: boeken in testdossier**.
2. Klik op **Boeken in testdossier**.
3. Kijk na of het dagboek klopt en pas per regel de **Rekening** en de **Btw-code** aan als dat nodig is. Een regel met verlegging van heffing krijgt de code voor medecontractant.
4. Vink aan dat je in het testdossier boekt en klik op **Boeken in testdossier**.

CPM boekt de factuur met de PDF als bijlage. Kent het testdossier de leverancier nog niet, dan maakt CPM ze aan. Je keuzes onthoudt CPM per leverancier voor de volgende factuur. Een factuur kan maar één keer geboekt worden.

CPM stelt de rekening en de btw-code voor in deze volgorde:

1. wat je bij de vorige boeking van deze leverancier bevestigde;
2. wat het dossier van het facturatiebedrijf van de factuur eerder voor deze leverancier boekte. CPM leert per dossier, omdat elk dossier een eigen rekeningstelsel heeft. Die gegevens komen uit de Octopus-synchronisatie. Voor oudere boekingen kies je in het venster **Sync Octopus** een vroege **vanaf datum** (bijvoorbeeld 01/01/2025) en klik je op **Enkel boekingsgeschiedenis ophalen**. Dat bewaart alleen rekeningen en btw-codes en maakt geen facturen of bijlagen aan;
3. de omschrijving van de factuur;
4. een standaardrekening (604000).

Bij verlegging van heffing kiest CPM de medecontractantcode van 21 %, bij voorkeur die voor diensten.

## Let op

- Klopt iets niet in het bestand, bijvoorbeeld de regels tellen niet op tot het totaal, dan leest CPM het toch in en zet de afwijking in de notitie. Kijk die notitie na.
- Een bestand dat dezelfde factuur bevat, wordt nooit twee keer ingelezen.
- Inlezen boekt niets. Pas als je op **Boeken in testdossier** klikt, gaat de factuur naar Octopus.
- Een creditnota boekt CPM met negatieve bedragen.
