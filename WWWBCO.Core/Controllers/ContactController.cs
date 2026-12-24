using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using BOCore;
using FacadeCore;
using Microsoft.AspNetCore.Mvc;
using WWWBCO.Infrastructure;
using WWWBCO.Services;

namespace WWWBCO.Controllers;

public class ContactController : Controller
{
    private const string Actie = "contact";
    private const double MinimumScore = 0.5;
    private const string Van = "info@bouwenconstructie.be";
    private const string Intern = "niels.lataire@groupln.be";

    // Een promotionele link in een vrij tekstveld is bijna altijd spam
    private static readonly Regex SpamUrl = new(@"https?://|www\.|\b[a-z0-9-]+\.(com|net|org|be|nl|shop|info|xyz|biz|club|online|top|site)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex Mailadres = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;
    private readonly IProjectService _projects;
    private readonly SmtpMailService _smtp;
    private readonly ReCaptchaValidator _captcha;

    public ContactController(IConfiguration config, IWebHostEnvironment env, IProjectService projects, SmtpMailService smtp, ReCaptchaValidator captcha)
    {
        _config = config; _env = env; _projects = projects; _smtp = smtp; _captcha = captcha;
    }

    [HttpGet("contact", Name = "Contact")]
    public IActionResult Index()
    {
        ViewData["SiteKey"] = _config["ReCaptchaV3SiteKey"];
        ViewData["Actie"] = Actie;
        return View();
    }

    /// <summary>Verwerking van het formulier. bco.js verwacht status 200 bij succes, alles anders toont de foutmelding.</summary>
    [HttpPost("contact/verzenden")]
    public async Task<IActionResult> Verzenden([FromForm] string? naam, [FromForm] string? mail, [FromForm] string? tel, [FromForm] string? vraag,
        [FromForm] string? website, [FromForm] string? captcha)
    {
        // Honeypot: een bot vult het verborgen veld in. We doen alsof het gelukt is.
        if (!string.IsNullOrWhiteSpace(website)) return Ok();

        naam = (naam ?? "").Trim(); mail = (mail ?? "").Trim(); tel = (tel ?? "").Trim(); vraag = (vraag ?? "").Trim();
        if (naam.Length is 0 or > 100 || mail.Length > 150 || !Mailadres.IsMatch(mail) || vraag.Length is 0 or > 4000 || tel.Length > 40)
            return BadRequest();
        if (SpamUrl.IsMatch(vraag) || SpamUrl.IsMatch(naam)) { ErrorLog.Line(_env, "CONTACT: spamfilter geblokkeerd"); return Ok(); }

        // reCAPTCHA enkel afdwingen als er een sitesleutel is ingesteld (eigen sleutels voor bouwenconstructie.be)
        if (!string.IsNullOrWhiteSpace(_config["ReCaptchaV3SiteKey"]))
        {
            var r = await _captcha.ValidateV3Async(captcha, Actie, MinimumScore);
            if (!r.Success) { ErrorLog.Line(_env, "CONTACT: reCAPTCHA geweigerd: " + string.Join(", ", r.ErrorCodes)); return BadRequest(); }
        }

        // Lokaal delen we de database met productie: nooit echt mailen of opslaan vanuit Development
        if (_env.IsDevelopment()) { ErrorLog.Line(_env, "CONTACT (Development): niets verstuurd, niets opgeslagen"); return Ok(); }

        var klantMail = "Mislukt"; var interneStatus = "Mislukt"; var verzonden = false;
        try
        {
            using var msg = new MailMessage { From = new MailAddress(Van, "BCO Bouw en Constructie"), Subject = "BCO - uw contactvraag", Body = BevestigingsMail(naam, tel, vraag), IsBodyHtml = true };
            msg.To.Add(mail);
            _smtp.SendWithRetry(msg);
            klantMail = "Verzonden"; verzonden = true;
        }
        catch (Exception ex) { ErrorLog.Line(_env, "CONTACT: MAIL AAN KLANT MISLUKT", ex); }
        try
        {
            using var msg = new MailMessage { From = new MailAddress(Van, "Website BCO"), Subject = "Website BCO: contactvraag van " + naam, Body = InterneMail(naam, mail, tel, vraag), IsBodyHtml = true };
            msg.To.Add(Intern);
            msg.ReplyToList.Add(new MailAddress(mail, naam));
            _smtp.SendWithRetry(msg);
            interneStatus = "Verzonden";
        }
        catch (Exception ex) { ErrorLog.Line(_env, "CONTACT: INTERNE MAIL MISLUKT", ex); }

        try
        {
            var response = _projects.InsertProjectContactRequest(new ContactRequestBO
            {
                Fullname = naam, Email = mail, Phone = tel, Subject = "Contactvraag", Question = vraag, RequestType = "Contact",
                Origin = "/contact", SourceSite = "BCO", ExternalMailStatus = klantMail, InternalMailStatus = interneStatus, CreatedAt = DateTime.UtcNow
            });
            if (response != null && response.HasErrors) ErrorLog.Line(_env, "CONTACTREQUEST SAVE FAILED: " + string.Join(" | ", response.Messages.Select(m => m.Message)));
        }
        catch (Exception ex) { ErrorLog.Line(_env, "CONTACTREQUEST SAVE FAILED", ex); }

        // Is de interne melding aangekomen, dan is de vraag binnen, ook als de bevestiging aan de klant mislukte
        return verzonden || interneStatus == "Verzonden" ? Ok() : StatusCode(500);
    }

    private static string E(string s) => WebUtility.HtmlEncode(s).Replace("\n", "<br>");

    private static string Kader(string kop, string inhoud) =>
        "<!DOCTYPE html><html><body style=\"margin:0;padding:24px;background:#f0f1f4;font-family:Arial,Helvetica,sans-serif;color:#222\">" +
        "<table width=\"640\" align=\"center\" cellpadding=\"0\" cellspacing=\"0\" style=\"background:#fff;border-radius:6px\"><tr><td style=\"background:#00532D;color:#fff;padding:22px;font-size:22px;font-weight:700\">" + kop + "</td></tr>" +
        "<tr><td style=\"padding:22px;font-size:14px;line-height:22px\">" + inhoud + "</td></tr>" +
        "<tr><td style=\"padding:14px 22px;border-top:1px solid #e6e6e6;color:#777;font-size:12px\">BCO Bouw en Constructie, Klaverdries 53, 9031 Drongen, 09 216 49 50</td></tr></table></body></html>";

    private static string BevestigingsMail(string naam, string tel, string vraag) => Kader("Bedankt voor uw bericht",
        "<p>Beste " + E(naam) + ",</p><p>Wij hebben uw vraag ontvangen en nemen zo snel mogelijk contact met u op.</p>" +
        "<p style=\"margin-bottom:4px\"><strong>Uw vraag</strong></p><p style=\"margin-top:0\">" + E(vraag) + "</p>" +
        (string.IsNullOrWhiteSpace(tel) ? "" : "<p>Telefoon: " + E(tel) + "</p>") + "<p>Met vriendelijke groeten,<br>BCO Bouw en Constructie</p>");

    private static string InterneMail(string naam, string mail, string tel, string vraag) => Kader("Nieuwe contactvraag",
        "<table cellpadding=\"6\" cellspacing=\"0\"><tr><td style=\"color:#777\">Naam</td><td>" + E(naam) + "</td></tr><tr><td style=\"color:#777\">E-mail</td><td>" + E(mail) + "</td></tr>" +
        "<tr><td style=\"color:#777\">Telefoon</td><td>" + E(tel) + "</td></tr><tr><td style=\"color:#777;vertical-align:top\">Vraag</td><td>" + E(vraag) + "</td></tr></table>");
}
