using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Html;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace WWWCOPRO;

/// <summary>
/// Promobadge per project (door CPMCore beheerd, tab "SEO &amp; website"; zie _migrations/184_ProjectWebsitePromo.sql).
/// Één badge per project, als zegel (op een beeld), lint (bij tekst of prijs) of pill (in kaarten en de prijslijst), met een
/// i-knop die de voorwaarden toont en een uitlegblok "Actie".
/// </summary>
public class ProjectPromo
{
    public int ProjectId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? UntilDate { get; set; }
    /// <summary>goud | groen | wit</summary>
    public string Tone { get; set; } = "goud";
    public bool Tilt { get; set; } = true;
    public string? Value { get; set; }
    public string? ShortText { get; set; }
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public string? InfoTitle { get; set; }
    public string? InfoText { get; set; }
    public string? InfoLinkText { get; set; }
    public string? PriceNote { get; set; }
    // Plaatsen
    public bool ListSeal { get; set; } = true;
    public bool ListText { get; set; } = true;
    public bool DetailSeal { get; set; } = true;
    public bool DetailRibbon { get; set; } = true;
    public bool DetailPriceList { get; set; } = true;
    // Uitlegblok "Actie"
    public string? ExplainTitle { get; set; }
    public string? ExplainText { get; set; }
    public string? ExplainNote { get; set; }
    public string? ExplainCta { get; set; }
    public List<V4TitleText> Conditions { get; set; } = new();

    /// <summary>Zichtbaar op deze dag: er is een waarde en de dag valt binnen de (optionele) periode, grenzen inclusief.</summary>
    public bool IsVisibleOn(DateTime day)
    {
        if (string.IsNullOrWhiteSpace(Value)) return false;
        if (FromDate.HasValue && day.Date < FromDate.Value.Date) return false;
        if (UntilDate.HasValue && day.Date > UntilDate.Value.Date) return false;
        return true;
    }

    public bool HasInfo => !string.IsNullOrWhiteSpace(InfoText);

    public bool HasExplain => !string.IsNullOrWhiteSpace(ExplainTitle) || !string.IsNullOrWhiteSpace(ExplainText) || Conditions.Count > 0;
}

public class ProjectPromoReader
{
    private const string CacheKey = "promobadge-alle";
    private readonly string _connectionString;
    private readonly IMemoryCache _cache;

    public ProjectPromoReader(IConfiguration configuration, IMemoryCache cache)
    {
        _connectionString = configuration.GetConnectionString("testdbSql") ?? throw new InvalidOperationException("ConnectionStrings:testdbSql ontbreekt.");
        _cache = cache;
    }

    /// <summary>
    /// Alle actieve badges in één round-trip (kleine set: enkel projecten met PromoActive = 1), 5 minuten gecachet.
    /// De periode wordt bij het tonen gecontroleerd (IsVisibleOn), niet bij het lezen. Bestaan de kolommen nog niet
    /// (migratie 184 niet gedraaid) of is de databank even weg: geen badges, de pagina werkt gewoon.
    /// </summary>
    public Dictionary<int, ProjectPromo> LoadAll()
    {
        if (_cache.TryGetValue(CacheKey, out Dictionary<int, ProjectPromo>? cached) && cached != null) return cached;
        Dictionary<int, ProjectPromo> result;
        try { result = Query(); }
        catch { result = new Dictionary<int, ProjectPromo>(); }
        _cache.Set(CacheKey, result, TimeSpan.FromMinutes(5));
        return result;
    }

    /// <summary>Badge van één project als ze vandaag zichtbaar is, anders null.</summary>
    public ProjectPromo? VisibleFor(int projectId)
        => LoadAll().TryGetValue(projectId, out var promo) && promo.IsVisibleOn(DateTime.Today) ? promo : null;

