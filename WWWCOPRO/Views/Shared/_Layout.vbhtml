@imports bo
@Code
    Dim _metaDesc As String = If(Not String.IsNullOrEmpty(CStr(ViewData("MetaDescription"))), CStr(ViewData("MetaDescription")), "Projectontwikkeling en Bouwcoördinatie van alle residentiële bouwprojecten.")
    Dim _ogTitle As String = If(Not String.IsNullOrEmpty(CStr(ViewData("ogtitle"))), CStr(ViewData("ogtitle")), CStr(ViewData("Title")))
    Dim _ogType As String = If(Not String.IsNullOrEmpty(CStr(ViewData("ogtype"))), CStr(ViewData("ogtype")), "website")
    Dim _ogDescription As String = If(Not String.IsNullOrEmpty(CStr(ViewData("ogdescription"))), CStr(ViewData("ogdescription")), _metaDesc)
    Dim _ogImage As String = If(Not String.IsNullOrEmpty(CStr(ViewData("ogimage"))), CStr(ViewData("ogimage")), "https://www.groupln.be/Content/img/logoimg.jpg")
    Dim _defaultCanonical As String = "https://www.groupln.be" & Request.Url.AbsolutePath.ToLowerInvariant().TrimEnd("/"c)
    If _defaultCanonical = "https://www.groupln.be" Then _defaultCanonical &= "/"
    Dim _ogUrl As String = If(Not String.IsNullOrEmpty(CStr(ViewData("ogurl"))), CStr(ViewData("ogurl")), _defaultCanonical)
    Dim _canonical As String = If(Not String.IsNullOrEmpty(CStr(ViewData("canonical"))), CStr(ViewData("canonical")), _defaultCanonical)
    Dim _heroHeader As Boolean = CBool(If(ViewData("HeroHeader"), False))
    ' Scrollafstand waarna de transparante hero-header solide wordt. Per pagina te
    ' overschrijven via ViewData("StickyStartAt") — laag zetten op pagina's met een
    ' korte hero, zodat de titel niet lang "achter" het menu doorschuift.
    Dim _stickyStartAt As Integer = If(_heroHeader, 175, 0)
    If ViewData("StickyStartAt") IsNot Nothing Then _stickyStartAt = CInt(ViewData("StickyStartAt"))
