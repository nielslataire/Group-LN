using System.Globalization;
using System.Text;
using FacadeCore;

namespace ServiceCore.Planning;

/// <summary>De keuzes van het afdrukvenster van de planning (design-handoff 59d, aangevuld zoals in MS Project).</summary>
public sealed class PlanningAfdrukOpties
{
    /// <summary>A3 · A4</summary>
    public string Papier { get; set; } = "A3";
    public bool Liggend { get; set; } = true;

    /// <summary>alles · 3maanden · eigen</summary>
    public string Periode { get; set; } = "alles";
    public string? Van { get; set; }
    public string? Tot { get; set; }

    /// <summary>alles · fases (fases en mijlpalen)</summary>
    public string Detail { get; set; } = "alles";

    /// <summary>auto (de periode past op de breedte van één blad) · dag · week · maand (vaste schaal, zo nodig meerdere bladen breed)</summary>
    public string Schaal { get; set; } = "auto";

    /// <summary>Kleinere regels zodat alle rijen op één blad hoog passen (tot een leesbare ondergrens).</summary>
    public bool EenBlad { get; set; } = true;

    /// <summary>Kommagescheiden: wbs, duur, start, einde, voorg, pct, uitvoerder, afw. De naam staat er altijd.</summary>
    public string? Kolommen { get; set; } = "wbs,duur,start,einde,pct";

    public bool Pijlen { get; set; } = true;
    public bool Kritiek { get; set; } = true;
    public bool Voortgang { get; set; } = true;
    public bool Basis { get; set; } = true;
    public bool Vrij { get; set; } = true;
    public bool Vandaag { get; set; } = true;
    public bool Deadline { get; set; } = true;
    public bool Legende { get; set; } = true;
    public bool Gegevens { get; set; } = true;

    /// <summary>De uitvoerder naast de balk; bij "enkel fases" de data van de fase.</summary>
    public bool Labels { get; set; } = true;

    // ── marges in mm: links en rechts vanaf de bladrand; boven en onder het wit tussen de groene band en de kop of voet ──
    public float MargeLinks { get; set; } = 18f;
    public float MargeRechts { get; set; } = 18f;
    public float MargeBoven { get; set; } = 7f;
    public float MargeOnder { get; set; } = 4f;

    public const float MargeMinimum = 3f, MargeMaximum = 40f;
    public static float Marge(float mm) => float.IsFinite(mm) ? Math.Clamp(mm, MargeMinimum, MargeMaximum) : MargeMinimum;
}

/// <summary>Een tekst naast een balk op regel Rij; X is de linkerkant van de tekst, of de rechterkant als Links (tekst vóór de balk).</summary>
public sealed record AfdrukLabel(int Rij, string Tekst, float X, bool Links);

public sealed record AfdrukKolom(string Sleutel, string Kop, float Breedte, bool Rechts);

public sealed record AfdrukRij(string Naam, int Niveau, bool IsFase, bool Kritiek, bool IsMijlpaal, bool Vertraagd, IReadOnlyList<string> Cellen);

/// <summary>Een vak in de tijdschaal boven de Gantt; X en breedte in mm vanaf de linkerkant van de grafiek.</summary>
public sealed record AfdrukSchaalVak(string Tekst, float X, float Breedte);

/// <summary>Eén blad: een reeks rijen voor een stuk van de periode.</summary>
public sealed class AfdrukPagina
{
    public List<AfdrukRij> Rijen { get; set; } = new();
    public List<AfdrukSchaalVak> Boven { get; set; } = new();
    public List<AfdrukSchaalVak> Onder { get; set; } = new();

    /// <summary>De grafiek van dit blad; viewBox in mm, breedte = GanttBreedte en hoogte = rijen × RijHoogte.</summary>
    public string Svg { get; set; } = "";
    public DateOnly Van { get; set; }
    public DateOnly Tot { get; set; }
    public bool MetGegevens { get; set; }
    public List<AfdrukLabel> Labels { get; set; } = new();

    /// <summary>Plaats (mm) van de lijn van vandaag en van de deadline op dit blad; leeg = niet op dit blad.</summary>
    public float? VandaagX { get; set; }
    public float? DeadlineX { get; set; }
}

