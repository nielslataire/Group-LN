using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using WWWBCO.Services;

namespace WWWBCO.Controllers;

public class ZoekmachineController : Controller
{
    private readonly BcoProjectProvider _projecten;
    private readonly IConfiguration _config;
    public ZoekmachineController(BcoProjectProvider projecten, IConfiguration config) { _projecten = projecten; _config = config; }

    private string Site => (_config["SiteUrl"] ?? "https://www.bouwenconstructie.be").TrimEnd('/');

    [HttpGet("robots.txt")]
    public ContentResult Robots() => Content("User-agent: *\nAllow: /\n\nSitemap: " + Site + "/sitemap.xml\n", "text/plain", Encoding.UTF8);

    [HttpGet("sitemap.xml")]
    public ContentResult Sitemap()
    {
        var realisaties = _projecten.Realisaties().Where(p => p.HeeftPagina).ToList();
        var werven = _projecten.Werven().Where(p => p.HeeftPagina).ToList();
        var urls = new List<(string Pad, DateTime? Gewijzigd)> { ("/", null), ("/over-bco", null), ("/realisaties", null), ("/op-de-werf", null), ("/contact", null), ("/privacybeleid", null), ("/cookiebeleid", null) };
        // typepagina's met minder dan drie projecten staan op noindex en dus niet in de sitemap
        foreach (var t in BcoTypes.Alle) if (realisaties.Count(p => p.Type == t) >= 3) urls.Add(("/realisaties/" + BcoTypes.Slug(t), null));
        urls.AddRange(realisaties.Select(p => ("/realisaties/" + p.Slug, (DateTime?)null)));
        urls.AddRange(werven.Select(p => ("/op-de-werf/" + p.Slug, (DateTime?)null)));
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var doc = new XDocument(new XDeclaration("1.0", "utf-8", null),
            new XElement(ns + "urlset", urls.Select(u => new XElement(ns + "url", new XElement(ns + "loc", Site + (u.Pad == "/" ? "/" : u.Pad))))));
        return Content(doc.Declaration + "\n" + doc.Root, "application/xml", Encoding.UTF8);
    }
}
