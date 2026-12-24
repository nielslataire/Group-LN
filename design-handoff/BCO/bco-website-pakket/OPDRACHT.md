# Opdracht: zet de huidige BCO-site om naar de nieuwe layout

Je werkt in de code van de bestaande website van BCO Aannemingen, het aannemingsbedrijf van Group LN. Deze map bevat het goedgekeurde ontwerp. Jouw taak is de bestaande site dat uitzicht te geven, zonder dat ze iets verliest wat vandaag werkt.

Schrijf tegen de eigenaar in het Nederlands, in de u-vorm.

## Grenzen

- Het ontwerp ligt vast. Verander geen kleuren, letters, afstanden, volgorde of hoeken. Zie je een fout of een conflict, meld het en stel iets voor.
- Behoud het platform, de databron en het beheer van de huidige site. Voeg geen framework, CSS-bibliotheek of bouwstap toe die er nog niet is.
- Raak CPMCore en de site van Group LN niet aan, ook niet als ze in dezelfde repository staan. De huidige site toont al gegevens uit CPMCore. Die koppeling blijft zoals ze is.
- Werk op een aparte branch. Zet niets online, voer geen migratie uit op een echte databank en verwijder geen inhoud of bestanden zonder uitdrukkelijk akkoord.
- Verzin geen feiten. Tekst tussen vierkante haken, zoals `[ondernemingsnummer]`, is nog niet ingevuld. Zoek ze op in de huidige site of vraag ze. Ze mag nooit online komen.
- Schrijf nergens dat BCO geen eigen arbeiders heeft. De eigenaar wil dat niet op de site.

## Lees eerst

1. `ONTWERPREGELS.md`: de regels en de namen van de bouwstenen.
2. `VELDEN.md`: de gegevens per project en de dynamische regels.
3. `SEO.md`: titels, adressen, gestructureerde gegevens en de overstap van de oude naar de nieuwe site.
4. `HUIDIGE-SITE.md`: wat er vandaag online staat, van buitenaf bekeken, met alle adressen.
5. `site/*.html`, `site/assets/css/bco.css` en `site/assets/js/bco.js`: het ontwerp als werkende code.
6. `referentie/schermen/`: zo moet het eruitzien op 1440 en 390 breed. De beelden zijn lang, dus bekijk ze in stukken.

Is er een verschil tussen een schermbeeld en de code in `site/`, dan geldt de code.

## Stap 1. Onderzoek en plan

Bekijk de huidige site en maak een kort plan. Wijzig nog niets. Zet in het plan:

- Het platform, hoe pagina's en gedeelde delen zijn opgebouwd, en hoe je de site lokaal start en test.
- Bovenaan: de kapotte contactpagina, met een voorstel om die meteen te herstellen.
- De tabel met adressen uit `HUIDIGE-SITE.md`, gecontroleerd in de code en aangevuld.
- Waar de projecten vandaan komen en welke velden uit `VELDEN.md` al bestaan. Voor elk veld dat ontbreekt: een voorstel.
- Inhoud van de huidige site die geen plaats heeft in het ontwerp. Laat die niet stil verdwijnen, maar vraag wat ermee moet gebeuren.
- Wat vandaag werkt en moet blijven werken: formulier en mail, spamfilter, cookiemelding, statistieken, privacy- en cookiepagina, talen, sitemap, `robots.txt` en gestructureerde gegevens.
- De nulmeting uit `SEO.md`.
- Je vragen, hoogstens vijf, met bij elke vraag jouw voorstel.

Wacht op akkoord.

## Stap 2. Basis

- Zet `site/assets/` op de plaats waar de huidige site zulke bestanden bewaart. Pas de paden in `bco.css` en in de HTML aan. De voorbeeldfoto's neem je enkel mee waar er nog geen echte foto is.
- Maak van kop, menu en voet één gedeeld deel. In de voet zijn de types en de lopende werven dynamisch. Een type zonder projecten of een lege lijst valt weg. Markeer de huidige pagina met `aria-current="page"` en de klasse `actief`.
- Laad de oude stijl niet meer op pagina's die omgezet zijn, zodat de twee elkaar niet storen.
- Laat `.site` en `.blad` rond de hele pagina staan. De breekpunten zijn container queries op `.site`.
- Zet elementen met `position: fixed`, zoals een cookiemelding, buiten `.site`. Geef de cookiemelding de stijl van het ontwerp.

Let op bij ASP.NET:

- In Razor-bestanden schrijf je `@@container`, `@@media` en `@@font-face` als er CSS in de pagina zelf staat. Beter is de CSS in het aparte bestand te laten.
- Web Forms heeft al één `<form runat="server">` rond de pagina. Zet er geen tweede formulier in, maar gebruik een `div` met `data-formulier` en pas `bco.js` daarop aan.
- Controleer of de server `.woff2`, `.webp` en `.svg` met het juiste type verstuurt.