    private Dictionary<int, ProjectPromo> Query()
    {
        const string sql =
            "SELECT ProjectId, PromoFrom, PromoUntil, PromoTone, PromoTilt, PromoValue, PromoShort, PromoTitle, PromoSubtitle, " +
            "PromoInfoTitle, PromoInfoText, PromoInfoLinkText, PromoPriceNote, PromoPlacesJson, " +
            "PromoExplainTitle, PromoExplainText, PromoExplainNote, PromoExplainCta " +
            "FROM dbo.ProjectWebsite WHERE PromoActive = 1;" +
            "SELECT c.ProjectId, c.Title, c.[Text] FROM dbo.ProjectWebsitePromoCondition c " +
            "JOIN dbo.ProjectWebsite w ON w.ProjectId = c.ProjectId AND w.PromoActive = 1 ORDER BY c.ProjectId, c.SortOrder, c.Id;";
        var result = new Dictionary<int, ProjectPromo>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        string? S(int i) => r.IsDBNull(i) ? null : r.GetString(i);
        while (r.Read())
        {
            var p = new ProjectPromo
            {
                ProjectId = r.GetInt32(0),
                FromDate = r.IsDBNull(1) ? null : r.GetDateTime(1),
                UntilDate = r.IsDBNull(2) ? null : r.GetDateTime(2),
                Tone = NormalizeTone(S(3)),
                Tilt = r.IsDBNull(4) || r.GetBoolean(4),
                Value = S(5), ShortText = S(6), Title = S(7), Subtitle = S(8),
                InfoTitle = S(9), InfoText = S(10), InfoLinkText = S(11), PriceNote = S(12),
                ExplainTitle = S(14), ExplainText = S(15), ExplainNote = S(16), ExplainCta = S(17)
            };
            ApplyPlaces(p, S(13));
            result[p.ProjectId] = p;
        }
        if (r.NextResult())
        {
            while (r.Read())
            {
                if (result.TryGetValue(r.GetInt32(0), out var p))
                    p.Conditions.Add(new V4TitleText { Title = r.GetString(1), Text = r.IsDBNull(2) ? "" : r.GetString(2) });
            }
        }
        return result;
    }

    private static string NormalizeTone(string? tone)
    {
        var t = (tone ?? "").Trim().ToLowerInvariant();
        return t is "groen" or "wit" ? t : "goud";
    }

    /// <summary>{"listSeal":true,...}; ontbrekende sleutel of onleesbare JSON = aan.</summary>
    private static void ApplyPlaces(ProjectPromo p, string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return;
        try
        {
            using var doc = JsonDocument.Parse(json);
            bool Read(string k) => !doc.RootElement.TryGetProperty(k, out var v) || (v.ValueKind != JsonValueKind.True && v.ValueKind != JsonValueKind.False) || v.GetBoolean();
            p.ListSeal = Read("listSeal");
            p.ListText = Read("listText");
            p.DetailSeal = Read("detailSeal");
            p.DetailRibbon = Read("detailRibbon");
            p.DetailPriceList = Read("detailPriceList");
        }
        catch
        {
            // onleesbaar: overal aan
        }
    }
}

/// <summary>
/// HTML van de promobadge in één van de drie vormen. Bewust server-side (SEO, geen layout-sprong); promobadge.js regelt
/// enkel het infovenster. Stijlen: Content/promobadge.css.
///   vorm: "zegel" (rond, enkel op een beeld) | "notitie" (rustige regel bij prijs, intro of prijslijst) | "lint" (kop van het uitlegblok) | "pill"
/// </summary>
public static class PromoBadgeHtml
{
    /// <summary>Wordt in Program.cs gezet; nodig voor het volgnummer van het infovenster per request.</summary>
    public static IHttpContextAccessor? Accessor { get; set; }

    private static string E(string? s) => WebUtility.HtmlEncode(s ?? "");

    private static string NextId()
    {
        var ctx = Accessor?.HttpContext;
        var n = 0;
        if (ctx != null)
        {
            n = (ctx.Items["pb-n"] is int i ? i : 0) + 1;
            ctx.Items["pb-n"] = n;
        }
        return "pb-pop-" + n;
    }