public sealed class PlanningAfdrukModel
{
    public float PaginaBreedte { get; set; }
    public float PaginaHoogte { get; set; }

    /// <summary>Breedte tussen de linker- en rechtermarge.</summary>
    public float InhoudBreedte { get; set; }
    public List<AfdrukKolom> Kolommen { get; set; } = new();
    public float NaamBreedte { get; set; }
    public float GanttBreedte { get; set; }
    public float RijHoogte { get; set; }
    public float Lettergrootte { get; set; }
    public int AantalRijen { get; set; }
    public List<AfdrukPagina> Paginas { get; set; } = new();

    /// <summary>Er is een basisplanning om te tonen, en er zijn verletdagen: anders horen kolom, balk en legende er niet bij.</summary>
    public bool HeeftBasis { get; set; }
    public bool HeeftVerlet { get; set; }

    /// <summary>Wat de gebruiker moet weten over deze afdruk (weggelaten kolommen, te veel bladen, niets in de periode).</summary>
    public List<string> Meldingen { get; set; } = new();
}

/// <summary>
/// Verdeelt een planning over bladen en tekent per blad de Gantt als SVG. Zuivere functie op <see cref="PlanningStaat"/>, zodat ze zonder PDF te testen is;
/// alle maten zijn millimeters. Het document zelf staat in <c>CPMCore/Documents/GlV2/PlanningDocumentV2.cs</c>.
/// </summary>
public static class PlanningAfdruk
{
    // Vaste hoogtes van het blad naast de instelbare marges: de twee banden (12), de kop met het logo (28), het wit eronder (4), de voetregel (7) en wat speling.
    private const float KopEnVoet = 55f;
    public const float SchaalHoogte = 9f, LegendeHoogte = 8f, GegevensHoogte = 17f, InhoudBoven = 4f;
    // Regelhoogte (59d): de regels vullen het blad (tot 7 mm, bij enkel fases tot 12 mm) en worden niet kleiner dan 3,4 mm.
    private const float RijNormaal = 5f, RijMinimum = 3.4f, RijMaximum = 7f, RijMaximumFases = 12f;
    private const float MinimumGantt = 80f;
    private const int MaxBreed = 20;

    private static readonly CultureInfo Nl = CultureInfo.GetCultureInfo("nl-BE");
    private static readonly string[] Maanden = { "jan", "feb", "mrt", "apr", "mei", "jun", "jul", "aug", "sep", "okt", "nov", "dec" };

    private static readonly (string Sleutel, string Kop, float Breedte, bool Rechts)[] AlleKolommen =
    {
        ("wbs", "WBS", 11.5f, false), ("naam", "Taak", 0f, false), ("duur", "Duur", 10.5f, true), ("start", "Start", 17f, false), ("einde", "Einde", 17f, false),
        ("afw", "Afw.", 10.5f, true), ("pct", "%", 11f, true), ("voorg", "Voorgangers", 20f, false), ("uitvoerder", "Uitvoerder", 28f, false),
    };

    private static DateOnly? Datum(string? iso) => DateOnly.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

