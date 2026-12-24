using Microsoft.AspNetCore.Mvc;

namespace WWWBCO.Controllers;

public class OverBcoController : Controller
{
    [HttpGet("over-bco", Name = "OverBco")]
    public IActionResult Index() => View();
}
