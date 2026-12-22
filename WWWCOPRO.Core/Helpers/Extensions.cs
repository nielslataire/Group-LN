using System.Globalization;
using System.Text.RegularExpressions;

namespace WWWCOPRO;

/// <summary>Kleine hulpfuncties (was de VB-module Extensions).</summary>
public static class Extensions
{
    private static readonly CultureInfo EuroCultureInfo = CreateEuroCulture();

    private static CultureInfo CreateEuroCulture()
    {
        var c = (CultureInfo)CultureInfo.CreateSpecificCulture("nl-BE").Clone();
        c.NumberFormat.CurrencySymbol = "€";
        c.NumberFormat.CurrencyDecimalDigits = 2;
        return c;
    }

    public static string ToEuroCurrency(this decimal amount) => string.Format(EuroCultureInfo, "{0:C2}", amount);

    public static string ToEuroCurrency(this decimal? amount) => amount.HasValue ? ToEuroCurrency(amount.Value) : string.Empty;

    public static string StripHtml(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;
        var stripped = Regex.Replace(html, "<[^>]+>", " ");
        stripped = System.Net.WebUtility.HtmlDecode(stripped);
        return Regex.Replace(stripped, @"\s+", " ").Trim();
    }

    public static string TruncateMetaDescription(string? text, int maxLength = 155)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var clean = StripHtml(text);
        if (clean.Length <= maxLength) return clean;
        var cut = clean.LastIndexOf(' ', maxLength);
        if (cut < 1) cut = maxLength;
        return clean[..cut].TrimEnd() + "…";
    }

    public static string BuildProjectSeoTitle(string? projectName, string? gemeente)
    {
        if (string.IsNullOrWhiteSpace(projectName)) return "Group LN";
        if (string.IsNullOrWhiteSpace(gemeente)) return projectName + " | Group LN";
        return projectName + " | Nieuwbouwproject in " + gemeente + " | Group LN";
    }

    public static string BuildProjectSeoDescription(string? projectName, string? gemeente, string? street, string? commercialTextNL, int maxLength = 155)
    {
        if (!string.IsNullOrWhiteSpace(commercialTextNL))
        {
            var fromText = TruncateMetaDescription(commercialTextNL, maxLength);
            if (!string.IsNullOrWhiteSpace(fromText)) return fromText;
        }
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(projectName)) parts.Add(projectName);
        if (!string.IsNullOrWhiteSpace(street)) parts.Add(street);
        if (!string.IsNullOrWhiteSpace(gemeente)) parts.Add(gemeente);
        var desc = "Ontdek nieuwbouwproject " + string.Join(", ", parts) + " van Group LN.";
        return TruncateMetaDescription(desc, maxLength);
    }
}
