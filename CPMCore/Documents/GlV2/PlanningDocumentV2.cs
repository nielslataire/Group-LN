using System.Globalization;
using FacadeCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ServiceCore.Planning;

namespace CPMCore.Documents.GlV2;

/// <summary>
/// Afdruk van de bouwplanning volgens design-handoff 59d (CRM Planning): kop met projectnaam, strook kerngegevens, omkaderde takenlijst met Gantt,
/// legende en een voet van één regel. De indeling over bladen en de grafiek komen uit <see cref="PlanningAfdruk"/>.
/// </summary>
public sealed class PlanningDocumentV2 : GlV2PdfDocumentBase
{
    private const string Haarlijn = "#241F2A1E";   // rgba(31,42,30,.14)
    private const string Kader = "#2E1F2A1E";      // rgba(31,42,30,.18)
    private const string Sterk = "#4D1F2A1E";      // rgba(31,42,30,.30)

    private readonly string _project;
    private readonly string _planning;
    private readonly PlanningKop _kop;
    private readonly PlanningAfdrukOpties _opties;
    private readonly PlanningAfdrukModel _model;
    private readonly string? _door;

    public PlanningDocumentV2(string project, string planning, PlanningKop kop, PlanningAfdrukOpties opties, PlanningAfdrukModel model, GlV2PdfCompanyInfo company, bool fontsAvailable, string? afgedruktDoor = null)
        : base(company, fontsAvailable)
    {
        _project = project; _planning = planning; _kop = kop; _opties = opties; _model = model; _door = afgedruktDoor;
    }

    public override DocumentMetadata GetMetadata() => new() { Title = $"Bouwplanning — {_project} — {_planning}", Author = Company.Name };

    protected override GlV2PdfFormat Format => string.Equals(_opties.Papier, "A4", StringComparison.OrdinalIgnoreCase)
        ? (_opties.Liggend ? GlV2PdfFormat.A4Liggend : GlV2PdfFormat.A4Staand)
        : (_opties.Liggend ? GlV2PdfFormat.A3Liggend : GlV2PdfFormat.A3Staand);

    protected override float MargeLinksMm => PlanningAfdrukOpties.Marge(_opties.MargeLinks);
    protected override float MargeRechtsMm => PlanningAfdrukOpties.Marge(_opties.MargeRechts);
    protected override float KopBovenMm => PlanningAfdrukOpties.Marge(_opties.MargeBoven);
    protected override float InhoudBovenMm => PlanningAfdruk.InhoudBoven;
    protected override float VoetOnderMm => PlanningAfdrukOpties.Marge(_opties.MargeOnder);

    // Zoals de andere documenten: het grote logo zonder bedrijfsnaam, op elk blad
    protected override bool FullHeaderOnEveryPage => true;
    protected override string? Kicker => "Bouwplanning";
    protected override string DocumentTitle => _project;
    // lange projectnamen: een bredere titelkolom waar het kan, en nooit meer dan één regel (anders loopt het blad over)
    protected override float TitelBreedteMm => Math.Clamp(_model.InhoudBreedte - 70f, 60f, 170f);
    protected override int? TitelMaxRegels => 1;
    protected override string? DocumentNumber => _planning
        + (_opties.Periode == "3maanden" ? " · komende 3 maanden" : _opties.Periode == "eigen" ? " · gekozen periode" : " · volledig project")
        + (_opties.Detail == "fases" ? " · enkel fases" : "");

    public override void Compose(IDocumentContainer container)
    {
        if (_model.Paginas.Count == 0)
        {
            ComposePage(container, Format, Content);
            return;
        }
        foreach (var pagina in _model.Paginas) ComposePage(container, Format, c => Blad(c, pagina));
    }

    protected override void Content(IContainer c) => c.Text("Er zijn geen taken in deze periode.").FontColor(GlV2PdfTheme.Gedempt);

