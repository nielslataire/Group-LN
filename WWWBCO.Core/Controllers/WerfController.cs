using Microsoft.AspNetCore.Mvc;
using WWWBCO.Services;

namespace WWWBCO.Controllers;

public class WerfController : Controller
{
    private readonly BcoProjectProvider _projecten;
    public WerfController(BcoProjectProvider projecten) => _projecten = projecten;

    [HttpGet("op-de-werf", Name = "OpDeWerf")]
    public IActionResult Index()
    {
        ViewData["Lijst"] = _projecten.Werven().ToList();
        return View("Overzicht");
    }

    [HttpGet("op-de-werf/{slug}")]
    public IActionResult Detail(string slug)
    {
        var project = _projecten.PerSlug(slug);
        if (project == null) return NotFound();
        // opgeleverd: verhuisd naar de realisaties
        if (project.Opgeleverd) return RedirectToActionPermanent("Detail", "Realisaties", new { slug = project.Slug });
        if (!project.HeeftPagina) return NotFound();
        return View("Detail", project);
    }
}
