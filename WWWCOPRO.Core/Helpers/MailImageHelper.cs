using System.Collections.Concurrent;

namespace WWWCOPRO;

/// <summary>
/// Afbeeldings-URL's voor e-mails. Veel mailclients (o.a. Outlook) tonen geen WebP, dus voor een .webp-foto zoeken we een
/// JPEG die de Storage-API bij de upload bewaart: eerst de mailvariant (pictures/mail/{naam}.jpg), anders de master
/// (pictures/original/{naam}.jpg); bestaat geen van beide, dan valt de URL terug op de gewone foto in "pictures".
/// </summary>
public static class MailImageHelper
{
    private static readonly ConcurrentDictionary<string, (bool Found, DateTime At)> ExistsCache = new();
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(3) };

    public static string? ImageWebUrl { get; set; }

    public static string Url(string? fileName)
    {
        var baseUrl = string.IsNullOrWhiteSpace(ImageWebUrl) ? "https://cpm.groupln.be/assets/" : ImageWebUrl;
        if (!baseUrl.EndsWith('/')) baseUrl += "/";
        if (string.IsNullOrWhiteSpace(fileName)) return baseUrl + "pictures/placeholder.jpg";

        var fallback = baseUrl + "pictures/" + Uri.EscapeDataString(fileName);
        if (!string.Equals(Path.GetExtension(fileName), ".webp", StringComparison.OrdinalIgnoreCase)) return fallback;

        var baseName = Uri.EscapeDataString(Path.GetFileNameWithoutExtension(fileName));
        foreach (var folder in new[] { "pictures/mail/", "pictures/original/" })
        {
            var candidate = baseUrl + folder + baseName + ".jpg";
            if (Exists(candidate)) return candidate;
        }
        return fallback;
    }

    private static bool Exists(string url)
    {
        if (ExistsCache.TryGetValue(url, out var cached) && DateTime.UtcNow - cached.At < CacheDuration) return cached.Found;
        var found = false;
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Head, url);
            using var resp = Http.Send(req);
            found = resp.StatusCode == System.Net.HttpStatusCode.OK;
        }
        catch { found = false; }
        ExistsCache[url] = (found, DateTime.UtcNow);
        return found;
    }
}
