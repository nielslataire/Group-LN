# De huidige BCO-site

Bekeken van buitenaf op 22 december 2026, op `https://www.bouwenconstructie.be`. De code en de databank zijn niet bekeken. Controleer deze lijst in de code en vul aan wat ontbreekt.

## Eerst melden: de contactpagina is stuk

`/Contact` geeft een serverfout (status 500) aan iedereen die ze opent. De pagina toont daarbij technische details. De melding zegt dat ASP.NET drie acties met dezelfde naam vindt en niet kan kiezen: `Index()`, `Index(MailModel)` en `Succes()` in `WWWBCO.ContactController`. Waarschijnlijk volstaat het om bij de ene `Index` GET en bij de andere POST aan te duiden, en `Succes` een eigen adres te geven.

Meld dit bovenaan in je plan en stel voor om het meteen op de huidige site te herstellen, los van de nieuwe layout. Zet het pas online na akkoord.

## Platform

- ASP.NET MVC 5.2 op .NET Framework 4.8, op IIS. De naam van het project is `WWWBCO`.
- Projecten en foto's komen uit CPMCore: de foto's staan op `cpm.groupln.be`. De koppeling bestaat dus al en blijft zoals ze is.
- De foto's worden via `http` geladen. Gebruik `https`.
- Google Tag Manager is aanwezig (`GTM-59FLTJNQ`), net als Google reCAPTCHA. Er is geen cookiemelding gevonden, dus vraag toestemming voor er statistieken laden.
- Technische foutmeldingen zijn zichtbaar voor bezoekers. Zet `customErrors` aan met een eigen foutpagina.

## Wat vandaag ontbreekt voor zoekmachines

- `robots.txt` en `sitemap.xml` bestaan niet.
- De startpagina heeft geen beschrijving en geen `h1`. De titel is "BCO - Aannemingen".
- Dezelfde pagina staat op twee adressen, zoals `/realisaties` en `/References`. Er is geen `canonical`.
- Op 17 realisaties staan de codes `<h3>` en `<p>` letterlijk in de tekst op het scherm. Toon de opmaak uit CPMCore als opmaak, met enkel toegelaten codes zoals `h3`, `p`, `strong`, `em` en lijsten.
- De projectteksten zijn vrijwel letterlijk dezelfde als op groupln.be. Google toont dan meestal maar één van de twee. Zie "Teksten" hieronder.

## Oud adres naar nieuw adres

Elke regel is één rechtstreekse 301, behalve waar "blijft" staat. ASP.NET maakt geen verschil tussen hoofdletters en kleine letters; laat adressen met hoofdletters doorverwijzen naar kleine letters.

| Oud adres | Nieuw adres |
|---|---|
| `/` | Blijft |
| `/realisaties` | Blijft |
| `/References` | `/realisaties` |
| `/References/ReferenceBySlug/{naam}` | `/realisaties/{naam}` |
| `/woonprojecten` en `/Projects` | `/op-de-werf` |
| `/woonprojecten/{naam}` en `/Projects/ProjectBySlug/{naam}` | `/op-de-werf/{naam}` als de werf loopt, `/realisaties/{naam}` als ze opgeleverd is |
| `/Projects/Photos/{naam}` | De pagina van dat project |
| `/Projects/News/{naam}` | De pagina van dat project |
| `/contact` | Blijft, en moet opnieuw werken |

`{naam}` blijft exact wat het vandaag is, zoals `wonnegaarde-otegem`. Groupln.be gebruikt dezelfde namen, dus er hoeft niets hernoemd te worden. Let op dat `/realisaties/meergezinswoningen` en de andere types voorrang krijgen op `/realisaties/{naam}`.

## De 28 realisaties

Het ontwerp toont er 12 als voorbeeld. **Alle 28 komen op de nieuwe site**, want ze hebben vandaag elk een pagina.

