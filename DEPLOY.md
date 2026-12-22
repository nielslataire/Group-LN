# Deploy & hosting — waar draait wat en hoe zet je een nieuwe versie online

Laatst bijgewerkt: 2026-09-24. Alles hieronder is geverifieerd op die datum.

## Overzicht

| Onderdeel | Waar | Hoe bereiken | Hoe deployen |
|---|---|---|---|
| **CPMCore** (backoffice, cpm.groupln.be) | SmarterASP.NET | Controlepaneel op smarterasp.net | Visual Studio publish-profiel `FolderProfile` → `C:\BUILDCPM` → uploaden naar SmarterASP |
| **Databases** (CPM + `db_ab5fbb_cpmmarketdata`) | SmarterASP.NET, server `sql6031.site4now.net` | SSMS met de connection string uit appsettings | Schema-wijzigingen CPM-database: handmatig SQL-script in `_migrations/NNN_*.sql`. MarketData-database: EF-migratie in `GroupLN.MarketData.Persistence`, wordt automatisch toegepast bij opstart van de worker (`ApplyMigrationsOnStartup=true`) |
| **MarketData-worker** (de crawler) | **Hetzner Cloud VPS**, IP `2.28.26.231`, Docker-container `groupln-marketdata-worker` | `ssh root@2.28.26.231` (sleutel `~/.ssh/id_ed25519` op deze pc) · beheer via console.hetzner.cloud | `.\deploy-marketdata.ps1` vanuit `E:\TFS` (zie hieronder) |
| WWWCOPRO (publieke site groupln.be) | SmarterASP.NET | idem CPMCore | Visual Studio publish (`Lokaal.pubxml`) |

Belangrijk: bij SmarterASP staat ook nog een oude upload van de worker (versie 28/07/2026, IIS-variant).
**Die doet niets** — Playwright/Chromium werkt niet op gedeelde Windows-hosting. De echte crawler is de
Docker-container op Hetzner. Die upload mag weg.

## MarketData-worker deployen

Je hoeft lokaal **niet** te builden of te publishen. Het script stuurt de broncode naar de server en de
Dockerfile daar doet zelf `dotnet restore` + `dotnet publish` tijdens de container-build.

```powershell
cd E:\TFS
.\deploy-marketdata.ps1
```

Wat het script doet:

1. Wacht tot de worker geen crawl uitvoert (kijkt in de containerlogs naar "Bronnencheck klaar"). Max 120 min, daarna stopt het met een melding.
2. Pakt de vier MarketData-projecten + `docker-compose.yml` + `.dockerignore` in een tar, zonder `bin/` en `obj/`.
3. Kopieert de tar via scp naar `/opt/marketdata` op de server.
4. Pakt uit en draait `docker compose up -d --build` (rebuild + herstart).
5. Toont `docker compose ps`, een ping op `/api/trigger/ping` en de laatste logregels.

Opties:

| Optie | Effect |
|---|---|
| `-LogsOnly` | Niets deployen, enkel containerstatus + laatste 80 logregels tonen |
| `-NoWait` | Niet wachten tot de worker idle is. Een lopende crawl wordt afgebroken (veilig: de run wordt als mislukt gemarkeerd en er wordt niets als inactief gezet) |
| `-MaxWaitMinutes 180` | Langer wachten dan de standaard 120 min |

Inplannen, bv. eenmalig vannacht om 03:00 (het script wacht zelf tot de worker idle is):

```powershell
schtasks /Create /TN "MarketData deploy" /SC ONCE /ST 03:00 /TR "powershell -ExecutionPolicy Bypass -File E:\TFS\deploy-marketdata.ps1"
```

Voorwaarden:

- Alle wijzigingen zijn **opgeslagen op schijf** (het script neemt de bestanden, niet de git-commit).
- De MarketData-projecten **compileren** lokaal (`dotnet build GroupLN.MarketData.Worker`). Faalt de build op de server, dan blijft de oude container gewoon draaien.
- Het `.env`-bestand met connection string, trigger-key en Anthropic-sleutel staat al op de server in `/opt/marketdata` en wordt **niet** overschreven. Sjabloon: `.env.example`.
- `appsettings.Production.json` wordt **wél** meegestuurd (volume-mount in de container). Wijzigingen aan bronnen, locaties of intervallen doe je dus lokaal in dat bestand en deploy je mee.

