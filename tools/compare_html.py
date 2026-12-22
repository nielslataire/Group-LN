"""Vergelijkt de HTML van de live site met die van WWWCOPRO.Core (lokaal): <body> genormaliseerd, verschillen getoond.
Gebruik: python tools/compare_html.py live.html core.html"""
import re, sys, difflib
def norm(path):
    t=open(path,encoding="utf-8",errors="replace").read()
    m=re.search(r"<body[^>]*>(.*)</body>",t,flags=re.S|re.I)
    b=m.group(1) if m else t
    b=re.sub(r"\?v=[\w\-_]+","",b)               # cache-busting hashes
    b=re.sub(r"<!--.*?-->","",b,flags=re.S)
    b=re.sub(r"[ \t]+"," ",b)
    lines=[l.strip() for l in b.splitlines() if l.strip()]
    return lines
a,b=norm(sys.argv[1]),norm(sys.argv[2])
d=[l for l in difflib.unified_diff(a,b,"live","core",lineterm="",n=0) if not l.startswith(("@@","---","+++"))]
print(len(a),"regels live,",len(b),"regels core,",len(d),"verschillen")
for l in d[:int(sys.argv[3]) if len(sys.argv)>3 else 40]: print(l[:200])
