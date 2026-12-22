using System.Net.Mail;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using WWWCOPRO.Models.Vacatures;
using WWWCOPRO.Services;

namespace WWWCOPRO.Controllers;

public class VacaturesController : Controller
{
    private const string ReCaptchaActionName = "sollicitatie";
    private const double ReCaptchaMinimumScore = 0.5;
    private const int MaxCvBytes = 5 * 1024 * 1024;
    private static readonly string[] ToegestaneExtensies = { ".pdf", ".doc", ".docx" };

    private static readonly Regex SpamUrlPattern = new(
        @"https?://|www\.|\b[a-z0-9-]+\.(com|net|org|be|nl|shop|info|xyz|biz|club|online|top|site)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;
    private readonly SmtpMailService _smtp;
    private readonly ReCaptchaValidator _captcha;
    private readonly ViewRenderer _views;
    private readonly string _connectionString;

    public VacaturesController(IConfiguration config, IWebHostEnvironment env, SmtpMailService smtp, ReCaptchaValidator captcha, ViewRenderer views)
    {
        _config = config;
        _env = env;
        _smtp = smtp;
        _captcha = captcha;
        _views = views;
        _connectionString = config.GetConnectionString("testdbSql") ?? throw new InvalidOperationException("ConnectionStrings:testdbSql ontbreekt.");
    }

    // GET: /vacatures
    [HttpGet("vacatures", Name = "Vacatures")]
    public IActionResult Index()
    {
        ViewData["HeroHeader"] = true;
        ViewData["Title"] = "Vacatures | Group LN";
        ViewData["MetaDescription"] = "Werken bij Group LN? Bekijk onze openstaande vacatures in projectontwikkeling, verkoop en marketing in Gent.";
        ViewData["canonical"] = "https://www.groupln.be/vacatures";
        ViewData["twittercard"] = "summary_large_image";
        ViewData["twittertitle"] = ViewData["Title"];
        ViewData["twitterdescription"] = ViewData["MetaDescription"];
        ViewData["twitterimage"] = "https://www.groupln.be/Content/img/logoimg.jpg";
        return View(GetGepubliceerdeVacatures());
    }

    // GET: /vacatures/{slug}  (ook preview via ?prev=token)
    [HttpGet("vacatures/{slug}", Name = "VacatureDetail")]
    public IActionResult Detail(string slug, string? prev)
    {
        var verwachtToken = _config["PreviewToken"];
        var isPreview = !string.IsNullOrEmpty(verwachtToken) && !string.IsNullOrEmpty(prev) && prev == verwachtToken;

        var vacature = GetVacatureBySlug(slug, isPreview);
        if (vacature == null) return NotFound();

        if (isPreview) ViewData["IsVoorvertoning"] = true;

        var canonicalSlug = (vacature.Slug ?? "").ToLowerInvariant();
        ViewData["Title"] = vacature.Titel + " | Group LN";
        ViewData["MetaDescription"] = !string.IsNullOrWhiteSpace(vacature.KorteBeschrijving) ? vacature.KorteBeschrijving : "Bekijk deze vacature bij Group LN.";
        ViewData["canonical"] = "https://www.groupln.be/vacatures/" + canonicalSlug;
        ViewData["twittercard"] = "summary_large_image";
        ViewData["twittertitle"] = ViewData["Title"];
        ViewData["twitterdescription"] = ViewData["MetaDescription"];
        ViewData["twitterimage"] = "https://www.groupln.be/Content/img/logoimg.jpg";
        ApplyRecaptchaSettings();
        return View(vacature);
    }

    // POST: /vacatures/{slug}/solliciteren
    [HttpPost("vacatures/{slug}/solliciteren")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Solliciteren(string slug, SollicitatieModel model, IFormFile? cvBestand)
    {
        var vacature = GetVacatureBySlug(slug, false);
        if (vacature == null) return NotFound();

        ApplyRecaptchaSettings();
        model.VacatureId = vacature.ID;
        model.VacatureSlug = vacature.Slug;
        model.VacatureTitel = vacature.Titel;

        if (!model.PrivacyAkkoord) ModelState.AddModelError("PrivacyAkkoord", "Gelieve akkoord te gaan met het privacybeleid.");

        if (cvBestand == null || cvBestand.Length == 0)
            ModelState.AddModelError("CvBestand", "Gelieve een cv toe te voegen.");
        else
        {
            var extensie = Path.GetExtension(cvBestand.FileName);
            if (string.IsNullOrWhiteSpace(extensie) || !ToegestaneExtensies.Contains(extensie.ToLowerInvariant()))
                ModelState.AddModelError("CvBestand", "Enkel PDF- of Word-bestanden zijn toegelaten.");
            else if (cvBestand.Length > MaxCvBytes)
                ModelState.AddModelError("CvBestand", "Het cv-bestand mag maximaal 5 MB groot zijn.");
        }

        if (!ModelState.IsValid)
        {
            var errors = new Dictionary<string, string>();
            foreach (var kv in ModelState)
                if (kv.Value.Errors.Count > 0) errors[kv.Key] = kv.Value.Errors[0].ErrorMessage;
            return Json(new { success = false, errors });
        }

        var form = Request.Form;
        var isHoneypotTriggered = !string.IsNullOrEmpty(form["website_url"]);
        var captchaResult = await _captcha.ValidateV3Async(form["g-recaptcha-response"], ReCaptchaActionName, ReCaptchaMinimumScore);
        var bevatVerdachteLink = SpamUrlPattern.IsMatch(model.Voornaam + " " + model.Achternaam + " " + model.Motivatie);

        if (isHoneypotTriggered || !captchaResult.Success || bevatVerdachteLink)
        {
            LogError("SOLLICITATIE: SPAM GEWEERD | honeypot=" + isHoneypotTriggered + " | captcha=" + captchaResult.Success +
                " (" + string.Join(",", captchaResult.ErrorCodes) + ") | verdachteLink=" + bevatVerdachteLink + " | email=" + model.Email);
            // Bewust geen foutmelding: een generiek succesbericht ontmoedigt bots niet om te blijven proberen
            return Json(new { success = true });
        }

        byte[] cvBytes;
        using (var ms = new MemoryStream())
        {
            await cvBestand!.CopyToAsync(ms);
            cvBytes = ms.ToArray();
        }
        var cvBestandsnaam = Path.GetFileName(cvBestand.FileName);
        var cvBestandType = string.IsNullOrWhiteSpace(cvBestand.ContentType) ? "application/octet-stream" : cvBestand.ContentType;

        var mailVerzonden = await VerstuurSollicitatieMail(model, cvBytes, cvBestandsnaam, cvBestandType);
        SlaSollicitatieOp(model, cvBytes, cvBestandsnaam, cvBestandType);

        if (!mailVerzonden)
            return Json(new { success = false, generalError = "Uw sollicitatie kon niet worden verstuurd. Probeer het later opnieuw of mail rechtstreeks naar info@groupln.be." });

        return Json(new { success = true });
    }

    // ── helpers ──

    private void ApplyRecaptchaSettings()
    {
        ViewBag.ReCaptchaSiteKey = _config["ReCaptchaV3SiteKey"];
        ViewBag.ReCaptchaAction = ReCaptchaActionName;
    }

    private async Task<bool> VerstuurSollicitatieMail(SollicitatieModel model, byte[] cvBytes, string cvBestandsnaam, string cvBestandType)
    {
        try
        {
            var html = await _views.RenderAsync(HttpContext, "~/Views/Emails/SollicitatieMail.cshtml", null, new Dictionary<string, object?>
            {
                ["VacatureTitel"] = model.VacatureTitel, ["FullName"] = model.FullName, ["Email"] = model.Email,
                ["Telefoon"] = model.Telefoon, ["Motivatie"] = model.Motivatie, ["CvBestandsnaam"] = cvBestandsnaam
            });
            using var msg = new MailMessage
            {
                From = new MailAddress("info@groupln.be", "Group LN - Website"),
                Subject = "Group LN - Nieuwe sollicitatie: " + model.VacatureTitel,
                Body = html,
                IsBodyHtml = true
            };
            msg.To.Add("info@groupln.be");
            using var ms = new MemoryStream(cvBytes);
            msg.Attachments.Add(new Attachment(ms, cvBestandsnaam, cvBestandType));
            _smtp.SendWithRetry(msg);
            return true;
        }
        catch (Exception ex)
        {
            LogError("SOLLICITATIE: MAIL FAILED", ex);
            return false;
        }
    }

    private void SlaSollicitatieOp(SollicitatieModel model, byte[] cvBytes, string cvBestandsnaam, string cvBestandType)
    {
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                @"INSERT INTO VacatureSollicitatie
                    (VacatureId, VacatureTitelSnapshot, Voornaam, Achternaam, Email, Telefoon, Motivatie, CvBestandsnaam, CvBestandType, CvBestand)
                  VALUES
                    (@VacatureId, @VacatureTitelSnapshot, @Voornaam, @Achternaam, @Email, @Telefoon, @Motivatie, @CvBestandsnaam, @CvBestandType, @CvBestand)", conn);
            cmd.Parameters.AddWithValue("@VacatureId", model.VacatureId);
            cmd.Parameters.AddWithValue("@VacatureTitelSnapshot", model.VacatureTitel);
            cmd.Parameters.AddWithValue("@Voornaam", model.Voornaam);
            cmd.Parameters.AddWithValue("@Achternaam", model.Achternaam);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Telefoon", model.Telefoon);
            cmd.Parameters.AddWithValue("@Motivatie", (object?)model.Motivatie ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CvBestandsnaam", cvBestandsnaam);
            cmd.Parameters.AddWithValue("@CvBestandType", cvBestandType);
            cmd.Parameters.AddWithValue("@CvBestand", cvBytes);
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            LogError("SOLLICITATIE: DB OPSLAG FAILED", ex);
        }
    }

    private static string? S(SqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetString(i);

    private List<VacatureModel> GetGepubliceerdeVacatures()
    {
        var result = new List<VacatureModel>();
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                @"SELECT Id, Titel, Slug, Categorie, Locatie, Dienstverband, KorteBeschrijving, SortOrder
                    FROM Vacature WHERE IsGepubliceerd = 1 ORDER BY SortOrder, Id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                result.Add(new VacatureModel
                {
                    ID = r.GetInt32(0), Titel = r.GetString(1), Slug = r.GetString(2), Categorie = S(r, 3), Locatie = S(r, 4),
                    Dienstverband = S(r, 5), KorteBeschrijving = S(r, 6), SortOrder = r.GetInt32(7)
                });
        }
        catch (Exception ex)
        {
            LogError("VACATURES INDEX", ex);
        }
        return result;
    }

    private VacatureModel? GetVacatureBySlug(string? slug, bool inclConcept)
    {
        if (string.IsNullOrWhiteSpace(slug)) return null;
        VacatureModel? v = null;
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var whereClause = inclConcept ? "Slug = @slug" : "Slug = @slug AND IsGepubliceerd = 1";
            using (var cmd = new SqlCommand(
                @"SELECT Id, Titel, Slug, Categorie, Locatie, Dienstverband, Opleiding, Start, KorteBeschrijving, Beschrijving, SortOrder, AangemaaktOp, VideoBestand, VideoPosterBestand
                    FROM Vacature WHERE " + whereClause, conn))
            {
                cmd.Parameters.AddWithValue("@slug", slug);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                    v = new VacatureModel
                    {
                        ID = r.GetInt32(0), Titel = r.GetString(1), Slug = r.GetString(2), Categorie = S(r, 3), Locatie = S(r, 4),
                        Dienstverband = S(r, 5), Opleiding = S(r, 6), Start = S(r, 7), KorteBeschrijving = S(r, 8), Beschrijving = S(r, 9),
                        SortOrder = r.GetInt32(10), AangemaaktOp = r.GetDateTime(11), VideoBestand = S(r, 12), VideoPosterBestand = S(r, 13)
                    };
            }
            if (v == null) return null;

            using (var cmd = new SqlCommand("SELECT Tekst FROM VacatureTaak WHERE VacatureId = @id ORDER BY SortOrder", conn))
            {
                cmd.Parameters.AddWithValue("@id", v.ID);
                using var r = cmd.ExecuteReader();
                while (r.Read()) v.Takenpakket.Add(r.GetString(0));
            }
            using (var cmd = new SqlCommand("SELECT Categorie, Tekst FROM VacatureVereiste WHERE VacatureId = @id ORDER BY SortOrder", conn))
            {
                cmd.Parameters.AddWithValue("@id", v.ID);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    if (r.GetString(0) == "MooiMeegenomen") v.MooiMeegenomen.Add(r.GetString(1));
                    else v.MustHaves.Add(r.GetString(1));
                }
            }
            using (var cmd = new SqlCommand("SELECT Tekst FROM VacatureVoordeel WHERE VacatureId = @id ORDER BY SortOrder", conn))
            {
                cmd.Parameters.AddWithValue("@id", v.ID);
                using var r = cmd.ExecuteReader();
                while (r.Read()) v.Voordelen.Add(r.GetString(0));
            }
            using (var cmd = new SqlCommand("SELECT Titel, Tekst FROM VacatureSollicitatieStap WHERE VacatureId = @id ORDER BY SortOrder", conn))
            {
                cmd.Parameters.AddWithValue("@id", v.ID);
                using var r = cmd.ExecuteReader();
                while (r.Read()) v.SollicitatieStappen.Add(new VacatureSollicitatieStapModel { Titel = S(r, 0), Tekst = S(r, 1) });
            }
            using (var cmd = new SqlCommand(
                @"SELECT TOP 2 Id, Titel, Slug, Categorie, Locatie, Dienstverband FROM Vacature
                   WHERE IsGepubliceerd = 1 AND Id <> @id ORDER BY SortOrder, Id", conn))
            {
                cmd.Parameters.AddWithValue("@id", v.ID);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    v.AndereVacatures.Add(new VacatureModel
                    {
                        ID = r.GetInt32(0), Titel = r.GetString(1), Slug = r.GetString(2), Categorie = S(r, 3), Locatie = S(r, 4), Dienstverband = S(r, 5)
                    });
            }
        }
        catch (Exception ex)
        {
            LogError("VACATURE DETAIL | slug=" + slug, ex);
            return null;
        }
        return v;
    }

    private void LogError(string context, Exception? ex = null)
        => Infrastructure.ErrorLog.Line(_env, "VACATURES: " + context, ex);
}
