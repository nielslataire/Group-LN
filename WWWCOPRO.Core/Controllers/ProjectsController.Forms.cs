using System.Net.Mail;
using BOCore;
using Microsoft.AspNetCore.Mvc;
using WWWCOPRO.Infrastructure;

namespace WWWCOPRO.Controllers;

// Formulieren van de projectpagina: plan/document/brochure/informatie aanvragen (modals) en de inschrijving.
public partial class ProjectsController
{
    private const double ReCaptchaMinimumScore = 0.5;
    private const string InschrijvingReCaptchaAction = "inschrijving";

    private void LogError(string message, Exception? ex = null) => ErrorLog.Line(_env, message, ex);

    private string ResolveOrigin(string fallback)
    {
        var referer = Request.Headers.Referer.ToString();
        return string.IsNullOrWhiteSpace(referer) ? fallback : referer;
    }

    private void SaveContactRequest(ContactRequestBO request)
    {
        try
        {
            request.SourceSite = "Group LN";
            if (request.CreatedAt == DateTime.MinValue) request.CreatedAt = DateTime.UtcNow;
            if (request.Origin != null && request.Origin.Length > 150) request.Origin = request.Origin.Substring(0, 150);
            var response = _projects.InsertProjectContactRequest(request);
            if (response != null && response.HasErrors)
                LogError("CONTACTREQUEST SAVE FAILED: " + string.Join(" | ", response.Messages.Select(m => m.Message)));
        }
        catch (Exception ex)
        {
            LogError("CONTACTREQUEST SAVE FAILED", ex);
        }
    }

    // Honeypot + reCAPTCHA; true = doorgaan.
    private async Task<bool> PassesBotChecks(string action, string logTag)
    {
        if (!string.IsNullOrEmpty(Request.Form["website_url"])) return false;
        var captcha = await _captcha.ValidateV3Async(Request.Form["g-recaptcha-response"], action, ReCaptchaMinimumScore);
        if (!captcha.Success)
        {
            LogError(logTag + ": CAPTCHA GEWEERD | " + string.Join(", ", captcha.ErrorCodes));
            return false;
        }
        return true;
    }

    private string InvalidFields() => string.Join(" ; ", ModelState.Where(kv => kv.Value!.Errors.Count > 0).Select(kv => kv.Key));

    private Task<string> RenderMail(string view, object? model, IDictionary<string, object?>? values = null)
        => _views.RenderAsync(HttpContext, "~/Views/Emails/" + view + ".cshtml", model, values);

    private static string ProjectNameWithGemeente(ProjectBO p) => p.Name + " - " + p.Postalcode.Gemeente;

    // ───────── Plan ─────────

    [HttpGet("projects/sendplan")]
    public IActionResult SendPlan(int id) => PartialView("ModalSendPlan", new ProjectSendPlanModel { UnitId = id });