Eerste keer op een nieuwe pc: PowerShell staat scripts standaard niet toe. Eenmalig:

```powershell
Set-ExecutionPolicy -Scope CurrentUser RemoteSigned
```

Dubbelklikken op het .ps1-bestand werkt niet; altijd vanuit een PowerShell-venster starten.

## Controleren of de worker draait

Vanaf deze pc:

```powershell
.\deploy-marketdata.ps1 -LogsOnly
```

Verwacht: `groupln-marketdata-worker ... Up ...` en logregels van de crawl. Onderaan de logs betekent
"Bronnencheck klaar" dat de worker idle is, "Bronnen controleren" zonder "klaar" erna dat er een crawl loopt.

In CPMCore: **Instellingen → MarketData status** toont per bron de laatste geslaagde crawl, de duur, de
laatste fout en de recente runs. Immoweb crawlt elke dag, Zimmo om de drie dagen.

Rechtstreeks op de server:

```bash
ssh root@2.28.26.231
cd /opt/marketdata
docker compose ps
docker compose logs --tail=200 -f      # live meekijken, Ctrl+C om te stoppen
curl -s localhost:8080/api/trigger/ping
docker compose restart                 # enkel herstarten, geen rebuild
```

Poort 8080 is enkel lokaal op de server bereikbaar (bewust), vandaar `localhost` via ssh.

## Zimmo vindt niets? Diagnose zonder database

Zimmo wijzigt af en toe de opbouw van zijn zoekpagina (in de zomer van 2026 van Next.js naar Angular).
Symptoom: Zimmo-runs van ~1 minuut met 0 gevonden. Draai dan de diagnose, die één zoekpagina opent en
rapporteert of het Cloudflare is (server-IP geblokkeerd) of een gewijzigde pagina-opbouw (selectors aanpassen
in `ZimmoCrawler.ExtractDomCardsAsync`):

```powershell
# lokaal (vanaf je eigen IP)
cd E:\TFS\GroupLN.MarketData.Worker\bin\Debug\net10.0
$env:DOTNET_ENVIRONMENT="Development"; dotnet GroupLN.MarketData.Worker.dll --zimmo-search-test --postcode 8000
```

```bash
# op de server (vanaf het Hetzner-IP), zelfde image als de worker
ssh root@2.28.26.231
cd /opt/marketdata && docker compose run --rm marketdata-worker --zimmo-search-test --postcode 8000 2>&1 | grep ZimmoSearchTest
```

Uitkomst per locatie: `OK` (kaarten gevonden), `CLOUDFLARE-BLOCKED`, `LEEG` (pagina laadt maar geen kaarten:
opbouw gewijzigd) of `NAVIGATIE-FOUT`. HTML, tekst en screenshot staan in `debug/zimmo-search-test/`.

Afspraak: Zimmo-detailpagina's worden **niet** gecrawld (`OpenProjectDetailPages=false`,
`OpenDetailPagesForLooseListings=false`). Zimmo levert dus enkel wat op de overzichtskaart staat: code, adres,
prijs, oppervlakte, slaapkamers en voor projecten het label "Project - 80% beschikbaar".

**Welke overzichtspagina (sinds 2026-10-02).** De crawler leest per gemeente de pagina die Zimmo zelf in zijn
sitemap aanbiedt: `https://www.zimmo.be/nl/{gemeente}-{postcode}/te-koop/nieuwbouwproject/` (paginatie `?page=2`).
De vroegere zoek-URL `/nl/zoeken/?search=…` en de `…/filter`-paginatie staan in `robots.txt` van Zimmo als
Disallow en worden niet meer gebruikt (`Sources.Zimmo.UseSearchFilterUrls=false`). Gevolg: Zimmo levert enkel
nog **projecten**, geen losse nieuwbouwlistings meer. De `CitySlug` in `AllowedLocations` moet exact de
schrijfwijze uit de sitemap zijn (bv. `"de panne"` met spatie, `"erpe-mere"`).

