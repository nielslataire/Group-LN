using Microsoft.AspNetCore.Mvc;
using WWWCOPRO.Models.Team;

namespace WWWCOPRO.Controllers;

public class TeamController : Controller
{
    private const string VideoMap = "Content/video/team/";
    private readonly IWebHostEnvironment _env;

    public TeamController(IWebHostEnvironment env) => _env = env;

    // /team (Team Index had in de oude site "Team" en de vertaling "team")
    [Route("team")]
    public IActionResult Index()
    {
        ViewData["HeroHeader"] = true;
        ViewData["StickyStartAt"] = 60;
        return View(TeamLijst.Groepen.Select(g => g with { Leden = g.Leden.Select(MetMedia).ToList() }).ToList());
    }

    // Oude URL (/ons-team) permanent doorsturen naar /team
    [Route("ons-team", Name = "TeamLegacy")]
    public IActionResult IndexLegacy() => RedirectPermanent("/team");

    // Video en still zijn optioneel: een bestand in Content/video/team zetten volstaat om ze te tonen.
    private TeamLid MetMedia(TeamLid lid)
    {
        var video = VideoMap + lid.Sleutel + ".mp4";
        var still = VideoMap + lid.Sleutel + ".jpg";
        return lid with
        {
            VideoUrl = Bestaat(video) ? "~/" + video : null,
            StillUrl = Bestaat(still) ? "~/" + still : lid.Foto
        };
    }

    // Gepubliceerd staat Content in wwwroot; lokaal nog in het oude project (zie Program.cs).
    private bool Bestaat(string pad) =>
        System.IO.File.Exists(Path.Combine(_env.WebRootPath, pad)) ||
        System.IO.File.Exists(Path.Combine(_env.ContentRootPath, "..", "WWWCOPRO", pad));
}