    public static PlanningAfdrukModel Maak(PlanningStaat staat, PlanningAfdrukOpties o, DateOnly vandaag)
    {
        var m = new PlanningAfdrukModel();
        var a4 = string.Equals(o.Papier, "A4", StringComparison.OrdinalIgnoreCase);
        var (lang, kort) = a4 ? (297f, 210f) : (420f, 297f);
        m.PaginaBreedte = o.Liggend ? lang : kort;
        m.PaginaHoogte = o.Liggend ? kort : lang;
        var inhoud = m.PaginaBreedte - PlanningAfdrukOpties.Marge(o.MargeLinks) - PlanningAfdrukOpties.Marge(o.MargeRechts);
        m.InhoudBreedte = inhoud;

        // ── kolommen en grafiekbreedte ──
        var gekozen = (o.Kolommen ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(k => k.ToLowerInvariant()).ToHashSet();
        m.HeeftBasis = o.Basis && staat.Rijen.Any(r => r.BasisStart != null);
        m.HeeftVerlet = staat.NietWerkdagen.Any(x => x.Soort == "verlet");
        if (m.HeeftBasis) gekozen.Add("afw"); else gekozen.Remove("afw");   // bij de basisplanning hoort de afwijking (59d)
        var kolommen = AlleKolommen.Where(k => k.Sleutel != "naam" && gekozen.Contains(k.Sleutel)).Select(k => new AfdrukKolom(k.Sleutel, k.Kop, k.Breedte, k.Rechts)).ToList();
        var naam = inhoud >= 300 ? 66f : 50f;
        float Gantt() => inhoud - naam - kolommen.Sum(k => k.Breedte) - 0.5f;
        if (Gantt() < MinimumGantt) naam = Math.Max(36f, naam - (MinimumGantt - Gantt()));
        var weg = new List<string>();
        foreach (var sleutel in new[] { "uitvoerder", "voorg", "afw", "pct", "wbs", "duur", "start" })
        {
            if (Gantt() >= MinimumGantt) break;
            var k = kolommen.FirstOrDefault(x => x.Sleutel == sleutel);
            if (k != null) { kolommen.Remove(k); weg.Add(k.Kop); }
        }
        if (weg.Count > 0) m.Meldingen.Add($"Niet alle kolommen passen op dit papier. Weggelaten: {string.Join(", ", weg)}. Kies A3 of liggend om ze te tonen.");
        m.Kolommen = kolommen; m.NaamBreedte = naam; m.GanttBreedte = Gantt();

        // ── rijen en periode ──
        var rijen = staat.Rijen.Where(r => o.Detail != "fases" || r.Soort == "fase" || r.IsMijlpaal).ToList();
        DateOnly? van = null, tot = null;
        if (o.Periode == "3maanden")
        {
            van = Maandag(vandaag).AddDays(-7); tot = van.Value.AddDays(7 * 14 - 1);   // 14 weken, vanaf vorige week
        }
        else if (o.Periode == "eigen")
        {
            van = Datum(o.Van); tot = Datum(o.Tot);
            if (van != null && tot != null && van > tot) (van, tot) = (tot, van);
        }
        if (van != null || tot != null)
            rijen = rijen.Where(r => Datum(r.Einde ?? r.Start) is DateOnly e && Datum(r.Start ?? r.Einde) is DateOnly s && (van == null || e >= van) && (tot == null || s <= tot)).ToList();
        m.AantalRijen = rijen.Count;
        if (rijen.Count == 0) { m.Meldingen.Add("Er zijn geen taken in deze periode."); return m; }

        var datums = rijen.SelectMany(r => new[] { Datum(r.Start), Datum(r.Einde), o.Basis ? Datum(r.BasisStart) : null, o.Basis ? Datum(r.BasisEinde) : null })
            .Where(d => d != null).Select(d => d!.Value).ToList();
        var deadline = o.Deadline ? Datum(staat.Kop.Deadline) : null;
        var begin = van ?? (datums.Count > 0 ? datums.Min() : vandaag);
        var einde = tot ?? (datums.Count > 0 ? datums.Max() : begin);
        if (einde < begin) einde = begin;
        // Passend: de deadline komt mee op het blad. Bij een vaste schaal niet, anders volgen er bladen met enkel die lijn; ze staat er wel als ze in de periode valt.
        var passend = o.Schaal is not ("dag" or "week" or "maand");
        if (passend && tot == null && deadline is DateOnly dl && dl > einde) einde = dl;

        // ── tijdschaal: eenheid, mm per dag en de stukken die elk een blad breed zijn ──
        string eenheid; float dagMm;
        var delen = new List<(DateOnly Van, DateOnly Tot)>();
        if (o.Schaal is "dag" or "week" or "maand")
        {
            eenheid = o.Schaal;
            dagMm = eenheid == "dag" ? 5f : eenheid == "week" ? 1.6f : 0.45f;
            var start = BeginVan(begin, eenheid);
            var slot = EindeVan(einde, eenheid);
            var capaciteit = (int)(m.GanttBreedte / dagMm);
            while (start <= slot && delen.Count < MaxBreed)
            {
                DateOnly stuk;
                if (eenheid == "maand")
                {
                    stuk = EindeVan(start, "maand");
                    while (EindeVan(stuk.AddDays(1), "maand").DayNumber - start.DayNumber + 1 <= capaciteit) stuk = EindeVan(stuk.AddDays(1), "maand");
                }
                else stuk = start.AddDays(Math.Max(7, capaciteit / 7 * 7) - 1);
                delen.Add((start, stuk));
                start = stuk.AddDays(1);
            }
            if (start <= slot) m.Meldingen.Add($"Met deze schaal zijn meer dan {MaxBreed} bladen naast elkaar nodig; de afdruk stopt op {delen[^1].Tot:dd/MM/yyyy}. Kies een grovere schaal.");
        }
        else
        {
            var ruw = m.GanttBreedte / (einde.DayNumber - begin.DayNumber + 1);
            eenheid = ruw >= 4f ? "dag" : ruw >= 1.1f ? "week" : ruw >= 0.3f ? "maand" : "kwartaal";
            var s = BeginVan(begin, eenheid);
            var e = EindeVan(einde, eenheid);
            dagMm = m.GanttBreedte / (e.DayNumber - s.DayNumber + 1);
            delen.Add((s, e));
        }

        // ── regelhoogte en verdeling van de rijen ──
        var vrij = m.PaginaHoogte - KopEnVoet - PlanningAfdrukOpties.Marge(o.MargeBoven) - PlanningAfdrukOpties.Marge(o.MargeOnder) - SchaalHoogte - (o.Legende ? LegendeHoogte * (inhoud >= 300 ? 1 : 2) : 0);
        var gegevens = o.Gegevens ? GegevensHoogte * (inhoud >= 240 ? 1 : 2) : 0;
        var hoogte = RijNormaal;
        if (o.EenBlad)
        {
            if (rijen.Count * RijMinimum <= vrij - gegevens)
                hoogte = Math.Clamp((vrij - gegevens) / rijen.Count, RijMinimum, o.Detail == "fases" ? RijMaximumFases : RijMaximum);
            else
                m.Meldingen.Add($"{rijen.Count} regels passen niet leesbaar op één blad; ze zijn over meerdere bladen verdeeld." + (o.Detail == "fases" ? "" : " Kies Enkel fases voor één blad."));
        }
        m.RijHoogte = hoogte;
        m.Lettergrootte = hoogte < 4.4f ? 6.2f : 7f;

        var nietWerk = staat.NietWerkdagen.Select(x => (Dag: Datum(x.Datum), x.Soort)).Where(x => x.Dag != null).GroupBy(x => x.Dag!.Value).ToDictionary(g => g.Key, g => g.First().Soort);
        foreach (var (s, e) in delen)
        {
            // Over meerdere bladen naast elkaar krijgt elk stuk enkel de regels met een balk in die periode: zo ontstaan er geen (bijna) lege bladen.
            var hier = delen.Count == 1 ? rijen : rijen.Where(r => TeZien(r, s, e, m.HeeftBasis)).ToList();
            var i = 0;
            while (i < hier.Count)
            {
                var eerste = m.Paginas.Count == 0;
                var past = Math.Max(1, (int)((vrij - (eerste ? gegevens : 0)) / hoogte + 0.001f));
                var n = Math.Min(past, hier.Count - i);
                // Een fase niet alleen onderaan een blad laten staan: ze gaat mee naar het volgende.
                while (n > 1 && i + n < hier.Count && hier[i + n - 1].Soort == "fase") n--;
                var blok = hier.GetRange(i, n);
                i += n;
                if (!blok.Any(r => TeZien(r, s, e, m.HeeftBasis))) continue;   // geen blad zonder balken
                var breedte = Math.Min(m.GanttBreedte, (e.DayNumber - s.DayNumber + 1) * dagMm);
                var pagina = new AfdrukPagina { Van = s, Tot = e, MetGegevens = o.Gegevens && eerste, Rijen = blok.Select(r => Regel(r, kolommen, o)).ToList() };
                Schaal(pagina, eenheid, s, e, dagMm, breedte);
                pagina.Svg = Teken(blok, s, e, dagMm, m.GanttBreedte, breedte, hoogte, eenheid, pagina.Onder, nietWerk, o, vandaag, deadline);
                if (o.Vandaag && vandaag >= s && vandaag <= e) pagina.VandaagX = (vandaag.DayNumber - s.DayNumber + 0.5f) * dagMm;
                if (deadline is DateOnly dd && dd >= s && dd <= e) pagina.DeadlineX = Math.Min((dd.DayNumber - s.DayNumber + 1) * dagMm, breedte - 0.4f);
                if (o.Labels && hoogte >= 3.9f) Namen(pagina, blok, s, dagMm, breedte, o.Detail == "fases");
                m.Paginas.Add(pagina);
            }
        }
        if (m.Paginas.Count == 0) m.Meldingen.Add("Er is in deze periode niets te tekenen.");
        return m;
    }

    /// <summary>Valt de balk van deze regel (of haar basisplanning) in dit stuk van de periode?</summary>
    private static bool TeZien(PlanningRij r, DateOnly van, DateOnly tot, bool basis)
    {
        bool In(string? s, string? e) => Datum(s) is DateOnly a && a <= tot && (Datum(e) ?? a) >= van;
        return In(r.Start, r.Einde) || (basis && In(r.BasisStart, r.BasisEinde));
    }

    private static AfdrukRij Regel(PlanningRij r, List<AfdrukKolom> kolommen, PlanningAfdrukOpties o)
    {
        string Kort(string? iso) => Datum(iso)?.ToString("dd/MM/yy", CultureInfo.InvariantCulture) ?? "";
        var cellen = kolommen.Select(k => k.Sleutel switch
        {
            "wbs" => r.Wbs,
            "duur" => r.IsMijlpaal ? "0" : r.Duur.ToString(CultureInfo.InvariantCulture),
            "start" => Kort(r.Start),
            "einde" => Kort(r.Einde),
            "voorg" => r.Voorgangers ?? "",
            "pct" => r.Voortgang + " %",
            "uitvoerder" => r.UitvoerderNaam ?? "",
            "afw" => r.Afwijking is int a ? (a > 0 ? "+" : a < 0 ? "−" : "") + Math.Abs(a) : "",
            _ => "",
        }).ToList();
        return new AfdrukRij(r.Naam, r.Niveau, r.Soort == "fase", o.Kritiek && r.Kritiek && r.Soort == "taak", r.IsMijlpaal, r.Afwijking > 0, cellen);
    }

    /// <summary>De tekst naast de balk: rechts ervan, of links als de balk bijna aan de rechterrand eindigt.</summary>
    private static void Namen(AfdrukPagina p, List<PlanningRij> rijen, DateOnly van, float dagMm, float breedte, bool enkelFases)
    {
        string Kort(DateOnly d) => d.ToString("dd/MM", CultureInfo.InvariantCulture);
        for (var i = 0; i < rijen.Count; i++)
        {
            var r = rijen[i];
            if (Datum(r.Start) is not DateOnly st) continue;
            var ei = Datum(r.Einde) ?? st;
            var tekst = !enkelFases ? (r.Soort == "taak" ? r.UitvoerderNaam : null)
                : r.Soort == "fase" ? $"{Kort(st)} – {Kort(ei)} · {r.Duur} wd" : Kort(st);
            if (string.IsNullOrWhiteSpace(tekst)) continue;
            var x1 = (st.DayNumber - van.DayNumber) * dagMm;
            var begin = r.IsMijlpaal ? x1 + dagMm / 2 - 2f : x1;
            var x2 = r.IsMijlpaal ? x1 + dagMm / 2 + 2f : (ei.DayNumber - van.DayNumber + 1) * dagMm;
            if (x2 < 0 || begin > breedte) continue;
            if (x2 <= breedte * 0.82f) p.Labels.Add(new AfdrukLabel(i, tekst, x2 + 1.2f, false));
            else if (begin > 12f) p.Labels.Add(new AfdrukLabel(i, tekst, begin - 1.2f, true));
        }
    }

    private static DateOnly Maandag(DateOnly d) => d.AddDays(-(((int)d.DayOfWeek + 6) % 7));

    private static DateOnly BeginVan(DateOnly d, string eenheid) => eenheid switch
    {
        "maand" => new DateOnly(d.Year, d.Month, 1),
        "kwartaal" => new DateOnly(d.Year, (d.Month - 1) / 3 * 3 + 1, 1),
        _ => Maandag(d),
    };

    private static DateOnly EindeVan(DateOnly d, string eenheid) => eenheid switch
    {
        "maand" => new DateOnly(d.Year, d.Month, 1).AddMonths(1).AddDays(-1),
        "kwartaal" => BeginVan(d, "kwartaal").AddMonths(3).AddDays(-1),
        _ => Maandag(d).AddDays(6),
    };

    /// <summary>De twee regels van de tijdschaal: boven de maand (of het jaar), onder de dag, week, maand of het kwartaal.</summary>
    private static void Schaal(AfdrukPagina p, string eenheid, DateOnly van, DateOnly tot, float dagMm, float breedte)
    {
        void Vakken(List<AfdrukSchaalVak> doel, Func<DateOnly, DateOnly> volgende, Func<DateOnly, float, string> tekst)
        {
            var d = van;
            while (d <= tot)
            {
                var n = volgende(d);
                var x = (d.DayNumber - van.DayNumber) * dagMm;
                var w = Math.Min(breedte - x, (n.DayNumber - d.DayNumber) * dagMm);
                if (w <= 0.05f) break;
                doel.Add(new AfdrukSchaalVak(tekst(d, w), x, w));
                d = n;
            }
        }
        DateOnly VolgendeMaand(DateOnly d) => new DateOnly(d.Year, d.Month, 1).AddMonths(1);
        DateOnly VolgendJaar(DateOnly d) => new DateOnly(d.Year + 1, 1, 1);
        string MaandJaar(DateOnly d, float w) => w >= 13f ? $"{Maanden[d.Month - 1]} {d.Year}" : w >= 6f ? Maanden[d.Month - 1] : "";

        if (eenheid == "dag")
        {
            Vakken(p.Boven, VolgendeMaand, MaandJaar);
            Vakken(p.Onder, d => d.AddDays(1), (d, w) => w >= 3.2f ? d.Day.ToString(Nl) : "");
        }
        else if (eenheid == "week")
        {
            Vakken(p.Boven, VolgendeMaand, MaandJaar);
            Vakken(p.Onder, d => Maandag(d).AddDays(7), (d, w) =>
                w >= 12f ? "wk " + ISOWeek.GetWeekOfYear(d.ToDateTime(TimeOnly.MinValue)) : w >= 5f ? ISOWeek.GetWeekOfYear(d.ToDateTime(TimeOnly.MinValue)).ToString(Nl) : "");
        }
        else if (eenheid == "maand")
        {
            Vakken(p.Boven, VolgendJaar, (d, w) => w >= 8f ? d.Year.ToString(Nl) : "");
            Vakken(p.Onder, VolgendeMaand, (d, w) => w >= 6f ? Maanden[d.Month - 1] : w >= 2.8f ? Maanden[d.Month - 1][..1].ToUpperInvariant() : "");
        }
        else
        {
            Vakken(p.Boven, VolgendJaar, (d, w) => w >= 8f ? d.Year.ToString(Nl) : "");
            Vakken(p.Onder, d => BeginVan(d, "kwartaal").AddMonths(3), (d, w) => w >= 5f ? "K" + ((d.Month - 1) / 3 + 1) : "");
        }
    }

    private static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    private static string Teken(List<PlanningRij> rijen, DateOnly van, DateOnly tot, float dagMm, float volleBreedte, float breedte, float rij, string eenheid,
        List<AfdrukSchaalVak> onder, Dictionary<DateOnly, string> nietWerk, PlanningAfdrukOpties o, DateOnly vandaag, DateOnly? deadline)
    {
        var hoogte = rijen.Count * rij;
        var s = new StringBuilder();
        s.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(volleBreedte)}mm\" height=\"{F(hoogte)}mm\" viewBox=\"0 0 {F(volleBreedte)} {F(hoogte)}\">");
        void Vlak(float x, float y, float w, float h, string kleur)
        {
            var x1 = Math.Max(0, x); var x2 = Math.Min(breedte, x + w);
            if (x2 - x1 <= 0.01f) return;
            s.Append($"<rect x=\"{F(x1)}\" y=\"{F(y)}\" width=\"{F(x2 - x1)}\" height=\"{F(h)}\" fill=\"{kleur}\"/>");
        }
        float X(DateOnly d) => (d.DayNumber - van.DayNumber) * dagMm;