    [HttpPost("projects/sendplan")]
    public async Task<IActionResult> SendPlan(ProjectSendPlanModel model)
    {
        if (!ModelState.IsValid)
        {
            LogError("SENDPLAN: VALIDATIE MISLUKT | " + InvalidFields());
            return PartialView("ModalFailPlan");
        }
        if (!await PassesBotChecks("sendplan", "SENDPLAN")) return PartialView("ModalFailPlan");

        try
        {
            string externalMailStatus = "Niet verzonden", internalMailStatus = "Niet verzonden";
            var externalMailSent = false;

            var unitResp = _units.GetUnitById(model.UnitId);
            if (!unitResp.Success) return PartialView("ModalFailPlan");
            var unit = unitResp.Value;
            var projectResp = _projects.GetProjectByID(unit.ProjectId);
            if (!projectResp.Success) return PartialView("ModalFailPlan");
            var project = projectResp.Value;

            var planRequest = new ContactRequestBO
            {
                ProjectId = project.Id, UnitId = unit.Id,
                DocumentName = "Plan " + unit.Type.Name + " " + unit.Name, DocumentFileName = unit.Plan,
                RequestType = "Plan", Firstname = model.Firstname, Lastname = model.Name, Email = model.Email, Phone = model.Phone,
                Origin = ResolveOrigin("ProjectsController.SendPlan"), SourceSite = "Group LN"
            };

            byte[] fileBytes;
            try { fileBytes = await _storage.DownloadAsync("Plans", unit.Plan); }
            catch (Exception ex)
            {
                LogError("PLAN DOWNLOAD FAILED: " + unit.Plan, ex);
                planRequest.ExternalMailStatus = "Mislukt";
                planRequest.InternalMailStatus = internalMailStatus;
                SaveContactRequest(planRequest);
                return PartialView("ModalFailPlan");
            }

            try
            {
                var emailHtml = await RenderMail("PlanMail", new
                {
                    To = model.Email, Projectname = ProjectNameWithGemeente(project), Title = project.CommercialTitleNL, Text = project.CommercialTextNL,
                    Image = project.DefaultPicture.Name, Imagecaption = project.DefaultPicture.Caption, Slug = project.Slug,
                    EmailTitle = "Group LN - Uw planaanvraag", Firstname = model.Firstname, Name = model.Name
                });
                using var msg = new MailMessage { From = new MailAddress("info@groupln.be"), Subject = "Group LN - Uw planaanvraag", Body = emailHtml, IsBodyHtml = true };
                msg.To.Add(model.Email);
                using var stream = new MemoryStream(fileBytes);
                msg.Attachments.Add(new Attachment(stream, "Plan " + unit.Type.Name + " " + unit.Name + " - " + project.Name + Path.GetExtension(unit.Plan)));
                _smtp.SendWithRetry(msg);
                externalMailStatus = "Verzonden";
                externalMailSent = true;
            }
            catch (Exception ex)
            {
                LogError("SENDPLAN: MAIL TO CUSTOMER FAILED", ex);
                planRequest.ExternalMailStatus = "Mislukt";
                planRequest.InternalMailStatus = internalMailStatus;
                SaveContactRequest(planRequest);
                return PartialView("ModalFailPlan");
            }

            try
            {
                var internalHtml = await RenderMail("PlanInternalMail", new
                {
                    Project = project.Name, Phone = model.Phone, Name = model.Name, Firstname = model.Firstname,
                    RequestType = "planaanvraag", RequestTitle = "Website Group LN - Nieuwe planaanvraag",
                    Unit = unit.Type.Name + " " + unit.Name, Question = "", To = model.Email
                });
                using var msg2 = new MailMessage { From = new MailAddress("info@groupln.be"), Subject = "Nieuwe planaanvraag", Body = internalHtml, IsBodyHtml = true };
                msg2.To.Add("niels.lataire@groupln.be");
                _smtp.SendWithRetry(msg2);
                internalMailStatus = "Verzonden";
            }
            catch (Exception ex)
            {
                LogError("SENDPLAN: INTERNAL MAIL FAILED", ex);
                internalMailStatus = "Mislukt";
            }

            planRequest.ExternalMailStatus = externalMailStatus;
            planRequest.InternalMailStatus = internalMailStatus;
            SaveContactRequest(planRequest);
            return externalMailSent ? PartialView("ModalSuccesPlan") : PartialView("ModalFailPlan");
        }
        catch (Exception ex)
        {
            LogError("SENDPLAN: UNEXPECTED ERROR", ex);
            return PartialView("ModalFailPlan");
        }
    }

    // ───────── Document en brochure (zelfde verloop) ─────────

    [HttpGet("projects/senddoc")]
    public IActionResult SendDoc(int id) => PartialView("ModalSendDoc", new ProjectSendDocModel { DocId = id });

    [HttpGet("projects/sendbrochure")]
    public IActionResult SendBrochure(int id) => PartialView("ModalSendBrochure", new ProjectSendBrochureModel { DocId = id });

    [HttpPost("projects/senddoc")]
    public Task<IActionResult> SendDoc(ProjectSendDocModel model)
        => SendDocument("SENDDOC", "senddoc", "Document", "Group LN - Uw documentaanvraag", "Nieuwe documentaanvraag", "documentaanvraag",
            "ProjectsController.SendDoc", model.DocId, model.Email, model.Phone, model.Firstname, model.Name, brochure: false);

