namespace WWWCOPRO;

/// <summary>
/// Een projectfoto uit de opslag (Storage API). HasVariants = WebP-varianten op breedte bestaan (nieuwe upload);
/// anders enkel de oude map "pictures". Width/Height = afmetingen van het origineel (voor width/height-attributen,
/// geen layout-verspringing).
/// </summary>
public class V4Pic
{
    public static readonly int[] Widths = { 320, 640, 960, 1280, 1920, 2560 };

    public string? Base { get; set; }
    public string? Name { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public bool HasVariants { get; set; }

    public string LegacyUrl() => Base + "pictures/" + Name;

    public string VariantUrl(int w) => Base + "pictures/w" + w + "/" + Name;

    /// <summary>Breedtes die bestaan: nooit groter dan het origineel (onbekend: tot 1280).</summary>
    public List<int> AvailableWidths()
    {
        if (!HasVariants) return new List<int>();
        var limit = Width > 0 ? Width : 1280;
        return Widths.Where(w => w <= limit).ToList();
    }

    /// <summary>Grootste beschikbare variant tot maxWidth (bv. voor og:image); anders de oude map.</summary>
    public string BestUrl(int maxWidth)
    {
        var ok = AvailableWidths().Where(w => w <= maxWidth).ToList();
        return ok.Count == 0 ? LegacyUrl() : VariantUrl(ok.Max());
    }
}