## Stap 3. De sjablonen

| Bestand | Pagina | Wat dynamisch is |
|---|---|---|
| `index.html` | Startpagina | Vier uitgekozen realisaties in de fotomuur, de vier volgende als lijst, één uitgekozen werf |
| `over-bco.html` | Over BCO | De projectleiders |
| `realisaties.html` | Overzicht | Alle opgeleverde projecten, nieuwste eerst, en de streken onder "Waar we bouwden" |
| `realisaties-meergezinswoningen.html` | Realisaties per type | Eén sjabloon voor de vier types, met een eigen titel, zin en tekst. De aantallen, zoals "93 appartementen", rekent de site zelf uit of ze vallen weg |
| `realisatie-detail.html` | Eén realisatie, voorbeeld Kervijn | Alles, volgens `VELDEN.md`, met onderaan twee andere realisaties |
| `op-de-werf.html` | Overzicht | Alle lopende werven met hun fase |
| `werf-detail.html` | Eén werf, voorbeeld Vlekkem | Alles, volgens `VELDEN.md` |
| `contact.html` | Contact | Verzending en foutmeldingen |

In het ontwerp heeft enkel Kervijn een eigen pagina. Op de echte site krijgt elk project er een, op basis van hetzelfde sjabloon. Heeft een project te weinig inhoud voor een eigen pagina, dan is de tegel een `div` in plaats van een link. De naam is dan niet onderlijnd.

Bestaande pagina's zonder sjabloon, zoals privacybeleid en cookiebeleid, krijgen het titelblok van `contact.html` met daaronder de tekst in `.c8`, met de klassen `titel-2`, `titel-3` en `tekst`.

Twee werven naast elkaar in `op-de-werf.html` tonen het ritme: de eerste in een groen vlak met foto links, de tweede op steen met foto rechts. Wissel zo af bij meer werven. Is er geen lopende werf, laat dan het blok "Nu op de werf" op de startpagina weg.

## Stap 4. Formulier

`contact.html` staat op `data-demo` en verstuurt niets. Koppel het aan de bestaande verwerking:

- Geef `action` het juiste adres en haal `data-demo` weg.
- `bco.js` verwacht een antwoord met status 200 bij succes en een andere status bij een fout. Pas dat aan als de huidige site anders werkt.
- Behoud of voeg toe: controle op de server, bescherming tegen vervalste verzoeken en een spamfilter.
- De vier toestanden (rust, bezig, klaar en fout) staan als beeld in `referentie/schermen/formulier-*.jpg`.
- Toon "Uw vraag is verzonden" enkel als de server dat bevestigt.

## Stap 5. Adressen en vindbaarheid

Volg `SEO.md` volledig. Dit onderdeel is even belangrijk als het uitzicht: de nieuwe site mag geen bezoekers verliezen die vandaag via Google komen.

## Stap 6. Foto's

- Lever elke foto in meerdere breedtes met `srcset` en `sizes`, zodat een gsm geen beeld van 2000 breed laadt.
- Geef altijd `width` en `height` mee, en een `alt` die zegt wat er te zien is.
- Laad foto's onder de vouw met `loading="lazy"`. De foto's bovenaan krijgen dat niet.
- Hoofdfoto's zijn liggend en minstens 2000 breed. Meld welke projecten zo'n foto missen.

## Klaar als

- [ ] Elke omgezette pagina op 1440 en 390 breed overeenkomt met de schermbeelden. Kijk ook op 768, 320 en 2560.
- [ ] `controle/meet.js` op elke pagina een leeg object `{}` geeft. Vul het uit in de console of met Playwright, op 1440, 768, 390 en 320.
- [ ] De controlelijst onderaan `SEO.md` is afgewerkt.
- [ ] Het menu, de links per type en het formulier werken met muis, toetsenbord en aanraking.
- [ ] De fotomuur bij elk aantal projecten een volle laatste rij geeft.
- [ ] Een project met lege velden er goed uitziet, zonder gaten.
- [ ] Alle oude adressen werken of doorverwijzen.
- [ ] Het formulier een echte testmail aflevert op een testadres, en een fout toont als het verzenden mislukt.
- [ ] De console leeg blijft en er geen tekst tussen vierkante haken meer staat.
- [ ] De bestaande tests en de build slagen.

Sluit af met een kort overzicht: wat er gewijzigd is, wat de eigenaar nog moet aanleveren en wat je niet kon testen. Vraag daarna pas of het online mag.