End Code
<!DOCTYPE html>
<html lang="nl">
<head>
    <script type="text/javascript">
        (function (c, l, a, r, i, t, y) {
            c[a] = c[a] || function () { (c[a].q = c[a].q || []).push(arguments) };
            t = l.createElement(r); t.async = 1; t.src = "https://www.clarity.ms/tag/" + i;
            y = l.getElementsByTagName(r)[0]; y.parentNode.insertBefore(t, y);
        })(window, document, "clarity", "script", "yi3jqkgfe3");
    </script>
    <!-- Google Consent Mode v2 — standaard alles geweigerd tot de bezoeker kiest (zie cookie-consent.js) -->
    <script>
        window.dataLayer = window.dataLayer || [];
        function gtag() { dataLayer.push(arguments); }
        gtag('consent', 'default', {
            ad_storage: 'denied',
            ad_user_data: 'denied',
            ad_personalization: 'denied',
            analytics_storage: 'denied',
            functionality_storage: 'granted',
            security_storage: 'granted',
            wait_for_update: 500
        });
        gtag('set', 'ads_data_redaction', true);

        // Google Tag Manager wordt pas geladen nadat de bezoeker statistiek of marketing aanvaardt.
        window.grouplnLoadGTM = function () {
            if (window.__grouplnGtmLoaded) { return; }
            window.__grouplnGtmLoaded = true;
            (function (w, d, s, l, i) {
                w[l] = w[l] || []; w[l].push({ 'gtm.start': new Date().getTime(), event: 'gtm.js' });
                var f = d.getElementsByTagName(s)[0], j = d.createElement(s),
                    dl = l != 'dataLayer' ? '&l=' + l : '';
                j.async = true; j.src = 'https://www.googletagmanager.com/gtm.js?id=' + i + dl;
                f.parentNode.insertBefore(j, f);
            })(window, document, 'script', 'dataLayer', 'GTM-KG5HPVWR');
        };
    </script>
    <!-- End Consent Mode / GTM-loader -->
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <title>@ViewData("Title")</title>
    <meta name="keywords" content="bouw appartement ontwikkeling appartementen coordinatie coördinatie opvolging project woning woningen budget controle werfopvolging werf bouwwerf bouwproject appartementsbouw vlaanderen oost-vlaanderen drongen klaverdries bouwteam copro" />
    <meta name="description" content="@_metaDesc" />
    <meta name="author" content="Group LN">
    <link rel="icon" href="@Url.Content("~/content/img/favicon.ico")" type="image/x-icon" />
    <meta property="og:title" content="@_ogTitle" />
    <meta property="og:type" content="@_ogType" />
    <meta property="og:description" content="@_ogDescription" />
    <meta property="og:image" content="@_ogImage" />
    <meta property="og:url" content="@_ogUrl" />
    <meta property="og:locale" content="nl_BE" />
    <meta property="og:site_name" content="Group LN" />
    @If Not String.IsNullOrEmpty(CStr(ViewData("twittercard"))) Then
        @<meta name="twitter:card" content="@ViewData("twittercard")" />
        @<meta name="twitter:title" content="@ViewData("twittertitle")" />
        @<meta name="twitter:description" content="@ViewData("twitterdescription")" />
        @<meta name="twitter:image" content="@ViewData("twitterimage")" />
    End If
    <link rel="canonical" href="@_canonical" />
    <script type="application/ld+json">
        {
          "@@id": "https://www.groupln.be/#organization",
          "@@context": "https://schema.org",
          "@@type": [
            "Organization",
            "LocalBusiness"
          ],
          "name": "Group LN",
          "url": "https://www.groupln.be/",
          "logo": "https://www.groupln.be/Content/img/logoimg.jpg",
          "image": "https://www.groupln.be/Content/img/logoimg.jpg",
          "telephone": "+32 9 216 49 50",
          "email": "info@groupln.be",
          "address": {
            "@@type": "PostalAddress",
            "streetAddress": "Klaverdries 53",
            "postalCode": "9031",
            "addressLocality": "Drongen",
            "addressRegion": "Oost-Vlaanderen",
            "addressCountry": {
              "@@type": "Country",
              "name": "BE"
            }
          },
          "areaServed": [
            {
              "@@type": "AdministrativeArea",
              "name": "Oost-Vlaanderen"
            },
            {
              "@@type": "AdministrativeArea",
              "name": "West-Vlaanderen"
            },
            {
               "@@type": "AdministrativeArea",
               "name": "Antwerpen"
             }
          ],
          "contactPoint": {
            "@@type": "ContactPoint",
            "telephone": "+32 9 216 49 50",
            "email": "info@groupln.be",
            "contactType": "sales",
            "areaServed": "BE",
            "availableLanguage": [
              "nl",
              "fr",
              "en"
            ]
          },
          "sameAs": [
            "https://www.facebook.com/GROUPLN",
            "https://www.linkedin.com/company/group-ln",
            "https://www.instagram.com/group.ln/"
          ]
        }
    </script>
    <!-- Web Fonts  -->
    <link href="https://fonts.googleapis.com/css2?family=Open+Sans:wght@300;400;600;700;800&family=Playfair+Display:wght@400;500;600&display=swap" rel="stylesheet" type="text/css">
    <link href="https://unpkg.com/boxicons@2.1.4/css/boxicons.min.css" rel="stylesheet" />
    @* reCAPTCHA wordt niet meer globaal geladen: elke pagina met een formulier (Contact, Blog/Artikel,
        Projects/Detail, Projects/Inschrijving) laadt zelf de juiste v3-api.js met render-sleutel. *@
    @Styles.Render("~/Vendor/css")
    @Styles.Render("~/Content/theme")
    @Styles.Render("~/Content/skin")
    <link rel="stylesheet" href="@Url.Content("~/Content/footer.css")" />
    <link rel="stylesheet" href="@Url.Content("~/Content/form-busy.css")" />
    <link rel="stylesheet" href="@Url.Content("~/Content/reveal.css")" />
    <link rel="stylesheet" href="@Url.Content("~/Content/cookie-consent.css")" />
    <script>
        if ('IntersectionObserver' in window) {
            document.documentElement.classList.add('js-reveal');
        }
    </script>
    @RenderSection("PageMeta", required:=False)
    @RenderSection("PageStyle", required:=False)

