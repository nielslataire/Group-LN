# Planning: alle schermen en vensters, met klikpad (stand 04/12/2026)

Werklijst om de opmaak te verfijnen. Elk onderdeel heeft een nummer: noem dat nummer als je iets wil laten aanpassen ("pas 4.7 aan").
Werk je een punt af, zet dan een x tussen de haakjes.

## 0. Voor je begint

- Herstart de app en druk op **Ctrl+F5**.
- Testproject: **81 (Residentie Hofstede)** → https://localhost:7046/Projects/81/Planning
- Na iets wat gegevens wijzigt: klik op **Ongedaan maken** in de blauwe balk bovenaan. Doe dat meteen, na herladen kan het niet meer.
- ⚠️ Je lokale app werkt op dezelfde database als productie. **Niet bevestigen:** Versturen (mail), Markeren van schijven, Toepassen van een projectsjabloon, Importeren.
- **Gsm of tablet nabootsen:** F12, daarna Ctrl+Shift+M. Zet de breedte op 390 (gsm) of 1024 (tablet) en herlaad de pagina. Voor aanraakopmaak kies je een toestel zoals iPad uit de lijst.

### Al opgevallen, om mee te beginnen
- [ ] **Sjabloon toepassen** staat scheef (4.2). Jij maakt er een volledig scherm van.
- [ ] Werkbalk op 1440 px: **Basis vastleggen** valt op een tweede regel (1.7).
- [ ] Fasenamen worden afgekapt in de takenlijst (1.8).
- [ ] **Per aannemer › Afdrukken** geeft een kale lijst, niet in de huisstijl (5.6).
- [ ] De selectiebalk ligt over de legende (2.8).

## 1. De pagina Planning

- [ ] **1.1 Lege planning** — Open een project zonder planning: Projecten → kies een ander project → in het projectmenu **Planning**.
- [ ] **1.2 Tabs bovenaan** — Project 81, bovenaan links: **Hoofdplanning**, **Per aannemer**, **+ Planning**. Tabs per bouwdeel en **Globaal** zie je pas als er een tweede planning is (3.8).
- [ ] **1.3 Knoppen rechtsboven** — **Fase**, **Taak toevoegen**, **Importeren**, **Sjablonen** en het tandwiel.
- [ ] **1.4 Kop** — De kaart **Bouwplanning** met "Geldt voor" en de kerncijfers. Klik op **alle tonen** voor de volledige lijst eenheden.
- [ ] **1.5 Label ALLEEN LEZEN** — Meld aan met een gebruiker die op Planning enkel leesrecht heeft. Het label staat naast de titel.
- [ ] **1.6 Meldingen onder de kop** — Op project 81 staan "Geen feestdagen en bouwverlof voor 2028" en "1 aandachtspunt". Klik op **Tonen** om de lijst met **Toon taak** te zien.
- [ ] **1.7 Werkbalk** — Boven de grafiek: **Dag, Week, Maand, Alles**, **Kritiek pad**, **Verlet**, **Begin**, **Vandaag**, **Fases inklappen**, **Afdrukken**, **Volledig scherm**, **Basis vastleggen**. Klik elk eens aan en uit.
- [ ] **1.8 Takenlijst** — Sleep de rand tussen lijst en grafiek naar links en rechts. Dubbelklik op de rand voor de compacte stand.
- [ ] **1.9 Bewerken in de cel** — Klik in de lijst op een naam, een duur of een voorganger. Druk op **Esc** om niets te wijzigen.
- [ ] **1.10 Rij verslepen** — Wijs een rij aan, pak ⋮⋮ links van de naam en sleep. Let op de lijn die de nieuwe plaats toont. Druk op **Esc**.
- [ ] **1.11 Grafiek en legende** — Bekijk balken, fasebalken, pijlen, muntjes (schijven) en de legende onderaan. Bij **Alles** zie je ook de rode deadlinelijn.
- [ ] **1.12 Basisplanning** — Klik **Basis vastleggen** en bevestig. Er verschijnt een knop **Basisplanning**. Versleep daarna een balk: je ziet grijze lijnen en +dagen. Dit blijft bewaard; enkel op het testproject doen.
- [ ] **1.13 Volledig scherm** — Klik **Volledig scherm**, sluit met **Esc**.

## 2. Wat boven de planning zweeft

