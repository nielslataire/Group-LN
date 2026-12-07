# Planning afwerken (design-handoff punt 69)

Bron: `design-handoff/Menu en toast design updates – CRM Planning afwerking.html`, schermen 69a tot 69m. Branch `planning-69`.
Uitpakken van het ontwerp: de template staat als JSON-string op de regel na `<script type="__bundler/template">`.

Status: `[ ]` open, `[x]` gebouwd, `[c]` gebouwd en in de echte app nagekeken.

| | Scherm | Kern van de wijziging |
|---|---|---|
| [c] | 69a hoofdscherm | Twee compacte meldingen (Invullen, Tonen); wijzigingsbalk wordt melding linksonder; kop op één regel met chips Geldt voor; even hoge kerncijfers, "start over …", verlet goud zonder weerstation; werkbalk links kijken, rechts navigeren en acties, volledig scherm en afdrukken als icoon, Vandaag grijs vóór de start; rijen 32 px, fases getint, schijfmuntje met teller, K, groene rand bij gekozen; Gantt: namen, muntje op einde, even weeknummers |
| [c] | 69b per aannemer | Tweede schakelaar weg; fase onder taaknaam; groepskop met kleur, aantal, periode, contractstand, Toewijzen; taken van anderen grijs gearceerd "vóór x"; zonder uitvoerder grijs in Gantt; legende |
| [c] | 69c importeren | Vinkjes en "Stap x van 5"; Volgende grijs zonder bestand; "Alles kan mee", chips enkel bij let op/fout; niet-overnemen inklapbaar; uitvoerders met voortgang, filter, zoeken, lijst met projectleveranciers en "Niet koppelen"; opties met keuzekaarten, eenheden per verdieping, Vervangen rood; resultaatstap |
| [c] | 69d sjablonen | Menu "Als sjabloon bewaren" + scheidingslijn; bewaren-modal met samenvatting; Sjabloon toepassen 780 breed met tabel per eenheid; variant zonder vragen met hoofdplanning bovenaan |
| [c] | 69e projectsjabloon | Eigen scherm: stappenbalk, 6 stappen onder elkaar, rechts "Wat er gebeurt", vaste voetbalk |
| [c] | 69f afdrukken | Groepen Pagina, Inhoud, Tonen; kolommen als chips; melding met voorstel "Enkel fases" |
| [c] | 69g zijpanelen | Feitenkaart; groepen Wanneer, Uitvoering, Koppelingen, Opvolging; schijven als chips met "+ Schijf" (fout: lijst 4x); voorgangers als chips; voortgang 5 knoppen; nieuwe taak toont gevolg; "Toevoegen en nog één" |
| [c] | 69h voorgangers | Kiezer onder het veld met vinkjes, zoeken, fases als kop, andere plannings apart; modal met één zin, twee balkjes, stapper wachttijd |
| [c] | 69i meerdere rijen | Actiebalk met groepslabels; contextmenu gegroepeerd, rij iconen; schijf bereikt één kop met regel per groep (fout: dubbel); modals nieuwe fase, uitvoerder, verschuiven met snelknoppen en gevolg |
| [x] | 69j tablet + paneel | Projectmenu achter ☰, lijst WBS/taak/duur, 44 px, paneel 400, Importeren en Sjablonen als icoon, knop "Taak" |
| [x] | 69k tablet selectie | Lang drukken opent contextmenu; actiebalk met icoon + label, rest achter Meer |
| [c] | 69l tablet staand | Projectsjabloon per stap met Vorige/Volgende en balk "Wat er gebeurt"; importeren als blad van onderen, velden 48 px |
| [~] | 69m gsm | Deels: lang drukken (menu met voortgang), importeren als volledig scherm met één voetrij, "Planning als PDF" + Delen, geen slepen/pijltjes in het menu. Open: bewerken met Bewaar bovenaan, voorgangersblad, selectiemodus + verschuifblad, Nieuwe fase, kop projectsjabloon |

## Nog te doen (stand 04/12/2026, einde dag)

Niets is gecommit: alles staat in de werkmap op branch `planning-69`. Herstart de app voor je test (view, service en script horen samen).

### Nog te bouwen

