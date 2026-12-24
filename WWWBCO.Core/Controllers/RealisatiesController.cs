using Microsoft.AspNetCore.Mvc;
using WWWBCO.Services;

namespace WWWBCO.Controllers;

public class RealisatiesController : Controller
{
    private readonly BcoProjectProvider _projecten;
    public RealisatiesController(BcoProjectProvider projecten) => _projecten = projecten;

    [HttpGet("realisaties", Name = "Realisaties")]
    public IActionResult Index()
    {
        ViewData["Lijst"] = _projecten.Realisaties().Where(p => p.HeeftPagina).ToList();
        return View("Overzicht");
    }

    // Typepagina's gaan voor op projectnamen (zie 301-tabel): /realisaties/meergezinswoningen
    [HttpGet("realisaties/{slug}")]
    public IActionResult Detail(string slug)
    {
        var type = BcoTypes.FromSlug(slug);
        if (type != null)
        {
            ViewData["Type"] = type.Value;
            ViewData["Lijst"] = _projecten.Realisaties().Where(p => p.HeeftPagina && p.Type == type).ToList();
            return View("Type");
        }
        var project = _projecten.PerSlug(slug);
        if (project == null || !project.Opgeleverd) return NotFound();
        // een lopende werf hoort onder /op-de-werf
        return View("Detail", project);
    }
}