        // arcering (59d): feestdag en verlof zandkleurig, verlet blauw; weekend enkel bij de dagschaal
        s.Append("<defs>"
            + "<pattern id=\"vl\" patternUnits=\"userSpaceOnUse\" width=\"0.9\" height=\"0.9\" patternTransform=\"rotate(45)\"><rect width=\"0.9\" height=\"0.9\" fill=\"#F6EEDC\"/><rect width=\"0.25\" height=\"0.9\" fill=\"#E3CC9C\"/></pattern>"
            + "<pattern id=\"vt\" patternUnits=\"userSpaceOnUse\" width=\"0.75\" height=\"0.75\" patternTransform=\"rotate(-45)\"><rect width=\"0.75\" height=\"0.75\" fill=\"#DCE4EE\"/><rect width=\"0.22\" height=\"0.75\" fill=\"#9FB2C9\"/></pattern>"
            + "</defs>");
        if (o.Vrij)
        {
            // aaneensluitende dagen van dezelfde soort als één vlak, zodat de arcering doorloopt
            string? Soort(DateOnly d) => nietWerk.TryGetValue(d, out var n) ? (n == "verlet" ? "url(#vt)" : "url(#vl)")
                : eenheid == "dag" && d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? "#F0F1ED" : null;
            for (var d = van; d <= tot;)
            {
                var soort = Soort(d); var e = d.AddDays(1);
                while (e <= tot && Soort(e) == soort) e = e.AddDays(1);
                if (soort != null) Vlak(X(d), 0, Math.Max(0.5f, X(e) - X(d)), hoogte, soort);
                d = e;
            }
        }
        // rasterlijnen als smalle vlakken: SVG-lijnen tekent de PDF-bibliotheek zwaarder en donkerder dan bedoeld
        foreach (var v in onder) if (v.X > 0.05f) Vlak(v.X, 0, 0.12f, hoogte, "#E4E7E0");
        for (var i = 1; i <= rijen.Count; i++) Vlak(0, i * rij - 0.12f, breedte, 0.12f, "#E4E7E0");

