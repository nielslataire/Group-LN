using System.Net.Mail;
using System.Text.RegularExpressions;
using BOCore;
using FacadeCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WWWCOPRO.Infrastructure;
using WWWCOPRO.Services;

namespace WWWCOPRO.Controllers;

public class ContactController : Controller
{
    private const string ReCaptchaActionName = "contact";
    private const double ReCaptchaMinimumScore = 0.5;

    // Herkent URL's/domeinnamen in vrije-tekstvelden — de meeste spam-bots proberen een promotionele link te slijten.
    private static readonly Regex SpamUrlPattern = new(
        @"https?://|www\.|\b[a-z0-9-]+\.(com|net|org|be|nl|shop|info|xyz|biz|club|online|top|site)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly string[] OnderwerpOpties =
    {
        "Algemene vraag", "Vraag over een project", "Projectbegeleiding", "Prijsofferte aanvragen",
        "Grond of pand aanbieden", "Klacht of opmerking", "Andere"
    };

    // Onderwerp van het formulier onderaan "Grond of pand aanbieden": vast, de bezoeker kiest het niet.
    private const string GrondOnderwerp = "Websiteaanvraag: aanbieden van een grond of gebouw";

    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;
    private readonly IProjectService _projects;
    private readonly SmtpMailService _smtp;
    private readonly ReCaptchaValidator _captcha;
    private readonly ViewRenderer _views;

    public ContactController(IConfiguration config, IWebHostEnvironment env, IProjectService projects, SmtpMailService smtp,
        ReCaptchaValidator captcha, ViewRenderer views)
    {
        _config = config;
        _env = env;
        _projects = projects;
        _smtp = smtp;
        _captcha = captcha;
        _views = views;
    }

    private static List<SelectListItem> OnderwerpOptiesVoor(string? selected) =>
        OnderwerpOpties.Select(o => new SelectListItem
        {
            Text = o, Value = o,
            Selected = !string.IsNullOrEmpty(selected) && string.Equals(o, selected, StringComparison.OrdinalIgnoreCase)
        }).ToList();

    private static string? CanoniekOnderwerp(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        return OnderwerpOpties.FirstOrDefault(o => string.Equals(o, raw.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private void ApplyRecaptchaSettings()
    {
        ViewBag.ReCaptchaSiteKey = _config["ReCaptchaV3SiteKey"];
        ViewBag.ReCaptchaAction = ReCaptchaActionName;
    }

    // GET: /contacteer-ons  (optioneel ?onderwerp= om het onderwerp voor te selecteren)
    [HttpGet("contacteer-ons", Name = "Contact")]
    public IActionResult Index(string? onderwerp)
    {
        var model = new MailModel { Title = CanoniekOnderwerp(onderwerp) };
        ApplyRecaptchaSettings();
        ViewBag.OnderwerpOpties = OnderwerpOptiesVoor(model.Title);
        return View(model);
    }

    [HttpPost("contacteer-ons")]
    public IActionResult IndexPost(MailModel model)
    {
        ApplyRecaptchaSettings();
        ViewBag.OnderwerpOpties = OnderwerpOptiesVoor(model.Title);
        return View("Index", model);
    }

    [HttpPost("verzenden")]
    public async Task<IActionResult> Send(MailModel model)
    {
        ApplyRecaptchaSettings();
        ViewBag.OnderwerpOpties = OnderwerpOptiesVoor(model.Title);

        if (!model.PrivacyAkkoord) ModelState.AddModelError("PrivacyAkkoord", "Gelieve akkoord te gaan met het privacybeleid.");
        if (!ModelState.IsValid) return View("Index", model);

        if (!await VerwerkAanvraag(model, "Contact", "ContactController.Send"))
        {
            AddMessage("error", "Uw bericht kon niet worden verstuurd. Probeer het opnieuw.", "Fout!");
            return View("Index", model);
        }

        ViewBag.SubmitSuccess = true;
        ViewBag.SubmittedNaam = model.Voornaam;
        ViewBag.SubmittedEmail = model.EmailTo;
        ModelState.Clear();
        return View("Index", new MailModel());
    }

    // POST: /contact/grondaanbieden - formulier onderaan /grond-of-pand-aanbieden (zelfde velden als Contact, zonder onderwerp).
    [HttpPost("contact/grondaanbieden")]
    public async Task<IActionResult> GrondAanbieden(MailModel model)
    {
        model.Title = GrondOnderwerp;
        ModelState.Remove("Title");

        if (!model.PrivacyAkkoord) ModelState.AddModelError("PrivacyAkkoord", "Gelieve akkoord te gaan met het privacybeleid.");

        if (!ModelState.IsValid)
        {
            ToonGrondPagina(model, null);
            return View("~/Views/AboutUs/Grondverwerving.cshtml", model);
        }

        if (!await VerwerkAanvraag(model, "Grond of pand aanbieden", "ContactController.GrondAanbieden"))
        {
            ToonGrondPagina(model, "Uw bericht kon niet worden verstuurd. Probeer het opnieuw of mail naar info@groupln.be.");
            return View("~/Views/AboutUs/Grondverwerving.cshtml", model);
        }

        // Post-redirect-get: een refresh verstuurt het formulier niet nog eens
        TempData["GrondSuccessNaam"] = model.Voornaam;
        TempData["GrondSuccessEmail"] = model.EmailTo;
        return Redirect("/grond-of-pand-aanbieden#grond-formulier");
    }

    private void ToonGrondPagina(MailModel model, string? fout)
    {
        AboutUsController.ApplyGrondViewData(ViewData);
        ViewBag.ReCaptchaSiteKey = _config["ReCaptchaV3SiteKey"];
        ViewBag.ReCaptchaAction = ReCaptchaActionName;
        ViewData["GrondForm"] = model;
        ViewData["GrondFout"] = fout;
    }

    // Gedeelde verwerking: spamcontrole, mail naar de bezoeker en intern, opslag.
    // True = klaar (ook bij geweerde spam, bewust zonder foutmelding); False = de bevestigingsmail kon niet verstuurd worden.
    private async Task<bool> VerwerkAanvraag(MailModel model, string requestType, string originFallback)
    {
        var form = Request.Form;
        var isHoneypotTriggered = !string.IsNullOrEmpty(form["website_url"]);
        var captchaResult = await _captcha.ValidateV3Async(form["g-recaptcha-response"], ReCaptchaActionName, ReCaptchaMinimumScore);
        var bevatVerdachteLink = SpamUrlPattern.IsMatch(model.Voornaam + " " + model.Achternaam + " " + model.Title + " " + model.Message);

        if (isHoneypotTriggered || !captchaResult.Success || bevatVerdachteLink)
        {
            ErrorLog.Line(_env, "CONTACT: SPAM GEWEERD | honeypot=" + isHoneypotTriggered + " | captcha=" + captchaResult.Success +
                " (" + string.Join(",", captchaResult.ErrorCodes) + ") | verdachteLink=" + bevatVerdachteLink + " | email=" + model.EmailTo);
            // Bewust geen foutmelding: een generiek succesbericht ontmoedigt bots niet om te blijven proberen
            return true;
        }

        var externalMailStatus = "Niet verzonden";
        var internalMailStatus = "Niet verzonden";
        var externalMailSent = false;

        try
        {
            var html = await _views.RenderAsync(HttpContext, "~/Views/Emails/ContactMail.cshtml", null, new Dictionary<string, object?>
            {
                ["To"] = model.EmailTo, ["ContactName"] = model.FullName, ["Title"] = model.Title, ["Message"] = model.Message
            });
            using var msg = new MailMessage { From = new MailAddress("info@groupln.be"), Subject = "Group LN - uw contactvraag", Body = html, IsBodyHtml = true };
            msg.To.Add(model.EmailTo);
            _smtp.SendWithRetry(msg);
            externalMailStatus = "Verzonden";
            externalMailSent = true;
        }
        catch (Exception ex)
        {
            ErrorLog.Line(_env, "CONTACT: MAIL TO CUSTOMER FAILED", ex);
            externalMailStatus = "Mislukt";
        }

        try
        {
            var html = await _views.RenderAsync(HttpContext, "~/Views/Emails/InternalMail.cshtml", null, new Dictionary<string, object?>
            {
                ["To"] = model.EmailTo, ["ContactName"] = model.FullName, ["Title"] = model.Title, ["Message"] = model.Message, ["Phone"] = model.Phone
            });
            using var msg = new MailMessage { From = new MailAddress("info@groupln.be"), Subject = "Website Group LN : " + model.Title, Body = html, IsBodyHtml = true };
            msg.To.Add("niels.lataire@groupln.be");
            _smtp.SendWithRetry(msg);
            internalMailStatus = "Verzonden";
        }
        catch (Exception ex)
        {
            ErrorLog.Line(_env, "CONTACT: INTERNAL MAIL FAILED", ex);
            internalMailStatus = "Mislukt";
        }

        SaveContactRequest(new ContactRequestBO
        {
            Fullname = model.FullName,
            Email = model.EmailTo,
            Phone = model.Phone,
            Subject = model.Title,
            Question = model.Message,
            RequestType = requestType,
            Origin = ResolveOrigin(originFallback),
            SourceSite = "Group LN",
            ExternalMailStatus = externalMailStatus,
            InternalMailStatus = internalMailStatus
        });

        return externalMailSent;
    }

    private void AddMessage(string type, string message, string title)
    {
        TempData["Message"] = message;
        TempData["MessageType"] = type;
        TempData["MessageTitle"] = title;
    }

    private string ResolveOrigin(string fallback)
    {
        var referer = Request.Headers.Referer.ToString();
        return string.IsNullOrWhiteSpace(referer) ? fallback : referer;
    }

    private void SaveContactRequest(ContactRequestBO request)
    {
        try
        {
            if (request.CreatedAt == DateTime.MinValue) request.CreatedAt = DateTime.UtcNow;
            if (request.Origin != null && request.Origin.Length > 150) request.Origin = request.Origin.Substring(0, 150);
            var response = _projects.InsertProjectContactRequest(request);
            if (response != null && response.HasErrors)
                ErrorLog.Line(_env, "CONTACTREQUEST SAVE FAILED: " + string.Join(" | ", response.Messages.Select(m => m.Message)));
        }
        catch (Exception ex)
        {
            ErrorLog.Line(_env, "CONTACTREQUEST SAVE FAILED", ex);
        }
    }
}