    [HttpPost("projects/sendbrochure")]
    public Task<IActionResult> SendBrochure(ProjectSendBrochureModel model)
        => SendDocument("SENDBROCHURE", "sendbrochure", "Brochure", "Group LN - Uw brochureaanvraag", "Nieuwe brochureaanvraag", "brochureaanvraag",
            "ProjectsController.SendBrochure", model.DocId, model.Email, model.Phone, model.Firstname, model.Name, brochure: true);

    private async Task<IActionResult> SendDocument(string tag, string captchaAction, string requestType, string customerSubject, string internalSubject,
        string requestWord, string originFallback, int docId, string email, string phone, string firstname, string name, bool brochure)
    {
        if (!ModelState.IsValid)
        {
            LogError(tag + ": VALIDATIE MISLUKT | " + InvalidFields());
            return PartialView("ModalFailDoc");
        }
        if (!await PassesBotChecks(captchaAction, tag)) return PartialView("ModalFailDoc");

        try
        {
            string externalMailStatus = "Niet verzonden", internalMailStatus = "Niet verzonden";
            var externalMailSent = false;

            var doc = _projects.GetProjectDoc(docId).Value;
            if (doc == null) return PartialView("ModalFailDoc");
            var resp = _projects.GetProjectByID(doc.ProjectId);
            if (!resp.Success) return PartialView("ModalFailDoc");
            var project = resp.Value;

            var contactRequest = new ContactRequestBO
            {
                ProjectId = project.Id, DocumentId = doc.Docid, DocumentName = doc.Name, DocumentFileName = doc.Filename,
                DocumentType = brochure || doc.IsBrochure ? "Brochure" : doc.Type.ToString(),
                Firstname = firstname, Lastname = name, Email = email, Phone = phone, RequestType = requestType,
                Origin = ResolveOrigin(originFallback), SourceSite = "Group LN"
            };

            byte[] fileBytes;
            try { fileBytes = await _storage.DownloadAsync("docs", doc.Filename); }
            catch (Exception ex)
            {
                LogError((brochure ? "BROCHURE" : "DOC") + " DOWNLOAD FAILED: " + doc.Filename, ex);
                contactRequest.ExternalMailStatus = "Mislukt";
                contactRequest.InternalMailStatus = internalMailStatus;
                SaveContactRequest(contactRequest);
                return PartialView("ModalFailDoc");
            }

            try
            {
                var emailHtml = await RenderMail("PlanMail", new
                {
                    To = email, Projectname = ProjectNameWithGemeente(project), Title = project.CommercialTitleNL, Text = project.CommercialTextNL,
                    Image = project.DefaultPicture.Name, Imagecaption = project.DefaultPicture.Caption, Slug = project.Slug,
                    EmailTitle = customerSubject, Firstname = firstname, Name = name
                });
                using var msg = new MailMessage { From = new MailAddress("info@groupln.be"), Subject = customerSubject, Body = emailHtml, IsBodyHtml = true };
                msg.To.Add(email);
                using var stream = new MemoryStream(fileBytes);
                msg.Attachments.Add(new Attachment(stream, doc.Name + " - " + project.Name + Path.GetExtension(doc.Filename)));
                _smtp.SendWithRetry(msg);
                externalMailStatus = "Verzonden";
                externalMailSent = true;
            }
            catch (Exception ex)
            {
                LogError(tag + ": MAIL TO CUSTOMER FAILED", ex);
                contactRequest.ExternalMailStatus = "Mislukt";
                contactRequest.InternalMailStatus = internalMailStatus;
                SaveContactRequest(contactRequest);
                return PartialView("ModalFailDoc");
            }

            try
            {
                var internalHtml = await RenderMail("PlanInternalMail", new
                {
                    Project = project.Name, Phone = phone, Name = name, Firstname = firstname, RequestType = requestWord,
                    RequestTitle = "Website Group LN - " + internalSubject.Replace("Nieuwe", "Nieuwe"), Unit = "", Question = "", To = email
                });
                using var msg2 = new MailMessage { From = new MailAddress("info@groupln.be"), Subject = internalSubject, Body = internalHtml, IsBodyHtml = true };
                msg2.To.Add("niels.lataire@groupln.be");
                _smtp.SendWithRetry(msg2);
                internalMailStatus = "Verzonden";
            }
            catch (Exception ex)
            {
                LogError(tag + ": INTERNAL MAIL FAILED", ex); // interne mail mag falen: de klantmail is al verstuurd
                internalMailStatus = "Mislukt";
            }

            contactRequest.ExternalMailStatus = externalMailStatus;
            contactRequest.InternalMailStatus = internalMailStatus;
            SaveContactRequest(contactRequest);
            return externalMailSent ? PartialView("ModalSuccesDoc") : PartialView("ModalFailDoc");
        }
        catch (Exception ex)
        {
            LogError(tag + ": UNEXPECTED ERROR", ex);
            return PartialView("ModalFailDoc");
        }
    }

