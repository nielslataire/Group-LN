# Planning afwerken (design-handoff punt 69)

Bron: `design-handoff/Menu en toast design updates – CRM Planning afwerking.html`, schermen 69a tot 69m. Branch `planning-69`.
Uitpakken van het ontwerp: de template staat als JSON-string op de regel na `<script type="__bundler/template">`.

Status: `[ ]` open, `[x]` gebouwd, `[c]` gebouwd en in de echte app nagekeken.

| | Scherm | Kern van de wijziging |
|---|---|---|
| [c] | 69a hoofdscherm | Twee compacte meldingen (Invullen, Tonen); wijzigingsbalk wordt melding linksonder; kop op één regel met chips Geldt voor; even hoge kerncijfers, "start over …", verlet goud zonder weerstation; werkbalk links kijken, rechts navigeren en acties, volledig scherm en afdrukken als icoon, Vandaag grijs vóór de start; rijen 32 px, fases getint, schijfmuntje met teller, K, groene rand bij gekozen; Gantt: namen, muntje op einde, even weeknummers |
| [c] | 69b per aannemer | Tweede schakelaar weg; fase onder taaknaam; groepskop met kleur, aantal, periode, contractstand, Toewijzen; taken van anderen grijs gearceerd "vóór x"; zonder uitvoerder grijs in Gantt; legende |
| [ ] | 69c importeren | Vinkjes en "Stap x van 5"; Volgende grijs zonder bestand; "Alles kan mee", chips enkel bij let op/fout; niet-overnemen inklapbaar; uitvoerders met voortgang, filter, zoeken, lijst met projectleveranciers en "Niet koppelen"; opties met keuzekaarten, eenheden per verdieping, Vervangen rood; resultaatstap |
| [c] | 69d sjablonen | Menu "Als sjabloon bewaren" + scheidingslijn; bewaren-modal met samenvatting; Sjabloon toepassen 780 breed met tabel per eenheid; variant zonder vragen met hoofdplanning bovenaan |
| [c] | 69e projectsjabloon | Eigen scherm: stappenbalk, 6 stappen onder elkaar, rechts "Wat er gebeurt", vaste voetbalk |
| [ ] | 69f afdrukken | Groepen Pagina, Inhoud, Tonen; kolommen als chips; melding met voorstel "Enkel fases" |
| [c] | 69g zijpanelen | Feitenkaart; groepen Wanneer, Uitvoering, Koppelingen, Opvolging; schijven als chips met "+ Schijf" (fout: lijst 4x); voorgangers als chips; voortgang 5 knoppen; nieuwe taak toont gevolg; "Toevoegen en nog één" |
| [c] | 69h voorgangers | Kiezer onder het veld met vinkjes, zoeken, fases als kop, andere plannings apart; modal met één zin, twee balkjes, stapper wachttijd |
| [c] | 69i meerdere rijen | Actiebalk met groepslabels; contextmenu gegroepeerd, rij iconen; schijf bereikt één kop met regel per groep (fout: dubbel); modals nieuwe fase, uitvoerder, verschuiven met snelknoppen en gevolg |
| [ ] | 69j tablet + paneel | Projectmenu achter ☰, lijst WBS/taak/duur, 44 px, paneel 400, Importeren en Sjablonen als icoon, knop "Taak" |
| [ ] | 69k tablet selectie | Lang drukken opent contextmenu; actiebalk met icoon + label, rest achter Meer |
| [ ] | 69l tablet staand | Projectsjabloon per stap met Vorige/Volgende en balk "Wat er gebeurt"; importeren als blad van onderen, velden 48 px |
| [ ] | 69m gsm | Taak/fase bewerken volledig scherm; voorgangersblad; actieblad bij lang drukken; selectiemodus; verschuifblad; projectsjabloon per stap; importeren; "Planning als PDF" + Delen |

## Nog te doen (stand 04/12/2026, einde dag)

Niets is gecommit: alles staat in de werkmap op branch `planning-69`. Herstart de app voor je test (view, service en script horen samen).

### Nog te bouwen

- [ ] **69c Planning importeren**: vinkjes bij afgewerkte stappen en "Stap x van 5", Volgende grijs zonder bestand, "Alles kan mee", chips enkel bij Let op of Fout, "Wat we niet overnemen" inklapbaar, uitvoerders met voortgang, filter en zoeken, opties met keuzekaarten, eenheden per verdieping, Vervangen rood met "Vervangen en importeren", resultaatstap met "Naar de planning".
- [ ] **69f Planning afdrukken**: opties in Pagina, Inhoud en Tonen, kolommen als chips, melding "58 regels" met voorstel Enkel fases.
- [ ] **69g, paneel Nieuwe planning**: chip met aantal, Alles wissen, zoeken, eenheden per verdieping met groepsvinkje. De bouwstenen zijn er: `eenheidGroepen()` en `PlanningEenheidOptie.Verdieping`.
- [ ] **69j Tablet liggend**: projectmenu achter ☰, lijst WBS, taak en duur, rijen en knoppen 44 px, zijpaneel 400 breed, Importeren en Sjablonen als icoon, hoofdknop "Taak".
- [ ] **69k Tablet selectie**: lang drukken opent het contextmenu, actiebalk met icoon en label, de rest achter Meer.
- [ ] **69l Tablet staand**: importeren als blad van onderen met velden van 48 px (het projectsjabloon per stap is klaar).
- [ ] **69m Gsm**: taak en fase bewerken op volledig scherm, voorgangersblad, actieblad bij lang drukken, selectiemodus met actiebalk, verschuifblad, importeren, "Planning als PDF" met Delen, kop van het projectsjabloon met voortgangsstreepjes.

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
