"""Eenvoudige VB-Razor -> C#-Razor omzetting voor views zonder echte VB-logica.
Gebruik: python tools/vbhtml2cshtml.py <bron.vbhtml> <doel.cshtml>
Zet om: @Imports (weg), @Code-blok met Layout/ViewData/commentaar, @section ... End Section, Url.Action/RouteUrl naar vaste paden.
Meldt alles wat nog VB lijkt, zodat dat met de hand nagekeken wordt."""
import re, sys
LINKS = {("Index","Home"):"/", ("Index","AboutUs"):"/over-ons", ("Index","Projects"):"/woonprojecten",
 ("Commercieel","Projects"):"/commerciele-projecten", ("Index","References"):"/realisaties",
 ("Index","Blog"):"/blog", ("Index","Team"):"/team", ("Index","Contact"):"/contacteer-ons",
 ("Privacybeleid","Legal"):"/privacybeleid", ("Cookiebeleid","Legal"):"/cookiebeleid",
 ("AlgemeneVoorwaarden","Legal"):"/algemene-voorwaarden", ("Projectmanagement","AboutUs"):"/projectbegeleiding",
 ("Grondverwerving","AboutUs"):"/grond-of-pand-aanbieden"}
ROUTES = {"OverOnsHub":"/over-ons","Grondverwerving":"/grond-of-pand-aanbieden","Vacatures":"/vacatures","Projectbegeleiding":"/projectbegeleiding"}

def code_block(m):
    out=[]
    for line in m.group(1).splitlines():
        s=line.strip()
        if not s: continue
        if s.startswith("'"): out.append("    //"+s[1:]); continue
        if re.match(r'Layout\s*=', s): continue
        mm=re.match(r'ViewData\("(\w+)"\)\s*=\s*(.+)$', s)
        if mm: out.append(f'    ViewData["{mm.group(1)}"] = {mm.group(2)};'); continue
        out.append("    /*VB?*/ "+s)
    return "@{\n"+"\n".join(out)+"\n}\n" if out else ""

def convert(src):
    src=src.lstrip("\ufeff")
    src=re.sub(r'^@Imports .*\n','',src,flags=re.M|re.I)
    src=re.sub(r'^@Code\s*\n(.*?)^\s*End Code\s*\n?', code_block, src, count=1, flags=re.S|re.M|re.I)
    # secties (niet-geneste, op regelbegin)
    src=re.sub(r'^@section (\w+)\s*\n', r'@section \1 {\n', src, flags=re.M|re.I)
    src=re.sub(r'^\s*End Section\s*$', '}', src, flags=re.M|re.I)
    def _link(m):
        url=LINKS[(m.group(1),m.group(2))]
        q=re.search(r'\.onderwerp\s*=\s*"([^"]*)"', m.group(3) or "")
        return url+("?onderwerp="+q.group(1).replace(" ","%20") if q else "")
    src=re.sub(r'@Url\.Action\("(\w+)", "(\w+)"(?:, (New With \{[^}]*\}))?\)', _link, src)
    src=re.sub(r'@Url\.RouteUrl\("(\w+)"\)', lambda m: ROUTES[m.group(1)], src)
    return src

if __name__=="__main__":
    s=open(sys.argv[1],encoding="utf-8-sig").read()
    o=convert(s)
    open(sys.argv[2],"w",encoding="utf-8").write(o)
    flags=[f"{i+1}: {l.strip()[:110]}" for i,l in enumerate(o.splitlines()) if re.search(r'/\*VB\?\*/|\bEnd (If|Code|Section|Function|Sub)\b|\bDim \b|For Each|\bThen\b|CStr\(|:=|Html\.Raw|Url\.Action|Url\.RouteUrl|\bNew With\b|\bNothing\b|IsNot', l)]
    print(sys.argv[2], "-> nog na te kijken:", flags if flags else "niets")
