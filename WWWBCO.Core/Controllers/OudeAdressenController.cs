using Microsoft.AspNetCore.Mvc;
using WWWBCO.Services;

namespace WWWBCO.Controllers;

/// <summary>Adressen van de oude site (kopie van Group LN) → één rechtstreekse 301 naar de nieuwe pagina met hetzelfde onderwerp (HUIDIGE-SITE.md).</summary>
public class OudeAdressenController : Controller
{
    private readonly BcoProjectProvider _projecten;
    public OudeAdressenController(BcoProjectProvider projecten) => _projecten = projecten;

    [HttpGet("references")] public IActionResult Referenties() => Verhuisd("/realisaties");
    [HttpGet("references/referencebyslug/{naam}")] public IActionResult Referentie(string naam) => Verhuisd("/realisaties/" + naam.ToLowerInvariant());
    [HttpGet("woonprojecten")] public IActionResult Woonprojecten() => Verhuisd("/op-de-werf");
    [HttpGet("projects")] public IActionResult Projecten() => Verhuisd("/op-de-werf");
    [HttpGet("woonprojecten/{naam}")] public IActionResult Woonproject(string naam) => Project(naam);
    [HttpGet("projects/projectbyslug/{naam}")] public IActionResult ProjectBySlug(string naam) => Project(naam);
    [HttpGet("projects/photos/{naam}")] public IActionResult Fotos(string naam) => Project(naam);
    [HttpGet("projects/news/{naam}")] public IActionResult Nieuws(string naam) => Project(naam);
    [HttpGet("team")] public IActionResult Team() => Verhuisd("/over-bco");
    [HttpGet("aboutus")] public IActionResult OverOns() => Verhuisd("/over-bco");

    private IActionResult Project(string naam)
    {
        var p = _projecten.PerSlug(naam.ToLowerInvariant());
        if (p == null) return NotFound();
        return Verhuisd(p.Opgeleverd ? "/realisaties/" + p.Slug : p.HeeftPagina ? "/op-de-werf/" + p.Slug : "/op-de-werf");
    }

    private IActionResult Verhuisd(string pad) => RedirectPermanent(pad);
}
