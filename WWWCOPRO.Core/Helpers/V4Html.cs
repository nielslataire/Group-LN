using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WWWCOPRO;

/// <summary>Weergavehulpjes voor de publieke projectpagina's (was de VB-module V4Html).</summary>
public static class V4Html
{
    private static readonly HashSet<string> AllowedTags =
        new(new[] { "p", "br", "strong", "b", "em", "i", "u", "ul", "ol", "li", "a" }, StringComparer.OrdinalIgnoreCase);

    /// <summary>Platte tekst uit CPMCore: een witregel start een nieuwe alinea, een gewone nieuwe regel wordt een regeleinde.</summary>
    public static IHtmlContent Paragraphs(string? text, string cssClass)
    {
        if (string.IsNullOrWhiteSpace(text)) return HtmlString.Empty;
        var sb = new System.Text.StringBuilder();
        var parts = Regex.Split(text.Replace("\r\n", "\n").Replace("\r", "\n").Trim(), @"\n[ \t]*\n+");
        foreach (var part in parts)
        {
            if (string.IsNullOrWhiteSpace(part)) continue;
            sb.Append("<p class=\"").Append(WebUtility.HtmlEncode(cssClass)).Append("\">");
            sb.Append(WebUtility.HtmlEncode(part.Trim()).Replace("\n", "<br />"));
            sb.Append("</p>");
        }
        return new HtmlString(sb.ToString());
    }

    /// <summary>Woorden met een koppelteken blijven op één regel: elk zo'n woord krijgt white-space: nowrap.</summary>
    public static IHtmlContent NoBreakHyphens(string? text)
    {
        if (string.IsNullOrEmpty(text)) return HtmlString.Empty;
        var encoded = WebUtility.HtmlEncode(text);
        return new HtmlString(Regex.Replace(encoded, @"[^\s-]+(?:-[^\s-]+)+", "<span class=\"pdv4-nowrap\">$0</span>"));
    }

    /// <summary>Plaatsnaam met hoofdletter per woord en de rest kleine letters ("ERPE-MERE" -> "Erpe-Mere").</summary>
    public static string? ProperName(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return text;
        var culture = new System.Globalization.CultureInfo("nl-BE");
        var chars = text.Trim().ToLower(culture).ToCharArray();
        var startOfWord = true;
        for (var i = 0; i < chars.Length; i++)
        {
            if (startOfWord && char.IsLetter(chars[i])) chars[i] = char.ToUpper(chars[i], culture);
            startOfWord = chars[i] == ' ' || chars[i] == '-';
        }
        return new string(chars);
    }

    /// <summary>Klinkt de projectnaam als een straatnaam? Dan "aan de Keerstraat", anders "bij Residentie X".</summary>
    public static bool IsStreetName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        return Regex.IsMatch(name.Trim(), "(straat|laan|weg|plein|dreef|steenweg|lei|kaai|dijk|baan|pad|hof|markt|gracht|park|ring)$", RegexOptions.IgnoreCase)
            && !name.Trim().Contains(' ');
    }

    /// <summary>Opgemaakte tekst uit CPMCore (bv. FAQ-antwoorden) veilig tonen: enkel eenvoudige opmaak en links, nooit scripts of attributen.</summary>
    public static IHtmlContent SafeHtml(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return HtmlString.Empty;
        var t = html;
        t = Regex.Replace(t, "<!--.*?-->", "", RegexOptions.Singleline);
        t = Regex.Replace(t, @"<(/?)([a-zA-Z][a-zA-Z0-9]*)\b([^>]*)>", m =>
        {
            var tag = m.Groups[2].Value.ToLowerInvariant();
            if (!AllowedTags.Contains(tag)) return "";
            if (m.Groups[1].Value == "/") return "</" + tag + ">";
            if (tag == "a")
            {
                var h = Regex.Match(m.Groups[3].Value, "href\\s*=\\s*(?:\"([^\"]*)\"|'([^']*)')", RegexOptions.IgnoreCase);
                var url = h.Success ? (h.Groups[1].Success ? h.Groups[1].Value : h.Groups[2].Value) : "";
                url = WebUtility.HtmlDecode(url).Trim();
                if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                    url.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase) || url.StartsWith("tel:", StringComparison.OrdinalIgnoreCase) ||
                    (url.StartsWith('/') && !url.StartsWith("//")))
                {
                    return "<a href=\"" + WebUtility.HtmlEncode(url) + "\" target=\"_blank\" rel=\"noopener noreferrer\">";
                }
                return "<a>";
            }
            return "<" + tag + ">";
        });
        return new HtmlString(t);
    }

    /// <summary>Platte tekst van opgemaakte tekst (voor de FAQPage-JSON-LD).</summary>
    public static string PlainText(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return "";
        var t = Regex.Replace(html, @"</(p|li)>|<br\s*/?>", " ", RegexOptions.IgnoreCase);
        t = WebUtility.HtmlDecode(Regex.Replace(t, "<[^>]+>", ""));
        return Regex.Replace(t, @"\s+", " ").Trim();
    }

    /// <summary>"~/..." -> app-relatieve URL; absolute URL's blijven ongewijzigd.</summary>
    public static string ResolveUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return "";
        return url.StartsWith("~/") ? "/" + url[2..] : url;
    }

    /// <summary>
    /// &lt;img&gt; als er een URL is, anders een neutrale plaatshouder (zodat de layout nooit breekt). Met een V4Pic die varianten
    /// heeft: srcset op breedte (w) + sizes, en width/height van het origineel zodat de browser de ruimte reserveert.
    /// priority = de belangrijkste foto (hero): niet lazy, fetchpriority="high".
    /// </summary>
    public static IHtmlContent Img(string? url, string? alt, bool lazy = true, V4Pic? pic = null, string? sizes = null, bool priority = false)
    {
        var widths = pic != null ? pic.AvailableWidths() : new List<int>();
        var hasSrc = !string.IsNullOrWhiteSpace(url) || widths.Count > 0;
        if (!hasSrc)
        {
            var ph = new TagBuilder("div");
            ph.AddCssClass("pdv4-ph");
            ph.Attributes["role"] = "img";
            ph.Attributes["aria-label"] = alt ?? "";
            return ph;
        }
        var t = new TagBuilder("img");
        if (widths.Count > 0 && pic != null)
        {
            // standaard-src: 960 breed (of de grootste kleinere), srcset laat de browser kiezen (ook voor retina)
            var smaller = widths.Where(w => w <= 960).ToList();
            var def = smaller.Count > 0 ? smaller.Max() : widths.Min();
            t.Attributes["src"] = pic.VariantUrl(def);
            t.Attributes["srcset"] = string.Join(", ", widths.Select(w => pic.VariantUrl(w) + " " + w + "w"));
            t.Attributes["sizes"] = sizes ?? "100vw";
        }
        else
        {
            t.Attributes["src"] = ResolveUrl(url);
        }
        t.Attributes["alt"] = alt ?? "";
        if (pic != null && pic.Width > 0 && pic.Height > 0)
        {
            t.Attributes["width"] = pic.Width.ToString();
            t.Attributes["height"] = pic.Height.ToString();
        }
        if (priority) t.Attributes["fetchpriority"] = "high";
        else if (lazy) t.Attributes["loading"] = "lazy";
        t.Attributes["decoding"] = "async";
        t.TagRenderMode = TagRenderMode.SelfClosing;
        return t;
    }
}