- [ ] **2.1 Rijmenu** — Klik **⋯** achter een taak, of rechtsklik op een balk. Bekijk ook het menu bij een fase.
- [ ] **2.2 Menu Sjablonen** — Klik rechtsboven **Sjablonen**.
- [ ] **2.3 Fiche bij een balk** — Houd de muis een halve seconde stil op een taakbalk, daarna op een fasebalk.
- [ ] **2.4 Sleeplabel** — Sleep een balk, de rechterrand, het voortgangsstreepje of een fasebalk. Druk op **Esc** vóór je loslaat.
- [ ] **2.5 Bolletjes en stippellijn** — Muis op een taak, sleep een bolletje naar een andere taak. Kijk ook naar het rode kader op een fase. Druk op **Esc**.
- [ ] **2.6 Pil "Opslaan en doorrekenen"** — Versleep een balk en laat los: onderaan verschijnt ze even. Daarna **Ongedaan maken**.
- [ ] **2.7 Blauwe wijzigingsbalk** — Verschijnt bovenaan na 2.6.
- [ ] **2.8 Selectiebalk** — Vink vooraan twee rijen aan. Bekijk ze ook op een smaller venster (enkel pictogrammen). Sluit met **Esc**.
- [ ] **2.9 Melding rechtsboven (toast)** — Sleep een taak met een voorganger ver naar links: "De taak kan niet verschuiven".
- [ ] **2.10 Rode foutmelding** — Klik in de rij **1.1** op de kolom Voorgangers, typ **2.1** en Enter. Dat maakt een kring; er wordt niets bewaard.

## 3. Het zijpaneel (schuift rechts open)

- [ ] **3.1 Taak bewerken** — Klik op een taakbalk. Scrol tot onderaan. Sluit met **Annuleren**.
- [ ] **3.2 Keuzelijst Beperking en datumkiezer** — In 3.1: kies **Niet eerder beginnen dan**, open de datum.
- [ ] **3.3 Voorganger zoeken** — In 3.1: knop **Kies uit de lijst** onder Voorgangers.
- [ ] **3.4 Uitvoerder en verantwoordelijke** — In 3.1: open beide keuzelijsten.
- [ ] **3.5 Schijven en trajectmijlpaal** — In 3.1 onderaan: **Koppeling met schijven** en **Koppeling met trajectmijlpaal**.
- [ ] **3.6 Fase bewerken** — Klik op een fasebalk. Onderaan **Budgetlot** en **Telt mee voor de fysieke voortgang**.
- [ ] **3.7 Nieuwe taak en nieuwe fase** — Knoppen **Taak toevoegen** en **Fase** rechtsboven. **Annuleren**.
- [ ] **3.8 Planning toevoegen** — Knop **+ Planning**. Wil je de tabs (1.2), het globale overzicht en de estafette zien, voeg ze dan echt toe en verwijder ze nadien via 3.9.
- [ ] **3.9 Planning instellen** — Het tandwiel rechtsboven, of **⋯** naast de titel Bouwplanning. Hier zit ook verwijderen.

## 4. Vensters (modals)

