using BOCore;
using FacadeCore;
using Microsoft.AspNetCore.Mvc;

namespace WWWCOPRO.Controllers;

public class ReferencesController : Controller
{
    private readonly IProjectService _projects;
    private readonly ICompanyService _companies;
    private readonly ProjectSlugHistoryReader _slugHistory;

    public ReferencesController(IProjectService projects, ICompanyService companies, ProjectSlugHistoryReader slugHistory)
    {
        _projects = projects;
        _companies = companies;
        _slugHistory = slugHistory;
    }

    // GET: /realisaties  (oude site: attribuut "References/{id?}", vertaald naar "realisaties")
    [HttpGet("realisaties", Name = "References")]
    public IActionResult Index()
    {
        var model = new ReferencesModel();
        var response = _projects.GetProjectsForList((ProjectType)0, 1);
        if (response.Success) model.Projects = response.Values.Where(p => p.IsPublished).ToList();
        model.Projects = model.Projects.OrderByDescending(m => m.DeliveryDate).ToList();
        return View(model);
    }

    [HttpGet("realisaties/{slug}", Name = "ReferenceBySlug")]
    public IActionResult ReferenceBySlug(string slug)
    {
        var model = new ReferenceDetailModel();
        var response = _projects.GetProjectBySlug(slug);
        if (response.Success) model.Data = response.Values.FirstOrDefault();
        if (model.Data == null || model.Data.Id == 0)
        {
            // Oude slug (naam of gemeente is gewijzigd)? Permanent doorsturen naar de huidige slug.
            var huidige = _slugHistory.CurrentSlugFor(slug);
            if (huidige != null && !string.Equals(huidige, slug, StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent("ReferenceBySlug", new { slug = huidige });
            }
            return NotFound();
        }

        // Nog niet opgeleverd? Dan hoort dit project (nog) bij woonprojecten, niet bij realisaties.
        if (model.Data.Status == null || model.Data.Status.Id != (int)ProjectStatusType.Opgeleverd)
        {
            return RedirectToRoutePermanent("ProjectBySlug", new { slug });
        }

        // sort pictures
        model.Data.Pictures = model.Data.Pictures.OrderByDescending(m => m.DateTimeUploaded).ToList();

        // Developer / Builder / Architect (zoals in de oude site: de .Success van de eerste respons bepaalt of ze gevuld worden)
        var response2 = _companies.GetCompanyByID(model.Data.Developer.ID);
        if (response.Success) model.Developer = response2.Values.FirstOrDefault();
        response2 = _companies.GetCompanyByID(model.Data.Builder.ID);
        if (response.Success) model.Builder = response2.Values.FirstOrDefault();
        response2 = _companies.GetCompanyByID(model.Data.Architect.ID);
        if (response.Success) model.Architect = response2.Values.FirstOrDefault();

        ViewData["Title"] = Extensions.BuildProjectSeoTitle(model.Data.Name, model.Data.Postalcode?.Gemeente);
        ViewData["MetaDescription"] = Extensions.BuildProjectSeoDescription(model.Data.Name, model.Data.Postalcode?.Gemeente, model.Data.Street, model.Data.CommercialTextNL);
        ViewData["canonical"] = "https://www.groupln.be/realisaties/" + (slug ?? "").ToLowerInvariant();
        return View("Detail", model);
    }
}
