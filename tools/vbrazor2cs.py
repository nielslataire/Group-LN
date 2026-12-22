"""VB-Razor (.vbhtml) -> C#-Razor (.cshtml) voor views mét logica (If/For Each/Dim/lambda's).

Gebruik: python tools/vbrazor2cs.py <bron.vbhtml> <doel.cshtml>

Doet: @ModelType/@Imports/@Code/@section, If/ElseIf/Else/End If, For Each/Next, Dim, If(a,b,c), AndAlso/OrElse/
Not/IsNot Nothing/&, lambda's (Function(x) expr), New X(Of T), ViewData("x"), Url.Action/RouteUrl naar vaste paden.
Wat het niet begrijpt blijft staan met een /*VB?*/-markering; de C#-compiler wijst de rest aan.
Niet bedoeld als volledige VB-parser: altijd nakijken en bouwen.
"""
import re, sys

LINKS = {("Index","Home"):"/", ("Index","AboutUs"):"/over-ons", ("Index","Projects"):"/woonprojecten",
 ("Commercieel","Projects"):"/commerciele-projecten", ("Index","References"):"/realisaties",
 ("Index","Blog"):"/blog", ("Index","Team"):"/team", ("Index","Contact"):"/contacteer-ons",
 ("Privacybeleid","Legal"):"/privacybeleid", ("Cookiebeleid","Legal"):"/cookiebeleid",
 ("AlgemeneVoorwaarden","Legal"):"/algemene-voorwaarden", ("Projectmanagement","AboutUs"):"/projectbegeleiding",
 ("Grondverwerving","AboutUs"):"/grond-of-pand-aanbieden"}
ROUTES = {"OverOnsHub":"/over-ons","Grondverwerving":"/grond-of-pand-aanbieden","Vacatures":"/vacatures",
          "Projectbegeleiding":"/projectbegeleiding"}

TYPES = {"Integer":"int","String":"string","Boolean":"bool","Decimal":"decimal","Double":"double","Long":"long","Date":"DateTime","Object":"object"}

# ---------------------------------------------------------------- expressies

def split_strings(s):
    """Splitst in [(is_string, tekst)]; VB-strings gebruiken "" als escape."""
    out, i, buf = [], 0, ""
    while i < len(s):
        c = s[i]
        if c == '"':
            if buf: out.append((False, buf)); buf = ""
            j = i + 1; lit = '"'
            while j < len(s):
                if s[j] == '"':
                    if j + 1 < len(s) and s[j+1] == '"': lit += '\\"'; j += 2; continue
                    lit += '"'; j += 1; break
                lit += s[j]; j += 1
            out.append((True, lit)); i = j
        else:
            buf += c; i += 1
    if buf: out.append((False, buf))
    return out

def find_close(s, i):
    """s[i] == '(' -> index van de bijbehorende ')'."""
    depth = 0; instr = False; j = i
    while j < len(s):
        c = s[j]
        if c == '"':
            if instr and j + 1 < len(s) and s[j+1] == '"': j += 2; continue
            instr = not instr
        elif not instr:
            if c == '(': depth += 1
            elif c == ')':
                depth -= 1
                if depth == 0: return j
        j += 1
    return -1

def split_args(s):
    args, depth, instr, cur = [], 0, False, ""
    i = 0
    while i < len(s):
        c = s[i]
        if c == '"':
            if instr and i + 1 < len(s) and s[i+1] == '"': cur += '""'; i += 2; continue
            instr = not instr
        if not instr:
            if c in "({": depth += 1
            elif c in ")}": depth -= 1
            elif c == "," and depth == 0: args.append(cur); cur = ""; i += 1; continue
        cur += c; i += 1
    args.append(cur)
    return [a.strip() for a in args]

def tr_new_with(s):
    # New With {.a = x, .b = y}  ->  new { a = x, b = y }  (de = is hier toewijzing, niet ==)
    def rep(m):
        inner = m.group(1)
        inner = re.sub(r'\.(\w+)\s*==?\s*', r'\1 = ', inner)
        return "new { " + inner.strip() + " }"
    return re.sub(r'New With \{([^{}]*)\}', rep, s)