- [ ] **4.1 Projectsjabloon toepassen** — **Sjablonen** → **Projectsjabloon** → kies **Appartementsgebouw**. Scrol links en bekijk rechts "Wat er gebeurt". Wissel ook tussen **Eén planning voor het gebouw** en **Per eenheid**, en open **Woningen zelf indelen**. Sluit met het kruisje.
- [ ] **4.1b Projectsjabloon met AI** — Zelfde venster: typ een beschrijving, klik **Laat de AI een voorstel doen** of **Pas de planning aan de beschrijving aan**. Dit is een echte, betalende aanroep.
- [ ] **4.2 Sjabloon toepassen** — **Sjablonen** → **Sjabloon**. Sluit met **Annuleren**.
- [ ] **4.3 Bewaren als sjabloon** — **Sjablonen** → **Als sjabloon**. **Annuleren**.
- [ ] **4.4 Importeren, stap Bestand** — Knop **Importeren**.
- [ ] **4.5 Importeren, stappen Controle, Uitvoerders, Opties** — In 4.4 kies je `docs/voortgang/testbestanden/planning-voorbeeld.xml`, daarna telkens **Volgende**. Stop vóór **Importeren**.
- [ ] **4.6 Planning afdrukken** — Werkbalk **Afdrukken**. Wissel papier, schaal en marges, klik **Vergroten** op het voorbeeld, en **Download PDF** voor het laad- en downloadscherm.
- [ ] **4.7 Voorganger** — Klik op een pijl in de grafiek (op Dag, Week of Maand). **Annuleren**.
- [ ] **4.8 Verschuiven** — Vink rijen aan → **Verschuiven…**
- [ ] **4.9 Uitvoerder kiezen** — Vink rijen aan → **Uitvoerder…** (je hebt dit nodig voor deel 5).
- [ ] **4.10 In een nieuwe fase** — Vink rijen aan → **In nieuwe fase…**
- [ ] **4.11 Bevestiging verwijderen** — Rijmenu → **Verwijderen…** → **Annuleren**. Zelfde venster bij een selectie, bij **Verwijderen** in 4.7 en bij **Basis vastleggen**.
- [ ] **4.12 Vraagt actie: kader en venster Afvinken** — Open taak 1.1, kies Beperking **Moet beginnen op** met een datum in het verleden, bijvoorbeeld 02/11/2026, en **Opslaan**. Boven de planning verschijnt "Planning loopt achter". Klik **Afvinken tot vandaag…**, bekijk, **Annuleren**. Daarna **Ongedaan maken**.
- [ ] **4.13 Vraagt actie: schijven markeren** — Klik het rondje vóór **1.2 Werf inrichten**. Klik daarna **Markeren…**, bekijk, **Annuleren** (niet bevestigen). Daarna **Ongedaan maken**.
- [ ] **4.14 Iemand anders wijzigde intussen** — Open de planning in twee browservensters. Wijzig in venster A de duur van een taak. Wijzig daarna in venster B een **andere** taak: "Geen conflict". Herhaal met **dezelfde** taak: keuze Hun waarde of De jouwe.
- [ ] **4.15 Planning naar de aannemer sturen** — Eerst 4.9, dan deel 5 → **Sturen naar aannemer**. Bekijk het venster en **Pdf bekijken**. Sluit met **Annuleren**.

## 5. Per aannemer

Hiervoor moet minstens één taak een uitvoerder hebben (4.9). Zonder zie je enkel 5.1.

- [ ] **5.1 Zonder uitvoerders** — Tab **Per aannemer** vóór je iemand toewijst.
- [ ] **5.2 Per taak** — Tab **Per aannemer**. Zet de schakelaars **Voorgaande taken van anderen tonen** en **Enkel vanaf vandaag** aan en uit.
- [ ] **5.3 Selectielijst** — Klik op het veld **Aannemers**.
- [ ] **5.4 Eén rij per aannemer** — Knop **1 rij per aannemer**, schaal **Alles**.
- [ ] **5.5 Menu Kiezen en venster Toewijzen** — Bij de groep **Geen uitvoerder**: **Kiezen** bij een taak, en **Toewijzen** bij de groep. Sluit zonder te kiezen.
- [ ] **5.6 Afdrukken** — Knop **Afdrukken** in deze weergave (opent een nieuw tabblad).

## 6. Gsm (390 breed) en tablet (1024 breed)

- [ ] **6.1 Week** — Open de planning op 390. Wil je "te laat" en "vandaag" zien, doe dan eerst de stap met de datum uit 4.12.
- [ ] **6.2 Lijst** — Knop **Lijst**, klap een fase open.
- [ ] **6.3 Tijdlijn** — Knop **Tijdlijn**.
- [ ] **6.4 Blad Planning kiezen** — Tik op **Hoofdplanning** boven de knoppen.
- [ ] **6.5 Taakblad** — Tik op een taak. Bekijk ook **Verschuiven** met − en +, en sluit met **Annuleren**.
- [ ] **6.6 Snelbalk onderaan en Meer** — **Vandaag, Verletdag, Taak, Meer**. In **Meer**: Fase toevoegen, Afdrukken, Per aannemer, Basis vastleggen, Importeren, Sjablonen, Instellen, Projectgegevens.
- [ ] **6.7 Blad Sjablonen** — **Meer** → **Sjablonen**.
- [ ] **6.8 Vensters op gsm** — Herhaal 3.7, 4.4 en 4.6 op 390.
- [ ] **6.9 Tablet** — Op 1024: smalle takenlijst, knop **Lijst uitklappen**, snelknoppen rechts, 2.8, en het rijmenu → **Voorganger trekken**.

## 7. Wat uit de planning komt

