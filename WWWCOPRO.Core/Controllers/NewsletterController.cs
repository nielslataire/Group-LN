using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;
using WWWCOPRO.Services;

namespace WWWCOPRO.Controllers;

public class NewsletterController : Controller
{
    private readonly ViewRenderer _views;
    private readonly SmtpMailService _smtp;

    public NewsletterController(ViewRenderer views, SmtpMailService smtp)
    {
        _views = views;
        _smtp = smtp;
    }

    // POST: /Newsletter (zoals de oude site: meldt de inschrijving intern; het formulier zelf staat nergens meer op de site)
    [HttpPost("Newsletter")]
    public async Task<IActionResult> Index(string? EmailTo)
    {
        try
        {
            var html = await _views.RenderAsync(HttpContext, "~/Views/Emails/InternalMail.cshtml", null, new Dictionary<string, object?>
            {
                ["To"] = EmailTo, ["ContactName"] = "", ["Title"] = "Nieuwsbrief", ["Message"] = "Nieuwsbrief"
            });
            using var msg = new MailMessage { From = new MailAddress("info@groupln.be"), Subject = "Website Group LN : Nieuwsbrief", Body = html, IsBodyHtml = true };
            msg.To.Add("niels.lataire@groupln.be");
            _smtp.SendWithRetry(msg);
        }
        catch { }
        return Json(new { success = true });
    }
}