def tr_if_calls(s):
    """If(a,b,c) -> (a ? b : c); If(a,b) -> (a ?? b). Binnenste eerst."""
    while True:
        m = None
        for mm in re.finditer(r'(?<![\w.])If\s*\(', s):
            # niet in een string
            pre = s[:mm.start()]
            if pre.count('"') % 2 == 0: m = mm; break
        if not m: return s
        op = m.end() - 1
        cl = find_close(s, op)
        if cl < 0: return s
        a = split_args(s[op+1:cl])
        a = [tr_expr(x, ifs=False) for x in a]
        if len(a) == 3: rep = f"({a[0]} ? {a[1]} : {a[2]})"
        elif len(a) == 2: rep = f"({a[0]} ?? {a[1]})"
        else: rep = f"/*VB?*/If({', '.join(a)})"
        s = s[:m.start()] + rep + s[cl+1:]

def tr_lambdas(s):
    s = re.sub(r'Function\s*\(\s*(\w+)\s*(?:As\s+\w+)?\s*\)\s*', r'\1 => ', s)
    s = re.sub(r'Function\s*\(\s*(\w+)\s*,\s*(\w+)\s*\)\s*', r'(\1, \2) => ', s)
    return s

def tr_types(t):
    t = t.strip()
    m = re.match(r'(.+?)\(Of\s+(.+)\)$', t)
    if m: return f"{tr_types(m.group(1))}<{tr_types(m.group(2))}>"
    q = t.endswith("?")
    base = t.rstrip("?")
    base = TYPES.get(base, base)
    return base + ("?" if q else "")

def tr_plain(seg):
    seg = re.sub(r'\bNot\s+([\w.()]+?)\s+Is\s+Nothing\b', r'\1 != null', seg)
    seg = re.sub(r'\bOr\b', '||', seg)
    seg = re.sub(r'\bAnd\b', '&&', seg)
    seg = re.sub(r'\b(\w+):=', r'\1: ', seg)
    seg = re.sub(r'(?<!&)&(?!&)', '+', seg)
    seg = re.sub(r'\bAndAlso\b', '&&', seg)
    seg = re.sub(r'\bOrElse\b', '||', seg)
    seg = re.sub(r'\bIsNot\s+Nothing\b', '!= null', seg)
    seg = re.sub(r'\bIs\s+Nothing\b', '== null', seg)
    seg = re.sub(r'\bNothing\b', 'null', seg)
    seg = re.sub(r'\bNot\s+', '!', seg)
    seg = re.sub(r'<>', '!=', seg)
    seg = re.sub(r'(?<![<>=!])=(?![=>])', '==', seg)
    seg = re.sub(r'\bTrue\b', 'true', seg)
    seg = re.sub(r'\bFalse\b', 'false', seg)
    seg = re.sub(r'\bMod\b', '%', seg)
    seg = re.sub(r'\bString\.', 'string.', seg)
    seg = re.sub(r'\bDate\.Today\b', 'DateTime.Today', seg)
    seg = re.sub(r'\b(\d+(?:\.\d+)?)D\b', r'\1m', seg)
    return seg