    public static IHtmlContent Render(ProjectPromo? promo, string vorm, bool groot = false, bool showInfo = false,
        bool infoRight = false, bool onImage = false, string? infoLink = null, string? extraClass = null,
        string? href = null, string? subOverride = null)
    {
        if (promo == null || string.IsNullOrWhiteSpace(promo.Value)) return HtmlString.Empty;
        var withInfo = showInfo && promo.HasInfo && (vorm == "lint" || vorm == "notitie");
        var cls = new List<string> { "pb", "pb--" + vorm, "pb--" + promo.Tone };
        if (groot) cls.Add("pb--groot");
        if (vorm == "zegel" && !promo.Tilt) cls.Add("pb--flat");
        if (onImage) cls.Add("pb--opbeeld");
        if (infoRight) cls.Add("pb--info-rechts");
        if (!string.IsNullOrWhiteSpace(extraClass)) cls.Add(extraClass);

        var shortText = string.IsNullOrWhiteSpace(promo.ShortText) ? promo.Title : promo.ShortText;
        var title = string.IsNullOrWhiteSpace(promo.Title) ? promo.ShortText : promo.Title;
        var infoTitle = string.IsNullOrWhiteSpace(promo.InfoTitle) ? ((promo.Value + " " + (title ?? "")).Trim()) : promo.InfoTitle;
        var popId = withInfo ? NextId() : "";
        var button = "";
        if (withInfo)
        {
            button = "<button type=\"button\" class=\"pb-info\" data-pb-toggle aria-expanded=\"false\" aria-controls=\"" + popId + "\" aria-label=\"Voorwaarden: " + E(infoTitle) + "\"><span class=\"pb-info__i\" aria-hidden=\"true\">i</span></button>";
        }

        var sb = new StringBuilder();
        sb.Append("<span class=\"").Append(string.Join(" ", cls)).Append("\">");
        switch (vorm)
        {
            case "zegel":
                sb.Append("<span class=\"pb-seal\">");
                sb.Append("<span class=\"pb-seal__ring\" aria-hidden=\"true\"></span>");
                sb.Append("<span class=\"pb-seal__v\">").Append(E(promo.Value)).Append("</span>");
                if (!string.IsNullOrWhiteSpace(shortText)) sb.Append("<span class=\"pb-seal__k\">").Append(E(shortText)).Append("</span>");
                if (!string.IsNullOrWhiteSpace(promo.Subtitle)) sb.Append("<span class=\"pb-seal__s\">").Append(E(promo.Subtitle)).Append("</span>");
                if (!string.IsNullOrWhiteSpace(href))
                {
                    sb.Append("<a class=\"pb-seal__link\" href=\"").Append(WebUtility.HtmlEncode(href)).Append("\" aria-label=\"");
                    sb.Append(E((promo.Value + " " + (shortText ?? "") + ", " + (promo.Subtitle ?? "") + ": lees de voorwaarden").Replace(" , ", ", "))).Append("\"></a>");
                }
                sb.Append("</span>");
                break;
            case "notitie":
                var noteSub = subOverride ?? promo.Subtitle;
                sb.Append("<span class=\"pb-note\">");
                sb.Append("<span class=\"pb-note__v\" aria-hidden=\"true\">").Append(E(promo.Value)).Append("</span>");
                sb.Append("<span class=\"pb-note__t\">");
                if (!string.IsNullOrWhiteSpace(title)) sb.Append("<strong>").Append(E(title)).Append("</strong>");
                if (!string.IsNullOrWhiteSpace(noteSub)) sb.Append(" <span class=\"pb-sub\">").Append(E(noteSub)).Append("</span>");
                sb.Append("</span>");
                sb.Append(button);
                sb.Append("</span>");
                break;
            case "lint":
                sb.Append("<span class=\"pb-ribbon\">");
                sb.Append("<span class=\"pb-a\">").Append(E(promo.Value)).Append("</span>");
                sb.Append("<span class=\"pb-ribbon__b\">");
                if (!string.IsNullOrWhiteSpace(title)) sb.Append("<span class=\"pb-ribbon__t\">").Append(E(title)).Append("</span>");
                if (!string.IsNullOrWhiteSpace(promo.Subtitle)) sb.Append("<span class=\"pb-sub\">").Append(E(promo.Subtitle)).Append("</span>");
                sb.Append("</span>");
                sb.Append(button);
                sb.Append("</span>");
                break;
            default: // pill
                sb.Append("<span class=\"pb-pill\">");
                sb.Append("<span class=\"pb-a\">").Append(E(promo.Value)).Append("</span>");
                sb.Append("<span class=\"pb-pill__txt\">");
                if (!string.IsNullOrWhiteSpace(shortText)) sb.Append("<b>").Append(E(shortText)).Append("</b>");
                if (!string.IsNullOrWhiteSpace(promo.Subtitle)) sb.Append("<span class=\"pb-sub\">").Append(string.IsNullOrWhiteSpace(shortText) ? "" : " · ").Append(E(promo.Subtitle)).Append("</span>");
                sb.Append("</span>");
                sb.Append(button);
                sb.Append("</span>");
                break;
        }

        if (withInfo)
        {
            sb.Append("<span class=\"pb-pop\" id=\"").Append(popId).Append("\" role=\"dialog\" aria-label=\"").Append(E(infoTitle)).Append("\" hidden>");
            sb.Append("<span class=\"pb-pop__head\"><span class=\"pb-pop__title\">").Append(E(infoTitle)).Append("</span>");
            sb.Append("<button type=\"button\" class=\"pb-pop__close\" data-pb-close aria-label=\"Sluiten\"><span aria-hidden=\"true\">&times;</span></button></span>");
            sb.Append("<span class=\"pb-pop__text\">").Append(E(promo.InfoText!.Trim())).Append("</span>");
            if (!string.IsNullOrWhiteSpace(infoLink))
            {
                var linkText = string.IsNullOrWhiteSpace(promo.InfoLinkText) ? "Lees alle voorwaarden" : promo.InfoLinkText;
                sb.Append("<a class=\"pb-pop__link\" data-pb-close href=\"").Append(WebUtility.HtmlEncode(infoLink)).Append("\">").Append(E(linkText)).Append("</a>");
            }
            sb.Append("</span>");
        }
        sb.Append("</span>");
        return new HtmlString(sb.ToString());
    }
}
