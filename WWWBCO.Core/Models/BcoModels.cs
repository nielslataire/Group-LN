#nullable disable
namespace WWWBCO;

/// <summary>Soort realisatie volgens het ontwerp (kolom ProjectBcoWebsite.BcoType).</summary>
public enum BcoType { Nieuwbouw, Meergezins, Verkaveling, Verbouwing }

public static class BcoTypes
{
    public static readonly BcoType[] Alle = { BcoType.Nieuwbouw, BcoType.Meergezins, BcoType.Verkaveling, BcoType.Verbouwing };

    public static string Code(BcoType t) => t switch { BcoType.Nieuwbouw => "nieuwbouw", BcoType.Meergezins => "meergezins", BcoType.Verkaveling => "verkaveling", _ => "verbouwing" };
    public static BcoType? Parse(string code) => Alle.Cast<BcoType?>().FirstOrDefault(t => string.Equals(Code(t.Value), code?.Trim(), StringComparison.OrdinalIgnoreCase));
    /// <summary>Deel van het webadres: /realisaties/{slug}</summary>
    public static string Slug(BcoType t) => t switch { BcoType.Nieuwbouw => "nieuwbouwwoningen", BcoType.Meergezins => "meergezinswoningen", BcoType.Verkaveling => "verkavelingen", _ => "verbouwingen" };
    public static BcoType? FromSlug(string slug) => Alle.Cast<BcoType?>().FirstOrDefault(t => string.Equals(Slug(t.Value), slug, StringComparison.OrdinalIgnoreCase));
    public static string Naam(BcoType t) => t switch { BcoType.Nieuwbouw => "Nieuwbouwwoningen", BcoType.Meergezins => "Meergezinswoningen", BcoType.Verkaveling => "Verkavelingen", _ => "Verbouwingen" };
    public static string Enkelvoud(BcoType t) => t switch { BcoType.Nieuwbouw => "Nieuwbouwwoning", BcoType.Meergezins => "Meergezinswoning", BcoType.Verkaveling => "Verkaveling", _ => "Verbouwing" };
    public static string Zin(BcoType t) => t switch
    {
        BcoType.Nieuwbouw => "Vrijstaande, halfopen en gesloten woningen in kleinschalige projecten.",
        BcoType.Meergezins => "Residenties met appartementen, van de kelder tot het dak.",
        BcoType.Verkaveling => "Volledige woonomgevingen, met wegen, nutsleidingen en woningen.",
        _ => "Bestaande en historische gebouwen, met respect vernieuwd."
    };
}

public class BcoFoto
{
    public string Naam { get; set; }
    public string Alt { get; set; }
    public int Breedte { get; set; }
    public int Hoogte { get; set; }
    public bool HeeftVarianten { get; set; }
    public int Volgorde { get; set; }
}

public class BcoVerloopFase
{
    public int Fase { get; set; }
    public string Periode { get; set; }
    public string Tekst { get; set; }
    public string Foto1 { get; set; }
    public string Foto2 { get; set; }
}

/// <summary>Een project (werf of realisatie) zoals de BCO-site het toont: gegevens uit CPMCore + de BCO-velden.</summary>
public class BcoProject
{
    public int Id { get; set; }
    public string Naam { get; set; }
    public string Slug { get; set; }
    public string Gemeente { get; set; }
    public string Provincie { get; set; }
    public string Straat { get; set; }
    public string Huisnummer { get; set; }
    public bool Opgeleverd { get; set; }
    public BcoType? Type { get; set; }
    public string Omvang { get; set; }
    public string Architect { get; set; }
    public int? Jaar { get; set; }
    public string KorteZin { get; set; }
    public string SeoTitle { get; set; }
    public string SeoDescription { get; set; }
    public int? Fase { get; set; }
    public DateOnly? StartWerken { get; set; }
    public string Opdracht { get; set; }
    public string VerhaalTitel { get; set; }
    public string VerhaalTekst { get; set; }
    public string BcoTekst { get; set; }
    public string VerkoopLink { get; set; }
    public int? HomeVolgorde { get; set; }
    public string UitgelichteFoto { get; set; }
    public BcoFoto Hoofdfoto { get; set; }
    public List<BcoFoto> Fotos { get; set; } = new();
    public List<BcoVerloopFase> Verloop { get; set; } = new();

    public string Ligging => string.Join(", ", new[] { string.Join(" ", new[] { Straat, Huisnummer }.Where(s => !string.IsNullOrWhiteSpace(s))), Gemeente }.Where(s => !string.IsNullOrWhiteSpace(s)));
    /// <summary>Heeft het project genoeg inhoud voor een eigen pagina? Zo niet is de tegel geen link.</summary>
    public bool HeeftPagina => Hoofdfoto != null;
}

public class Crumb
{
    public string Naam { get; set; }
    public string Pad { get; set; }
}

/// <summary>Zoekmachine- en deelgegevens van een pagina; de views zetten ze in ViewData["Meta"].</summary>
public class PageMeta
{
    public string Title { get; set; }
    public string Description { get; set; }
    /// <summary>Canoniek pad zonder domein, bv. "/realisaties".</summary>
    public string Pad { get; set; }
    public string OgImage { get; set; }
    public string Robots { get; set; }
    public List<Crumb> Kruimels { get; set; } = new();
    /// <summary>Extra JSON-LD-objecten (als JSON-tekst) voor deze pagina.</summary>
    public List<string> JsonLd { get; set; } = new();
    public bool Home { get; set; }
}

/// <summary>Titel, korte toelichting en optionele knop voor het groene titelvlak bovenaan een pagina.</summary>
public class TitelModel
{
    public string Titel { get; set; }
    public string Tekst { get; set; }
    public bool Overlap { get; set; }
    public string KnopTekst { get; set; }
    public string KnopHref { get; set; }
}
