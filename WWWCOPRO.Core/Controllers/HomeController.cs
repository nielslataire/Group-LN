using Microsoft.AspNetCore.Mvc;
using WWWCOPRO.Services;

namespace WWWCOPRO.Controllers;

public class HomeController : Controller
{
    private readonly HomeHeroService _hero;

    public HomeController(HomeHeroService hero) => _hero = hero;

    [Route("Home/Index", Name = "HomeIndex")]
    [Route("Home", Name = "Home")]
    [Route("welkom")]
    [Route("~/", Name = "defaultroute")]
    public IActionResult Index()
    {
        // /welkom (en /Home, /Home/Index) zijn alternatieve routes naar dezelfde homepage: permanent doorsturen naar de
        // echte root, zodat er maar één indexeerbare URL voor de homepage bestaat.
        if (Request.Path.Value != "/")
        {
            return RedirectPermanent("/");
        }

        ViewData["HeroSearchOptions"] = _hero.BuildHeroSearchOptions();
        ViewData["HomeHeroFeatured"] = _hero.GetHomeHeroFeatured();
        return View();
    }
}