    /// <summary>Voet van 59d: bedrijf links, planning en aantal regels in het midden, afdrukdatum en paginanummer rechts.</summary>
    protected override void Footer(IContainer c)
    {
        c.BorderTop(0.3f, Unit.Millimetre).BorderColor(Haarlijn).PaddingTop(2.6f, Unit.Millimetre).Row(row =>
        {
            row.Spacing(8, Unit.Millimetre);
            var bedrijf = string.Join(" · ", new[] { Company.Name, string.Join(", ", new[] { Company.Street, Company.PostalCity }.Where(s => !string.IsNullOrWhiteSpace(s))), Company.Email }.Where(s => !string.IsNullOrWhiteSpace(s)));
            row.RelativeItem(1.2f).Text(bedrijf).FontSize(6.5f).FontColor(GlV2PdfTheme.Gedempt).ClampLines(1);
            // Zonder ingevulde verlofkalender kloppen de data niet: dat moet ook op papier staan.
            if (_kop.VerlofOntbreektVanaf is int leeg)
                row.RelativeItem(1f).AlignCenter().Text($"Let op: geen verlofdagen ingevuld vanaf {leeg}, data te vroeg").FontSize(6.5f).Bold().FontColor("#8B2A2A").ClampLines(1);
            else
                row.RelativeItem(1f).AlignCenter().Text($"Bouwplanning {_project} · {_model.AantalRijen} {(_model.AantalRijen == 1 ? "regel" : "regels")}").FontSize(6.5f).FontColor(GlV2PdfTheme.Gedempt).ClampLines(1);
            row.RelativeItem(1.2f).AlignRight().Text(t =>
            {
                t.DefaultTextStyle(x => x.FontSize(6.5f).FontColor(GlV2PdfTheme.Gedempt));
                t.ClampLines(1);
                t.Span($"Afgedrukt {DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}{(string.IsNullOrWhiteSpace(_door) ? "" : " door " + _door)} · ");
                t.CurrentPageNumber().Bold().FontColor(GlV2PdfTheme.Inkt);
                t.Span(" / ").Bold().FontColor(GlV2PdfTheme.Inkt);
                t.TotalPages().Bold().FontColor(GlV2PdfTheme.Inkt);
            });
        });
    }

    private static string Datum(string? iso) => DateOnly.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : "—";

    private bool Smal => _model.InhoudBreedte < 240;

    private void Blad(IContainer c, AfdrukPagina p)
    {
        c.Column(col =>
        {
            if (p.MetGegevens) col.Item().Height(PlanningAfdruk.GegevensHoogte * (Smal ? 2 : 1), Unit.Millimetre).AlignTop().Element(x => Gegevens(x, p));
            col.Item().Border(0.25f, Unit.Millimetre).BorderColor(Kader).Column(tabel =>
            {
                tabel.Item().Element(x => Kop(x, p));
                tabel.Item().Element(x => Regels(x, p));
            });
            if (_opties.Legende) col.Item().PaddingTop(2.6f, Unit.Millimetre).Element(Legende);
        });
    }

    /// <summary>De strook kerngegevens tussen twee haarlijnen; op een smal blad in twee regels.</summary>
    private void Gegevens(IContainer c, AfdrukPagina p)
    {
        var basis = "—";
        if (_kop.BasisOp != null)
            basis = Datum(_kop.BasisOp) + (_kop.BasisAfwijking is int a ? a == 0 ? " · einde volgens basis" : $" · einde {(a > 0 ? "+" : "−")}{Math.Abs(a)} wd" : "");
        var velden = new List<(string Label, string Waarde, bool Slecht)>
        {
            ("START", Datum(_kop.Start), false),
            ("GEPLAND EINDE", Datum(_kop.Einde), false),
            ("DUUR", $"{_kop.DuurWerkdagen} werkdagen", false),
            ("DEADLINE OPLEVERING", Datum(_kop.Deadline) + (_kop.Marge is int m && m < 0 ? $" · {-m} wd te laat" : ""), _kop.Marge < 0),
            ("BASISPLANNING", basis, _kop.BasisAfwijking > 0),
            ("VERLETDAGEN", !_kop.VerletMeetellen ? "niet geteld" : $"{_kop.VerletDagen} {(_kop.VerletDagen == 1 ? "dag" : "dagen")}", false),
            ("PERIODE OP DIT BLAD", $"{p.Van:dd/MM/yyyy} – {p.Tot:dd/MM/yyyy}", false),
        };
        var perRegel = Smal ? 4 : velden.Count;
        c.BorderTop(0.3f, Unit.Millimetre).BorderBottom(0.3f, Unit.Millimetre).BorderColor(Haarlijn).Column(col =>
        {
            foreach (var regel in velden.Chunk(perRegel))
                col.Item().PaddingVertical(2.4f, Unit.Millimetre).Row(row =>
                {
                    for (var i = 0; i < perRegel; i++)
                    {
                        // op een breed blad zo breed als de tekst, op een smal blad in gelijke vakken
                        var item = Smal ? row.RelativeItem() : row.AutoItem();
                        if (i >= regel.Length) continue;
                        var v = regel[i];
                        var cel = i == 0 ? item.PaddingRight(5, Unit.Millimetre) : item.BorderLeft(0.25f, Unit.Millimetre).BorderColor(Haarlijn).PaddingHorizontal(Smal ? 3 : 5, Unit.Millimetre);
                        cel.Column(veld =>
                        {
                            veld.Spacing(0.8f, Unit.Millimetre);
                            veld.Item().Text(v.Label).FontSize(5.6f).SemiBold().LetterSpacing(0.12f).FontColor(GlV2PdfTheme.Gedempt);
                            veld.Item().Text(v.Waarde).FontSize(Smal ? 7.5f : 9f).Bold().FontColor(v.Slecht ? "#8B2A2A" : GlV2PdfTheme.Inkt).EnableFontFeature(FontFeatures.TabularFigures);
                        });
                    }
                });
        });
    }

