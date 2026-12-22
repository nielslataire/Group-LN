"""Vergelijkt live site en WWWCOPRO.Core (lokaal) over een URL-lijst: status, redirect, <title>, meta description,
canonical, robots, h1-aantal, JSON-LD-aantal, og:*-tags. Enkel GET's.
Gebruik: PYTHONIOENCODING=utf-8 python tools/compare_site.py [http://127.0.0.1:5188] [https://www.groupln.be]"""
import ssl, os, re, sys, urllib.request, urllib.error, urllib.parse, html
CORE = sys.argv[1] if len(sys.argv) > 1 else "http://127.0.0.1:5188"
LIVE = sys.argv[2] if len(sys.argv) > 2 else "https://www.groupln.be"
class NoRedir(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, *a, **k): return None
CTX = ssl.create_default_context()
if os.environ.get("INSECURE") == "1":  # certificaatfouten negeren (enkel voor een testsite)
    CTX.check_hostname = False; CTX.verify_mode = ssl.CERT_NONE
op = urllib.request.build_opener(NoRedir, urllib.request.HTTPSHandler(context=CTX))
def get(base, path):
    req = urllib.request.Request(base + path, headers={"User-Agent": "Mozilla/5.0 compare"})
    try:
        r = op.open(req, timeout=40); return r.status, r.headers, r.read()
    except urllib.error.HTTPError as e:
        return e.code, e.headers, e.read()
    except Exception as e:
        print("  FOUT bij", base + path, "->", e); return 0, {}, str(e).encode()
def tag(t, pat): m = re.search(pat, t, re.S | re.I); return html.unescape(m.group(1).strip()) if m else None
def info(base, path):
    st, h, body = get(base, path)
    loc = h.get("Location") if h else None
    if loc: loc = urllib.parse.urlparse(loc).path + (("?" + urllib.parse.urlparse(loc).query) if urllib.parse.urlparse(loc).query else "")
    d = {"status": st, "redirect": loc}
    ct = (h.get("Content-Type") or "") if h else ""
    d["ct"] = ct.split(";")[0]
    if "html" in ct:
        t = body.decode("utf-8", "replace")
        d["title"] = tag(t, r"<title[^>]*>(.*?)</title>")
        d["desc"] = tag(t, r'<meta\s+name="description"\s+content="(.*?)"')
        d["canonical"] = tag(t, r'<link\s+rel="canonical"\s+href="(.*?)"')
        d["robots"] = tag(t, r'<meta\s+name="robots"\s+content="(.*?)"')
        d["h1"] = len(re.findall(r"<h1[\s>]", t, re.I))
        d["jsonld"] = len(re.findall(r'application/ld\+json', t))
        d["og"] = len(re.findall(r'property="og:', t))
    elif "xml" in ct:
        d["urls"] = len(re.findall(r"<loc>", body.decode("utf-8", "replace")))
    return d
paths = ["/", "/welkom", "/Home", "/Home/Index", "/woonprojecten", "/commerciele-projecten", "/Projects", "/realisaties", "/References",
 "/over-ons", "/AboutUs", "/over-ons-nieuw", "/projectbegeleiding", "/grond-of-pand-aanbieden", "/team", "/Team", "/ons-team",
 "/contacteer-ons", "/Contact", "/contacteer-ons?onderwerp=projectbegeleiding", "/blog", "/Blog", "/nieuws", "/vacatures", "/privacybeleid", "/cookiebeleid", "/algemene-voorwaarden",
 "/sitemap.xml", "/robots.txt", "/error/404", "/error/500", "/bestaat-niet", "/woonprojecten/bestaat-niet", "/blog/bestaat-niet", "/vacatures/bestaat-niet",
 "/Projects/SendPlan?id=1", "/Projects/SendDoc?id=1", "/Projects/SendBrochure?id=1", "/Projects/SendMail?id=1"]
# URL's uit de live sitemap
st, h, body = get(LIVE, "/sitemap.xml")
for u in re.findall(r"<loc>(.*?)</loc>", body.decode("utf-8", "replace")):
    p = urllib.parse.urlparse(u).path
    if p not in paths: paths.append(p)
print(len(paths), "URL's"); bad = 0
for p in paths:
    a, b = info(LIVE, p), info(CORE, p)
    diffs = [f"{k}: live={a.get(k)!r} core={b.get(k)!r}" for k in sorted(set(a) | set(b)) if a.get(k) != b.get(k)]
    if diffs:
        bad += 1; print("\n" + p); [print("   ", d[:260]) for d in diffs]
print(f"\n{len(paths) - bad} identiek, {bad} met verschillen")
