using Microsoft.AspNetCore.Mvc;

namespace WWWBCO.Controllers;

public class FoutController : Controller
{
    [Route("fout/{code:int}")]
    public IActionResult Index(int code)
    {
        Response.StatusCode = code is >= 400 and < 600 ? code : 500;
        ViewData["Meta"] = new PageMeta { Title = code == 404 ? "Pagina niet gevonden | BCO Bouw en Constructie" : "Er ging iets mis | BCO Bouw en Constructie", Robots = "noindex, follow" };
        return View(code == 404 ? "NietGevonden" : "Fout");
    }
}
