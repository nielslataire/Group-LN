#nullable disable
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Html;

namespace WWWBCO;

public static class Bco
{
    private static readonly JsonSerializerOptions Json = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, WriteIndented = true };
    public static string ToJson(object o) => JsonSerializer.Serialize(o, Json);

    /// <summary>Klasse van een tegel in de fotomuur (Vlaams verband): strek, kop, kop, strek; de laatste rij is altijd vol.</summary>
    public static string WandKlasse(int index, int totaal)
    {
        var laatste = index == totaal - 1;
        return (index % 4) switch { 0 => laatste ? "a" : "s", 1 => laatste ? "c" : "k", 2 => laatste ? "b" : "k", _ => "s" };
    }

    /// <summary>&lt;img&gt; met srcset als er breedtevarianten bestaan; width/height zijn de weergavematen van het ontwerp.</summary>
    public static IHtmlContent Foto(BcoFoto foto, string imageBase, string klasse, int breedte, int hoogte, string alt = null, bool lazy = true, bool prioriteit = false, string sizes = "100vw")
    {
        if (foto == null || string.IsNullOrEmpty(foto.Naam)) return HtmlString.Empty;
        var pic = new V4Pic { Base = imageBase, Name = foto.Naam, Width = foto.Breedte, Height = foto.Hoogte, HasVariants = foto.HeeftVarianten };
        var enc = HtmlEncoder.Default;
        var sb = new System.Text.StringBuilder("<img");
        if (!string.IsNullOrEmpty(klasse)) sb.Append(" class=\"").Append(enc.Encode(klasse)).Append('"');
        sb.Append(" src=\"").Append(enc.Encode(pic.BestUrl(1280))).Append('"');
        var breedtes = pic.AvailableWidths();
        if (breedtes.Count > 0)
        {
            sb.Append(" srcset=\"").Append(string.Join(", ", breedtes.Select(w => enc.Encode(pic.VariantUrl(w)) + " " + w + "w"))).Append('"');
            sb.Append(" sizes=\"").Append(enc.Encode(sizes)).Append('"');
        }
        sb.Append(" alt=\"").Append(enc.Encode(alt ?? foto.Alt ?? "")).Append('"');
        sb.Append(" width=\"").Append(breedte).Append("\" height=\"").Append(hoogte).Append('"');
        if (prioriteit) sb.Append(" fetchpriority=\"high\"");
        else if (lazy) sb.Append(" loading=\"lazy\"");
        sb.Append(" decoding=\"async\">");
        return new HtmlString(sb.ToString());
    }

    /// <summary>Tweede foto van een project voor een uitgelichte plaats; liefst een met breedtevarianten (oude foto's ontbreken soms op de fotoserver).</summary>
    public static BcoFoto Tweede(BcoProject p)
    {
        if (p == null) return null;
        var gekozen = string.IsNullOrWhiteSpace(p.UitgelichteFoto) ? null : p.Fotos.FirstOrDefault(f => string.Equals(f.Naam, p.UitgelichteFoto, StringComparison.OrdinalIgnoreCase));
        if (gekozen != null) return gekozen;
        return p.Fotos.Skip(1).FirstOrDefault(f => f.HeeftVarianten) ?? p.Fotos.FirstOrDefault(f => f.HeeftVarianten) ?? p.Hoofdfoto;
    }


    private static readonly Dictionary<string, string> Pictogrammen = new()
    {
        ["pijl-rechtsboven"] = "<path d=\"M7 7h10v10\"/><path d=\"M7 17 17 7\"/>",
        ["pijl-onder"] = "<path d=\"M12 5v14\"/><path d=\"m19 12-7 7-7-7\"/>",
        ["pijl-links"] = "<path d=\"m12 19-7-7 7-7\"/><path d=\"M19 12H5\"/>",
        ["telefoon"] = "<path d=\"M13.832 16.568a1 1 0 0 0 1.213-.303l.355-.465A2 2 0 0 1 17 15h3a2 2 0 0 1 2 2v3a2 2 0 0 1-2 2A18 18 0 0 1 2 4a2 2 0 0 1 2-2h3a2 2 0 0 1 2 2v3a2 2 0 0 1-.8 1.6l-.468.351a1 1 0 0 0-.292 1.233 14 14 0 0 0 6.392 6.384\"/>",
        ["mail"] = "<path d=\"m22 7-8.991 5.727a2 2 0 0 1-2.009 0L2 7\"/><rect x=\"2\" y=\"4\" width=\"20\" height=\"16\" rx=\"2\"/>",
        ["plek"] = "<path d=\"M20 10c0 4.993-5.539 10.193-7.399 11.799a1 1 0 0 1-1.202 0C9.539 20.193 4 14.993 4 10a8 8 0 0 1 16 0\"/><circle cx=\"12\" cy=\"10\" r=\"3\"/>",
        ["menu"] = "<path d=\"M4 12h16\"/><path d=\"M4 18h16\"/><path d=\"M4 6h16\"/>",
        ["sluiten"] = "<path d=\"M18 6 6 18\"/><path d=\"m6 6 12 12\"/>",
        ["pauze"] = "<rect x=\"14\" y=\"3\" width=\"5\" height=\"18\" rx=\"1\"/><rect x=\"5\" y=\"3\" width=\"5\" height=\"18\" rx=\"1\"/>",
        ["speel"] = "<polygon points=\"6 3 20 12 6 21 6 3\"/>"
    };

    /// <summary>Pictogram (lijntekening) als inline svg; decoratief, dus verborgen voor schermlezers.</summary>
    public static IHtmlContent Icoon(string naam, string klasse = "icoon") =>
        new HtmlString("<svg aria-hidden=\"true\" class=\"" + klasse + "\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\">" + Pictogrammen[naam] + "</svg>");

    public static readonly string[] FaseNamen = { "Grondwerk en fundering", "Ruwbouw", "Dak en gevel", "Technieken", "Afwerking", "Oplevering" };
    public static string FaseNaam(int fase) => fase >= 1 && fase <= 6 ? FaseNamen[fase - 1] : "";

    /// <summary>Tekst van de laatste werfupdate: het verloop van de huidige (of de laatste ingevulde) fase.</summary>
    public static string LaatsteUpdate(BcoProject p) => p.Verloop.Where(v => (p.Fase == null || v.Fase <= p.Fase) && !string.IsNullOrWhiteSpace(v.Tekst)).OrderByDescending(v => v.Fase).Select(v => v.Tekst).FirstOrDefault();

    public static string Maand(DateOnly? d) => d.HasValue ? d.Value.ToString("MMMM yyyy", new System.Globalization.CultureInfo("nl-BE")) : null;
}
