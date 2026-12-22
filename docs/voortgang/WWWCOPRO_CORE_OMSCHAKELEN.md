# WWWCOPRO.Core – omschakelen in SmarterASP (stap 8)

Status 22/12/2026: code klaar (branch `websites-core`), lokaal vergeleken met live (stap 7), formulieren door Niels getest. Een publish-build is getest (draait zelfstandig, statische bestanden uit wwwroot). **Er is nog niets op de server aangeraakt.**
Terugweg: tag `websites-framework48-origineel` + de oude site blijft ongewijzigd staan tot de nieuwe bevestigd werkt.

## 0. Voorwaarden
- SmarterASP-plan moet ASP.NET Core 10 (in-process, ASP.NET Core Hosting Bundle) ondersteunen: CPMCore draait daar al op .NET 10, dus dat klopt voor jullie account.
- De site draait **naast** de oude: eerst op een testsite/subdomein, pas daarna de echte domeinnaam.
- Gedeelde db `testdb`: de nieuwe site schrijft in dezelfde tabellen (aanvragen, sollicitaties, cookie-events) en stuurt echte mails. Tijdens de test dus geen echte formulieren invullen met echte adressen.

## 1. Publish maken (op deze pc)
```powershell
cd E:\TFS
git checkout websites-core
dotnet publish WWWCOPRO.Core -c Release -o E:\BUILDWWW
```
- Resultaat ≈ 420 MB (waarvan 204 MB `wwwroot\Content`: beelden/video's). Bevat `web.config` (in-process, `dotnet .\WWWCOPRO.Core.dll`).
- Alle Views zitten gecompileerd in de dll; er is geen Views-map.
- Optioneel de mappen `runtimes\linux-*`, `osx-*`, `win-arm64`, `win-x86` weglaten bij upload (enkel `win-x64` en `win` nodig).

## 2. Configuratie op de server (`appsettings.Production.json`, niet in git)
Lokaal staat dit bestand al in `WWWCOPRO.Core\appsettings.Production.json` (gitignored, gemaakt uit de user-secrets) en wordt automatisch meegepubliceerd naar `E:\BUILDWWW`. Inhoud: dezelfde waarden als in de oude `Web.config`/appSettings van WWWCOPRO:
```json
{
  "ConnectionStrings": { "testdbSql": "<zelfde als oude site>" },
  "StorageReadApiKey": "<…>",
  "ReCaptchaV3SecretKey": "<…>",
  "SmtpUser": "<…>",
  "SmtpPassword": "<…>",
  "PreviewToken": "<…>"
}
```
`ReCaptchaV3SiteKey`, `ImageWebURL` en `StorageApiBaseUrl` staan al in `appsettings.json`. Controleer in de oude Web.config of de ConnectionString-naam `testdbSql` is en neem exact dezelfde reCAPTCHA-sleutelparen over.
Zet `ASPNETCORE_ENVIRONMENT=Production` (staat standaard goed in web.config-less hosting; niet op Development zetten: dan worden gebruikersgeheimen/oude-mappen-fallback actief).

## 3. Eerst testen op een tijdelijke site
1. In het SmarterASP-controlepaneel een tweede site/subdomein aanmaken (bv. `nieuw.groupln.be`) met .NET 10.
2. Publish-map + `appsettings.Production.json` uploaden.
3. Controleren: startpagina, /woonprojecten, een projectdetail, /blog, /sitemap.xml, een afbeelding, `/Content/…`, een formulier met een eigen testadres.
4. Lokaal tegen die URL: `python tools/compare_site.py https://nieuw.groupln.be https://www.groupln.be` (alle URL's uit de sitemap). Let op: https/www-redirect-middleware kan op een ander host anders reageren; die is bedoeld voor `groupln.be`.
5. Kijk in `App_Data\error-log.txt` op de server of er fouten staan.

## 4. Omschakelen
1. **Back-up** van de huidige WWWCOPRO-map via FTP/controlepaneel (volledige kopie naar lokale pc), en noteer de huidige IIS-instelling (.NET Framework 4.8, pipeline).
2. Stel een tijdstip met weinig verkeer in (bv. avond). 
3. In het controlepaneel: de site van de echte domeinnaam op .NET 10/ASP.NET Core zetten, of de domeinnaam laten verwijzen naar de nieuwe site (afhankelijk van wat SmarterASP toelaat; navragen vooraf).
4. Als de oude site in dezelfde map blijft staan: oude `bin\`, `Views\`, `Web.config` eerst wegzetten (hernoemen naar `_oud`), anders botst de oude Web.config met de nieuwe.
5. Direct testen: startpagina, project, blog, formulier, `sitemap.xml`, `robots.txt`.
6. Search Console: sitemap opnieuw laten inlezen; de komende dagen op crawl-fouten letten.

## 5. Terugdraaien (als er iets misloopt)
- Domeinnaam/handler terug op de oude site of de back-up van stap 4.1 terugzetten (inclusief oude Web.config en `bin`).
- Er zijn geen schema-wijzigingen in de database gebeurd voor deze migratie; terugdraaien raakt dus de data niet.

## 6. Na de omschakeling
- `E:\TFS_oud` en mirror-clones opruimen (bevatten oude geheimen).
- Optioneel: bundling/minificatie van css/js (nu losse bestanden), statische mappen verhuizen van WWWCOPRO naar WWWCOPRO.Core\wwwroot zodra het oude project verdwijnt.
- WWWBCO daarna op dezelfde manier.