def tr_expr(e, ifs=True):
    e = e.strip()
    if ifs: e = tr_if_calls(e)
    e = tr_lambdas(e)
    parts = split_strings(e)
    out = ""
    for is_str, t in parts:
        if is_str: out += t
        else:
            out += tr_plain(t)
    out = re.sub(r'(?:System\.Web\.Configuration\.)?(?:WebConfigurationManager|ConfigurationManager)\.AppSettings\("(\w+)"\)', r'Configuration["\1"]', out)
    out = re.sub(r'\bBO\.(\w+)', r'BOCore.\1', out)
    out = re.sub(r'\bCInt\(', 'Convert.ToInt32(', out)
    out = re.sub(r'\bCBool\(', 'Convert.ToBoolean(', out)
    out = re.sub(r'\bCStr\(', 'Convert.ToString(', out)
    out = re.sub(r'\bCDec\(', 'Convert.ToDecimal(', out)
    out = re.sub(r'\bCDbl\(', 'Convert.ToDouble(', out)
    out = re.sub(r'ViewData\("(\w+)"\)', r'ViewData["\1"]', out)
    out = tr_new_with(out)
    # New X(Of T)(args) From {..}
    out = re.sub(r'New\s+(\w+)\(Of\s+([^()]+)\)\s*\(([^)]*)\)\s*From\s*\{', lambda m: f"new {m.group(1)}<{tr_types(m.group(2))}>({m.group(3)}) {{", out)
    out = re.sub(r'New\s+(\w+)\(Of\s+([^()]+)\)\s*From\s*\{', lambda m: f"new {m.group(1)}<{tr_types(m.group(2))}> {{", out)
    out = re.sub(r'New\s+(\w+)\(Of\s+([^()]+)\)(?!\s*\()', lambda m: f"new {m.group(1)}<{tr_types(m.group(2))}>()", out)
    out = re.sub(r'New\s+(\w+)\(Of\s+([^()]+)\)\s*\(', lambda m: f"new {m.group(1)}<{tr_types(m.group(2))}>(", out)
    out = re.sub(r'\bNew\s+(\w[\w.]*)\s*(?=$|[,)\s;])(?!\s*[({<])', r'new \1()', out)
    out = re.sub(r'\bNew\s+(\w[\w.]*)\s*\(', r'new \1(', out)
    return out

# ---------------------------------------------------------------- statements

def join_continuations(lines):
    """Voegt VB-voortzettingsregels (eindigend op operator/komma/open haakje, of onafgesloten haakje) samen."""
    out, buf = [], None
    for ln in lines:
        s = ln.rstrip()
        if buf is not None:
            buf += " " + s.strip(); s = buf
        stripped = re.sub(r"'[^\"]*$", "", s) if "'" in s and s.count('"') % 2 == 0 and not s.strip().startswith("'") else s
        depth = 0; instr = False
        for c in stripped:
            if c == '"': instr = not instr
            elif not instr:
                if c in "({": depth += 1
                elif c in ")}": depth -= 1
        cont = depth > 0 or re.search(r'(AndAlso|OrElse|&|,|\(|=|\bAnd|\bOr|\bFrom\s*\{|\+)\s*_?$', stripped.strip()) is not None
        first = (buf is not None) or re.match(r'^\s*(Dim\s|@?If\s|ElseIf\s|@?For\s|[\w.()"]+\s*=\s)', s)
        if cont and first and not re.match(r'^\s*(@?<|\*@|@\*|\')', s.strip()):
            buf = s.rstrip("_ ").rstrip(); continue
        out.append(s); buf = None
    if buf is not None: out.append(buf)
    return out

def tr_statement(stmt):
    """Een VB-statement (zonder voorloopwitruimte) -> C#-statement(s) of control-flow-regel."""
    s = stmt
    m = re.match(r"^'(.*)$", s)
    if m: return "//" + m.group(1)
    m = re.match(r'^(?:@)?If\s+(.*?)\s+Then\s*$', s)
    if m: return "if (" + tr_expr(m.group(1)) + ")\n{"
    m = re.match(r'^ElseIf\s+(.*?)\s+Then\s*$', s)
    if m: return "}\nelse if (" + tr_expr(m.group(1)) + ")\n{"
    if re.match(r'^Else\s*$', s): return "}\nelse\n{"
    if re.match(r'^End\s+If\s*$', s): return "}"
    m = re.match(r'^(?:@)?For\s+Each\s+(\w+)(?:\s+As\s+\w+)?\s+In\s+(.*)$', s)
    if m: return f"foreach (var {m.group(1)} in {tr_expr(m.group(2))})\n{{"
    m = re.match(r'^(?:@)?For\s+(\w+)\s+As\s+Integer\s*=\s*(.*?)\s+To\s+(.*)$', s)
    if m: return f"for (int {m.group(1)} = {tr_expr(m.group(2))}; {m.group(1)} <= {tr_expr(m.group(3))}; {m.group(1)}++)\n{{"
    if re.match(r'^Next\s*$', s): return "}"
    m = re.match(r'^Dim\s+(\w+)\s+As\s+New\s+(.+)$', s)
    if m: return f"var {m.group(1)} = {tr_expr('New ' + m.group(2))};"
    m = re.match(r'^Dim\s+(\w+)\s+As\s+([\w?.()]+(?:\(Of [^=]+\))?)\s*=\s*(.*)$', s)
    if m: return f"{tr_types(m.group(2))} {m.group(1)} = {tr_expr(m.group(3))};"
    m = re.match(r'^Dim\s+(\w+)\s*=\s*(.*)$', s)
    if m: return f"var {m.group(1)} = {tr_expr(m.group(2))};"
    m = re.match(r'^Dim\s+(\w+)\s+As\s+(.+)$', s)
    if m: return f"{tr_types(m.group(1+1))} {m.group(1)} = default;"
    m = re.match(r'^Layout\s*=', s)
    if m: return ""
    m = re.match(r'^(ViewData\("\w+"\)|ViewBag\.\w+|[\w.]+)\s*(\+|-|&)?=\s*(.*)$', s)
    if m and not s.startswith(("If", "Return")):
        op = m.group(2) or ""
        if op == "&": op = "+"
        return f"{tr_expr(m.group(1))} {op}= {tr_expr(m.group(3))};"
    m = re.match(r'^\w[\w.]*\(.*\)\s*$', s)
    if m: return tr_expr(s) + ";"
    return "/*VB?*/ " + s

