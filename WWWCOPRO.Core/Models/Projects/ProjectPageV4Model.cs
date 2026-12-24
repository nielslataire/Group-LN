#nullable disable
namespace WWWCOPRO;

/// <summary>
/// ViewModel voor Views/Projects/Detail (design "Project Detail v4 Split").
/// Alles wat de pagina toont zit in dit model: per blok een Visible-vlag + de teksten en beeld-URL's. De view bevat zelf
/// geen projectspecifieke tekst. Zie ProjectPageV4Provider voor de plek waar het model opgebouwd wordt.
/// </summary>
public class ProjectPageV4Model
{
    // ── Identiteit / SEO ──
    public int ProjectId { get; set; }
    public string Slug { get; set; }
    public string Name { get; set; }
    public string Deelgemeente { get; set; }
    public string Gemeente { get; set; }
    public string Provincie { get; set; }
    public string Street { get; set; }
    /// <summary>Straatnaam zonder huisnummer (label rechtsboven op de foto).</summary>
    public string StreetName { get; set; }
    public string Postcode { get; set; }
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string MetaTitle { get; set; }
    public string MetaDescription { get; set; }
    public string CanonicalUrl { get; set; }
    public string OgImageUrl { get; set; }

    /// <summary>Linkerkolom: beelden die crossfaden per blok. Key wordt door een blok (MediaKey) en door de lot-renders ("lot-{Id}") gebruikt.</summary>
    public List<V4Media> Media { get; set; } = new();

    /// <summary>Overschrijft de automatisch berekende hero-tekst (badge / regel / prijs) indien ingevuld.</summary>
    public string HeroBadgeOverride { get; set; }
    public string HeroLineOverride { get; set; }
    public string HeroPriceOverride { get; set; }

    /// <summary>Woningen (gedeeld door kaart, prijslijst, calculator, formulier, JSON-LD).</summary>
    public List<V4Lot> Lots { get; set; } = new();

    /// <summary>Volgorde van de sorteerbare blokken. De intro staat altijd bovenaan, het contactformulier altijd onderaan.</summary>
    public List<string> BlockOrder { get; set; } = new() { "story", "architecture", "comfort", "homes", "promo", "documents", "location", "buildphase", "buy", "faq" };

    /// <summary>Promobadge (zegel op het beeld, lint in de intro, regel onder de prijslijst) en het uitlegblok "Actie" (sleutel "promo"). null = geen actieve badge vandaag.</summary>
    public ProjectPromo Promo { get; set; }
    public bool PromoBlockVisible { get; set; } = true;

    public bool PromoExplainShown => Promo != null && PromoBlockVisible && Promo.HasExplain;

    // ── Blokken ──
    public V4IntroBlock Intro { get; set; } = new();
    public V4StoryBlock Story { get; set; } = new();
    public V4ArchitectureBlock Architecture { get; set; } = new();
    public V4HomesBlock Homes { get; set; } = new();
    public V4LocationBlock Location { get; set; } = new();
    public V4BuildPhaseBlock BuildPhase { get; set; } = new();
    public V4BuyBlock Buy { get; set; } = new();
    public V4FaqBlock Faq { get; set; } = new();
    public V4ContactBlock Contact { get; set; } = new();
    public V4ComfortBlock Comfort { get; set; } = new();
    public V4DocumentsBlock Documents { get; set; } = new();

    // Mobiele CTA-balk (< 1000px)
    public bool ShowMobileBar { get; set; } = true;
    public string Phone { get; set; } = "+32 (0)9 216 49 50";
    public string PhoneHref { get; set; } = "+3292164950";

    // Endpoints voor de formulieren. Leeg = formulier toont enkel de bevestiging (geen verzending).
    /// <summary>Brochure-document van het project (ProjectDoc.IsBrochure): de aanvraag loopt via Projects/SendBrochure.</summary>
    public int BrochureDocId { get; set; }
    public string ContactPostUrl { get; set; }
    public string BrochurePostUrl { get; set; }
    public string UpdatesPostUrl { get; set; }

    // ── Afgeleide waarden ──
    public List<V4Lot> AvailableLots => Lots.Where(l => l.IsAvailable).ToList();

    /// <summary>"Vanaf"-prijs voor hero, balk en JSON-LD: de hoofdprijs (eerste afwerking) per beschikbaar lot.</summary>
    public decimal? MinPrice
    {
        get
        {
            var prices = AvailableLots.Where(l => l.HasPrice).Select(l => l.FromPrice.Value).ToList();
            return prices.Count == 0 ? null : prices.Min();
        }
    }

    /// <summary>Laagste prijs over alle afwerkingen heen (prijslijst-samenvatting).</summary>
    public decimal? MinPriceAnyFinish
    {
        get
        {
            var prices = AvailableLots.SelectMany(l => l.Finishes.Select(f => f.Price)).ToList();
            return prices.Count == 0 ? null : prices.Min();
        }
    }

    public string HeroBadge
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(HeroBadgeOverride)) return HeroBadgeOverride;
            var n = AvailableLots.Count;
            if (n == 0) return "Uitverkocht";
            if (n == 1) return "Laatste woning beschikbaar";
            // Alles nog vrij: "Nog 5 van 5 woningen vrij" zegt vooral dat er nog niets verkocht is
            if (n == Lots.Count) return "Nieuw: " + n + " woningen";
            return "Nog " + n + " van " + Lots.Count + " woningen vrij";
        }
    }

    public string HeroLine
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(HeroLineOverride)) return HeroLineOverride;
            var av = AvailableLots;
            if (av.Count == 0) return "";
            // Het type "woning" laten we weg: "5 woningen · woning · ..." zegt twee keer hetzelfde
            var typeNamen = av.Select(l => (l.Type ?? "").Trim().ToLowerInvariant()).Where(t => t != "" && t != "woning").Distinct().ToList();
            var types = string.Join(" & ", typeNamen);
            if (av.Count == 1) return av[0].Name + (types != "" ? " · " + types : "") + " · " + av[0].LivingArea + " m²";
            return av.Count + " woningen" + (types != "" ? " · " + types : "") + " · " + V4Format.Range(av.Select(l => (decimal)l.LivingArea), " m²");
        }
    }

    public string HeroPrice
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(HeroPriceOverride)) return HeroPriceOverride;
            if (!MinPrice.HasValue) return "";
            return "Vanaf " + V4Format.Eur(MinPrice.Value);
        }
    }

    /// <summary>Titel van het contactblok volgens de logica uit de handoff (client-side wordt die live bijgewerkt).</summary>
    public string ContactTitleDefault
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Contact.CustomTitle)) return Contact.CustomTitle;
            var av = AvailableLots;
            if (av.Count == 1) return av[0].Name + " kan de jouwe zijn.";
            return Contact.TitleMany;
        }
    }

    public string MobileBarLine
    {
        get
        {
            var av = AvailableLots;
            if (av.Count == 0 || !MinPrice.HasValue) return "";
            if (av.Count == 1) return av[0].Name + " · vanaf " + V4Format.Eur(MinPrice.Value);
            return av.Count + " woningen vrij · vanaf " + V4Format.Eur(MinPrice.Value);
        }
    }
}
