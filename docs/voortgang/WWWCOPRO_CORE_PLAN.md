# WWWCOPRO naar .NET 10 (ASP.NET Core) - plan

Beslissingen (Niels):
- WWWCOPRO en WWWBCO blijven twee aparte apps (aparte sites in SmarterASP).
- Bestaande URL's blijven exact gelijk.
- Eerst WWWCOPRO, daarna WWWBCO (die krijgt later de layout van WWWCOPRO).
- Terugweg: git-tag `websites-framework48-origineel`; oude projecten blijven onaangeroerd; nieuw project `WWWCOPRO.Core` (C#).

## Omvang (huidige site)
- 53 VB-bestanden, ~7.000 regels; 14 controllers (ProjectsController 1.323 r., BlogController 370, VacaturesController 366, ContactController 297)
- 47 `.vbhtml` views -> `.cshtml` (C#); 1 extra area V2 (Home + _LayoutV2)
- Modellen en readers in `Models/Projects` (~2.500 r.), grotendeels directe SQL (`SqlConnection`)
- Oude laag: BO, DALNEW, Facade, Service (EF6, VB). Core-tegenhangers bestaan: BOCore, DALCore, ServiceCore (ProjectService, UnitService, CompanyService, VacatureService, BlogArtikelService, ...). Te controleren: bieden die alle methodes die de site gebruikt?

## Wat verdwijnt of vervangen wordt
| Nu | Straks |
|---|---|
| `Global.asax`, `Application_Start`, `Application_Error` | `Program.cs`, exception-handling middleware (log naar App_Data/app-error.txt behouden) |
| RouteLocalization.Mvc + `RouteTranslations.vb` | attribute routes met de vertaalde paden letterlijk (zie URL-lijst) |
| `BundleConfig` (System.Web.Optimization) | gewone `<link>/<script>`-tags of build-stap |
| `Web.config` rewrite (https + www-redirect), httpErrors, webp MIME | middleware voor redirect (groupln.be -> https://www.groupln.be), `UseStatusCodePagesWithReExecute` voor 404/500, MIME-mapping |
| `HttpContext.Current`, `Server.MapPath`, `HostingEnvironment` | `IHttpContextAccessor`, `IWebHostEnvironment` |
| `ConfigurationManager.AppSettings` + `*.secrets.config` | `IConfiguration` + user secrets lokaal / `appsettings.Production.json` (gitignored) of omgevingsvariabelen op de server |
| `SmtpMailHelper` (System.Net.Mail) | blijft werken in Core (SmtpClient), eventueel later MailKit |
| Postal.Mvc5 / RazorEngine voor mails | views renderen naar string via `IRazorViewEngine` (vervanger van `ViewRenderHelper`) |
| Owin/Identity/Web API-pakketten | geen (niet gebruikt voor publieke site) |
| ReCaptchaV2 validator (WebClient) | `HttpClient` |
| `Html.Img`, `Html.Paragraphs`, `Html.SafeHtml`... (Helpers/Extensions.vb) | `HtmlHelper`-extensions of tag helpers in C# |

## Publieke URL's die exact moeten blijven
Home: `/`, `/welkom`, `/Home`, `/Home/Index`
Projecten: `/woonprojecten`, `/woonprojecten/{slug}`, `/commerciele-projecten`, `/commerciele-projecten/{slug}`, `/Projects/{id?}`, `/Projects/ProjectBySlug/{slug}` (legacy), `/projectpagina-v4/{slug?}`, `/Projects/Inschrijving/{slug}` (GET+POST)
Realisaties: `/realisaties/{id}`, `/realisaties/{slug}`, `/References/{id?}`, `/References/ReferenceBySlug/{slug}`
Overig: `/over-ons`, `/AboutUs`, `/over-ons-nieuw`, `/projectbegeleiding`, `/grond-of-pand-aanbieden`, `/team`, `/Team`, `/ons-team`, `/contacteer-ons`, `/Contact`, `/Contact/Send`, `/Contact/GrondAanbieden`, `/Verzenden`, `/Blog`, `/Nieuws`, `/Blog/{slug}`, `/Nieuws/{slug}`, `/vacatures`, `/vacatures/{slug}`, `/vacatures/{slug}/solliciteren` (POST), `/privacybeleid`, `/cookiebeleid`, `/algemene-voorwaarden`, `/cookie-consent-event` (POST), `/sitemap.xml`, `/error/404`, `/error/500`, `/robots.txt`
Fallback: conventionele route `{controller}/{action}/{id}` (Home/Index) moet blijven werken.
Hoofdletters: `LowercaseUrls = true` in de huidige site; in Core `RouteOptions.LowercaseUrls = true` en routes zijn niet hoofdlettergevoelig.
Controle: 301-redirects en vertaalde paden vergelijken met een URL-lijst oud vs nieuw (script).

## Voorgestelde volgorde
1. Skelet `WWWCOPRO.Core` (C#, net10.0): Program.cs, configuratie, statische bestanden (Content, Fonts, Scripts, Vendor, Uploads), HTTPS/www-redirect, foutpagina's, MIME webp.
2. Dataverbinding: ProjectService/UnitService/CompanyService/VacatureService/BlogArtikelService uit ServiceCore via DI + de SQL-readers (Models/Projects/*Reader) overnemen.
3. Layout (`_Layout`, 459 r.) + Home + Legal + AboutUs + Team + Error (eenvoudige pagina's, URL-test).
4. Projecten (Index, Detail, v4, Inschrijving, modals), Realisaties, Sitemap.
5. Formulieren: Contact, Nieuwsbrief, Vacatures/solliciteren (reCAPTCHA, antiforgery, mails via view-naar-string).
6. Blog, CookieConsent, area V2.
7. Vergelijkingstest oud vs nieuw (URL-lijst, SEO-tags, structured data, sitemap, formulieren) op testsubdomein.
8. Omschakeling in SmarterASP; oude map en tag blijven als terugweg.

## Risico's
- Vertaalde routes en SEO: URL-lijst hierboven is de checklist.
- ProjectsController (1.323 r.) heeft veel logica; stap 4 is de grootste.
- Cookies/consent en reCAPTCHA-gedrag moeten functioneel gelijk blijven.
- Ongeverifieerd: welke service-methodes de site precies aanroept en of ServiceCore die levert (eerste taak bij stap 2).
- Hosting: SmarterASP moet .NET 10 voor deze sites kunnen draaien (CPMCore draait al zo, dus ok), aparte site per domein met eigen publicatiemap.

## Voortgang
- Stap 1 gebouwd (22/12/2026): `WWWCOPRO.Core` in Copro.sln. Program.cs met nl-BE, https/www-redirect, 404/500-pagina's (logt naar App_Data/app-error.txt), webp-MIME, forwarded headers. Statische mappen Content/Fonts/Scripts/Vendor worden lokaal uit het oude project geserveerd en bij publiceren naar wwwroot gezet (niet gekopieerd in git). Startpagina `/` is een tijdelijke placeholder. Lokaal getest: statische bestanden, robots.txt, 404-pagina, redirect groupln.be; publish OK. Niet getest: echte onverwachte fout via UseExceptionHandler.
- Stap 2 gebouwd (22/12/2026): DI voor cpmRunningContext (connection string `ConnectionStrings:testdbSql`), UnitOfWorkCore, ProjectService/UnitService/CompanyService/RouteService(Null) uit ServiceCore. Alle service-methodes die de oude site gebruikt bestaan in ServiceCore (GetProjectByID/BySlug/ForList, GetSalesSettings, GetProjectSalesData, GetProjectDoc(s), GetUnitById, GetUnitsWithDetailsByProjectId, GetCompanyByID, InsertProjectContactRequest). Geheimen (testdbSql, StorageReadApiKey, ReCaptchaV3SecretKey, SmtpUser/Password, PreviewToken) overgezet naar user secrets van WWWCOPRO.Core. Getest lokaal via tijdelijk `/_debug/db` (alleen Development): 64 woonprojecten, project op slug gevonden.
- Aanpassing aan plan: de SQL-readers (Models/Projects/*Reader) worden niet nu overgenomen maar samen met hun modellen in stap 4 (ze hangen aan ProjectPageV4Model); die van de homepage (HomeHeroDataHelper) in stap 3.
- Productie: `ConnectionStrings:testdbSql` en de sleutels komen in `appsettings.Production.json` (gitignored) op de server.

- Stap 3 gebouwd (22/12/2026): `_Layout.cshtml` (bundels vervangen door losse tags in dezelfde volgorde, `asp-append-version` voor cache-busting), Home (hero-zoekopties + uitgelicht project via `HomeHeroService`, `V4Pic`, `V4Html`, `ProjectPictureInfoReader`), Legal x3, AboutUs (Index + Projectbegeleiding), Team, redirects (/welkom, /Home, /ons-team, /over-ons-nieuw). Grondverwerving volgt in stap 5 (formulier).
- Vergelijking met de live site (`tools/compare_html.py`, `<body>` genormaliseerd): enkel verschillen = gebundelde scripts zijn nu losse tags, en de JSON-LD op Home is gecorrigeerd (live heeft `"@@type"` i.p.v. `"@type"`). Statuscodes en redirects gelijk; /Home en /Home/Index geven live 500 en nu 301 naar /.
- Gevonden en opgelost in ServiceCore: `ProjectSalesSettingsTranslator` crashte bij `RegistrationType = null` (oude VB gaf 0). Fix: `?? 0`. Geldt ook voor CPMCore.
- Technisch: `ScriptTagHelper` herschrijft ALLE `<script>`-tags met entiteiten (`ld&#x2B;json`); JSON-LD-scripts daarom als `<!script ...>` (opt-out). Niet-ASCII wordt rechtstreeks geschreven (UnicodeRanges.All).
- Hulpscripts: `tools/vbhtml2cshtml.py` (eenvoudige views omzetten, meldt resterende VB), `tools/vbhtml2cshtml_layout.py`, `tools/compare_html.py`.
- Open voor later: bundelen/minifiëren van css/js (de oude site deed dat; nu ~25 losse bestanden) bv. met WebOptimizer.

- Stap 4 gebouwd (22/12/2026), behalve Inschrijving: Projects Index/Commercieel, `ProjectBySlug`/`CommercieelBySlug` (redirects: oude slug, opgeleverd -> realisatie, verkeerd type, v4/legacy), Detail (v4) met `ProjectPageV4Provider`, `ProjectWebsiteReader` (+ `LoadSeo`), JSON-LD, References Index/Detail, Sitemap. Tools: `tools/vbrazor2cs.py`.
- Gevonden en opgelost in ServiceCore (oude EF6 gebruikte lazy loading, Core niet): `GetProjectBySlug` zonder includes (gemeente, afbeeldingen, bedrijven ontbraken) -> zelfde includes als `GetProjectByID`; `GetUnitsWithDetailsByProjectId` miste type, afwerkingsopties en bouwwaarden (en `ClientAccountId`) -> expliciet geladen; `ProjectDocsTranslator` vulde `IsBrochure` niet; `GetProjectsForList` zonder `IsPublished` en `Street`/`Number`.
- Vergelijking met live: sitemap identiek (514 regels), lijstpagina's en 3 projectdetails + 1 realisatie gelijk op encoding na (`&#233;` vs `é`, `&#x2B;`) en de gebundelde scripts. Verschil dat blijft: citaten in architectuurblok staan in de bron met krullende aanhalingstekens, live toont rechte (live-build wijkt af van de bron); kaartlinks naar `/projects/inschrijving/{slug}` werken pas na de Inschrijving-route (stap 5; nu 500).
- Nog niet gedaan in stap 4: `Projects/Inschrijving` (GET/POST), SendPlan/SendDoc/SendBrochure/SendMail (stap 5).

## Stap 5 – formulieren en mails (04/12/2026… 22/12/2026)
Gebouwd: Contact (/contacteer-ons, /verzenden, /contact/grondaanbieden), Grondverwerving, Newsletter, Vacatures (+solliciteren), cookie-consent-event, Projects Send* modals (plan/doc/brochure/mail) en Inschrijving (GET + POST JSON), mailviews in Views/Emails, services SmtpMailService, ReCaptchaValidator, ViewRenderer, StorageDownloader.
Getest lokaal (enkel veilige paden): modal-GETs en Inschrijving-pagina vergeleken met live, honeypot/validatie. NIET getest: echte mailverzending en DB-inserts (gedeelde db), Vacatures-detail/solliciteren (geen vacature), Newsletter.
Verschil met live: Core-formulieren zonder antiforgery-token behalve Vacatures; Send*-modals posten rechtstreeks naar /projects/sendX.

## Stap 6 – blog (22/12/2026)
Gebouwd: BlogController (/blog, /blog/{slug}, ?prev=PreviewToken, /nieuws → 301 /blog), Models/Blog, Views/Blog (Index, Artikel incl. JSON-LD via System.Text.Json en "ontdek meer"-kaarten). Alle 8 gepubliceerde artikels vergeleken met live: enkel witruimte/entiteiten, prijsnotatie bewust op "." gezet (ICU nl-BE geeft anders een niet-brekende spatie).
Bewust niet overgenomen: area V2 (/v2, noindex-preview die live bovendien de gewone homepage toont), Shared/_ValidationSummary (nergens gebruikt), Helpers/LatestNews (ongebruikt). Cookie-consent zit in de layout.
Niet getest: het contactformulier in het artikel (post naar /verzenden → echte mail).

## Stap 7 – vergelijking oud/nieuw (22/12/2026, lokaal tegenover live)
Scripts: tools/compare_site.py (status, redirect, title, description, canonical, robots, h1/JSON-LD/og-aantal over 116 URL's: vaste lijst + live sitemap), tools/compare_bodies.py (genormaliseerde body per pagina), losse extra-URL-controle (hoofdletters, slash, legacy-routes).
Resultaat: 109/116 identiek; de rest zijn redirect-bodies of verbeteringen (/Home, /Home/Index en GET /Newsletter geven live een 500, Core een 301/404).
Gevonden en opgelost: JSON-LD ItemList op /woonprojecten werd door de ScriptTagHelper stuk-gecodeerd (`ld&#x2B;json`) → `<!script>`; team/stefanie.jpeg stond enkel op de server, niet in de repo (nu toegevoegd).
Bodies: enige structurele verschil is dat de gebundelde vendor/js-bundles nu losse bestanden zijn. Alle 79 lokale assets uit 89 pagina's geven 200 (enkel /Content/img/grondverwerving/hero.jpg ontbreekt, ook live).
Nog te doen vóór omschakeling: formulieren door Niels getest (echte mails), WWWCOPRO.Core publish + appsettings.Production.json op de server, back-up, stap 8.