# ---------------------------------------------------------------- markup

def tr_markup_expr_parens(line):
    """@( ... ) en @Ident.Meth( ... ) in markup: inhoud vertalen."""
    out = ""; i = 0
    while i < len(line):
        mm = re.match(r'@([A-Za-z_][\w.]*)\(', line[i:])
        if mm and not line.startswith("@(", i):
            op = i + mm.end() - 1
            cl = find_close(line, op)
            if cl > 0:
                out += "@" + mm.group(1) + "(" + tr_expr(line[op+1:cl]) + ")"; i = cl + 1; continue
        if line.startswith("@(", i):
            cl = find_close(line, i + 1)
            if cl > 0:
                out += "@(" + tr_expr(line[i+2:cl]) + ")"; i = cl + 1; continue
        out += line[i]; i += 1
    return out

def url_links(line):
    def link(m):
        url = LINKS.get((m.group(1), m.group(2)))
        if url is None: return m.group(0)
        vals = re.sub(r'\.id\s*=\s*UrlParameter\.Optional', '', m.group(3) or "")
        vals = re.sub(r'\.onderwerp\s*=\s*"[^"]*"', '', vals)
        if re.search(r'\.\w+\s*=', vals): return m.group(0)
        q = re.search(r'\.onderwerp\s*=\s*"([^"]*)"', m.group(3) or "")
        return url + ("?onderwerp=" + q.group(1).replace(" ", "%20") if q else "")
    line = re.sub(r'@\(?Url\.Action\("(\w+)",\s*"(\w+)"(?:,\s*(New With \{[^}]*\}))?\)\)?', link, line)
    line = re.sub(r'@Url\.RouteUrl\("(\w+)"\)', lambda m: ROUTES.get(m.group(1), m.group(0)), line)
    return line

def convert(src):
    src = src.lstrip("\ufeff").replace("\r\n", "\n")
    # blokcommentaar @* *@ blijft
    lines = join_continuations(src.split("\n"))
    out = []
    i = 0
    in_code = False
    code_buf = []
    # @Code-blokken eerst samenvoegen
    while i < len(lines):
        ln = lines[i]
        st = ln.strip()
        mm_ = re.match(r'^@ModelType\s+(.+)$', st, flags=re.I)
        if mm_:
            out.append("@model " + mm_.group(1).replace('BO.', 'BOCore.')); i += 1; continue
        m = re.match(r'^@Imports\s+(.+)$', st, flags=re.I)
        if m:
            ns = m.group(1).strip()
            if ns.lower() in ("bo", "wwwcopro.extensions", "wwwcopro"): ns = {"bo": "BOCore", "wwwcopro.extensions": "WWWCOPRO", "wwwcopro": "WWWCOPRO"}[ns.lower()]
            out.append("@using " + ns); i += 1; continue
        if re.match(r'^@Code\s*$', st, flags=re.I):
            j = i + 1; buf = []
            while j < len(lines) and not re.match(r'^\s*End Code\s*$', lines[j], flags=re.I):
                buf.append(lines[j]); j += 1
            out.append("@{")
            out.extend(convert_code_block(buf))
            out.append("}")
            i = j + 1; continue
        m = re.match(r'^@section\s+(\w+)\s*$', st, flags=re.I)
        if m: out.append(f"@section {m.group(1)} {{"); i += 1; continue
        if re.match(r'^End\s+Section\s*$', st, flags=re.I): out.append("}"); i += 1; continue
        out.append(convert_markup_line(ln)); i += 1
    return "\n".join(out)

