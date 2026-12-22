using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace WWWCOPRO.Controllers;

public class CookieConsentEventModel
{
    public string? EventType { get; set; }
}

/// <summary>
/// Anonieme telling van de cookiebanner-uitkomst (getoond/aanvaard/geweigerd/verlaten), voor CPMCore/Instellingen
/// (migraties 033 en 059). Best-effort: een fout hier mag de bezoekerservaring nooit verstoren. Bots en crawlers worden
/// op user-agent overgeslagen zodat ze de telling niet vervuilen.
/// </summary>
public class CookieConsentController : Controller
{
    private static readonly string[] AllowedEventTypes = { "Shown", "Accepted", "Rejected", "Abandoned" };

    private static readonly Regex BotUserAgent = new(
        "bot|crawl|spider|slurp|headless|lighthouse|pagespeed|gtmetrix|pingdom|uptime|monitor|" +
        "facebookexternalhit|preview|embedly|quora link|python|java/|curl|wget|httpclient|okhttp|" +
        "phantomjs|puppeteer|playwright|selenium|scrapy|go-http-client|libwww|ahrefs|semrush|mj12",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private readonly string _connectionString;

    public CookieConsentController(IConfiguration config)
        => _connectionString = config.GetConnectionString("testdbSql") ?? "";

    [HttpPost("cookie-consent-event", Name = "CookieConsentEvent")]
    public IActionResult LogEvent([FromBody] CookieConsentEventModel? model)
    {
        try
        {
            var normalized = AllowedEventTypes.FirstOrDefault(t => t.Equals(model?.EventType ?? "", StringComparison.OrdinalIgnoreCase));
            if (normalized == null) return StatusCode(204);
            if (IsBot(Request.Headers.UserAgent.ToString())) return StatusCode(204);

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("INSERT INTO dbo.CookieConsentEvent (EventType) VALUES (@EventType)", conn);
            cmd.Parameters.AddWithValue("@EventType", normalized);
            cmd.ExecuteNonQuery();
        }
        catch
        {
            // stil negeren: best-effort teller
        }
        return StatusCode(204);
    }

    /// <summary>Geen of een lege user-agent telt ook als bot: echte browsers sturen er altijd een.</summary>
    private static bool IsBot(string? userAgent) => string.IsNullOrWhiteSpace(userAgent) || BotUserAgent.IsMatch(userAgent);
}