        // omlijnde balk: eerst de randkleur, daarbinnen de vulling
        void Balk(float x, float y, float w, float h, string vulling, string rand)
        {
            Vlak(x, y, w, h, rand);
            var x1 = Math.Max(0, x) + 0.2f; var x2 = Math.Min(breedte, x + w) - 0.2f;
            if (x2 > x1) Vlak(x1, y + 0.2f, x2 - x1, h - 0.4f, vulling);
        }
        void Ruit(float cx, float cy, float half, string kleur) => s.Append($"<path d=\"M{F(cx)} {F(cy - half)} L{F(cx + half)} {F(cy)} L{F(cx)} {F(cy + half)} L{F(cx - half)} {F(cy)} Z\" fill=\"{kleur}\"/>");

        // balken
        var plaats = new Dictionary<int, (float Begin, float Einde, float Y)>();
        for (var i = 0; i < rijen.Count; i++)
        {
            var r = rijen[i];
            var midden = i * rij + rij * 0.5f;
            var fase = r.Soort == "fase";
            var h = rij * (fase ? (o.Detail == "fases" ? 0.34f : 0.28f) : 0.5f);
            if (o.Basis && !fase && Datum(r.BasisStart) is DateOnly bs && Datum(r.BasisEinde) is DateOnly be)
            {
                if (r.IsMijlpaal) { var bx = X(be) + dagMm / 2; if (bx >= 0 && bx <= breedte) { Ruit(bx, midden, 1.4f, "#7A8A78"); Ruit(bx, midden, 1f, "#FFFFFF"); } }
                else Vlak(X(bs), Math.Min(midden + h / 2 + 0.25f, (i + 1) * rij - 0.6f), Math.Max(0.5f, X(be.AddDays(1)) - X(bs)), 0.6f, "#9AA898");
            }
            if (Datum(r.Start) is not DateOnly st) continue;
            var ei = Datum(r.Einde) ?? st;
            var x1 = X(st); var x2 = X(ei.AddDays(1));
            var kritiek = o.Kritiek && r.Kritiek && !fase;
            var sleutel = r.Id * (r.Soort == "taak" ? 1 : -1);
            if (r.IsMijlpaal)
            {
                var half = Math.Min(2f, rij * 0.4f); var cx = X(st) + dagMm / 2;
                if (cx >= 0 && cx <= breedte) Ruit(cx, midden, half, kritiek ? "#8B2A2A" : "#1F2A1E");
                plaats[sleutel] = (cx - half, cx + half, midden);
                continue;
            }
            x2 = Math.Max(x2, x1 + 0.6f);
            if (fase) Vlak(x1, midden - h / 2, x2 - x1, h, "#1F2A1E");
            else
            {
                Balk(x1, midden - h / 2, x2 - x1, h, kritiek ? "#C98E8E" : "#A9C29E", kritiek ? "#8B2A2A" : "#5F7D55");
                if (o.Voortgang && r.Voortgang > 0)
                    Vlak(x1, midden - h / 2, (x2 - x1) * Math.Min(100, r.Voortgang) / 100f, h, kritiek ? "#8B2A2A" : "#2F6038");
            }
            plaats[sleutel] = (x1, x2, midden);
        }

