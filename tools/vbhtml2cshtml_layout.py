# Eenmalige hulp: zet WWWCOPRO/Views/Shared/_Layout.vbhtml om naar WWWCOPRO.Core/Views/Shared/_Layout.cshtml
import re
src = open("WWWCOPRO/Views/Shared/_Layout.vbhtml", encoding="utf-8-sig").read()

links = {
 ("Index","Home"):"/", ("Index","AboutUs"):"/over-ons", ("Index","Projects"):"/woonprojecten",
 ("Commercieel","Projects"):"/commerciele-projecten", ("Index","References"):"/realisaties",
 ("Index","Blog"):"/blog", ("Index","Team"):"/team", ("Index","Contact"):"/contacteer-ons",
 ("Privacybeleid","Legal"):"/privacybeleid", ("Cookiebeleid","Legal"):"/cookiebeleid",
 ("AlgemeneVoorwaarden","Legal"):"/algemene-voorwaarden",
}
routes = {"Grondverwerving":"/grond-of-pand-aanbieden", "Vacatures":"/vacatures"}

# 1. VB-kop vervangen
head_cs = '''@using Microsoft.AspNetCore.Http.Extensions
@{
    string Vd(string key) => ViewData[key] as string ?? "";
    var metaDesc = !string.IsNullOrEmpty(Vd("MetaDescription")) ? Vd("MetaDescription") : "Projectontwikkeling en Bouwcoördinatie van alle residentiële bouwprojecten.";
    var ogTitle = !string.IsNullOrEmpty(Vd("ogtitle")) ? Vd("ogtitle") : Vd("Title");
    var ogType = !string.IsNullOrEmpty(Vd("ogtype")) ? Vd("ogtype") : "website";
    var ogDescription = !string.IsNullOrEmpty(Vd("ogdescription")) ? Vd("ogdescription") : metaDesc;
    var ogImage = !string.IsNullOrEmpty(Vd("ogimage")) ? Vd("ogimage") : "https://www.groupln.be/Content/img/logoimg.jpg";
    var defaultCanonical = "https://www.groupln.be" + (Context.Request.Path.Value ?? "").ToLowerInvariant().TrimEnd('/');
    if (defaultCanonical == "https://www.groupln.be") { defaultCanonical += "/"; }
    var ogUrl = !string.IsNullOrEmpty(Vd("ogurl")) ? Vd("ogurl") : defaultCanonical;
    var canonical = !string.IsNullOrEmpty(Vd("canonical")) ? Vd("canonical") : defaultCanonical;
    var heroHeader = ViewData["HeroHeader"] is bool hh && hh;
    // Scrollafstand waarna de transparante hero-header solide wordt. Per pagina te
    // overschrijven via ViewData["StickyStartAt"] - laag zetten op pagina's met een
    // korte hero, zodat de titel niet lang "achter" het menu doorschuift.
    var stickyStartAt = heroHeader ? 175 : 0;
    if (ViewData["StickyStartAt"] != null) { stickyStartAt = Convert.ToInt32(ViewData["StickyStartAt"]); }
}
'''
src = re.sub(r"^@imports bo\s*@Code.*?End Code\s*", head_cs, src, count=1, flags=re.S|re.I)

# 2. twitter-blok
src = re.sub(r'@If Not String\.IsNullOrEmpty\(CStr\(ViewData\("twittercard"\)\)\) Then\s*(.*?)\s*End If',
  lambda m: '@if (!string.IsNullOrEmpty(Vd("twittercard")))\n    {\n        ' +
    re.sub(r'@(<meta)', r'\1', m.group(1)).replace('@ViewData("twittercard")','@Vd("twittercard")').replace('@ViewData("twittertitle")','@Vd("twittertitle")').replace('@ViewData("twitterdescription")','@Vd("twitterdescription")').replace('@ViewData("twitterimage")','@Vd("twitterimage")') + '\n    }',
  src, count=1, flags=re.S)

# 3. variabelen
for a,b in [("@_metaDesc","@metaDesc"),("@_ogTitle","@ogTitle"),("@_ogType","@ogType"),("@_ogDescription","@ogDescription"),("@_ogImage","@ogImage"),("@_ogUrl","@ogUrl"),("@_canonical","@canonical"),("@_stickyStartAt","@stickyStartAt")]:
    src = src.replace(a,b)