- [c] **69c Planning importeren** (gebouwd 07/12, nog niet op het scherm nagekeken; ook de eenhedenkiezer `ekBouw` die het paneel Nieuwe planning gebruikt): vinkjes bij afgewerkte stappen en "Stap x van 5", Volgende grijs zonder bestand, "Alles kan mee", chips enkel bij Let op of Fout, "Wat we niet overnemen" inklapbaar, uitvoerders met voortgang, filter en zoeken, opties met keuzekaarten, eenheden per verdieping, Vervangen rood met "Vervangen en importeren", resultaatstap met "Naar de planning".
- [c] **69f Planning afdrukken** (gebouwd 07/12, nog niet nagekeken: groepen met een lijn, labels op één lijn, kolomchips met vinkje, voetregel, melding met voorstel): opties in Pagina, Inhoud en Tonen, kolommen als chips, melding "58 regels" met voorstel Enkel fases.
- [c] **69g, paneel Nieuwe planning** (gebouwd 07/12 met `ekBouw`, nog niet nagekeken): chip met aantal, Alles wissen, zoeken, eenheden per verdieping met groepsvinkje. De bouwstenen zijn er: `eenheidGroepen()` en `PlanningEenheidOptie.Verdieping`.
- [x] **69j Tablet liggend** (gebouwd 07/12, nog niet nagekeken; rijen 44 px, iconen, kerncijfers in één rij, paneel 400): projectmenu achter ☰, lijst WBS, taak en duur, rijen en knoppen 44 px, zijpaneel 400 breed, Importeren en Sjablonen als icoon, hoofdknop "Taak".
- [x] **69k Tablet selectie** (gebouwd 07/12, nog niet nagekeken; lang drukken met een eigen timer omdat iOS geen contextmenu-gebeurtenis kent, balk met Meer): lang drukken opent het contextmenu, actiebalk met icoon en label, de rest achter Meer.
- [c] **69l Tablet staand** (gebouwd en nagekeken 07/12 op 820×1180): importeren als blad van onderen met velden van 48 px, tussen 768 en 992 px breed; het projectsjabloon per stap was al klaar.
- [~] **69m Gsm** (deels gebouwd 07/12, nagekeken op 390×844 in mijn eigen instantie): lang drukken op een taak of fase opent het rijmenu als blad (voortgang bovenaan, zonder pijltjes en voorganger trekken); importeren heeft een voetrij Vorige · Volgende en "Stap n van 5 · naam" als kop; afdrukken heet "Planning als PDF" met Papier, Richting, Periode, Detail en een knop Delen (Web Share met bestand, anders downloaden). **Nog te doen:** bewerkscherm met Bewaar bovenaan en samenvatting, voorgangersblad met vinkjes, selectiemodus met actiebalk en Verschuiven als blad, Nieuwe fase als scherm, kop "Projectsjabloon" op het projectsjabloonscherm, echte lang-druk met de vinger.

### Nog uit te proberen (niets hiervan is in het echt bewaard of verstuurd)

- [ ] Taak en fase opslaan vanuit het nieuwe paneel, ook een taak naar een andere fase zetten, schijf koppelen en loskoppelen.
- [ ] Meerdere rijen: verschuiven, uitvoerder toewijzen, nieuwe fase, verwijderen.
- [ ] Sjabloon bewaren en toepassen, ook een sjabloon zonder vragen achter de hoofdplanning.
- [ ] Projectsjabloon: één keer met de **echte AI** (één knop, daarna "Opnieuw vragen"), en Toepassen met de melding op de planning.
- [ ] Projectsjabloon en de rest op **gsm-breedte** (enkel computer en tablet staand bekeken).
- [ ] Mail naar een aannemer (echte mail, ook vanaf de eigen pc: eerst je eigen adres invullen).
- [ ] `PLANNING_TESTLIJST_C1.md` delen 14 tot 17; de testlijst heeft nog geen onderdeel voor punt 69.

### Te beslissen of na te kijken

- De informatiemelding is grijs (zo vraagt DESIGN.md), het ontwerp tekent ze blauw.
- "Schijvenlijst vier keer onder elkaar" was niet na te maken; zie je het nog, noteer het project.
- Voortgang in het paneel is enkel 0, 25, 50, 75 of 100; een ander percentage zet je door te slepen.
- In het projectsjabloonscherm valt stap 6 in de stappenbalk op 1600 px half buiten beeld (de balk scrolt).
- "Annuleren" in de zijpanelen heeft geen rand, in het ontwerp wel.

### Afwerken

- [ ] Committen (en daarna samenvoegen met master) zodra Niels dat vraagt. Let op: `.impeccable/config.json` kreeg één uitzondering (side-tab voor de planning-CSS).
- [ ] `docs/voortgang/PLANNING_SCHERMEN.md` (klikpaden) is door punt 69 verouderd: bijwerken of weggooien.
- [ ] Helpafbeeldingen nemen na het verfijnen: `docs/archive/help/HELP_SCREENSHOTS.md`, ook de rijen "opnieuw nemen".
- [ ] Voor een uitrol op de server: migraties tot en met 182, beslissen over `Planning:DeadlineMail`, verlofdagen 2028 en 2029 invullen.

## Per scherm: wat af is en wat niet

