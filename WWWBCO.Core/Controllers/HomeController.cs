using Microsoft.AspNetCore.Mvc;
using WWWBCO.Services;

namespace WWWBCO.Controllers;

public class HomeController : Controller
{
    private readonly BcoProjectProvider _projecten;
    public HomeController(BcoProjectProvider projecten) => _projecten = projecten;

    [HttpGet("", Name = "Home")]
    public IActionResult Index()
    {
        var realisaties = _projecten.Realisaties().Where(p => p.HeeftPagina).ToList();
        // Uitgekozen realisaties (volgorde uit CPMCore), aangevuld met de nieuwste; vier in de fotomuur, de vier volgende in de lijst
        var gekozen = realisaties.Where(p => p.HomeVolgorde.HasValue).OrderBy(p => p.HomeVolgorde).ToList();
        var rest = realisaties.Where(p => !p.HomeVolgorde.HasValue).ToList();
        var volgorde = gekozen.Concat(rest).ToList();
        ViewData["Muur"] = volgorde.Take(4).ToList();
        ViewData["Lijst"] = volgorde.Skip(4).Take(4).ToList();
        ViewData["Werf"] = _projecten.Werven().FirstOrDefault(p => p.HomeVolgorde.HasValue && p.Fase.HasValue)
            ?? _projecten.Werven().FirstOrDefault(p => p.Fase.HasValue);
        return View();
    }
}
