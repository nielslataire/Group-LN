# Gegevens per project

Een project is een werf of een realisatie. Het is hetzelfde soort gegeven, met een status. Koppel deze velden aan wat de huidige site al heeft en noem ze zoals de bestaande code dat doet.

## Alle projecten

| Veld | Soort | Verplicht | Waar het verschijnt |
|---|---|---|---|
| Naam | Tekst | Ja | Titel van de pagina en tegel |
| Status | Op de werf of opgeleverd | Ja | Bepaalt het overzicht en het sjabloon |
| Type | Nieuwbouwwoningen, meergezinswoningen, verkavelingen of verbouwingen | Ja | Pagina per type en feitenlijst |
| Gemeente | Tekst | Ja | Tegel en feitenlijst |
| Omvang | Tekst, zoals "9 woningen" | Nee | Feitenlijst |
| Ligging | Straat, nummer en gemeente | Ja, als het adres gekend is | Feitenlijst |
| Architect | Tekst | Nee | Feitenlijst |
| Korte zin | Hoogstens 120 tekens | Ja | Naast de titel, en als beschrijving voor zoekmachines |
| Hoofdfoto | Liggend, minstens 2000 breed | Ja | Tegel en bovenaan de pagina |
| Beschrijving van de foto | Tekst | Ja | `alt` van de foto |
| Deel van het adres | Tekst, zoals `parkdomein-kervijn-mariakerke-gent` | Ja, vanzelf uit naam en gemeente | Webadres. Verandert niet als de naam later wijzigt |
| Titel voor zoekmachines | Hoogstens 60 tekens | Nee, anders volgens `SEO.md` | Titel in Google |
| Beschrijving voor zoekmachines | Hoogstens 155 tekens | Nee, anders de korte zin | Tekst in Google |
| Uitgekozen voor de startpagina | Ja of nee, met volgorde | Nee | Startpagina |

## Enkel bij een realisatie

| Veld | Soort | Verplicht | Waar het verschijnt |
|---|---|---|---|
| Jaar van oplevering | Getal | Ja | Tegel en feitenlijst, bepaalt de volgorde: nieuwste eerst |
| Verhaal | Titel en twee alinea's | Nee | Onder de foto's |
| Extra foto's | Een tot acht | Nee | Fotomuur, vanzelf in verband |

## Enkel bij een werf

| Veld | Soort | Verplicht | Waar het verschijnt |
|---|---|---|---|
| Fase | 1 tot 6 | Ja | Bouwmuur, overal waar de werf staat |
| Start van de werken | Maand en jaar | Nee | Feitenlijst |
| Opdracht | Twee of drie zinnen | Nee | "Wat we hier bouwen" |
| Verloop per fase | Periode, korte tekst, een of twee foto's | Nee | "Verloop van de werf", nieuwste fase eerst |
| Link naar de verkoop | Webadres bij Group LN | Nee | Gouden knop |

De zes fasen: 1 Grondwerk en fundering, 2 Ruwbouw, 3 Dak en gevel, 4 Technieken, 5 Afwerking, 6 Oplevering. In de bouwmuur heet de eerste kortweg "Grondwerk".

## Wat de site zelf doet

- **Van werf naar realisatie.** Krijgt een werf de status opgeleverd, dan verhuist ze van "Op de werf" naar "Realisaties". Het adres blijft werken.
- **Lege velden.** Een leeg veld laat geen gat achter. De regel, het blok of de knop valt weg.
- **Verloop.** Een fase zonder foto of tekst wordt niet getoond. Eén foto is liggend (16/9), twee foto's staan naast elkaar (4/5).
- **Pagina per type.** Elk type heeft een eigen pagina, zoals `/realisaties/meergezinswoningen`. Een type zonder projecten krijgt geen link. De startpagina en de voet linken ernaar.
- **Meer realisaties.** Onderaan een realisatie staan twee andere: eerst van hetzelfde type of dezelfde gemeente, dan de nieuwste.
- **Startpagina.** Toont vier uitgekozen realisaties en één uitgekozen werf. Is er niets uitgekozen, dan de nieuwste.

## Voorbeeld

```json
{
  "naam": "Vlekkem",
  "status": "op-de-werf",
  "type": "nieuwbouw",
  "gemeente": "Erpe-Mere",
  "omvang": "4 woningen",
  "korteZin": "Vier nieuwbouwwoningen in Erpe-Mere, in opbouw.",
  "fase": 4,
  "verkoopLink": "https://www.groupln.be/woonprojecten"
}
```

De fase in dit voorbeeld is niet echt. De types in de HTML zijn `nieuwbouw`, `meergezins`, `verkaveling` en `verbouwing`.

## Voorbeeldgegevens in het ontwerp

| Project | Type | Omvang | Gemeente | Jaar |
|---|---|---|---|---|
| Parkdomein Kervijn | Verbouwingen | 9 woningen | Mariakerke | 2023 |
| Verkaveling Ketenhoekstraat | Verkavelingen | 11 woningen | Merelbeke | 2026 |
| Wonnegaarde | Meergezinswoningen | 8 appartementen | Otegem | 2023 |
| Sportstraat | Nieuwbouwwoningen | 3 woningen | Merelbeke | 2021 |
| Locanda | Meergezinswoningen | 5 appartementen | Maldegem | 2021 |
| Elisabeth | Meergezinswoningen | 6 appartementen | Maldegem | 2019 |
| Zuidleie | Meergezinswoningen | 32 appartementen | Beernem | 2019 |
| De Vos | Meergezinswoningen | 8 appartementen | Wenduine | 2017 |
| De Broderie | Meergezinswoningen | 8 appartementen | Gits | 2016 |
| Woonproject Nieuwstraat | Nieuwbouwwoningen | 2 woningen | Mechelen | 2016 |
| Floreale | Meergezinswoningen | 16 appartementen | Gentbrugge | 2014 |
| Casa Matta | Meergezinswoningen | 10 appartementen | Gent | 2012 |

Deze gegevens komen van de website van Group LN. Controleer ze tegen de huidige BCO-site. Verschillen ze, vraag dan welke juist zijn.

Vervang de foto's `dc-trap`, `dc-gevel` en `dc-keuken`. Ze tonen Residentie DC, een opvolgingsproject dat niet als eigen realisatie geldt. Vraag ook na waar `trap-detail` vandaan komt.
