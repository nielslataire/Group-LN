# WWWBCO.Core – nieuwe BCO-site op ASP.NET Core 10 met de nieuwe layout

Gestart 22/12/2026, branch `wwwbco-core`. Ontwerp: `design-handoff/bco/bco-website-pakket` (niet in git). Aanpak zoals WWWCOPRO.Core (zie WWWCOPRO_CORE_PLAN.md); de oude VB-site WWWBCO blijft onaangeroerd als terugweg.

## Beslissingen (Niels, 22/12/2026)
1. Direct naar .NET Core mét de nieuwe layout.
2. Gegevens uit CPMCore hergebruiken (dezelfde projecten en foto's als Group LN) met filter bouwheer BCO (BuilderId 1039). Ontbrekende gegevens = nieuwe velden in CPMCore (tabel ProjectBcoWebsite, migratie 191). Eigen BCO-teksten per project zijn toegestaan.
3. Team, nieuwsbrief, Send-modals, eenheden/prijzen vallen weg; /Team → 301 /over-bco; Photos/News → projectpagina; Facebook/LinkedIn weg.
4. Status komt altijd uit CPMCore (Opgeleverd = realisatie, In uitvoering = op de werf). Ondernemingsnummer BE 0464.670.778.
5. Cookietoestemming van WWWCOPRO, in de stijl van het BCO-ontwerp; GTM (GTM-59FLTJNQ) pas na toestemming.

## Vondsten uit de nulmeting
- /Contact geeft op de oude site een 500 (drie acties met route "Contact"); wordt vanzelf opgelost in de nieuwe site.
- /privacybeleid en /cookiebeleid bestaan niet op de oude BCO-site (404): nieuw te maken.
- https://bouwenconstructie.be (zonder www) heeft geen certificaat.
- BuilderId 1039: 28 opgeleverde + Woning Brugge (niet gepubliceerd); in uitvoering: Villa Cauxyde, Keerstraat Vlekkem, Renaat De Rudderstraat; Aalter-Bosstraat en Drongen Luchterenstraat staan op "In ontwerp" (dus niet "op de werf" zolang de status zo staat).
- Werffase (1-6) bestaat niet in CPMCore → veld in ProjectBcoWebsite.

## Stappen
1. Basis: project, Program.cs, ontwerp-assets in wwwroot, gedeelde layout (kop/menu/voet), SEO-model.
2. Startpagina met echte gegevens. 3. Realisaties (overzicht, per type, detail). 4. Op de werf (overzicht, detail met bouwmuur). 5. Over BCO. 6. Contact + formulier + mail. 7. Privacy/cookies + cookietoestemming. 8. 301's, sitemap, robots, JSON-LD. 9. Foto's (srcset). 10. Vergelijking en controlelijst, CPMCore-scherm voor de BCO-velden, omschakeling.

## Voortgang
Stap 1-9 gebouwd op 22/12/2026 (branch wwwbco-core, lokaal getest op poort 5190 met echte data; niet online):
- Layout, Home, Realisaties (overzicht, 4 typepagina's met noindex bij <3, detail), Op de werf (overzicht, detail met bouwmuur en verloop), Over BCO, Contact (formulier, mail, honeypot, spamfilter, reCAPTCHA v3 enkel als ReCaptchaV3SiteKey is ingesteld), Privacy/Cookiebeleid, cookiemelding (GTM pas na toestemming), 301's van de oude adressen, kleine letters/geen slash, sitemap.xml, robots.txt, JSON-LD.
- Contact in Development stuurt/bewaart niets (gedeelde db).
Nog open:
- Stap 10: CPMCore-scherm om ProjectBcoWebsite/ProjectBcoVerloop te bewerken (nu enkel via SQL), vergelijking/controlelijst (controle/meet.js), omschakelen.
- Eigen reCAPTCHA v3-sleutels voor bouwenconstructie.be (ReCaptchaV3SiteKey/SecretKey) + SmtpUser/Password in appsettings.Production.json; controleren dat info@bouwenconstructie.be als afzender mag.
- Over BCO: sectie 'Onze projectleiders' weggelaten (geen namen/portretten). Werf-velden (fase, opdracht, startdatum) leeg tot ingevuld. Verloop-foto's via bestandsnaam uit de projectfoto's.
- Privacy-/cookieteksten zijn een beknopt voorstel: juridisch laten nalezen.
- Foto 20200220134130287.jpg (Parkdomein Kervijn) bestaat niet op cpm.groupln.be (404).

- 22/12: CPMCore-scherm Projecten/BcoWebsite gebouwd (niet browser-getest); kolom UitgelichteFoto = migratie 192 (vóór gebruik uitvoeren). Startpagina/Over BCO/Contact gebruiken die foto, anders de tweede foto.
