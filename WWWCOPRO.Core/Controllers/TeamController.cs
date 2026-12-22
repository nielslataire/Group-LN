using Microsoft.AspNetCore.Mvc;

namespace WWWCOPRO.Controllers;

public class TeamController : Controller
{
    // /team (Team Index had in de oude site "Team" en de vertaling "team")
    [Route("team")]
    public IActionResult Index() => View();

    // Oude URL (/ons-team) permanent doorsturen naar /team
    [Route("ons-team", Name = "TeamLegacy")]
    public IActionResult IndexLegacy() => RedirectPermanent("/team");
}