**Cloudflare.** Op 2026-10-02 gaf de Hetzner-server HTTP 403 "Even geduld..." op de oude zoek-URL. Of de
sitemap-pagina vanaf de server wél doorkomt, toont de diagnose hierboven na een deploy. Blijft het 403, dan
is Zimmo vanaf een datacenter-adres niet haalbaar: de beveiliging wordt niet omzeild. Alternatieven: de
Zimmo-run vanaf een eigen (kantoor)verbinding, toestemming/feed vragen aan Zimmo, of de bron uitzetten
(`Sources.Zimmo.Enabled=false`).

## Crawl-time-out

`CrawlerSettings.CrawlTimeoutHours` (productie: 8) is de maximale duur van één run per bron. Een run die
afgebroken wordt staat op de statuspagina als **Gedeeltelijk** met de melding "Afgebroken door time-out";
verdwenen listings worden dan niet inactief gezet. Staat Immoweb structureel op Gedeeltelijk: time-out verhogen,
gemeenten verminderen of `Sources.Immoweb.DelayBetweenRequestsSeconds` verlagen.

## Als het misloopt

- **ssh weigert de verbinding** → server bestaat niet meer of staat uit: kijk in console.hetzner.cloud. Sleutel-probleem: de publieke sleutel `~/.ssh/id_ed25519.pub` moet in `/root/.ssh/authorized_keys` op de server staan; via de Hetzner-webconsole kun je altijd binnen.
- **Docker-build faalt op de server** → de foutmelding staat in de output van het script. Meestal een compilefout; lokaal `dotnet build GroupLN.MarketData.Worker` geeft dezelfde fout. De oude container blijft draaien.
- **Container start maar crawlt niet** → `docker compose logs --tail=200`. Controleer `.env` op de server (connection string, trigger-key) en `CrawlerSettings.EnableCrawler` in `appsettings.Production.json`.
- **Playwright/Chromium-fout** → de runtime-image in de Dockerfile (`mcr.microsoft.com/playwright/dotnet:v1.49.0-noble`) moet dezelfde versie hebben als het `Microsoft.Playwright` NuGet-pakket in `GroupLN.MarketData.Infrastructure`. Bij een upgrade van dat pakket ook de tag in de Dockerfile aanpassen.
- **Schijf vol op de server** → oude images opruimen: `docker image prune -f`.

## CPMCore deployen

1. In Visual Studio: rechtsklik CPMCore → Publish → profiel `FolderProfile` (doel `C:\BUILDCPM`).
2. De inhoud van `C:\BUILDCPM` uploaden naar de site bij SmarterASP (controlepaneel of FTP).
3. Schema-wijzigingen: het bijhorende script uit `_migrations/` handmatig uitvoeren op de live database (zie de kop van elk script; ze zijn idempotent en additief).

Mappenstructuur (okt. 2026, geen gedragswijziging): Views/ heeft 15 modulemappen. Per module staan de
acties in partials `<Controller>Controller.<Groep>.cs` en de paginaviews in `Views/<Module>/<Groep>/`;
satelliet-controllers (UserAdmin, ProjectsIssues, SigningAdmin, ContractorPortal, …) hebben hun views in de
map van hun module. Razor vindt dat via `Helpers/CustomViewLocationExpander.cs` (`FeatureFolders` en
`ControllerFolders`); een nieuwe groeps- of satellietnaam hoort daar erbij. Absolute viewpaden
(`~/Views/…`) omzeilen die expander en moeten de submap zelf noemen. Stand en patroon:
`docs/archive/STRUCTUREREN_VOORTGANG.md`.

## Elektronisch ondertekenen (signingmodule)

Ontwerp en fasering: `docs/archive/ONDERTEKENEN_VOORSTEL.md`. Uitrol gebeurt "donker": de code staat in de build,
de module is onbereikbaar tot `Features:EnableSigning` op `true` staat.

