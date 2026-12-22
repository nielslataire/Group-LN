using System.Text;
using System.Xml.Linq;
using BOCore;
using FacadeCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace WWWCOPRO.Controllers;

public class SitemapController : Controller
{
    private const string BaseUrl = "https://www.groupln.be";
    private static readonly XNamespace Xmlns = "http://www.sitemaps.org/schemas/sitemap/0.9";

    private readonly IProjectService _projects;
    private readonly string _connectionString;
    private readonly ILogger<SitemapController> _log;

    public SitemapController(IProjectService projects, IConfiguration configuration, ILogger<SitemapController> log)
    {
        _projects = projects;
        _connectionString = configuration.GetConnectionString("testdbSql") ?? throw new InvalidOperationException("ConnectionStrings:testdbSql ontbreekt.");
        _log = log;
    }

    // GET: /sitemap.xml
    [HttpGet("sitemap.xml", Name = "Sitemap")]
    public IActionResult Index()
    {
        var urlset = new XElement(Xmlns + "urlset");

        // Statische pagina's
        AddUrl(urlset, "/", "daily", "1.0");
        AddUrl(urlset, "/over-ons", "monthly", "0.6");
        AddUrl(urlset, "/team", "monthly", "0.5");
        AddUrl(urlset, "/projectbegeleiding", "monthly", "0.6");
        AddUrl(urlset, "/grond-of-pand-aanbieden", "monthly", "0.6");
        AddUrl(urlset, "/contacteer-ons", "monthly", "0.5");
        AddUrl(urlset, "/woonprojecten", "weekly", "0.9");
        AddUrl(urlset, "/commerciele-projecten", "weekly", "0.8");
        AddUrl(urlset, "/realisaties", "monthly", "0.6");
        AddUrl(urlset, "/blog", "weekly", "0.7");
        AddUrl(urlset, "/vacatures", "weekly", "0.6");

        // Projecten: actieve projecten -> /woonprojecten/{slug}, opgeleverde -> /realisaties/{slug}
        try
        {
            var response = _projects.GetProjectsForList((ProjectType)0, 0, null, 0, false);
            if (response.Success)
            {
                foreach (var p in response.Values.Where(x => x.IsPublished))
                {
                    if (string.IsNullOrWhiteSpace(p.Slug)) continue;
                    if (p.Status == null) continue;
                    if (p.Status.Id == (int)ProjectStatusType.Stopgezet) continue;

                    // Kleine letters: de sitemap moet overeenkomen met de canonical.
                    var pSlug = p.Slug.ToLowerInvariant();
                    if (p.Status.Id == (int)ProjectStatusType.Opgeleverd)
                    {
                        string? lastmod = p.DeliveryDate.HasValue ? p.DeliveryDate.Value.ToString("yyyy-MM-dd") : null;
                        AddUrl(urlset, "/realisaties/" + pSlug, "yearly", "0.4", lastmod);
                    }
                    else if (p.ProjectType == ProjectType.Commerciëel)
                    {
                        AddUrl(urlset, "/commerciele-projecten/" + pSlug, "weekly", "0.7");
                    }
                    else
                    {
                        AddUrl(urlset, "/woonprojecten/" + pSlug, "weekly", "0.7");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Sitemap: projecten niet beschikbaar"); // sitemap moet blijven werken
        }

        // lastmod komt uit GewijzigdOp (echte laatste-wijzigingsdatum), niet Datum (de redactionele publicatiedatum).
        AddFromSql(urlset, "SELECT Slug, GewijzigdOp FROM BlogArtikel WHERE IsGepubliceerd = 1 ORDER BY Datum DESC", "/blog/", "monthly", "0.6");
        AddFromSql(urlset, "SELECT Slug, GewijzigdOp FROM Vacature WHERE IsGepubliceerd = 1 ORDER BY SortOrder", "/vacatures/", "weekly", "0.6");

        var doc = new XDocument(new XDeclaration("1.0", "UTF-8", null), urlset);
        return Content(doc.Declaration + Environment.NewLine + urlset, "application/xml", Encoding.UTF8);
    }

    private void AddFromSql(XElement urlset, string sql, string prefix, string changefreq, string priority)
    {
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var slug = reader.GetString(0).ToLowerInvariant();
                string? lastmod = reader.IsDBNull(1) ? null : reader.GetDateTime(1).ToString("yyyy-MM-dd");
                AddUrl(urlset, prefix + slug, changefreq, priority, lastmod);
            }
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Sitemap: {Prefix} niet beschikbaar", prefix); // sitemap moet blijven werken
        }
    }

    private static void AddUrl(XElement urlset, string path, string changefreq, string priority, string? lastmod = null)
    {
        var el = new XElement(Xmlns + "url",
            new XElement(Xmlns + "loc", BaseUrl + path),
            new XElement(Xmlns + "changefreq", changefreq),
            new XElement(Xmlns + "priority", priority));
        if (!string.IsNullOrEmpty(lastmod)) el.Add(new XElement(Xmlns + "lastmod", lastmod));
        urlset.Add(el);
    }
}