    // ───────── Algemene informatieaanvraag ─────────

    [HttpGet("projects/sendmail")]
    public IActionResult SendMail(int id) => PartialView("ModalSendMail", new ProjectSendMailModel { ProjectId = id });

    [HttpPost("projects/sendmail")]
    public async Task<IActionResult> SendMail(ProjectSendMailModel model)
    {
        if (!await PassesBotChecks("sendmail", "SENDMAIL")) return PartialView("ModalFailMail");
        if (!ModelState.IsValid)
        {
            LogError("SENDMAIL: VALIDATIE MISLUKT | " + InvalidFields());
            return PartialView("ModalFailMail");
        }

        var project = new ProjectBO();
        var response = _projects.GetProjectByID(model.ProjectId);
        if (response.Success) project = response.Value;

        try
        {
            var mailHtml = await RenderMail("ProjectMail", null, new Dictionary<string, object?>
            {
                ["To"] = model.Email, ["Projectname"] = ProjectNameWithGemeente(project), ["Title"] = project.CommercialTitleNL,
                ["Text"] = project.CommercialTextNL, ["Image"] = project.DefaultPicture.Name, ["Imagecaption"] = project.DefaultPicture.Caption,
                ["Slug"] = project.Slug, ["Phone"] = model.Phone, ["Firstname"] = model.Firstname, ["Name"] = model.Name, ["Question"] = model.Question
            });
            using var msg = new MailMessage { From = new MailAddress("info@groupln.be"), Subject = "Group LN - Uw informatieaanvraag", Body = mailHtml, IsBodyHtml = true };
            msg.To.Add(model.Email);
            _smtp.SendWithRetry(msg);
        }
        catch (Exception ex) { LogError("SENDMAIL: MAIL TO CUSTOMER FAILED", ex); }

        try
        {
            var internalHtml = await RenderMail("ProjectInternalMail", null, new Dictionary<string, object?>
            {
                ["Project"] = project.Name, ["Phone"] = model.Phone, ["Name"] = model.Name, ["Firstname"] = model.Firstname,
                ["Email"] = model.Email, ["Question"] = model.Question
            });
            using var msg2 = new MailMessage { From = new MailAddress("info@groupln.be"), Subject = "Website Group LN - informatieaanvraag", Body = internalHtml, IsBodyHtml = true };
            msg2.To.Add("niels.lataire@groupln.be");
            _smtp.SendWithRetry(msg2);
        }
        catch (Exception ex) { LogError("SENDMAIL: INTERNAL MAIL FAILED", ex); }

        SaveContactRequest(new ContactRequestBO
        {
            ProjectId = project.Id, Firstname = model.Firstname, Lastname = model.Name, Email = model.Email, Phone = model.Phone,
            RequestType = "ProjectContact", Question = model.Question, Subject = "Projectcontact",
            Origin = ResolveOrigin("ProjectsController.SendMail"), SourceSite = "Group LN"
        });
        return PartialView("ModalSuccesMail");
    }

    // ───────── Inschrijving ─────────