### Configuratie
| Sleutel | Waar | Verplicht bij `EnableSigning=true` | Toelichting |
|---|---|---|---|
| `Features:EnableSigning` | appsettings | — | `false` = module aanwezig maar uit (geen knoppen, geen publieke route, geen achtergrondjob). |
| `Signing:OtpHmacKey` | **user-secrets / omgevingsvariabele, nooit in appsettings of git** | ja | ≥ 32 bytes willekeurig als base64 (bv. `openssl rand -base64 48`). Sleutel voor de HMAC van verificatiecodes. Roteren = alle lopende codes ongeldig (dossiers blijven intact). |
| `Signing:PublicBaseUrl` | appsettings per omgeving | ja | Basis-URL zonder slash, bv. `https://cpm.groupln.be`. Wordt in de ondertekenlinks gebruikt. |
| `Signing:TestRecipientOverride` | appsettings **test** | nee | Gevuld = ÁLLE signing-mails gaan naar dit adres (echte ontvanger in het onderwerp). **Leeg in productie.** De app logt een waarschuwing bij het opstarten als het gevuld is. |
| `Signing:SigningSessionMinutes` | appsettings | nee (30) | Geldigheid van een ondertekensessie zonder activiteit, en maximale ouderdom van een verificatie bij het ondertekenen. |
| `Signing:StorageFolder` | appsettings | nee (`signing`) | Map in de Storage API voor de spiegelkopieën. |
| `Signing:DownloadLinkDays` | appsettings | nee (90) | Geldigheid van de downloadlink in de bevestigingsmail. |
| `Signing:FromEmail` | appsettings | nee | Afzender van signing-mails; leeg = de SMTP-gebruiker. |
| `Signing:SmsProvider` | appsettings | nee | Sleutel van de SMS-provider (fase 4); leeg = SMS niet beschikbaar. |

Ontbreekt `OtpHmacKey` of `PublicBaseUrl` terwijl de module aanstaat, dan **start de applicatie niet** (bewust: fail closed).

### Schema
Migratie `_migrations/055_Signing.sql` (8 tabellen, trigger `TR_SigningEvent_AppendOnly`, seed van het
beleid voor wijzigingsopdrachten). Toegepast op `db_ab5fbb_testdb` op 27/09/2026; op live handmatig
via SSMS zoals elke migratie hier. De trigger weigert UPDATE/DELETE op `SigningEvent` — ook voor een
beheerder in SSMS. Wie een event wil corrigeren, kan dat niet: dat is de bedoeling.

### Testen vóór productie
1. Op de testomgeving: `Features:EnableSigning=true`, `Signing:OtpHmacKey` en `Signing:PublicBaseUrl`
   zetten, en `Signing:TestRecipientOverride` op een eigen adres.
2. Een wijzigingsopdracht ter ondertekening aanbieden (fase 1) — alle mails komen op het testadres aan,
   met `[TEST → klant@…]` in het onderwerp.
3. De link uit de mail openen, code aanvragen (komt op hetzelfde testadres), ondertekenen (fase 2).
4. In CPM: statusblok, auditrapport, "Audit trail controleren".
5. Unit-tests: `dotnet test ServiceCore.Tests` (tokens, OTP-HMAC, hash-ketting, ALL/ANY/ORDERED).

### Operationele randvoorwaarden
- **Klok**: alle bewijs is server-side UTC; de host moet NTP-gesynchroniseerd zijn.
- **E-mail**: SPF/DKIM/DMARC op het verzenddomein, anders belanden uitnodigingen in spam.
- **Reverse proxy**: opgelost in fase 3 — `Program.cs` roept `app.UseForwardedHeaders(...)` als eerste
  middleware aan (`ForwardedHeaders.XForwardedFor | XForwardedProto`, `ForwardLimit = 1`, lege
  `KnownNetworks`/`KnownProxies`). Aanname: SmarterASP.NET is gedeelde IIS-hosting met IIS als enige
  hop vóór de app — als er toch nog een laag vóór IIS zit (CDN/eigen load balancer) moet `ForwardLimit`
  naar 2. Verifiëren: na deploy een test-ondertekening doorlopen en in de audit trail checken dat het
  IP je eigen (herkenbare) adres is, niet steeds hetzelfde interne adres.
