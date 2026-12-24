# Ontwerpregels

De volledige stijlgids staat in `referentie/stijlgids.html`, met een beeld in `referentie/schermen/stijlgids-1440.jpg`. Alle waarden staan als variabelen bovenaan `site/assets/css/bco.css`. Gebruik die variabelen, geen losse waarden.

## Kleuren

| Naam | Waarde | Aandeel | Gebruik |
|---|---|---|---|
| Steen | `#E6E4E0` | 60% | Draagt de pagina. Er is geen puur wit. |
| Donkergrijs | `#2B2C2B` | 15% | Tekst, titelblokken, onderste rand |
| Groen | `#00532D` | 15% | Menubalk, voet en werfblokken |
| Goud | `#D8BC85` | 10% | Enkel op iets waarop u klikt, nooit als versiering |

Per blok staat er hoogstens één gouden knop. Al de rest is een onderlijnde link (`.meer`).

## Letters

Archivo, lokaal geladen. Titels zijn breed gezet (`font-stretch` 112% of 106%, gewicht 500), tekst gewoon (400).

| Klasse | Groot scherm | Tot 1200 | Tot 860 |
|---|---|---|---|
| `titel-1` | 96 / 96 | 72 / 72 | 48 / 48 |
| `titel-2` | 56 / 56 | 48 / 48 | 40 / 40 |
| `zin` | 40 / 48 | 32 / 40 | 28 / 36 |
| `titel-3` | 24 / 32 | 24 / 32 | 24 / 32 |
| `tekst` | 18 / 28 | 18 / 28 | 18 / 28 |
| `klein` | 16 / 24 | 16 / 24 | 16 / 24 |

Kleiner dan 16 bestaat niet. Regels zijn hoogstens zo'n 75 tekens lang.

## Afstanden en raster

- Elke afstand komt uit 4, 8, 16, 24, 32, 40, 48, 56, 64, 72, 80, 96 of 128. Regelhoogtes zijn een veelvoud van 4.
- `.g` is een raster van 12 kolommen met 32 ertussen. De inhoud is hoogstens 1408 breed, met een zijmarge van 64, 40 of 24.
- Hoeken zijn recht: `border-radius` is overal 0. Zo klopt de regel dat de binnenste hoek gelijk is aan de buitenste min de afstand ertussen.
- Alles waarop u klikt is minstens 48 hoog.
- Er zijn geen schaduwen en geen kaders rond kaarten. Lijnen van 1 en vlakken in een andere kleur scheiden de inhoud.

## Kijkvolgorde

Per scherm springt één ding eruit: eerst de titel, dan de foto, dan de knop. Lichte en donkere vlakken wisselen elkaar af. De menubalk blijft bovenaan staan.

## Logo

- Menubalk: groen, met `logo/Logo/SVG/bco-logo-2-kleur-lichte-tekst.svg`. In `site/` heet dat bestand `bco-logo-menubalk.svg`.
- Op steen of wit: versie 1, in kleur. Op donkergrijs of een foto: versie 9, volledig wit.
- Rondom blijft minstens 24 vrij en het logo is nooit lager dan 48.

## Tekenbladraster (`.raster`)

De kubus van het logo is getekend op een isometrisch raster, zoals op een tekenblad. Dat raster staat heel licht (16%) bovenaan de groene voet en nergens anders op de site. Een vak is 64 hoog. De lijntekening van de kubus (`.tekening`) ligt exact op de kruispunten. Verschuif ze enkel met hele vakken. Gebruik het niet achter lange teksten of foto's.

## Voet

1. Bovenaan de verwijzing naar het aanbod van Group LN, met het raster en de lijntekening. Dit is de enige gouden knop in de voet.
2. Daaronder vier kolommen: adres, pagina's, types en lopende werven. Op gsm staat het adres op de volle breedte en de rest in twee kolommen.
3. Onderaan, op donkergrijs: Group LN, btw-nummer, privacy en cookies.

Het adres is overal letterlijk hetzelfde geschreven: BCO Bouw en Constructie, Klaverdries 53, 9031 Drongen.

## Kruimelpad

Staat op elke pagina behalve de startpagina, boven de titel. De huidige pagina is geen link.

## Fotomuur (`.wand`)

Foto's liggen in Vlaams verband, zoals baksteen: een strek (2/3) en een kop (1/3), en op de volgende rij omgekeerd. De voeg is 8. De naam staat linksonder op een vlak in steen.

Zet `data-verband` op `.wand` als het aantal foto's kan wisselen. `bco.js` geeft elke tegel dan zijn klasse, zodat de laatste rij altijd vol is:

| Plaats in de reeks | Klasse | Laatste tegel |
|---|---|---|
| 1, 5, 9 | `s` (2/3) | `a` (volle breedte) |
| 2, 6, 10 | `k` (1/3) | `c` (1/3, vult op gsm de rij) |
| 3, 7, 11 | `k` (1/3) | `b` (volle breedte) |
| 4, 8, 12 | `s` (2/3) | `s` |

Zet diezelfde klassen ook al op de server, zodat er niets verspringt bij het laden.

## Bouwmuur (`.muur`)

Toont in welke van de zes fasen een werf zit. Je levert enkel de lijst met namen en `data-fase`. De stenen tekent `bco.js`.

```html
<ol class="muur" data-fase="4" reversed aria-label="Bouwfasen, fase 4 van 6 is bezig">
  <li><span class="laag">Oplevering</span></li>
  <li><span class="laag">Afwerking</span></li>
  <li class="bezig"><span class="laag">Technieken, bezig</span></li>
  <li><span class="laag">Dak en gevel</span></li>
  <li><span class="laag">Ruwbouw</span></li>
  <li><span class="laag">Grondwerk</span></li>
</ol>
```

- Op een groen vlak voeg je `muur-op-donker` toe. De brede versie op de werfpagina heeft ook `muur-groot`.
- Elke fase telt vier lagen in Vlaams verband. De fase die bezig is, heeft een eigen kleur en stopt op een hele steen, zoals een metselaar werkt.
- Verander het aantal kwarten in `bco.js` niet zomaar. Enkel 10, 16, 22, 28 enzovoort laten beide lagen gelijk eindigen.

## Laden en acties

- Duurt laden korter dan 0,3 seconden, toon dan niets. Daarna een muur die van onder naar boven gelegd wordt: `<span class="lader" role="status" aria-label="Even geduld"></span>`.
- Een foto die laadt, toont een zacht vlak op dezelfde plaats. Daarna schuift de foto van onder naar boven open.
- De knop houdt zijn breedte tijdens het versturen.
- Knop en link: 0,24 seconden. Tegels die verschijnen: 0,4 seconden. Foto: 0,8 seconden.
- Wie beweging uitzet op zijn toestel (`prefers-reduced-motion`), krijgt een stille site.

## Toon

Kort en concreet, in de u-vorm. Zeg wat BCO doet, zonder superlatieven. Wie een woning wil kopen, gaat naar Group LN.
