using BOCore;
using FacadeCore;
using Microsoft.AspNetCore.Mvc;
using WWWCOPRO.Services;

namespace WWWCOPRO.Controllers;

public partial class ProjectsController : Controller
{
    private readonly IProjectService _projects;
    private readonly IUnitService _units;
    private readonly ICompanyService _companies;
    private readonly HomeHeroService _hero;
    private readonly ProjectPromoReader _promos;
    private readonly ProjectSlugHistoryReader _slugHistory;
    private readonly ProjectWebsiteReader _web;
    private readonly ProjectPictureInfoReader _pics;
    private readonly IConfiguration _config;
    private readonly ILogger<ProjectsController> _log;
    private readonly IWebHostEnvironment _env;
    private readonly Services.SmtpMailService _smtp;
    private readonly Services.ReCaptchaValidator _captcha;
    private readonly Services.ViewRenderer _views;
    private readonly Services.StorageDownloader _storage;

    public ProjectsController(IProjectService projects, IUnitService units, ICompanyService companies, HomeHeroService hero,
        ProjectPromoReader promos, ProjectSlugHistoryReader slugHistory, ProjectWebsiteReader web, ProjectPictureInfoReader pics, IConfiguration config, ILogger<ProjectsController> log,
        IWebHostEnvironment env, Services.SmtpMailService smtp, Services.ReCaptchaValidator captcha, Services.ViewRenderer views, Services.StorageDownloader storage)
    {
        _projects = projects;
        _units = units;
        _companies = companies;
        _hero = hero;
        _promos = promos;
        _slugHistory = slugHistory;
        _web = web;
        _pics = pics;
        _config = config;
        _log = log;
        _env = env;
        _smtp = smtp;
        _captcha = captcha;
        _views = views;
        _storage = storage;
    }