- **Back-up**: de ondertekende documenten en het auditrapport staan als bytes in SQL (`SigningDocument`);
  de databaseback-up dekt ze. De Storage API-map `signing/` is een spiegel, geen bewijsbron.

### Fase 1 (27/09/2026): wijzigingsopdrachten + interne schermen
- **Migratie `_migrations/056_SigningCase_SourceFingerprint.sql`** (één kolom, additief). Toegepast op
  `db_ab5fbb_testdb`; op live handmatig via SSMS ná 055.
- **Permissie toekennen.** De nieuwe code `Signing` ("Elektronisch ondertekenen") staat in de catalogus
  maar is aan geen enkele rol gekoppeld. Zonder leesrecht: geen menu-item "Ondertekeningen", geen
  ingang op de lijst Wijzigingsopdrachten, 403 op `/SigningAdmin`. Schrijfrecht = aanbieden,
  herinneren, nieuwe link, annuleren.
- **Routes.** `/SigningAdmin/Index?projectId=`, `/SigningAdmin/Start?documentType=ChangeOrder&sourceId=`,
  `/SigningAdmin/Dossier/{id}`, `/SigningAdmin/Download?caseId=&kind=`. Alle 404 zolang
  `Features:EnableSigning` uit staat. De publieke route `/ondertekenen/{token}` komt in fase 2.
- **Wijzigingsopdracht-PDF** (`Projecten/ChangeOrderPDF`) rendert nu via QuestPDF i.p.v. wkhtmltopdf;
  de Rotativa-binary is voor deze actie niet meer nodig (wel nog voor `MinimalTestPDF`).
- **Vergrendeling.** Zolang een dossier Draft/Open is, weigeren `EditChangeOrder` en
  `DeleteChangeOrder` met een verwijzing naar het dossier. Annuleren in het dossier heft dat op.
- **Testen (fase 1):** module aan + testmodus (zie hierboven) → Projecten › Wijzigingsopdrachten ›
  icoon "Elektronisch laten ondertekenen" → Start (controleer "Bekijk de pdf") → Aanbieden → de
  uitnodigingsmail komt op het testadres; het dossier toont per partij "Uitgenodigd", de audit trail
  toont CaseCreated/DocumentStored/CaseOpened/InvitationSent. De link in de mail werkt pas in fase 2.

### Fase 2 (28/09/2026): publieke ondertekenpagina
- **Route `/tekenen`**, niet `/ondertekenen`: die laatste is nog de route van de oudere,
  live link-per-e-mail-flow (`SigningController`) tot de cutover — zie docs/voortgang/ONDERTEKENEN_VOORTGANG.md
  "Samenloop". `OndertekenenController` ([AllowAnonymous], sessiecookie `gl_tekenen_sid`).
- **Handtekening verplicht**: de klant tekent op een canvas vóór "Ondertekenen" bruikbaar wordt; ook
  server-side afgedwongen (`OndertekenenController.Tekenen` weigert zonder `SignatureImagePng`).
- **`ISigningDocumentRenderer`** is niet langer de fase-0-stub: `SignedDocumentComposer` (QuestPDF +
  PdfSharpCore) bouwt het ondertekende document en het auditrapport — zonder dit blijft elk dossier
  voor altijd hangen in `FinalizationFailed` (fase 3 lost het "hangen" zelf ook op, zie hieronder).
- **Documentenkoppeling**: bij voltooiing komt het ondertekende PDF ook als `ProjectDocs`-revisie
  binnen (map "Contracten"), gekoppeld via `ChangeOrder.Id` → `ProjectDocs.ChangeOrderId`.

