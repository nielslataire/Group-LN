using Microsoft.AspNetCore.Mvc;

namespace WWWCOPRO.Controllers;

public class AboutUsController : Controller
{
    // /over-ons (oude site: attribuut "AboutUs" vertaald naar "over-ons")
    [Route("over-ons", Name = "OverOnsHub")]
    public IActionResult Index()
    {
        ViewData["HeroHeader"] = true;
        ViewData["StickyStartAt"] = 20;
        ViewData["Title"] = "Over Group LN | Projectontwikkelaar in Gent en Oost-Vlaanderen";
        ViewData["MetaDescription"] = "Group LN ontwikkelt en begeleidt residentiële en commerciële bouwprojecten in Gent en Oost-Vlaanderen, van eerste ontwerp tot definitieve oplevering.";
        ViewData["canonical"] = "https://www.groupln.be/over-ons";
        return View();
    }

    // Oude preview-URL, permanent doorsturen naar /over-ons
    [Route("over-ons-nieuw")]
    public IActionResult OverOnsNieuw() => RedirectToActionPermanent("Index");

    [Route("projectbegeleiding", Name = "Projectbegeleiding")]
    public IActionResult Projectmanagement()
    {
        ViewData["HeroHeader"] = true;
        ViewData["StickyStartAt"] = 20;
        ViewData["Title"] = "Projectbegeleiding | Group LN";
        ViewData["MetaDescription"] = "Group LN begeleidt uw bouwproject van ontwerp tot definitieve oplevering: aanbesteding, werfopvolging, budgetbewaking, klantenopvolging en nazorg.";
        ViewData["canonical"] = "https://www.groupln.be/projectbegeleiding";
        return View();
    }

    // /grond-of-pand-aanbieden: formulier met reCAPTCHA, komt in stap 5 (met ContactController)
}