def convert_code_block(buf):
    res = []
    buf = join_continuations(buf)
    for ln in buf:
        st = ln.strip()
        if not st: res.append(""); continue
        ind = "    "
        if st.startswith("@<") or st.startswith("<"):
            res.append(ind + convert_markup_line(ln).strip()); continue
        t = tr_statement(url_links(st))
        for part in t.split("\n"): res.append(ind + part)
    return res

CTRL = re.compile(r'^(\s*)(@?)(If\b.*\bThen|ElseIf\b.*\bThen|Else|End If|For Each\b.*|For\b.*\bTo\b.*|Next|Dim\b.*)\s*$')

def convert_markup_line(ln):
    # inline: @If c Then @<text>a</text> Else @<text>b</text> End If
    m = re.match(r'^(.*?)@If\s+(.+?)\s+Then\s+(.*?)\s+End If(.*)$', ln)
    if m and "@<" in m.group(3):
        pre, cond, body, post = m.groups()
        em = re.match(r'^(.*?)\s+Else\s+(.*)$', body)
        a, b = (em.group(1), em.group(2)) if em else (body, None)
        a = re.sub(r'@(<)', r'\1', a)
        res = f"{pre}@if ({tr_expr(cond)}) {{ {a} }}"
        if b is not None: res += " else { " + b.replace("@<", "<") + " }"
        return url_links(tr_markup_expr_parens(res + post))
    ln = url_links(ln)
    mc = re.match(r"^(\s*)'(.*)$", ln)
    if mc and not ln.lstrip().startswith("'\""): return mc.group(1) + "//" + mc.group(2)
    mcall = re.match(r'^(\s*)([A-Za-z_][\w.]*\(.*\))\s*$', ln)
    if mcall and not ln.lstrip().startswith(("<", "@")) and re.match(r'^[a-z_][\w.]*\.(Add|Append|Remove|Clear)\(', mcall.group(2)):
        return mcall.group(1) + tr_expr(mcall.group(2)) + ";"
    m = CTRL.match(ln)
    if m:
        ind, at, stmt = m.groups()
        # 'Dim' in markup-context (binnen @If-blok): C#-statement
        t = tr_statement(stmt)
        if at and t.startswith(("if", "foreach", "for")): t = "@" + t
        return "\n".join(ind + p for p in t.split("\n"))
    ln = re.sub(r'^(\s*)@(<)', r'\1\2', ln)
    ln = url_links(ln)
    ln = tr_markup_expr_parens(ln)
    ln = re.sub(r'ViewData\("(\w+)"\)', r'ViewData["\1"]', ln)
    ln = url_links(ln)
    return ln

if __name__ == "__main__":
    s = open(sys.argv[1], encoding="utf-8-sig").read()
    o = convert(s)
    open(sys.argv[2], "w", encoding="utf-8").write(o)
    flags = [f"{n+1}: {l.strip()[:120]}" for n, l in enumerate(o.splitlines())
             if re.search(r'/\*VB\?\*/|\bEnd (If|Code|Section|Function|Sub)\b|\bNext$|\bThen\b|\bElseIf\b|For Each|\bAs (String|Integer|Boolean|New)\b|\bNew With\b|Url\.(Action|RouteUrl)|\bNothing\b|IsNot|CType|\bAndAlso\b|\bOrElse\b', l)]
    print(sys.argv[2], "-> na te kijken:", len(flags))
    for f in flags[:40]: print("   ", f)