- **69a** Gebouwd en nagekeken op project 81. Weekschaal 4,5 px/dag, maand 2,2; weekends enkel gearceerd vanaf 6 px. Ctrl+Z toegevoegd omdat de wijzigingsmelding na 8 s verdwijnt. Rode blokkerende meldingen en "Vraagt actie" blijven zoals ze waren.
- **69b** Gebouwd en bekeken met voorbeeld-uitvoerders. Op gsm blijft de schakelaar Bouwplanning/Per aannemer staan (daar zijn de tabs er niet).
- **69g / 69h** Gebouwd en nagekeken. Taak kan nu ook van fase wisselen in het paneel (opdracht "verplaats" na het opslaan). Nieuwe taak vraagt een proefberekening (`PlanningCommando.Proef`, transactie wordt teruggedraaid), enkel als de server `ProefKan` meestuurt. "Schijvenlijst vier keer": op project 81 niet na te maken (16 unieke schijven, één lijst); de lijst is sowieso vervangen door blokjes. Het paneel Nieuwe planning (eenheden per verdieping, 59j) is nog niet aangepast.
- Voortgang in het paneel is nu 0/25/50/75/100 (een bestaande andere waarde krijgt een eigen knop); vrij percentage enkel nog door te slepen in de grafiek.
- **Nagekeken in de app (04/12/2026):** 69g, 69h, 69i en 69d op project 81, met een tweede eigen instantie op poort 7047 (Development) en alle schrijfacties geblokkeerd, behalve de proefberekening. Hersteld: venster Voorganger lag achter zijn achtergrond; Esc in een venster wiste ook de selectie of sloot het paneel.
- **69i** Nieuwe sneltoetsen op een balk: F2, Insert, Ctrl+Enter.
- **69d** Een sjabloon zonder vragen kan nu in de hoofdplanning, achter wat er staat (`PlanningToepassingPlanning.Hoofdplanning`; vervangen kan niet). Eenheden gegroepeerd per betalingsgroep of type en verdieping (`PlanningEenheidOptie.Verdieping`): bruikbaar voor het paneel Nieuwe planning (69g, nog te doen) en voor 69c. Het toepassen zelf is niet uitgeprobeerd (bewaart in de gedeelde database); wel een test.
- **69e** Eigen scherm `Projects/{id}/Planning?scherm=projectsjabloon` (`_ProjectSjabloonV2.cshtml` in de planningpagina); de modal is weg. **Beslist door Niels: één AI-knop** (wijkt af van het ontwerp): eerst de keuzes, dan bij een gebouw met één planning meteen de taken; "Pas de taken opnieuw aan" enkel na een wijziging of fout. Onder 992 px één stap per scherm (dat is al het projectsjabloondeel van 69l en 69m, behalve de gsm-kop in 69m). Nagekeken met een **nagebootste** AI; de echte AI-aanroepen en Toepassen zijn niet uitgeprobeerd.

## Help (bijgewerkt voor 69a, b, d, e, g, h, i)

- planning-per-aannemer: schakelaar "Taken van anderen ervoor" en "Vanaf vandaag" (nieuwe namen), geen tweede schakelaar, kolommen, legende, Afdrukken is een icoon.
- planning (hoofdscherm): meldingen met Invullen en Tonen, wijzigingsmelding linksonder + Ctrl+Z, werkbalk, Volledig scherm en Afdrukken als icoon, weeknummers.
- voorgangers, opbouwen (rijmenu en sneltoetsen), meerdere taken, schijven koppelen, sjablonen, projectsjabloon toepassen (eigen scherm, één AI-knop).

## Herziening van het ontwerp (07/12/2026): nieuwe nummering

Niels heeft design-handoff aangepast. Oude nummers worden: **69j → 69m** (tablet liggend, zijpaneel taak), **69k → 69n** (selectie en contextmenu op tablet), **69l → 69o** (tablet staand, projectsjabloon en importeren), **69m → 69q** (gsm: bewerken, projectsjabloon, importeren, PDF). Nieuw zijn **69j** (tablet liggend, de planning zelf), **69k** (tablet staand, de planning zelf), **69l** (tablet liggend, Per aannemer) en **69p** (gsm, de planning zelf: Week, Lijst, Tijdlijn, Aannemer).