    [HttpGet("projects/inschrijving/{slug}", Name = "ProjectInschrijvingBySlug")]
    public IActionResult Inschrijving(string slug)
    {
        var model = new ProjectDetailModel();
        var response = _projects.GetProjectBySlug(slug);
        if (response.Success) model.Data = response.Values.FirstOrDefault();
        if (model.Data == null || model.Data.Id == 0)
        {
            var huidige = _slugHistory.CurrentSlugFor(slug);
            if (huidige != null && !string.Equals(huidige, slug, StringComparison.OrdinalIgnoreCase))
                return RedirectToRoutePermanent("ProjectInschrijvingBySlug", new { slug = huidige });
            return NotFound();
        }
        model.Data.Pictures = model.Data.Pictures.Where(m => m.Type != PictureType.Nieuws).ToList();

        model.SalesData = _projects.GetProjectSalesData(new List<int> { model.Data.Id }).Values.FirstOrDefault();
        model.SalesSetttings = _projects.GetSalesSettings(model.Data.Id).Value ?? new ProjectSalesSettingsBO { SaleVisible = false };

        // Status niet (of nog niet volledig) op Inschrijving: gewoon de normale projectpagina tonen.
        if (!IsInschrijvingActief(model.SalesSetttings))
            return model.Data.ProjectType == ProjectType.Commerciëel
                ? RedirectToRoute("CommercieelBySlug", new { slug })
                : RedirectToRoute("ProjectBySlug", new { slug });

        ViewData["Title"] = "Inschrijving " + model.Data.Name + " | Group LN";
        ViewBag.Metatitle = "Inschrijvingspagina " + model.Data.Name + " | Group LN";
        ViewBag.MetaDescription = "Schrijf u in voor " + model.Data.Name + " in " + model.Data.Postalcode.Gemeente;
        ViewBag.ReCaptchaSiteKey = _config["ReCaptchaV3SiteKey"];
        return View("Inschrijving", model);
    }

    // Het formulier gebruikt eigen $.ajax()-JS en verwacht JSON (success true/false).
    [HttpPost("projects/inschrijving/{slug}")]
    public async Task<IActionResult> Inschrijving(string slug, ProjectInschrijvingFormModel model)
    {
        if (!ModelState.IsValid) return Json(new { success = false });
        if (!string.IsNullOrEmpty(Request.Form["website_url"])) return Json(new { success = false });
        var captcha = await _captcha.ValidateV3Async(Request.Form["g-recaptcha-response"], InschrijvingReCaptchaAction, ReCaptchaMinimumScore);
        if (!captcha.Success) return Json(new { success = false });

        var projectResp = _projects.GetProjectBySlug(slug);
        if (!projectResp.Success) return Json(new { success = false });
        var project = projectResp.Values.FirstOrDefault();
        if (project == null || !IsInschrijvingActief(project.Id)) return Json(new { success = false });

        var interestText = !string.IsNullOrEmpty(model.Interest) ? model.Interest : "/";
        var questionText = "Interesse: " + interestText + (!string.IsNullOrEmpty(model.Remarks) ? " | Opmerkingen: " + model.Remarks : "");

        // Mail en opslag zijn bewust ontkoppeld: een mislukte mail mag de opslag niet blokkeren, en omgekeerd.
        var mailVerzonden = false;
        try
        {
            var internalHtml = await RenderMail("ProjectInternalMail", null, new Dictionary<string, object?>
            {
                ["Project"] = project.Name, ["Phone"] = model.Phone, ["Name"] = model.Name, ["Firstname"] = model.Firstname,
                ["Email"] = model.Email, ["Question"] = questionText, ["RequestTitle"] = "Nieuwe inschrijving"
            });
            using var msg = new MailMessage { From = new MailAddress("info@groupln.be"), Subject = "Website Group LN - inschrijving", Body = internalHtml, IsBodyHtml = true };
            msg.To.Add("niels.lataire@groupln.be");
            _smtp.SendWithRetry(msg);
            mailVerzonden = true;
        }
        catch (Exception ex) { LogError("INSCHRIJVING: MAIL FAILED", ex); }

        SaveContactRequest(new ContactRequestBO
        {
            ProjectId = project.Id, Firstname = model.Firstname, Lastname = model.Name, Email = model.Email, Phone = model.Phone,
            RequestType = "ProjectInschrijving", Question = questionText, Subject = "Inschrijving - " + project.Name,
            Origin = ResolveOrigin("ProjectsController.Inschrijving"), SourceSite = "Group LN"
        });

        return Json(new { success = mailVerzonden });
    }
}