| Naam in het adres | Project | Gemeente | Type (voorstel) | Omvang | Architect | Jaar | In het ontwerp |
|---|---|---|---|---|---|---|---|
| `verkaveling-ketenhoekstraat-merelbeke` | Verkaveling Ketenhoekstraat | Merelbeke | Verkavelingen | 11 woningen | TARCH | 2026 | Ja |
| `parkdomein-kervijn-mariakerke-gent` | Parkdomein Kervijn | Mariakerke | Verbouwingen | 9 woningen | Eric Boddaert | 2023 | Ja |
| `wonnegaarde-otegem` | Wonnegaarde | Otegem | Meergezinswoningen | 8 appartementen | Jan Maes | 2023 | Ja |
| `sportstraat-merelbeke` | Sportstraat | Merelbeke | Nieuwbouwwoningen | 3 woningen | TARCH | 2021 | Ja |
| `locanda-maldegem` | Locanda | Maldegem | Meergezinswoningen | 5 appartementen | AIKO | 2021 | Ja |
| `elisabeth-maldegem` | Elisabeth | Maldegem | Meergezinswoningen | 6 appartementen | AIKO | 2019 | Ja |
| `zuidleie-beernem` | Zuidleie | Beernem | Meergezinswoningen | 32 appartementen | GC-Architecten | 2019 | Ja |
| `de-vlaschaard-avelgem` | De Vlaschaard | Avelgem | Meergezinswoningen | 20 appartementen | Eric Boddaert | 2019 | Nee |
| `t-karveel-blankenberge` | 't Karveel | Blankenberge | Meergezinswoningen | 5 duplexappartementen en 1 studio | Eric Boddaert | Ontbreekt | Nee |
| `il-gallo-de-haan` | Il Gallo | De Haan | Verbouwingen | 3 appartementen boven een handelsruimte | Eric Boddaert | Ontbreekt | Nee |
| `de-vos-wenduine` | De Vos | Wenduine | Meergezinswoningen | 8 appartementen | GC-Architecten | 2017 | Ja |
| `woonproject-nieuwstraat-mechelen` | Woonproject Nieuwstraat | Mechelen | Nieuwbouwwoningen | 2 woningen | Eric Boddaert | 2016 | Ja |
| `de-broderie-gits` | De Broderie | Gits | Meergezinswoningen | 8 appartementen | GC-Architecten | 2016 | Ja |
| `muelenaers-westrozebeke` | Muelenaers | Westrozebeke | Meergezinswoningen | 15 appartementen en 4 woningen | GC-Architecten | 2016 | Nee |
| `palude-zulte` | Palude | Zulte | Meergezinswoningen | 7 appartementen | GC-Architecten | 2015 | Nee |
| `floreale-gentbrugge` | Floreale | Gentbrugge | Meergezinswoningen | 16 appartementen | Eric Boddaert | 2014 | Ja |
| `casa-matta-gent` | Casa Matta | Gent | Meergezinswoningen | 10 appartementen | Eric Boddaert | 2012 | Ja |
| `normandie-de-haan` | Normandie | De Haan | Meergezinswoningen | 10 appartementen | Eric Boddaert | 2012 | Nee |
| `zonneweelde-oostende` | Zonneweelde | Oostende | Meergezinswoningen | 11 appartementen | GC-Architecten | Ontbreekt | Nee |
| `res-riethalm-wondelgem` | Riethalm | Wondelgem | Meergezinswoningen | 7 appartementen | Eric Boddaert | Ontbreekt | Nee |
| `o-trevo-drongen` | O Trevo | Drongen | Meergezinswoningen | 10 appartementen | Eric Boddaert | 2010 | Nee |
| `nymphea-gent` | Nymphea | Gent | Meergezinswoningen | 9 appartementen | Eric Boddaert | Ontbreekt | Nee |
| `rietgracht-wondelgem` | Rietgracht | Wondelgem | Meergezinswoningen | 6 appartementen | Eric Boddaert | Ontbreekt | Nee |
| `plaatsmolen-meulebeke` | Plaatsmolen | Meulebeke | Meergezinswoningen | 6 appartementen | GC-Architecten | Ontbreekt | Nee |
| `savoie-blankenberge` | Savoie | Blankenberge | Meergezinswoningen | 10 appartementen | Korestate | 2007 | Nee |
| `plettinck-meulebeke` | Plettinck | Meulebeke | Meergezinswoningen | 6 appartementen | GC-Architecten | 2006 | Nee |
| `de-sterre-meulebeke` | De Sterre | Meulebeke | Meergezinswoningen | 9 appartementen | GC-Architecten | Ontbreekt | Nee |
| `stijnen-oostende` | Stijnen | Oostende | Meergezinswoningen | 9 appartementen | Walter Haelvoet | 2004 | Nee |

- Bij 8 projecten is geen jaar gevonden. Zoek het in de databank of vraag het. Zonder jaar valt die regel weg en staat het project achteraan.
- De jaren van de projecten uit het ontwerp komen deels van groupln.be. Controleer ze.
- Bij oude projecten is de tekst kort en zijn de foto's soms klein. Gebruik dan geen grote foto bovenaan.

## Lopende en verkochte projecten

| Naam in het adres | Vandaag op de site | Nieuw |
|---|---|---|
| `verkaveling-keerstraat-vlekkem` | 4 woningen, 75% verkocht | Op de werf, zoals in het ontwerp |
| `villa-cauxyde-koksijde` | 2 villa's, uitverkocht, TARCH | Vraag of de werf nog loopt |
| `renaat-de-rudderstraat-deinze` | 3 woningen in Landegem, uitverkocht, TARCH | Vraag of het project opgeleverd is |

Aalter, dat in het ontwerp als tweede werf staat, komt van groupln.be en staat niet op de huidige BCO-site.

Prijzen, beschikbaarheid en verkoopbrochures verhuizen niet mee. Die staan bij Group LN, en elke werf linkt ernaar.

## Teksten

- **Bruikbaar voor "Over BCO":** de huidige startpagina noemt kennis, functioneel en tijdloos bouwen, planning en één aanspreekpunt. Controleer dat deze vier onderwerpen in de nieuwe tekst terugkomen.
- "Meer dan 15 jaar ervaring" is verouderd. De oudste realisatie met een jaartal is van 2004. Group LN schrijft zelf dat het 27 jaar geleden begon. Vraag de eigenaar welk getal voor BCO klopt.
- **Werfnieuws:** bij Wonnegaarde en Parkdomein Kervijn staan korte berichten over de werken, zoals dakwerken en hellingsbeton. Dit is eigen tekst van BCO die niet op de projectpagina van Group LN gevonden is. Gebruik ze voor het verloop of het verhaal van dat project en gooi ze niet weg.
- **Projectteksten:** geef BCO een eigen tekstveld per project in plaats van de tekst van groupln.be te tonen. Begin met de 12 uit het ontwerp. Dezelfde inhoud in andere woorden is niet genoeg: dan strijden beide pagina's om dezelfde zoekwoorden. Group LN schrijft over het wonen, zoals ligging, kamers en prijs. BCO schrijft over het bouwen. Een vijftal zinnen is een goed begin. Schrijf over het bouwen: de opdracht, de gevel, de technieken en wat moeilijk was. Verzin niets, maar vraag het aan de projectleider. Zolang er geen eigen tekst is, toon je enkel een korte zin en de feiten.
- De links naar Facebook (Group LN) en LinkedIn (`bouwteam-copro`) staan niet in het ontwerp. Vraag of ze mogen verdwijnen.