        // pijlen tussen taken die allebei op dit blad staan
        if (o.Pijlen)
            foreach (var r in rijen.Where(r => r.Soort == "taak"))
            {
                if (!plaats.TryGetValue(r.Id, out var doel)) continue;
                foreach (var l in r.VoorgangerLinks)
                {
                    if (!plaats.TryGetValue(l.TaakId, out var bron)) continue;
                    var vanEinde = l.Type is "FS" or "FF"; var naarBegin = l.Type is "FS" or "SS";
                    var bx = vanEinde ? bron.Einde : bron.Begin; var dx = naarBegin ? doel.Begin : doel.Einde;
                    if (bx < 0 || bx > breedte || dx < 0 || dx > breedte - 0.3f) continue;   // geen pijl naar een balk buiten het blad
                    var uit = bx + (vanEinde ? 0.9f : -0.9f); var richting = naarBegin ? 1f : -1f; var aanloop = dx - richting * 0.9f;
                    var pad = new StringBuilder($"M{F(bx)} {F(bron.Y)} H{F(uit)}");
                    if (naarBegin ? uit <= aanloop : uit >= aanloop) pad.Append($" V{F(doel.Y)} H{F(dx)}");
                    else pad.Append($" V{F(bron.Y + Math.Sign(doel.Y - bron.Y) * rij / 2)} H{F(aanloop)} V{F(doel.Y)} H{F(dx)}");
                    s.Append($"<path d=\"{pad}\" fill=\"none\" stroke=\"#6B7769\" stroke-width=\"0.18\"/>");
                    var kop = Math.Min(0.9f, rij * 0.22f);
                    s.Append($"<path d=\"M{F(dx)} {F(doel.Y)} L{F(dx - richting * kop)} {F(doel.Y - kop * 0.7f)} L{F(dx - richting * kop)} {F(doel.Y + kop * 0.7f)} Z\" fill=\"#6B7769\"/>");
                }
            }

        if (o.Vandaag && vandaag >= van && vandaag <= tot) Vlak(X(vandaag) + dagMm / 2 - 0.25f, 0, 0.5f, hoogte, "#2F4F7A");
        if (deadline is DateOnly dl && dl >= van && dl <= tot)
            for (var y = 0f; y < hoogte; y += 2f) Vlak(Math.Min(X(dl.AddDays(1)), breedte - 0.4f), y, 0.4f, Math.Min(1.3f, hoogte - y), "#B8935A");
        s.Append("</svg>");
        return s.ToString();
    }
}