src = src.replace('<title>@ViewData("Title")</title>','<title>@Vd("Title")</title>')
src = src.replace('@(If(_heroHeader, "header-transparent header-transparent-brand", ""))','@(heroHeader ? "header-transparent header-transparent-brand" : "")')

# 4. bundels -> losse tags (zelfde volgorde als BundleConfig)
def css(paths): return "\n".join(f'    <link rel="stylesheet" href="{p}" asp-append-version="true" />' for p in paths)
def js(paths): return "\n".join(f'    <script src="{p}" asp-append-version="true"></script>' for p in paths)
vendor_css = ["/vendor/bootstrap/css/bootstrap.min.css","/vendor/font-awesome/css/font-awesome.min.css","/vendor/simple-line-icons/css/simple-line-icons.min.css","/vendor/owl.carousel/assets/owl.carousel.min.css","/vendor/owl.carousel/assets/owl.theme.default.min.css","/vendor/magnific-popup/magnific-popup.min.css","/vendor/pnotify/pnotify.custom.css"]
theme_css = ["/content/theme.css","/content/theme-elements.css","/content/theme-blog.css","/content/theme-shop.css","/content/theme-animate.css","/content/custom.css"]
vendor_js = ["/vendor/jquery.appear/jquery.appear.min.js","/vendor/jquery.easing/jquery.easing.min.js","/vendor/jquery-cookie/jquery-cookie.min.js","/vendor/bootstrap/js/bootstrap.min.js","/vendor/common/common.min.js","/vendor/jquery.validation/jquery.validation.min.js","/vendor/isotope/jquery.isotope.min.js","/vendor/owl.carousel/owl.carousel.min.js","/vendor/magnific-popup/jquery.magnific-popup.min.js","/vendor/pnotify/pnotify.custom.js"]
site_js = ["/Scripts/theme.js","/Scripts/custom.js","/scripts/real-estate.js","/Scripts/theme.init.js","/Scripts/reveal.js"]
src = src.replace('@Styles.Render("~/Vendor/css")', css(vendor_css).lstrip())
src = src.replace('@Styles.Render("~/Content/theme")', css(theme_css).lstrip())
src = src.replace('@Styles.Render("~/Content/skin")', css(["/content/skins/default.css"]).lstrip())
src = src.replace('@Scripts.Render("~/Vendor/jquerybundle")', js(["/Vendor/jquery/jquery.js"]).lstrip())
src = src.replace('@Scripts.Render("~/Vendor/headlibs")', js(["/vendor/modernizr/modernizr.min.js"]).lstrip())
src = src.replace('@Scripts.Render("~/Vendor/jsbundle")', js(vendor_js).lstrip())
src = src.replace('@Scripts.Render("~/Scripts/jsbundle")', js(site_js).lstrip())
# overige eigen stylesheets/scripts: cache-busting
src = re.sub(r'<link rel="stylesheet" href="@Url\.Content\("~/Content/([^"]+)"\)" />', r'<link rel="stylesheet" href="/Content/\1" asp-append-version="true" />', src)
src = re.sub(r'<script src="@Url\.Content\("~/Scripts/([^"]+)"\)"></script>', r'<script src="/Scripts/\1" asp-append-version="true"></script>', src)

# 5. secties
src = re.sub(r'@RenderSection\("(\w+)", required:=False\)', r'@await RenderSectionAsync("\1", required: false)', src)

# 6. links
src = re.sub(r'@Url\.Action\("(\w+)", "(\w+)"(?:, New With \{[^}]*\})?\)', lambda m: links[(m.group(1),m.group(2))], src)
src = re.sub(r'@Url\.RouteUrl\("(\w+)"\)', lambda m: routes[m.group(1)], src)
open("WWWCOPRO.Core/Views/Shared/_Layout.cshtml","w",encoding="utf-8").write(src)

left = [l.strip()[:120] for l in src.splitlines() if re.search(r'Url\.Action|Url\.RouteUrl|\bEnd (If|Code|Section)\b|CStr|Request\.Url|Styles\.|Scripts\.Render|:=|\bThen\b', l)]
print("restanten:", left)