    private void Kop(IContainer c, AfdrukPagina p)
    {
        var hoogte = PlanningAfdruk.SchaalHoogte;
        c.Height(hoogte, Unit.Millimetre).Background("#F7F9F5").BorderBottom(0.3f, Unit.Millimetre).BorderColor(Sterk).Row(row =>
        {
            void KolomKop(float mm, string tekst, bool rechts)
            {
                var cel = row.ConstantItem(mm, Unit.Millimetre).AlignMiddle().PaddingHorizontal(0.8f, Unit.Millimetre);
                if (rechts) cel = cel.AlignRight();
                cel.Text(tekst.ToUpperInvariant()).FontSize(5.6f).Bold().LetterSpacing(0.1f).FontColor(GlV2PdfTheme.Gedempt).ClampLines(1);
            }
            var wbs = _model.Kolommen.FirstOrDefault(k => k.Sleutel == "wbs");
            if (wbs != null) KolomKop(wbs.Breedte, wbs.Kop, false);
            KolomKop(_model.NaamBreedte, "Taak", false);
            foreach (var k in _model.Kolommen.Where(k => k.Sleutel != "wbs")) KolomKop(k.Breedte, k.Kop, k.Rechts);

            row.ConstantItem(_model.GanttBreedte, Unit.Millimetre).BorderLeft(0.3f, Unit.Millimetre).BorderColor(Sterk).Column(schaal =>
            {
                void Regel(List<AfdrukSchaalVak> vakken, bool boven)
                {
                    schaal.Item().Height((hoogte - 0.3f) / 2, Unit.Millimetre).Row(r =>
                    {
                        var x = 0f;
                        foreach (var v in vakken)
                        {
                            if (v.X - x > 0.05f) { r.ConstantItem(v.X - x, Unit.Millimetre); x = v.X; }
                            var breedte = Math.Max(0.05f, Math.Min(v.Breedte, _model.GanttBreedte - x));
                            var cel = r.ConstantItem(breedte, Unit.Millimetre).BorderLeft(boven ? 0.25f : 0.15f, Unit.Millimetre).BorderColor(boven ? Sterk : Haarlijn);
                            if (v.Tekst.Length > 0)
                            {
                                var tekst = (boven ? cel.AlignMiddle().PaddingLeft(1, Unit.Millimetre) : cel.AlignMiddle().AlignCenter()).ScaleToFit().Text(v.Tekst).FontSize(boven ? 6f : 5f).LineHeight(1f);
                                if (boven) tekst.Bold(); else tekst.FontColor(GlV2PdfTheme.Gedempt);
                            }
                            x += breedte;
                        }
                    });
                }
                Regel(p.Boven, true);
                Regel(p.Onder, false);
            });
        });
    }