- [ ] **7.1 PDF van de planning** — 4.6 → **Download PDF**. Probeer A3 en A4, en schaal Week (meerdere bladen).
- [ ] **7.2 PDF voor de aannemer** — 4.15 → **Pdf bekijken**.
- [ ] **7.3 Mail naar de aannemer** — 4.15: zet bij **Aan** enkel je eigen adres en klik **Versturen**.
- [ ] **7.4 Excel** — **Sjablonen** → **Exporteren naar Excel**.
- [ ] **7.5 Deadlinewaarschuwing per mail** — Niet te openen: ze vertrekt enkel automatisch vanaf de server.

## 8. Instellingen

- [ ] **8.1 Kaarten** — https://localhost:7046/Instellingen: kaarten Planningssjablonen en Projectsjablonen.
- [ ] **8.2 Planningssjablonen, lijst** — https://localhost:7046/Instellingen/Planningssjablonen, ook het menu van een rij.
- [ ] **8.3 Planningssjabloon bewerken** — Klik **Appartementsgebouw**. Bekijk blokken, taakregels, **Norm**, rechts **Voorbeeld** en **Proefdraaien**, en een blok in- en uitklappen.
- [ ] **8.4 Venster Voorganger kiezen** — In 8.3: **+ voorganger** bij een taak, daarna **Klaar**.
- [ ] **8.5 Venster Wijzigingen bewaren?** — In 8.3: wijzig een naam en klik de terugpijl. Kies niet bewaren.
- [ ] **8.6 Nieuw planningssjabloon** — Lijst → **Nieuw sjabloon**. Niet opslaan.
- [ ] **8.7 Projectsjablonen, lijst en bewerken** — https://localhost:7046/Instellingen/Projectsjablonen, open er een. Niet opslaan.
- [ ] **8.8 Verlofdagen** — https://localhost:7046/Instellingen/Vacationdays
- [ ] **8.9 Weerverlet** — https://localhost:7046/Projecten/Weather
- [ ] **8.10 Schijvensjabloon, "Code in planning"** — https://localhost:7046/Instellingen/Schijvensjablonen, open er een. Niet opslaan.

## 9. Planning op andere pagina's

- [ ] **9.1 Projectenlijst** — https://localhost:7046/Projecten/Index: de planningsregel onderaan de projectkaart.
- [ ] **9.2 Projectpagina** — https://localhost:7046/Projecten/Detail?projectid=81: de planningsregel met **Open de planning**, eventueel de melding "Planning te laat" of "Krappe planning", en het blok **Projectsjabloon**.
- [ ] **9.3 Projectpagina op gsm** — Zelfde adres op 390: knop **Planning** in de snelbalk.
- [ ] **9.4 Dashboard** — https://localhost:7046/ : planningsregel op de werfkaart. De melding "planning te laat" verschijnt enkel als een planning voorbij haar deadline gaat.
- [ ] **9.5 Project bewerken, tabblad Planning** — https://localhost:7046/Projecten/Edit?projectid=81 → tab **Planning**. Niet opslaan.
- [ ] **9.6 Projectsjabloon bij een project** — Projecten → nieuw project: het blok om een projectsjabloon te kiezen. Niet opslaan.
- [ ] **9.7 Traject, venster mijlpaal** — https://localhost:7046/Projects/81/Traject → klik een mijlpaal → onder **PLANNING** het veld **Volgt de planning**. Sluit zonder opslaan.
- [ ] **9.8 Betalingsschijven** — https://localhost:7046/Projecten/PaymentStages?projectid=81: de planning onder elke schijf. De venster **Schijf bereikt** (klik op een bolletje) en **Werffoto kiezen**: niet bevestigen.
- [ ] **9.9 Betalingsgroep bewerken** — Vanuit 9.8: groep bewerken, venster **Sjabloon toepassen**. Niet opslaan.

## Bestanden voor de opmaak

- `CPMCore/wwwroot/css/gl-v2-projecten-planning.css` (pagina, vensters, gsm, tablet)
- `CPMCore/wwwroot/css/gl-v2/gantt.css` (grafiek, projectbreed)
- `CPMCore/wwwroot/css/gl-v2-instellingen-planningsjabloon.css`
- `CPMCore/Views/Projecten/Planning/IndexV2.cshtml` (pagina en vensters)
- `CPMCore/wwwroot/js/gl-v2-projecten-planning.js` (lijst, panelen en wat zweeft)
- `CPMCore/Documents/GlV2/PlanningDocumentV2.cs` en `ServiceCore/Planning/PlanningAfdruk.cs` (PDF)
- Ontwerp: `CPMCore/DESIGN.md` en `design-handoff/Menu en toast design updates – CRM Planning.html`
