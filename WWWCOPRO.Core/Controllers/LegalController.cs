using Microsoft.AspNetCore.Mvc;

namespace WWWCOPRO.Controllers;

public class LegalController : Controller
{
    [Route("privacybeleid", Name = "Privacybeleid")]
    public IActionResult Privacybeleid()
    {
        ViewData["Title"] = "Privacybeleid | Group LN";
        ViewData["MetaDescription"] = "Hoe Group LN BV omgaat met je persoonsgegevens: welke gegevens we verwerken, waarom, hoe lang en welke rechten je hebt.";
        ViewData["canonical"] = "https://www.groupln.be/privacybeleid";
        return View();
    }

    [Route("cookiebeleid", Name = "Cookiebeleid")]
    public IActionResult Cookiebeleid()
    {
        ViewData["Title"] = "Cookiebeleid | Group LN";
        ViewData["MetaDescription"] = "Welke cookies de website van Group LN gebruikt, waarvoor ze dienen en hoe je je voorkeuren beheert.";
        ViewData["canonical"] = "https://www.groupln.be/cookiebeleid";
        return View();
    }

    [Route("algemene-voorwaarden", Name = "AlgemeneVoorwaarden")]
    public IActionResult AlgemeneVoorwaarden()
    {
        ViewData["Title"] = "Algemene voorwaarden | Group LN";
        ViewData["MetaDescription"] = "De voorwaarden voor het gebruik van de website van Group LN BV.";
        ViewData["canonical"] = "https://www.groupln.be/algemene-voorwaarden";
        return View();
    }
}