| Status | Scherm | Stand |
|---|---|---|
| [c] | 69o (was 69l) | Importeren als blad van onderen op 820×1180, nagekeken |
| [x] | 69m, 69n (waren 69j, 69k) | Gebouwd, nog niet nagekeken op een tablet |
| [x] | 69j, 69k (nieuw) | Gebouwd 07/12: geen groene rail op tablet maar een zwevende + Taak rechtsonder, Taak uit de kop, Dag verborgen op staande tablet, gouden streep "werf start … · vandaag …" in de Gantt als vandaag ver voor de start ligt. Nog niet bekeken. **Niet gedaan:** Importeren en Sjablonen achter ⋯ op de staande tablet, kerncijfers van de staande tablet zonder Verletdagen, afdrukken en volledig scherm verbergen op de staande tablet |
| [ ] | 69l (nieuw) | Per aannemer op tablet liggend: nog niet vergeleken met het ontwerp |
| [~] | 69p (nieuw) | Gsm: vierde weergave Aannemer (kaart per uitvoerder), kopkaart met tegels Duur, Deadline, Marge en "Geldt voor … · de werf start over n weken", Lijst met filters Alle · Kritiek pad · Met schijf, K en schijfmuntje. Nagekeken op 390×844. **Niet gedaan:** meldingen onder de kopkaart (staan nog bovenaan), Tijdlijn met Fases/Alle taken en verticale balken, Sturen naar de aannemer op gsm, Kiezen per taak zonder uitvoerder |
| [~] | 69q (was 69m) | Gsm: lang drukken, selecteren (donkere kop, vinkjes, actiebalk Voltooid · Verschuiven · Uitvoerder · Nieuwe fase · Meer) en Verschuiven (volledig scherm), importeren, Planning als PDF + Delen. **Niet gedaan:** bewerkscherm met donkere kop en Bewaar bovenaan, voorgangersblad met vinkjes, Nieuwe fase als scherm met Voeg toe bovenaan, kop "Projectsjabloon" met streepjesvoortgang, Verschuiven als echt blad |

### Stand later op 07/12/2026

- **69j, 69k** nagekeken op 1180×820 en 820×1180 (eigen instantie): zwevende + Taak, werf-startlijn (label rechts van de lijn), staande tablet zonder Dag, afdrukken, volledig scherm en basis vastleggen verborgen. Nog open: Importeren en Sjablonen achter ⋯, kerncijfers van de staande tablet zonder Verletdagen.
- **69n** (selectie op tablet) nagekeken: actiebalk met Voltooid · Volgens schema · Verschuiven · Uitvoerder · Nieuwe fase · Inspringen · Uitspringen · Meer klopt. Lang drukken zelf niet met een echte vinger geprobeerd.
- **69l** Per aannemer op tablet: toont nog de computeropbouw met Start en Einde; ontwerp heeft enkel WBS, Taak · fase, Duur, Uitvoerder.
- **69q**: bewerkscherm en Nieuwe fase op gsm hebben nu een donkere kop met × en Bewaar / Voeg toe (nagekeken op 390×844). **Nog open:** voorgangersblad met vinkjes (gsm gebruikt het bestaande venster), kop "Projectsjabloon" met streepjesvoortgang (toont de gewone projectkop), Verschuiven als blad (nu volledig scherm).

### Afgewerkt later op 07/12/2026

- Staande tablet: Importeren en Sjablonen achter ⋯, kerncijfers zonder Verletdagen (nagekeken op 820×1180).
- Gsm (69p): meldingen onder de kopkaart in Week, Tijdlijn met Fases/Alle taken, rode kritieke balken, schijfmuntje, werfstart- en deadlinelijn (nagekeken op 390×844).
- Gsm (69q): Verschuiven en het voorganger-venster als blad van onderen; voorgangers kiezen gebeurt in de bestaande lijst met zoekveld en vinkjes; het projectsjabloonscherm toont op gsm geen projecttabs.
- **Nog open:** Per aannemer op tablet toont Start en Einde (ontwerp: WBS, Taak · fase, Duur, Uitvoerder); titel "Projectsjabloon" met kicker "Residentie Hofstede" in de gsm-topbalk (blijft "Residentie Hofstede" met kicker PROJECT · PLANNING); Sturen naar de aannemer op gsm; Kiezen per taak zonder uitvoerder op gsm.

### Laatste open punten, afgewerkt 07/12/2026

- **69l** Per aannemer op tablet: Start en Einde zijn verborgen (WBS, Taak · fase, Duur, Uitvoerder blijven); nagekeken op 1180×820.
- **69q** Gsm-topbalk bij het projectsjabloon: titel "Projectsjabloon" met kicker "Residentie Hofstede" (view `IndexV2.cshtml`); nagekeken op 390×844.
- **69p** Gsm Aannemer: knop "Sturen naar …" per aannemer (opent het bestaande mailvenster met die aannemer gekozen, niets verstuurd bij het testen) en "Kiezen" bij taken zonder uitvoerder (opent de lijst met leveranciers van het project als blad); niet echt toegewezen.
- Lang drukken op tablet: met een nagebootste aanraking (pointerType touch) opent het menu met voortgang; met een echte vinger nog niet beproefd.
- ⋯-knop staat enkel op de staande tablet (768 tot 992 px), niet op liggend.
