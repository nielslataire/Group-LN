"""Vergelijkt de genormaliseerde <body> (live vs core) voor alle sitemap-URL's + hoofdpagina's; toont het aantal verschillende regels.
Entiteiten (&#233; vs é) en witruimte worden genormaliseerd."""
import ssl, os, re, sys, html, difflib, urllib.request, urllib.parse
CORE=sys.argv[2] if len(sys.argv)>2 else "http://127.0.0.1:5188"; LIVE=sys.argv[3] if len(sys.argv)>3 else "https://www.groupln.be"
CTX = ssl.create_default_context()
if os.environ.get("INSECURE") == "1":
    CTX.check_hostname = False; CTX.verify_mode = ssl.CERT_NONE
def fetch(u):
    try: return urllib.request.urlopen(urllib.request.Request(u,headers={"User-Agent":"Mozilla/5.0"}),timeout=40,context=CTX).read().decode("utf-8","replace")
    except Exception as e: return ""
def norm(t):
    m=re.search(r"<body[^>]*>(.*)</body>",t,flags=re.S|re.I); b=m.group(1) if m else t
    b=re.sub(r"\?v=[\w\-_]+","",b); b=re.sub(r"<!--.*?-->","",b,flags=re.S)
    b=re.sub(r'<input name="__RequestVerificationToken"[^>]*>',"",b)
    b=html.unescape(b); b=re.sub(r"\s+"," ",b); b=re.sub(r">\s+<","><",b)
    return [x for x in re.split(r"(?<=>)",b) if x.strip()]
paths=["/","/woonprojecten","/over-ons","/team","/contacteer-ons","/blog","/vacatures","/privacybeleid","/cookiebeleid","/algemene-voorwaarden","/grond-of-pand-aanbieden","/projectbegeleiding"]
for u in re.findall(r"<loc>(.*?)</loc>",fetch(LIVE+"/sitemap.xml")):
    p=urllib.parse.urlparse(u).path
    if p not in paths: paths.append(p)
for p in paths:
    a,b=norm(fetch(LIVE+p)),norm(fetch(CORE+p))
    d=[l for l in difflib.unified_diff(a,b,n=0,lineterm="") if l[:1] in "+-" and not l.startswith(("+++","---"))]
    print(f"{len(d):4d}  {p}   ({len(a)} / {len(b)})")
    if len(sys.argv)>1 and len(d)>=int(sys.argv[1]): [print("      ",l[:170]) for l in d[:12]]