    private void Regels(IContainer c, AfdrukPagina p)
    {
        var rij = _model.RijHoogte;
        var punten = _model.Lettergrootte;
        var totaal = p.Rijen.Count * rij;
        c.Height(totaal, Unit.Millimetre).Row(row =>
        {
            row.ConstantItem(_model.NaamBreedte + _model.Kolommen.Sum(k => k.Breedte), Unit.Millimetre).Column(lijst =>
            {
                foreach (var r in p.Rijen)
                {
                    var regel = lijst.Item().Height(rij, Unit.Millimetre).BorderBottom(0.15f, Unit.Millimetre).BorderColor("#1A1F2A1E");
                    if (r.IsFase) regel = regel.Background("#F1F4EE");
                    regel.Row(cellen =>
                    {
                        IContainer Vak(float mm, float inspring = 0f) => cellen.ConstantItem(mm, Unit.Millimetre).AlignMiddle().PaddingLeft(0.8f + inspring, Unit.Millimetre).PaddingRight(0.8f, Unit.Millimetre);
                        void Cel(AfdrukKolom k, string tekst)
                        {
                            var cel = Vak(k.Breedte);
                            if (k.Rechts) cel = cel.AlignRight();
                            var slecht = k.Sleutel == "afw" && r.Vertraagd;
                            var t = cel.Text(tekst).FontSize(punten).LineHeight(1f).FontColor(slecht ? "#8B2A2A" : k.Sleutel == "wbs" ? GlV2PdfTheme.Gedempt : GlV2PdfTheme.Inkt).EnableFontFeature(FontFeatures.TabularFigures).ClampLines(1);
                            if (r.IsFase || slecht) t.Bold();
                        }
                        var i = _model.Kolommen.FindIndex(k => k.Sleutel == "wbs");
                        if (i >= 0) Cel(_model.Kolommen[i], r.Cellen[i]);

                        // naam: inspringing per niveau, een ruit voor een mijlpaal en het K-label voor het kritieke pad
                        Vak(_model.NaamBreedte, Math.Min(r.Niveau, 5) * 2.6f).Row(naam =>
                        {
                            naam.Spacing(1.2f, Unit.Millimetre);
                            if (r.IsMijlpaal) naam.ConstantItem(2.2f, Unit.Millimetre).AlignMiddle().Height(2.2f, Unit.Millimetre)
                                .Svg("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 10 10\"><path d=\"M5 0 L10 5 L5 10 L0 5 Z\" fill=\"#1F2A1E\"/></svg>");
                            var t = naam.RelativeItem().AlignMiddle().Text(r.Naam).FontSize(punten).LineHeight(1f).ClampLines(1);
                            if (r.IsFase) t.Bold();
                            if (r.Kritiek) naam.ConstantItem(3f, Unit.Millimetre).AlignMiddle().Height(2.6f, Unit.Millimetre).Background("#8B2A2A").AlignCenter().AlignMiddle().Text("K").FontSize(5f).LineHeight(1f).Bold().FontColor(Colors.White);
                        });
                        for (var k = 0; k < _model.Kolommen.Count; k++)
                            if (_model.Kolommen[k].Sleutel != "wbs") Cel(_model.Kolommen[k], r.Cellen[k]);
                    });
                }
            });
            row.ConstantItem(_model.GanttBreedte, Unit.Millimetre).BorderLeft(0.3f, Unit.Millimetre).BorderColor(Sterk).Layers(lagen =>
            {
                lagen.PrimaryLayer().Height(totaal, Unit.Millimetre).Svg(p.Svg);
                if (p.Labels.Count > 0) lagen.Layer().Element(x => Namen(x, p));
                if (p.VandaagX is float v) lagen.Layer().Element(x => LijnLabel(x, "VANDAAG", v + 0.6f, false, "#2F4F7A"));
                if (p.DeadlineX is float d) lagen.Layer().Element(x => LijnLabel(x, "DEADLINE", d - 0.6f, true, "#6B5226"));
            });
        });
    }

    /// <summary>De uitvoerder (of de data) naast de balk, als tekst bovenop de grafiek.</summary>
    private void Namen(IContainer c, AfdrukPagina p)
    {
        var rij = _model.RijHoogte;
        var breedte = _model.GanttBreedte;
        var perRij = p.Labels.ToDictionary(l => l.Rij);
        c.Column(col =>
        {
            for (var i = 0; i < p.Rijen.Count; i++)
            {
                var item = col.Item().Height(rij, Unit.Millimetre);
                if (!perRij.TryGetValue(i, out var l)) continue;
                var ruimte = Math.Max(1f, l.Links ? l.X : breedte - l.X);
                item.Row(r =>
                {
                    var x = Math.Clamp(l.X, 0f, breedte - 1f);
                    var cel = l.Links ? r.ConstantItem(x, Unit.Millimetre).AlignMiddle().AlignRight() : null;
                    if (cel == null)
                    {
                        r.ConstantItem(x, Unit.Millimetre);
                        cel = r.ConstantItem(Math.Min(ruimte, breedte - x), Unit.Millimetre).AlignMiddle();
                    }
                    cel.Text(l.Tekst).FontSize(Math.Max(5f, _model.Lettergrootte - 0.8f)).LineHeight(1f).FontColor(GlV2PdfTheme.Gedempt).ClampLines(1);
                });
            }
        });
    }

