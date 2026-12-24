using Microsoft.AspNetCore.Mvc;

namespace WWWBCO.Controllers;

public class LegalController : Controller
{
    [HttpGet("privacybeleid", Name = "Privacy")]
    public IActionResult Privacy() => View();

    [HttpGet("cookiebeleid", Name = "Cookies")]
    public IActionResult Cookies() => View();
}
