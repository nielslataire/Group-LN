using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WWWCOPRO.Infrastructure;

namespace WWWCOPRO.Controllers;

public class ErrorController : Controller
{
    [Route("error/404", Name = "Error404")]
    public IActionResult NotFound404()
    {
        Response.StatusCode = 404;
        ViewData["Title"] = "Pagina niet gevonden | Group LN";
        return View("NotFound");
    }

    [Route("error/500", Name = "Error500")]
    public IActionResult ServerError500()
    {
        var feature = HttpContext.Features.Get<IExceptionHandlerFeature>();
        if (feature?.Error != null)
        {
            ErrorLog.Write(HttpContext.RequestServices, feature.Path, feature.Error);
        }
        Response.StatusCode = 500;
        ViewData["Title"] = "Er ging iets mis | Group LN";
        return View("ServerError");
    }
}