    private void LijnLabel(IContainer c, string tekst, float x, bool links, string kleur)
    {
        const float vak = 16f;
        var van = links ? x - vak : x;
        if (van < 0f || van + vak > _model.GanttBreedte) { van = Math.Clamp(van, 0f, Math.Max(0f, _model.GanttBreedte - vak)); }
        c.PaddingTop(0.5f, Unit.Millimetre).Row(r =>
        {
            r.ConstantItem(van, Unit.Millimetre);
            var cel = r.ConstantItem(vak, Unit.Millimetre);
            cel = cel.AlignTop();                       // anders vult de witte achtergrond de hele hoogte van de grafiek
            cel = links ? cel.AlignRight() : cel.AlignLeft();
            cel.Background(Colors.White).PaddingHorizontal(0.6f, Unit.Millimetre).Text(tekst).FontSize(5f).LineHeight(1.2f).Bold().LetterSpacing(0.06f).FontColor(kleur);
        });
    }

    private void Legende(IContainer c)
    {
        c.Inlined(row =>
        {
            row.Spacing(Smal ? 2.5f : 4f, Unit.Millimetre);
            row.VerticalSpacing(1f, Unit.Millimetre);
            row.BaselineMiddle();
            IContainer Item() => row.Item().Height(4f, Unit.Millimetre);
            void Post(string svg, string tekst, float breedte = 7f, float hoogte = 2f)
            {
                Item().Row(r =>
                {
                    r.Spacing(1.4f, Unit.Millimetre);
                    r.ConstantItem(breedte, Unit.Millimetre).AlignMiddle().Height(hoogte, Unit.Millimetre)
                        .Svg($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {breedte.ToString(CultureInfo.InvariantCulture)} {hoogte.ToString(CultureInfo.InvariantCulture)}\">{svg}</svg>");
                    r.AutoItem().AlignMiddle().Text(tekst).FontSize(Smal ? 5.5f : 6.5f).FontColor("#3D4A3B");
                });
            }
            static string Vul(string kleur, float x = 0, float b = 7, float h = 2) => FormattableString.Invariant($"<rect x=\"{x}\" y=\"0\" width=\"{b}\" height=\"{h}\" fill=\"{kleur}\"/>");
            static string Omlijnd(string vulling, string rand) => Vul(rand) + $"<rect x=\"0.2\" y=\"0.2\" width=\"6.6\" height=\"1.6\" fill=\"{vulling}\"/>";
            static string Gearceerd(string vlak, string streep) => $"<rect width=\"3\" height=\"3\" fill=\"{vlak}\"/><path d=\"M0 1 L1 0 L1.4 0 L0 1.4 Z M0 2.4 L2.4 0 L2.8 0 L0 2.8 Z M1 3 L3 1 L3 1.4 L1.4 3 Z M2.4 3 L3 2.4 L3 2.8 L2.8 3 Z\" fill=\"{streep}\"/>";

            Item().AlignMiddle().Text("LEGENDE").FontSize(5.8f).Bold().LetterSpacing(0.14f).FontColor(Accent);
            Post(Omlijnd("#A9C29E", "#5F7D55"), "taak");
            if (_opties.Voortgang) Post(Vul("#A9C29E") + Vul("#2F6038", 0, 3.9f), "voortgang");
            if (_opties.Kritiek) Post(Omlijnd("#C98E8E", "#8B2A2A"), "kritiek pad (K)");
            Post(Vul("#1F2A1E", 0, 7, 1.2f), "fase", 7f, 1.2f);
            Post("<path d=\"M1.2 0 L2.4 1.2 L1.2 2.4 L0 1.2 Z\" fill=\"#1F2A1E\"/>", "mijlpaal", 2.4f, 2.4f);
            if (_model.HeeftBasis) Post(Vul("#9AA898", 0, 7, 0.7f), "basisplanning · AFW. = afwijking einde in werkdagen", 7f, 0.7f);
            if (_opties.Vrij) { Post(Gearceerd("#F6EEDC", "#E3CC9C"), "feestdag / bouwverlof", 3f, 3f); if (_model.HeeftVerlet) Post(Gearceerd("#DCE4EE", "#9FB2C9"), "verletdag", 3f, 3f); }
            if (_opties.Vandaag) Post(Vul("#2F4F7A", 0, 0.5f, 3), "vandaag", 0.5f, 3f);
        });
    }
}