### Fase 3 (28/09/2026): opvolging & hardening
- **`SigningHostedService`** (nieuw, `CPMCore/Services/`): elke 15 min — verlopen dossiers sluiten,
  vervallen herinneringen versturen, de bewaarregel toepassen, én dossiers die regel-compleet zijn maar
  nooit voltooid raakten (mislukte finalisatie) opnieuw proberen (`ISigningService.RetryStuckFinalizationsAsync`,
  nieuw). Ook bereikbaar via `GET /api/trigger/signing?key=...` (fire-and-forget, 202 Accepted) —
  **`TriggerKeys:Signing` staat nog nergens ingesteld**, moet vóór gebruik gezet worden:
  `dotnet user-secrets set "TriggerKeys:Signing" "<waarde>"` vanuit `CPMCore/` (lokaal/test), en de
  overeenkomstige config op de testomgeving/live.
- **Publieke verificatiepagina `/verifieer/{id}`** (nieuw, `VerifieerController`): toont dossierstatus,
  aantal ondertekenaars, voltooiingsdatum en beide SHA-256-hashes — geen namen/IP's. De QR die hiernaar
  wijst staat nu ook weer op het ondertekende document (was tijdelijk weggehaald toen de pagina nog
  niet bestond).
- **`ForwardedHeaders`**: zie "Operationele randvoorwaarden" hierboven.
- **`ClientContactChangeLog`** wordt nu gevuld vanuit `Klanten/Edit` én `Klanten/EditProject`
  (e-mail/gsm-wijzigingen, gemaskeerd) — bekende beperking: het `EditProject`-pad
  (`ServiceCore/ClientService.InsertUpdate`) heeft geen gebruikerscontext, dus `ChangedByUserId` blijft
  daar leeg. Een parallelle, oudere .NET-Framework-4.8-app (`CPM/Controllers/KlantenController.vb`) kan
  dezelfde tabellen bewerken buiten deze log om, als die nog gebruikt wordt.
- **Testen (fase 3):** een dossier laten voltooien → `/api/trigger/signing?key=...` aanroepen → logs
  tonen de vier sub-jobs zonder exceptions; de QR op het ondertekende PDF scannen → `/verifieer/{id}`
  toont het dossier; een klant- of contactformulier bewerken met een gewijzigd e-mailadres/gsm-nummer →
  rij verschijnt in `ClientContactChangeLog`.


## Inhoudingsplicht (RSZ BillRetainment)

Migraties `137_LeverancierInhoudingscontrole.sql` en `138_InhoudingsplichtLijstnaam.sql` vóór de app-start. Pagina: Facturatie → Inhoudingsplicht.

| Sleutel | Waar | Toelichting |
|---|---|---|
| `RszBillRetainment:ClientId` | appsettings per omgeving | Client ID van het REST-account in Chaman. |
| `RszBillRetainment:PrivateKeyPem` | **omgevingsvariabele `RszBillRetainment__PrivateKeyPem` of user-secret, nooit in appsettings of git** | De private sleutel als PEM-tekst (`-----BEGIN PRIVATE KEY-----` … `-----END …-----`). Mag op één regel met een letterlijke `\n` als regeleinde. Heeft voorrang op het pad. |
| `RszBillRetainment:PrivateKeyPath` | appsettings per omgeving | Alternatief: pad naar het PEM-bestand, **buiten** het project en buiten `wwwroot` (lokaal `C:\Users\<jij>\rsz-keys\…`). Het bestand mag nooit in de repo of in de publish-map staan. |
| `RszBillRetainment:UseSimulation` | appsettings per omgeving | `true` (standaard) = testomgeving van de RSZ, vaste testgegevens zonder bewijswaarde. Pas op `false` als de RSZ de productie-integratie toelaat. |
| `RszBillRetainment:ScheduleEnabled` | appsettings | `false` zet de geplande controle (elke 6 uur, enkel in productie) uit. |

Lokaal instellen met user-secrets (vanuit `CPMCore/`): `dotnet user-secrets set "RszBillRetainment:PrivateKeyPem" "<pem-tekst>"`. Zonder Client ID en sleutel is de koppeling uit: de pagina toont dan "nog niet ingesteld" en facturen en contracten werken gewoon verder.