</head>
<body>
    @* Google Tag Manager laadt via Consent Mode pas na toestemming (zie <head> + cookie-consent.js).
       De <noscript>-fallback is bewust weggelaten: zonder JavaScript kan er geen toestemming gevraagd worden. *@
    <a class="skip-to-content" href="#main">Naar de inhoud</a>
    <div class="body">
        <header id="header" class="header-no-border-bottom header-full-width @(If(_heroHeader, "header-transparent header-transparent-brand", ""))" data-plugin-options='{"stickyEnabled": true, "stickyEnableOnBoxed": true, "stickyEnableOnMobile": true, "stickyStartAt": @_stickyStartAt, "stickySetTop": 0, "stickyChangeLogo": false}'>
            <div class="header-body">
                <div class="header-container container-fluid">
                    <div class="header-row header-row-redesign">
                        <div class="header-column header-logo-col">
                            <div class="header-logo">
                                <a href="@Url.Action("Index", "Home")" class="header-logo-brand">
                                    <img alt="Group LN" class="header-brand-img" src="@Url.Content("~/Content/img/logo.png")">
                                    <span class="header-brand-text">
                                        <span class="header-brand-name">GROUP LN</span>
                                        <span class="header-brand-sub">Projectontwikkeling</span>
                                    </span>
                                  
                                </a>
                            </div>
                            <a href="tel:+3292164950" class="header-phone">
                                <span class="header-phone-icon"><i class="fa fa-phone" aria-hidden="true"></i></span>
                                <span class="header-phone-text">
                                    <span class="header-phone-label">Bel ons</span>
                                    <span class="header-phone-number">+32 (0)9 216 49 50</span>
                                </span>
                            </a>
                        </div>
                        <div class="header-column header-nav-col">
                            <nav class="hero-nav-items" id="heroNavItems">
                                <a class="hero-nav-item" href="@Url.Action("Index", "Projects", New With {.id = UrlParameter.Optional})">Woonprojecten</a>
                                <a class="hero-nav-item" href="@Url.RouteUrl("Grondverwerving")">Grond aanbieden</a>
                                <a class="hero-nav-item" href="@Url.Action("Index", "Blog")">Blog</a>
                                <a class="hero-nav-item" href="@Url.Action("Index", "Contact")">Contact</a>
                            </nav>
                            <button type="button" id="navOverlayToggle" class="hamburger-btn" aria-label="Menu openen" aria-expanded="false" aria-controls="navOverlay">
                                <span class="hamburger-lines" aria-hidden="true"><span></span><span></span><span></span></span>
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </header>

        <div id="navOverlay" class="nav-overlay" aria-hidden="true">
            <div class="nav-overlay-backdrop" data-nav-overlay-close></div>
            <div class="nav-overlay-panel" role="dialog" aria-modal="true" aria-label="Menu">
                <button type="button" id="navOverlayClose" class="nav-overlay-close" aria-label="Menu sluiten">&times;</button>
                <nav>
                    <ul class="nav-overlay-list" id="mainNav">
                        <li>
                            <a href="@Url.Action("Index", "Home")">
                                Home
                            </a>
                        </li>
                        <li>
                            <a href="@Url.Action("Index", "AboutUs")">
                                Over ons
                            </a>
                        </li>
                        <li>
                            <a href="@Url.Action("Index", "Projects", New With {.id = UrlParameter.Optional})">
                                Woonprojecten
                            </a>
                        </li>
                        <li>
                            <a href="@Url.RouteUrl("Grondverwerving")">
                                Grond aanbieden
                            </a>
                        </li>
                        <li>
                            <a href="@Url.Action("Commercieel", "Projects")">
                                Commercieel
                            </a>
                        </li>
                        <li>
                            <a href="@Url.Action("Index", "References", New With {.id = UrlParameter.Optional})">
                                Realisaties
                            </a>
                        </li>
                        <li>
                            <a href="@Url.Action("Index", "Blog")">
                                Blog
                            </a>
                        </li>
                        <li>
                            <a href="@Url.Action("Index", "Team")">
                                Team
                            </a>
                        </li>
                        <li>
                            <a href="@Url.RouteUrl("Vacatures")">
                                Vacatures
                            </a>
                        </li>
                        <li>
                            <a href="@Url.Action("Index", "Contact")">
                                Contact
                            </a>
                        </li>
                    </ul>
                </nav>
                <div class="nav-overlay-info">
                    <div class="nav-overlay-contact">
                        <h4>Contact</h4>
                        <p><a href="tel:+3292164950">+32 (0)9 216 49 50</a></p>
                        <p><a href="mailto:info@groupln.be">info@groupln.be</a></p>
                    </div>
                    <div class="nav-overlay-address">
                        <h4>Adres</h4>
                        <p>Klaverdries 53, 9031 Drongen</p>
                    </div>
                </div>
            </div>
        </div>
        <main id="main" role="main" class="main" tabindex="-1">
            @RenderBody()
        </main>
        <footer id="footer" class="site-footer">
            <div class="container">
                <p class="footer-quote">Bouwen aan plekken waar mensen graag thuiskomen.</p>
            </div>
            <div class="container">
                <div class="footer-divider"></div>
            </div>
            <div class="container">
                <div class="footer-columns">
                    <div class="footer-col footer-col-brand">
                        <a href="@Url.Action("Index", "Home")" class="footer-logo-brand">
                            <img alt="Group LN" class="footer-brand-img" src="@Url.Content("~/Content/img/logo.png")">
                            <span class="footer-brand-text">
                                <span class="footer-brand-name">GROUP LN</span>
                                <span class="footer-brand-sub">Projectontwikkeling</span>
                            </span>
                        </a>
                        <ul class="footer-social">
                            <li><a href="https://www.instagram.com/group.ln/" target="_blank" rel="noopener" aria-label="Instagram"><i class="bx bxl-instagram" aria-hidden="true"></i></a></li>
                            <li><a href="https://www.linkedin.com/company/group-ln" target="_blank" rel="noopener" aria-label="LinkedIn"><i class="bx bxl-linkedin" aria-hidden="true"></i></a></li>
                            <li><a href="https://www.facebook.com/GROUPLN" target="_blank" rel="noopener" aria-label="Facebook"><i class="bx bxl-facebook" aria-hidden="true"></i></a></li>
                            <li><a href="@("https://www.tiktok.com/@groupln_")" target="_blank" rel="noopener" aria-label="TikTok"><i class="bx bxl-tiktok" aria-hidden="true"></i></a></li>
                            <li><a href="@("https://www.youtube.com/@Group_LN")" target="_blank" rel="noopener" aria-label="YouTube"><i class="bx bxl-youtube" aria-hidden="true"></i></a></li>
                        </ul>
                    </div>
                    <div class="footer-col footer-col-projecten">
                        <h4 class="footer-col-title">Projecten</h4>
                        <ul class="footer-links">
                            <li><a href="@Url.Action("Index", "Projects", New With {.id = UrlParameter.Optional})">Woonprojecten</a></li>
                            <li><a href="@Url.Action("Commercieel", "Projects")">Commercieel</a></li>
                            <li><a href="@Url.Action("Index", "References", New With {.id = UrlParameter.Optional})">Realisaties</a></li>
                        </ul>
                    </div>
                    <div class="footer-col footer-col-groupln">
                        <h4 class="footer-col-title">Group LN</h4>
                        <ul class="footer-links">
                            <li><a href="@Url.Action("Index", "AboutUs")">Over ons</a></li>
                            <li><a href="@Url.Action("Index", "Blog")">Blog</a></li>
                            <li><a href="@Url.Action("Index", "Contact")">Contact</a></li>
                        </ul>
                    </div>
                    <div class="footer-col">
                        <h4 class="footer-col-title">Gegevens</h4>
                        <ul class="footer-links">
                            <li>Klaverdries 53</li>
                            <li>9031 Drongen</li>
                            <li><a href="tel:+3292164950">+32 (0)9 216 49 50</a></li>
                            <li><a href="mailto:info@groupln.be">info@groupln.be</a></li>
                        </ul>
                    </div>
                </div>
            </div>
            <div class="footer-bottom">
                <div class="container footer-bottom-inner">
                    <p class="footer-copyright">© @DateTime.Now.Year Group LN · Projectontwikkeling</p>
                    <ul class="footer-legal">
                        <li><a href="@Url.Action("Privacybeleid", "Legal")">Privacybeleid</a></li>
                        <li><a href="@Url.Action("Cookiebeleid", "Legal")">Cookiebeleid</a></li>
                        <li><a href="@Url.Action("AlgemeneVoorwaarden", "Legal")">Algemene voorwaarden</a></li>
                    </ul>
                    <p class="footer-ai-note"><i class="bx bx-time-five" aria-hidden="true"></i> Onderdelen van deze site zijn met AI-ondersteuning gebouwd</p>
                </div>
            </div>
        </footer>
    </div>
    @Scripts.Render("~/Vendor/jquerybundle")
    @Scripts.Render("~/Vendor/headlibs")
    @Scripts.Render("~/Vendor/jsbundle")
    @Scripts.Render("~/Scripts/jsbundle")
    <script src="@Url.Content("~/Scripts/form-busy.js")"></script>
    @RenderSection("scripts", required:=False)
    @*@section scripts
            <script>
                $(function () {
                    $('#FormNewsletter').submit(function () {
                        if ($(this).valid()) {
                            $.ajax({
                                url: this.action,
                                type: this.method,
                                data: $(this).serialize(),
                                success: function (result) {

                                    if(result.success === true){
                                        //$.post(result.url,function(partial){
                                        //    $('#DepartmentRows').html(partial);
                                        //});

                                    }
                                    else{
                                        //$.post(result.url,function(partial){
                                        $('#ValSummary').html(partial);
                                        //});
                                    }

                                }

                            });
                        }
                        return false;
                    });
                });
            </script>
        End Section*@

    @* ── Cookietoestemming ── *@
    @* Banner staat gecentreerd op het scherm met een blokkerende overlay; op gsm (≤767px) als bottom sheet onderaan (zie cookie-consent.css/.js). *@
    <div id="ccConsent" class="cc">
        <div class="cc-overlay" data-cc-close-prefs></div>

        <div class="cc-banner" role="dialog" aria-live="polite" aria-labelledby="ccBannerTitle" aria-describedby="ccBannerText">
            <div class="cc-banner-inner">
                <p id="ccBannerTitle" class="cc-banner-title">Cookies op deze website</p>
                <p id="ccBannerText" class="cc-banner-text">
                    We gebruiken noodzakelijke cookies om de site te laten werken. Met jouw toestemming
                    plaatsen we ook cookies voor statistiek en marketing. Meer info in ons
                    <a href="@Url.Action("Cookiebeleid", "Legal")">cookiebeleid</a>.
                </p>
                <div class="cc-banner-acties">
                    <button type="button" class="cc-btn cc-btn-ghost" data-cc-action="reject">Alles weigeren</button>
                    <button type="button" class="cc-btn cc-btn-primary" data-cc-action="accept">Alles aanvaarden</button>
                </div>
                <button type="button" class="cc-prefs-link" data-cc-action="prefs">Voorkeuren aanpassen</button>
            </div>
        </div>

        <div class="cc-dialog" role="dialog" aria-modal="true" aria-labelledby="ccDialogTitle">
            <div class="cc-dialog-panel">
                <div class="cc-dialog-head">
                    <p id="ccDialogTitle" class="cc-dialog-title">Cookievoorkeuren</p>
                    <button type="button" class="cc-dialog-close" data-cc-close-prefs aria-label="Sluiten">&times;</button>
                </div>
                <div class="cc-dialog-body">
                    <p class="cc-dialog-intro">
                        Kies welke cookies we mogen plaatsen. Je kan je keuze later altijd wijzigen via
                        het cookie-icoon linksonder op elke pagina.
                    </p>

                    <div class="cc-cat">
                        <div class="cc-cat-head">
                            <span class="cc-cat-naam">Noodzakelijk</span>
                            <span class="cc-cat-verplicht">Altijd actief</span>
                        </div>
                        <p class="cc-cat-tekst">Nodig om de website en de formulieren te laten werken en om je cookiekeuze te onthouden. Deze kan je niet uitschakelen.</p>
                    </div>

                    <div class="cc-cat">
                        <div class="cc-cat-head">
                            <label class="cc-cat-naam" for="ccCatAnalytics">Statistiek</label>
                            <span class="cc-switch">
                                <input type="checkbox" id="ccCatAnalytics" />
                                <span class="cc-switch-slider"></span>
                            </span>
                        </div>
                        <p class="cc-cat-tekst">Anonieme statistiek over het gebruik van de site (Google Analytics), zodat we de website kunnen verbeteren.</p>
                    </div>

                    <div class="cc-cat">
                        <div class="cc-cat-head">
                            <label class="cc-cat-naam" for="ccCatMarketing">Marketing</label>
                            <span class="cc-switch">
                                <input type="checkbox" id="ccCatMarketing" />
                                <span class="cc-switch-slider"></span>
                            </span>
                        </div>
                        <p class="cc-cat-tekst">Cookies waarmee we onze advertenties relevanter kunnen maken en het resultaat ervan kunnen meten.</p>
                    </div>
                </div>
                <div class="cc-dialog-acties">
                    <button type="button" class="cc-btn cc-btn-ghost" data-cc-action="reject">Alles weigeren</button>
                    <button type="button" class="cc-btn cc-btn-primary" data-cc-action="save">Keuze bewaren</button>
                </div>
            </div>
        </div>
    </div>

    <button type="button" id="ccFab" class="cc-fab" aria-label="Cookievoorkeuren openen">
        <svg viewBox="0 0 24 24" width="22" height="22" aria-hidden="true" focusable="false">
            <path fill="currentColor" d="M12 2a10 10 0 1 0 10 10 4 4 0 0 1-4-4 3 3 0 0 1-3-3 3 3 0 0 1-3-3zm-3.5 7a1.5 1.5 0 1 1 0 3 1.5 1.5 0 0 1 0-3zm7 6a1.5 1.5 0 1 1 0 3 1.5 1.5 0 0 1 0-3zm-6 1a1 1 0 1 1 0 2 1 1 0 0 1 0-2zm4-6a1 1 0 1 1 0 2 1 1 0 0 1 0-2z"/>
        </svg>
    </button>

    <script src="@Url.Content("~/Scripts/cookie-consent.js")"></script>
</body>
</html>