    // GET: /woonprojecten  (oude site: attribuut "Projects/{id?}", vertaald naar "woonprojecten")
    [HttpGet("woonprojecten", Name = "Projects")]
    public IActionResult Index(ProjectType Type = 0, string? Gemeente = null, decimal? PriceMin = null, decimal? PriceMax = null, string? UnitCategory = null)
    {
        // Type=0 bestaat niet als enum-waarde (Woonproject=1, Commerciëel=2) — zonder expliciete Type valt GetProjectsForList
        // terug op "geen filter" (gemengde lijst). Voor de overzichtspagina normaliseren we dat hier naar Woonproject, zodat
        // de kale /woonprojecten-URL altijd deterministisch dezelfde inhoud toont.
        var typeWasExplicit = !string.IsNullOrEmpty(Request.Query["Type"]);
        if (Type == 0) Type = ProjectType.Woonproject;

        if (typeWasExplicit)
        {
            // Oude ?Type=...-URL's permanent doorsturen naar de schone, canonieke URL (/woonprojecten of
            // /commerciele-projecten), met behoud van de overige filters.
            var cleanPath = Type == ProjectType.Woonproject ? "/woonprojecten" : "/commerciele-projecten";
            var qsParts = Request.Query
                .Where(kv => !kv.Key.Equals("Type", StringComparison.OrdinalIgnoreCase))
                .Select(kv => Uri.EscapeDataString(kv.Key) + "=" + Uri.EscapeDataString(kv.Value.ToString()))
                .ToList();
            return RedirectPermanent(cleanPath + (qsParts.Count > 0 ? "?" + string.Join("&", qsParts) : ""));
        }

        if (Type == ProjectType.Woonproject)
        {
            ViewData["Title"] = "Woonprojecten | Group LN";
            ViewBag.Metatitle = "Woonprojecten | Group LN";
            ViewBag.MetaDescription = "Woonprojecten";
            ViewBag.MetaURL = "https://www.groupln.be/woonprojecten";
            ViewBag.MetaImageUrl = "https://www.groupln.be/content/img/slides/slide2.jpg";
        }
        else
        {
            ViewData["Title"] = "Commerciële projecten | Group LN";
            ViewBag.Metatitle = "Commerciële projecten | Group LN";
            ViewBag.MetaDescription = "Commerciële projecten";
            ViewBag.MetaURL = "https://www.groupln.be/commerciele-projecten";
            ViewBag.MetaImageUrl = "https://www.groupln.be/content/img/slides/slide2.jpg";
        }
        ViewBag.IsWoonproject = Type == ProjectType.Woonproject;

        var heroFilterActive = !string.IsNullOrWhiteSpace(Gemeente) || PriceMin.HasValue || PriceMax.HasValue || !string.IsNullOrWhiteSpace(UnitCategory);

        var model = new ProjectModel();
        var response = _projects.GetProjectsForList(Type, 0, null, 0, true);
        if (response.Success) model.Projects = response.Values.Where(p => p.IsPublished).ToList();
        model.Projects = model.Projects.Where(m => m.Status.Id != (int)ProjectStatusType.Opgeleverd && m.Status.Id != (int)ProjectStatusType.Stopgezet).ToList();

        if (heroFilterActive)
        {
            var coordinationIds = _hero.GetCoordinationOnlyProjectIds();
            model.Projects = model.Projects.Where(m => !coordinationIds.Contains(m.Id)).ToList();
            if (!string.IsNullOrWhiteSpace(Gemeente))
            {
                model.Projects = model.Projects.Where(m => m.Postalcode != null &&
                    string.Equals(m.Postalcode.Gemeente, Gemeente, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }

        model.Projects = model.Projects.OrderByDescending(m => m.Id).ToList();
        var response2 = _projects.GetProjectSalesData(model.Projects.Select(m => m.Id).ToList());
        if (response2.Success) model.SalesData = response2.Values;
        // Let op: GetSalesSettings(ids) zet Response.Success op False zodra ÉÉN project uit de batch geen instellingen-record
        // heeft (heel normaal) — .Values blijft dan wél correct gevuld voor de projecten die wél een record hebben, dus
        // .Success hier bewust negeren.
        var response3 = _projects.GetSalesSettings(model.Projects.Select(m => m.Id).ToList());
        if (response3.Values != null) model.SalesSettings = response3.Values;

        if (heroFilterActive)
        {
            model.Projects = model.Projects.Where(p =>
            {
                var s = model.SalesSettings.FirstOrDefault(x => x.ProjectId == p.Id);
                return s != null && s.SaleVisible == true;
            }).ToList();

            model.Projects = model.Projects.Where(p =>
            {
                var sd = model.SalesData.FirstOrDefault(x => x.ProjectId == p.Id);
                return sd != null && (sd.LivingUnits - sd.LivingUnitsSold) > 0;
            }).ToList();

            if (PriceMin.HasValue || PriceMax.HasValue)
            {
                model.Projects = model.Projects.Where(p =>
                {
                    var sd = model.SalesData.FirstOrDefault(x => x.ProjectId == p.Id);
                    if (sd == null) return false;
                    if (PriceMin.HasValue && sd.StartingPrice < PriceMin.Value) return false;
                    if (PriceMax.HasValue && sd.StartingPrice > PriceMax.Value) return false;
                    return true;
                }).ToList();
            }

            if (!string.IsNullOrWhiteSpace(UnitCategory))
            {
                model.Projects = model.Projects.Where(p =>
                {
                    var sd = model.SalesData.FirstOrDefault(x => x.ProjectId == p.Id);
                    if (sd == null) return false;
                    return UnitCategory switch
                    {
                        "Appartement" => sd.NumberAppartments > 0,
                        "Woning" => sd.NumberHouses > 0,
                        "Handelspand" => sd.NumberCommercial > 0,
                        _ => true
                    };
                }).ToList();
            }

            var finalIds = model.Projects.Select(m => m.Id).ToList();
            model.SalesData = model.SalesData.Where(sd => finalIds.Contains(sd.ProjectId)).ToList();
            model.SalesSettings = model.SalesSettings.Where(ss => finalIds.Contains(ss.ProjectId)).ToList();
        }

        model.Promos = _promos.LoadAll();
        return View("Index", model);
    }

    // GET: /commerciele-projecten
    [HttpGet("commerciele-projecten")]
    public IActionResult Commercieel(string? Gemeente = null, decimal? PriceMin = null, decimal? PriceMax = null, string? UnitCategory = null)
        => Index(ProjectType.Commerciëel, Gemeente, PriceMin, PriceMax, UnitCategory);

    [HttpGet("Projects/ProjectBySlug/{slug}", Name = "ProjectBySlugLegacy")]
    public IActionResult RedirectProjectBySlug(string slug)
        => RedirectToRoutePermanent("ProjectBySlug", new { slug });

    [HttpGet("woonprojecten/{slug}", Name = "ProjectBySlug")]
    public IActionResult ProjectBySlug(string slug)
    {
        var data = LoadBySlug(slug, "ProjectBySlug", out var early);
        if (early != null) return early;

        if (data.ProjectType == ProjectType.Commerciëel) return RedirectToRoutePermanent("CommercieelBySlug", new { slug });
        if (IsInschrijvingActief(data.Id)) return RedirectToRoute("ProjectInschrijvingBySlug", new { slug });
        return RenderProjectPage(data);
    }

    [HttpGet("commerciele-projecten/{slug}", Name = "CommercieelBySlug")]
    public IActionResult CommercieelBySlug(string slug)
    {
        var data = LoadBySlug(slug, "CommercieelBySlug", out var early);
        if (early != null) return early;

        if (data.ProjectType == ProjectType.Woonproject) return RedirectToRoutePermanent("ProjectBySlug", new { slug });
        if (IsInschrijvingActief(data.Id)) return RedirectToRoute("ProjectInschrijvingBySlug", new { slug });
        return RenderProjectPage(data);
    }

    // Gedeeld: project zoeken, oude slug doorsturen, opgeleverd -> realisatie.
    private ProjectBO? LoadBySlug(string slug, string routeName, out IActionResult? early)
    {
        early = null;
        var response = _projects.GetProjectBySlug(slug);
        var data = response.Success ? response.Values.FirstOrDefault() : null;
        if (data == null || data.Id == 0)
        {
            var huidige = _slugHistory.CurrentSlugFor(slug);
            early = huidige != null && !string.Equals(huidige, slug, StringComparison.OrdinalIgnoreCase)
                ? RedirectToRoutePermanent(routeName, new { slug = huidige })
                : NotFound();
            return null;
        }
        // Eenmaal opgeleverd hoort een project bij de realisaties.
        if (data.Status != null && data.Status.Id == (int)ProjectStatusType.Opgeleverd)
        {
            early = RedirectToRoutePermanent("ReferenceBySlug", new { slug });
            return null;
        }
        return data;
    }

    private const int SalesDisplayStatusInschrijving = 4;

    private static bool IsInschrijvingActief(ProjectSalesSettingsBO? s) =>
        s != null && s.SalesDisplayStatus.HasValue && s.SalesDisplayStatus.Value == SalesDisplayStatusInschrijving &&
        !string.IsNullOrWhiteSpace(s.InschrijvingTitle) && !string.IsNullOrWhiteSpace(s.InschrijvingText);

    private bool IsInschrijvingActief(int projectId)
    {
        var resp = _projects.GetSalesSettings(projectId);
        return resp.Success && IsInschrijvingActief(resp.Value);
    }

    private IActionResult RenderProjectPage(ProjectBO data)
    {
        data.Pictures = data.Pictures.Where(m => m.Type != PictureType.Nieuws).OrderByDescending(m => m.DateTimeUploaded).ToList();

        var units = new List<UnitWithDetailsBO>();
        var unitsResponse = _units.GetUnitsWithDetailsByProjectId(data.Id);
        if (unitsResponse.Success) units = unitsResponse.Values;

        var settings = _projects.GetSalesSettings(data.Id).Value;
        if (settings == null) settings = new ProjectSalesSettingsBO { SaleVisible = false };

        var imageBase = _config["ImageWebURL"];
        var canonicalBase = data.ProjectType == ProjectType.Commerciëel ? "commerciele-projecten" : "woonprojecten";
        var canonical = "https://www.groupln.be/" + canonicalBase + "/" + (data.Slug ?? "").ToLowerInvariant();

        // SEO
        var seo = _web.LoadSeo(data.Id);
        var imgUrl = data.DefaultPicture != null && !string.IsNullOrWhiteSpace(data.DefaultPicture.Name)
            ? imageBase + "pictures/" + data.DefaultPicture.Name : imageBase + "pictures/placeholder.jpg";
        var seoTitle = !string.IsNullOrWhiteSpace(seo.Title) ? seo.Title : Extensions.BuildProjectSeoTitle(data.Name, data.Postalcode?.Gemeente);
        var seoDesc = !string.IsNullOrWhiteSpace(seo.Description) ? seo.Description
            : Extensions.BuildProjectSeoDescription(data.Name, data.Postalcode?.Gemeente, data.Street, data.CommercialTextNL);
        ViewData["Title"] = seoTitle;
        ViewData["MetaDescription"] = seoDesc;
        ViewData["canonical"] = canonical;
        ViewData["ogtitle"] = seoTitle;
        ViewData["ogtype"] = "website";
        ViewData["ogdescription"] = seoDesc;
        ViewData["ogimage"] = imgUrl;
        ViewData["ogurl"] = canonical;
        ViewData["twittercard"] = "summary_large_image";
        ViewData["twittertitle"] = seoTitle;
        ViewData["twitterdescription"] = seoDesc;
        ViewData["twitterimage"] = imgUrl;

        ViewBag.ReCaptchaSiteKey = _config["ReCaptchaV3SiteKey"];

        var web = _web.Load(data.Id);
        var picInfo = _pics.Load(data.Id);

        var docsResponse = _projects.GetProjectDocs(data.Id, ProjectDocType.Sales);
        var docs = docsResponse.Values ?? new List<ProjectDocBO>();
        var model = ProjectPageV4Provider.FromProject(data, units, settings, imageBase, canonical, web, picInfo, docs);
        model.Promo = _promos.VisibleFor(data.Id);

        var brochure = docs.FirstOrDefault(d => d.IsBrochure);
        model.BrochureDocId = brochure != null && settings.SaleVisible == true ? brochure.Docid : 0;
        if (model.BrochureDocId == 0) model.Story.ShowBrochureCta = false;

        // Deelbeeld = eerste galerijfoto, bij voorkeur 1200-1600 px breed
        var shareMedia = model.Media.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.ImageUrl));
        if (shareMedia != null)
        {
            var shareUrl = shareMedia.ImageUrl;
            if (shareMedia.Pic != null)
            {
                var widths = shareMedia.Pic.AvailableWidths();
                var pick = widths.Where(w => w >= 1200).OrderBy(w => w).FirstOrDefault();
                if (pick == 0 && widths.Count > 0) pick = widths.Max();
                if (pick > 0) shareUrl = shareMedia.Pic.VariantUrl(pick);
            }
            ViewData["ogimage"] = shareUrl;
            ViewData["twitterimage"] = shareUrl;
        }
        return View("Detail", model);
    }

    // Tijdelijke testroute van het v4-ontwerp: permanent doorsturen naar de definitieve projectpagina.
    [HttpGet("projectpagina-v4/{slug?}", Name = "ProjectV4")]
    public IActionResult ProjectV4(string? slug = null)
    {
        if (string.IsNullOrWhiteSpace(slug)) return RedirectPermanent("/woonprojecten");
        return RedirectToRoutePermanent("ProjectBySlug", new { slug });
    }
}
