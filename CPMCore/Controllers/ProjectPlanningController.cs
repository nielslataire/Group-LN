using System.Text.Json;
using BOCore;
using CPMCore.Attributes;
using CPMCore.Helpers;
using CPMCore.Models.Planning;
using DALCore.Models;
using FacadeCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmartBreadcrumbs.Nodes;

namespace CPMCore.Controllers;

/// <summary>
/// Bouwplanning van een project: taken en fases met duur in werkdagen en voorgangers, doorgerekend met de werkkalender
/// (feestdagen, bouwverlof, verlet). De pagina stuurt elke wijziging als <see cref="PlanningCommando"/> en krijgt de herberekende
/// staat terug; de rekenlogica staat in <c>ServiceCore.Planning</c>.
/// </summary>
[Authorize]
[CPMCore.Filters.PermissionRead(PermissionCodes.ProjectsPlanning)]
[Route("Projects/{projectId:int}/Planning")]
public class ProjectPlanningController : BaseController
{
    private static readonly JsonSerializerOptions JsonOpties = new(JsonSerializerDefaults.Web);

    private readonly cpmRunningContext _db;
    private readonly IPlanningService _planning;
    private readonly IPlanningSjabloonService _sjablonen;

    public ProjectPlanningController(cpmRunningContext db, IPlanningService planning, IPlanningSjabloonService sjablonen)
    {
        _db = db;
        _planning = planning;
        _sjablonen = sjablonen;
    }

    private string? UserId => User.FindFirst(CpmClaims.UserId)?.Value;

    [HttpGet("~/Projects/Planning")]
    public IActionResult MenuRedirect()
    {
        AddMessage("info", "Selecteer eerst een project om de planning te bekijken.", "Info");
        return RedirectToAction("Index", "Projecten");
    }

    [HttpGet("")]
    [Breadcrumb("Planning")]
    public async Task<IActionResult> Index(int projectId, int? planningId = null, string? scherm = null)
    {
        var projectInfo = await _db.Project.AsNoTracking()
            .Where(p => p.ProjectId == projectId).Select(p => new { p.ProjectName, p.ProjectCode }).FirstOrDefaultAsync();
        if (projectInfo == null) return NotFound();
        var projectName = projectInfo.ProjectName;

        // De kruimel stopt bij de projectnaam; "Planning" is al de paginatitel (zoals Traject).
        ViewData["BreadcrumbNode"] = new MvcBreadcrumbNode("Detail", "Projecten", projectName)
        {
            Parent = new MvcBreadcrumbNode("Index", "Projecten", "Projecten") { Parent = new MvcBreadcrumbNode("Index", "Home", "Dashboard") },
            RouteValues = new { projectid = projectId }
        };
        SetPageHeader("ph ph-chart-bar-horizontal", "Planning");
        ViewData["HelpScreenId"] = "planning-index";

        var ps = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
        // Eigen scherm "Projectsjabloon toepassen" (69e): dezelfde pagina en gegevens, met de planning als kruimel erboven. Zonder schrijfrecht bestaat het niet.
        var eigenScherm = scherm == "projectsjabloon" && ps.HasWrite(PermissionCodes.ProjectsPlanning) ? scherm : null;
        if (eigenScherm != null)
        {
            var project = (MvcBreadcrumbNode)ViewData["BreadcrumbNode"]!;
            ViewData["BreadcrumbNode"] = new MvcBreadcrumbNode("Index", "ProjectPlanning", "Planning") { Parent = project, RouteValues = new { projectId } };
            // De kruimel stopt bij "Planning" (de paginatitel is al "Projectsjabloon toepassen"): die laatste kruimel moet klikbaar zijn
            ViewData["BreadcrumbLastIsLink"] = true;
            SetPageHeader("ph ph-buildings", "Projectsjabloon toepassen");
        }
        var staat = await _planning.Laad(projectId, planningId);
        return View("IndexV2", new PlanningIndexVm
        {
            Scherm = eigenScherm,
            ProjectId = projectId,
            ProjectName = projectName,
            ProjectCode = projectInfo.ProjectCode,
            CanWrite = ps.HasWrite(PermissionCodes.ProjectsPlanning),
            CanDelete = ps.HasDelete(PermissionCodes.ProjectsPlanning),
            CanLinkTraject = ps.HasWrite(PermissionCodes.ProjectsTraject),
            CanSaveTemplate = ps.HasWrite(PermissionCodes.SettingsPlanningSjablonen),
            CanDeleteTemplate = ps.HasDelete(PermissionCodes.SettingsPlanningSjablonen),
            StaatJson = JsonSerializer.Serialize(staat, JsonOpties),
        });
    }

    /// <summary>Eén wijziging aan de planning; het antwoord bevat de volledig herberekende staat.</summary>
    [HttpPost("Commando")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> Commando(int projectId, [FromBody] PlanningCommando commando)
    {
        if (commando == null) return BadRequest();

        // Verwijderen vraagt het verwijderrecht (zoals Traject en Dossiers).
        if ((commando.Type == "verwijder" || commando.Type == "planningVerwijder")
            && !HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasDelete(PermissionCodes.ProjectsPlanning))
            return Forbid();

        var uitkomst = await _planning.Voer(projectId, commando, UserId);
        return Json(uitkomst, JsonOpties);
    }

    /// <summary>
    /// Koppelt een trajectmijlpaal aan een taak of fase van de planning (of haalt de koppeling weg). Vraagt naast schrijfrecht op de planning
    /// ook schrijfrecht op het Traject: de mijlpaal in het Traject volgt voortaan de planning.
    /// </summary>
    [HttpPost("Koppeling")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> Koppeling(int projectId, [FromBody] PlanningKoppelCommando commando)
    {
        if (commando == null) return BadRequest();
        if (!HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasWrite(PermissionCodes.ProjectsTraject))
            return Forbid();

        var uitkomst = await _planning.Koppel(projectId, commando, UserId);
        return Json(uitkomst, JsonOpties);
    }

    /// <summary>Koppelt een betalingsschijf aan een taak of fase van de planning (of haalt de koppeling weg).</summary>
    [HttpPost("SchijfKoppeling")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> SchijfKoppeling(int projectId, [FromBody] PlanningSchijfKoppelCommando commando)
    {
        if (commando == null) return BadRequest();
        return Json(await _planning.KoppelSchijf(projectId, commando, UserId), JsonOpties);
    }

    /// <summary>"Schijf bereikt" markeren voor de eenheden van de planning (of terugzetten). Vraagt ook schrijfrecht op de facturatie.</summary>
    [HttpPost("SchijfMarkeren")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> SchijfMarkeren(int projectId, [FromBody] PlanningSchijfMarkeerCommando commando)
    {
        if (commando == null) return BadRequest();
        if (!HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasWrite(PermissionCodes.ProjectsInvoicing))
            return Forbid();
        return Json(await _planning.MarkeerSchijf(projectId, commando, UserId), JsonOpties);
    }

    public sealed class SjabloonBewaarVerzoek
    {
        public int? PlanningId { get; set; }
        public string Naam { get; set; } = "";
        public string? Beschrijving { get; set; }
    }

    public sealed class SjabloonVerwijderVerzoek
    {
        public int Id { get; set; }
    }

    // ── Projectsjabloon: planning, traject en schijven in één keer, aangepast aan het gebouw (migratie 156) ──

    public sealed class ProjectSjabloonVerzoek
    {
        public int SjabloonId { get; set; }
        public ProjectSjabloonAntwoorden Antwoorden { get; set; } = new();
    }

    public sealed class ProjectSjabloonAiVerzoek
    {
        public string Beschrijving { get; set; } = "";
    }

    public sealed class PlanningAanpassenVerzoek
    {
        public int SjabloonId { get; set; }
        public ProjectSjabloonAntwoorden? Antwoorden { get; set; }
        public string Beschrijving { get; set; } = "";
    }

    /// <summary>Start het AI-voorstel dat het planningssjabloon aan de beschrijving aanpast. Bewaart niets; de pagina vraagt daarna de stand op.</summary>
    [HttpPost("ProjectSjabloonAanpassen")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> ProjectSjabloonAanpassen(int projectId, [FromBody] PlanningAanpassenVerzoek verzoek)
    {
        if (verzoek == null) return BadRequest();
        if (string.IsNullOrWhiteSpace(verzoek.Beschrijving)) return Json(new { fout = "Beschrijf eerst het gebouw." }, JsonOpties);
        var persoonlijk = ServiceCore.Planning.ProjectSjabloonAiVerwerker.ControleerPrivacy(verzoek.Beschrijving);
        if (persoonlijk.Count > 0)
            return Json(new { fout = "In de beschrijving lijkt " + string.Join(", ", persoonlijk) + " te staan. Haal dat weg: er gaan geen persoonsgegevens, adressen of bedragen naar de AI." }, JsonOpties);
        var context = await HttpContext.RequestServices.GetRequiredService<IProjectSjabloonService>().AanpassingContext(projectId, verzoek.SjabloonId, verzoek.Antwoorden ?? new());
        if (!context.Ok) return Json(new { fout = context.Fout }, JsonOpties);
        var id = HttpContext.RequestServices.GetRequiredService<CPMCore.Services.ProjectSjabloon.PlanningAanpassingOpdrachten>().Start(projectId, UserId ?? "", verzoek.Beschrijving, context);
        return Json(id == null ? new { fout = "Er loopt al een voorstel. Wacht tot dat klaar is.", id = (Guid?)null } : new { fout = (string?)null, id }!, JsonOpties);
    }

    [HttpGet("ProjectSjabloonAanpassen")]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public IActionResult ProjectSjabloonAanpassenStand(int projectId, Guid id)
    {
        var (klaar, voorstel) = HttpContext.RequestServices.GetRequiredService<CPMCore.Services.ProjectSjabloon.PlanningAanpassingOpdrachten>().Stand(id, projectId, UserId ?? "");
        return Json(new { klaar, voorstel }, JsonOpties);
    }

    /// <summary>Rekent de aangevinkte wijzigingen door met de planning. Bewaart niets.</summary>
    [HttpPost("ProjectSjabloonDoorrekenen")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> ProjectSjabloonDoorrekenen(int projectId, [FromBody] ProjectSjabloonVerzoek verzoek)
    {
        if (verzoek == null) return BadRequest();
        return Json(await HttpContext.RequestServices.GetRequiredService<IProjectSjabloonService>().Doorrekenen(projectId, verzoek.SjabloonId, verzoek.Antwoorden ?? new()), JsonOpties);
    }

    /// <summary>De vorige standen van de planning (migratie 183). Terugzetten gaat via Commando (type versieTerugzetten).</summary>
    [HttpGet("Versies")]
    public async Task<IActionResult> Versies(int projectId, int overslaan = 0, int aantal = 20) => Json(await _planning.Versies(projectId, overslaan, aantal), JsonOpties);

    public sealed class VersieVerwijderVerzoek
    {
        public int Id { get; set; }
    }

    /// <summary>Eén vorige versie verwijderen: vraagt het verwijderrecht op de planning (zoals een planning verwijderen).</summary>
    [HttpPost("VersieVerwijderen")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> VersieVerwijderen(int projectId, [FromBody] VersieVerwijderVerzoek verzoek)
    {
        if (verzoek == null) return BadRequest();
        if (!HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasDelete(PermissionCodes.ProjectsPlanning)) return Forbid();
        var ok = await _planning.VersieVerwijderen(projectId, verzoek.Id);
        return Json(new { ok, fout = ok ? null : "Die versie bestaat niet meer." }, JsonOpties);
    }

    /// <summary>Exporteert een planning naar Excel (D4): fases en taken met start, einde, voorgangers, uitvoerder, voortgang en speling, A3 liggend.</summary>
    [HttpGet("Export")]
    public async Task<IActionResult> Export(int projectId, int? planningId, string? formaat = null)
    {
        var staat = await _planning.Laad(projectId, planningId);
        if (!staat.HeeftPlanning || staat.Rijen.Count == 0) return NotFound();
        var projectNaam = await _db.Project.AsNoTracking().Where(p => p.ProjectId == projectId).Select(p => p.ProjectName).FirstOrDefaultAsync() ?? "Project";
        var planningNaam = staat.Planningen.FirstOrDefault(p => p.Id == staat.ActiefPlanningId)?.Naam ?? "Planning";
        var basis = new string($"Planning {projectNaam} {planningNaam}".Select(c => System.IO.Path.GetInvalidFileNameChars().Contains(c) ? ' ' : c).ToArray()).Trim();
        // MS Project-XML (MSPDI): MS Project opent dit rechtstreeks; een .mpp schrijven kan niet (gesloten formaat).
        if (string.Equals(formaat, "msproject", StringComparison.OrdinalIgnoreCase))
            return File(ServiceCore.Planning.PlanningMsProject.Maak(staat, projectNaam), "application/xml", basis + ".xml");
        var bytes = ServiceCore.Planning.PlanningExcel.Maak(staat, projectNaam);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", basis + ".xlsx");
    }

    // ── Afdrukken (design-handoff 59d): PDF en voorbeeld per blad ──

    private const int MaxVoorbeeldBladen = 12;

    private async Task<(CPMCore.Documents.GlV2.PlanningDocumentV2 Document, ServiceCore.Planning.PlanningAfdrukModel Model, string Bestandsnaam)?> AfdrukDocument(
        int projectId, int? planningId, ServiceCore.Planning.PlanningAfdrukOpties opties)
    {
        var staat = await _planning.Laad(projectId, planningId);
        if (!staat.HeeftPlanning) return null;
        var projectNaam = await _db.Project.AsNoTracking().Where(p => p.ProjectId == projectId).Select(p => p.ProjectName).FirstOrDefaultAsync() ?? "Project";
        var planningNaam = staat.Planningen.FirstOrDefault(p => p.Id == staat.ActiefPlanningId)?.Naam ?? "Globaal overzicht";
        var model = ServiceCore.Planning.PlanningAfdruk.Maak(staat, opties, DateOnly.FromDateTime(DateTime.Today));
        var services = HttpContext.RequestServices;
        var company = await services.GetRequiredService<CPMCore.Services.Signing.ChangeOrderPdfBuilder>().BuildGlV2CompanyForProjectAsync(projectId);
        var fonts = CPMCore.Documents.GlV2.GlV2PdfFonts.EnsureRegistered(
            services.GetRequiredService<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>(), services.GetRequiredService<ILogger<ProjectPlanningController>>());
        var document = new CPMCore.Documents.GlV2.PlanningDocumentV2(projectNaam, planningNaam, staat.Kop, opties, model, company, fonts, User.FindFirst(CpmClaims.DisplayName)?.Value);
        var bestand = new string($"Planning {projectNaam} {planningNaam} {DateTime.Today:yyyyMMdd}".Select(c => System.IO.Path.GetInvalidFileNameChars().Contains(c) ? ' ' : c).ToArray()).Trim() + ".pdf";
        return (document, model, bestand);
    }

    /// <summary>De planning als PDF. <paramref name="download"/> = false toont ze in de browser, om van daaruit af te drukken.</summary>
    [HttpGet("Afdruk")]
    public async Task<IActionResult> Afdruk(int projectId, int? planningId, [FromQuery] ServiceCore.Planning.PlanningAfdrukOpties opties, bool download = true)
    {
        var uit = await AfdrukDocument(projectId, planningId, opties);
        if (uit == null) return NotFound();
        var pdf = QuestPDF.Fluent.GenerateExtensions.GeneratePdf(uit.Value.Document);
        if (download) return File(pdf, "application/pdf", uit.Value.Bestandsnaam);
        Response.Headers.ContentDisposition = new Microsoft.Net.Http.Headers.ContentDispositionHeaderValue("inline") { FileNameStar = uit.Value.Bestandsnaam }.ToString();
        return File(pdf, "application/pdf");
    }

    /// <summary>Het voorbeeld in het afdrukvenster: elk blad als afbeelding, precies zoals in de PDF.</summary>
    [HttpGet("AfdrukVoorbeeld")]
    public async Task<IActionResult> AfdrukVoorbeeld(int projectId, int? planningId, [FromQuery] ServiceCore.Planning.PlanningAfdrukOpties opties)
    {
        var uit = await AfdrukDocument(projectId, planningId, opties);
        if (uit == null) return NotFound();
        var settings = new QuestPDF.Infrastructure.ImageGenerationSettings { RasterDpi = 110 };
        var bladen = QuestPDF.Fluent.GenerateExtensions.GenerateImages(uit.Value.Document, settings).Take(MaxVoorbeeldBladen)
            .Select(b => "data:image/png;base64," + Convert.ToBase64String(b)).ToList();
        var totaal = Math.Max(1, uit.Value.Model.Paginas.Count);
        var meldingen = uit.Value.Model.Meldingen.ToList();
        if (totaal > MaxVoorbeeldBladen) meldingen.Add($"Het voorbeeld toont de eerste {MaxVoorbeeldBladen} van {totaal} bladen; de PDF bevat ze allemaal.");
        return Json(new { bladen, totaal, meldingen }, JsonOpties);
    }

    // ── De planning van een aannemer versturen (ontwerp 59e punt 6) ──

    private async Task<(byte[] Pdf, string Bestandsnaam, string Bedrijf, string Project, int Taken)?> AannemerDocument(int projectId, int bedrijfId, bool voorgaand, bool vanafVandaag)
    {
        var alles = await _planning.Laad(projectId, ServiceCore.Planning.PlanningService.GlobaalId);
        if (!alles.HeeftPlanning) return null;
        var bedrijf = await _db.CompanyInfo.AsNoTracking().Where(c => c.CompanyId == bedrijfId).Select(c => c.BedrijfsNaam).FirstOrDefaultAsync();
        if (bedrijf == null) return null;
        var (staat, taken) = ServiceCore.Planning.PlanningAannemer.Filter(alles, bedrijfId, voorgaand, vanafVandaag, DateOnly.FromDateTime(DateTime.Today));
        if (taken == 0) return null;
        var projectNaam = await _db.Project.AsNoTracking().Where(p => p.ProjectId == projectId).Select(p => p.ProjectName).FirstOrDefaultAsync() ?? "Project";
        var opties = new ServiceCore.Planning.PlanningAfdrukOpties { Papier = "A4", Kolommen = "wbs,duur,start,einde", Gegevens = false, Kritiek = false, Basis = false, Deadline = false, Labels = false };
        var model = ServiceCore.Planning.PlanningAfdruk.Maak(staat, opties, DateOnly.FromDateTime(DateTime.Today));
        var services = HttpContext.RequestServices;
        var company = await services.GetRequiredService<CPMCore.Services.Signing.ChangeOrderPdfBuilder>().BuildGlV2CompanyForProjectAsync(projectId);
        var fonts = CPMCore.Documents.GlV2.GlV2PdfFonts.EnsureRegistered(
            services.GetRequiredService<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>(), services.GetRequiredService<ILogger<ProjectPlanningController>>());
        var document = new CPMCore.Documents.GlV2.PlanningDocumentV2(projectNaam, "Planning voor " + bedrijf, staat.Kop, opties, model, company, fonts, User.FindFirst(CpmClaims.DisplayName)?.Value);
        var bestand = new string($"Planning {projectNaam} {bedrijf} {DateTime.Today:yyyyMMdd}".Select(c => System.IO.Path.GetInvalidFileNameChars().Contains(c) ? ' ' : c).ToArray()).Trim() + ".pdf";
        return (QuestPDF.Fluent.GenerateExtensions.GeneratePdf(document), bestand, bedrijf, projectNaam, taken);
    }

    /// <summary>Adressen en een voorstel voor onderwerp en bericht, om het verzendvenster te vullen.</summary>
    [HttpGet("AannemerMail")]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> AannemerMailVoorstel(int projectId, int bedrijfId)
    {
        var projectNaam = await _db.Project.AsNoTracking().Where(p => p.ProjectId == projectId).Select(p => p.ProjectName).FirstOrDefaultAsync() ?? "Project";
        var ontvangers = await ServiceCore.Planning.PlanningAannemer.Ontvangers(_db, projectId, bedrijfId);
        var werfleider = await HttpContext.RequestServices.GetRequiredService<IWerfMail>().WerfleiderEmailAsync(projectId);
        var afzender = User.FindFirst(CpmClaims.DisplayName)?.Value;
        return Json(new
        {
            ontvangers,
            werfleider,
            onderwerp = $"Planning {projectNaam}",
            bericht = $"Beste,\n\nIn bijlage vind je jouw planning voor {projectNaam}, met de stand van {DateTime.Today:dd/MM/yyyy}. Laat weten als een periode niet past.\n\nMet vriendelijke groeten" + (string.IsNullOrWhiteSpace(afzender) ? "" : "\n" + afzender),
        }, JsonOpties);
    }

    /// <summary>De pdf zoals ze verstuurd zou worden, om eerst na te kijken.</summary>
    [HttpGet("AannemerPdf")]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> AannemerPdf(int projectId, int bedrijfId, bool voorgaand = true, bool vanafVandaag = false)
    {
        var uit = await AannemerDocument(projectId, bedrijfId, voorgaand, vanafVandaag);
        if (uit == null) return NotFound("Deze aannemer heeft geen taken om te tonen.");
        Response.Headers.ContentDisposition = new Microsoft.Net.Http.Headers.ContentDispositionHeaderValue("inline") { FileNameStar = uit.Value.Bestandsnaam }.ToString();
        return File(uit.Value.Pdf, "application/pdf");
    }

    [HttpPost("AannemerMail")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> AannemerMail(int projectId, [FromBody] AannemerMailVerzoek verzoek)
    {
        if (verzoek == null) return BadRequest();
        var (adressen, fout) = ServiceCore.Planning.PlanningAannemer.LeesAdressen(verzoek.Aan);
        if (fout != null) return Json(new { ok = false, fout }, JsonOpties);
        var onderwerp = (verzoek.Onderwerp ?? "").Trim();
        var bericht = (verzoek.Bericht ?? "").Trim();
        if (onderwerp.Length == 0 || onderwerp.Length > 200) return Json(new { ok = false, fout = "Vul een onderwerp in van hoogstens 200 tekens." }, JsonOpties);
        if (bericht.Length == 0 || bericht.Length > 4000) return Json(new { ok = false, fout = "Vul een bericht in van hoogstens 4000 tekens." }, JsonOpties);
        var uit = await AannemerDocument(projectId, verzoek.BedrijfId, verzoek.Voorgaand, verzoek.VanafVandaag);
        if (uit == null) return Json(new { ok = false, fout = "Deze aannemer heeft geen taken om te versturen." }, JsonOpties);

        var mail = HttpContext.RequestServices.GetRequiredService<IWerfMail>();
        var verstuurd = new List<string>();
        foreach (var adres in adressen)
        {
            try
            {
                await mail.VerstuurAsync(projectId, adres, onderwerp, ServiceCore.Planning.PlanningAannemer.MailHtml(bericht),
                    new[] { new EmailAttachment(uit.Value.Bestandsnaam, uit.Value.Pdf, "application/pdf") });
                verstuurd.Add(adres);
            }
            catch (Exception ex)
            {
                HttpContext.RequestServices.GetRequiredService<ILogger<ProjectPlanningController>>().LogError(ex, "Planning van een aannemer niet verstuurd voor project {ProjectId}.", projectId);
                return Json(new { ok = false, fout = $"Versturen naar {adres} is mislukt." + (verstuurd.Count > 0 ? " Wel verstuurd naar " + string.Join(", ", verstuurd) + "." : "") }, JsonOpties);
            }
        }
        return Json(new { ok = true, verstuurd }, JsonOpties);
    }

    [HttpGet("ProjectSjablonen")]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> ProjectSjablonen(int projectId)
        => Json(await HttpContext.RequestServices.GetRequiredService<IProjectSjabloonService>().Keuzes(), JsonOpties);

    /// <summary>Het projectsjabloon dat op het project gekozen is, met de bewaarde antwoorden (E1): het venster Projectsjabloon vult die vooraf in.</summary>
    [HttpGet("ProjectKeuze")]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> ProjectKeuze(int projectId)
        => Json(await HttpContext.RequestServices.GetRequiredService<IProjectSjabloonService>().ProjectKeuze(projectId), JsonOpties);

    /// <summary>Wat het projectsjabloon met deze antwoorden zou doen. Bewaart niets.</summary>
    [HttpPost("ProjectSjabloonVoorbeeld")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> ProjectSjabloonVoorbeeld(int projectId, [FromBody] ProjectSjabloonVerzoek verzoek)
    {
        if (verzoek == null) return BadRequest();
        if ((verzoek.Antwoorden?.VervangPlanning ?? false) && !HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasDelete(PermissionCodes.ProjectsPlanning))
            return Json(new ProjectSjabloonResultaat { Fout = "De bestaande planning vervangen vraagt het recht Verwijderen op Planning. Je rol heeft dat niet." }, JsonOpties);
        return Json(await HttpContext.RequestServices.GetRequiredService<IProjectSjabloonService>().Voorbeeld(projectId, verzoek.SjabloonId, verzoek.Antwoorden ?? new()), JsonOpties);
    }

    /// <summary>Past het projectsjabloon toe. Naast schrijfrecht op de planning is schrijfrecht op facturatie nodig, want de schijven komen in de betalingsgroepen.</summary>
    [HttpPost("ProjectSjabloonToepassen")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> ProjectSjabloonToepassen(int projectId, [FromBody] ProjectSjabloonVerzoek verzoek)
    {
        if (verzoek == null) return BadRequest();
        if (!HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasWrite(PermissionCodes.ProjectsInvoicing))
            return Json(new ProjectSjabloonResultaat { Fout = "Voor een projectsjabloon heb je ook schrijfrecht op de facturatie nodig, want de schijven komen in de betalingsgroepen." }, JsonOpties);
        if ((verzoek.Antwoorden?.VervangPlanning ?? false) && !HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasDelete(PermissionCodes.ProjectsPlanning))
            return Json(new ProjectSjabloonResultaat { Fout = "De bestaande planning vervangen vraagt het recht Verwijderen op Planning. Je rol heeft dat niet." }, JsonOpties);
        var sjablonen = HttpContext.RequestServices.GetRequiredService<IProjectSjabloonService>();
        var resultaat = await sjablonen.Toepassen(projectId, verzoek.SjabloonId, verzoek.Antwoorden ?? new(), UserId);
        // Wat toegepast is, onthoudt het project als zijn keuze (zonder het traject opnieuw aan te maken)
        if (resultaat.Ok)
        {
            // De wijzigingen en oppervlaktes horen bij deze ene toepassing, niet bij de bewaarde keuze van het project.
            var keuze = verzoek.Antwoorden ?? new();
            keuze.Aanpassingen = null; keuze.Oppervlaktes = new();
            await sjablonen.BewaarProjectKeuze(projectId, verzoek.SjabloonId, keuze, false, UserId);
        }
        return Json(resultaat, JsonOpties);
    }

    /// <summary>De AI vult de antwoorden in uit een beschrijving van het gebouw. Enkel een voorstel: er wordt niets bewaard of toegepast.</summary>
    [HttpPost("ProjectSjabloonAi")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> ProjectSjabloonAi(int projectId, [FromBody] ProjectSjabloonAiVerzoek verzoek, CancellationToken ct)
    {
        if (verzoek == null) return BadRequest();

        // Privacy: niets wat persoonlijk kan zijn gaat naar de externe AI. Namen van mensen kunnen we niet herkennen; daarom staat dat ook in de uitleg bij het veld.
        var persoonlijk = ServiceCore.Planning.ProjectSjabloonAiVerwerker.ControleerPrivacy(verzoek.Beschrijving);
        if (persoonlijk.Count > 0)
            return Json(new ProjectSjabloonAiVoorstel { Fout = "In de beschrijving lijkt " + string.Join(", ", persoonlijk) + " te staan. Haal dat weg: er gaan geen persoonsgegevens, adressen of bedragen naar de AI." }, JsonOpties);

        var sjablonen = HttpContext.RequestServices.GetRequiredService<IProjectSjabloonService>();
        var context = await sjablonen.AiContext(projectId);
        var voorstel = await HttpContext.RequestServices.GetRequiredService<IProjectSjabloonAiService>().Voorstel(verzoek.Beschrijving, context, ct);
        // De duur komt uit de planning, niet van de AI.
        if (voorstel.Ok && voorstel.SjabloonId is int gekozen) voorstel.Controle = await sjablonen.Controle(projectId, gekozen, voorstel.Antwoorden);
        return Json(voorstel, JsonOpties);
    }

    /// <summary>Bewaart de getoonde planning als sjabloon. Vraagt naast schrijfrecht op de planning het recht op planningssjablonen.</summary>
    [HttpPost("SjabloonBewaren")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> SjabloonBewaren(int projectId, [FromBody] SjabloonBewaarVerzoek verzoek)
    {
        if (verzoek == null) return BadRequest();
        if (!HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasWrite(PermissionCodes.SettingsPlanningSjablonen))
            return Forbid();
        return Json(await _sjablonen.BewaarVanPlanning(projectId, verzoek.PlanningId, verzoek.Naam, verzoek.Beschrijving, UserId), JsonOpties);
    }

    [HttpPost("SjabloonVerwijderen")]
    [ValidateAntiForgeryToken]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> SjabloonVerwijderen(int projectId, [FromBody] SjabloonVerwijderVerzoek verzoek)
    {
        if (verzoek == null) return BadRequest();
        if (!HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasDelete(PermissionCodes.SettingsPlanningSjablonen))
            return Forbid();
        var fout = await _sjablonen.Verwijder(verzoek.Id);
        return Json(new { ok = fout == null, fout }, JsonOpties);
    }

    /// <summary>
    /// Stap 1 en 2 van "Planning importeren": leest een MS Project-XML in en geeft het voorbeeld terug (niets wordt bewaard).
    /// De pagina stuurt het resultaat daarna als commando <c>importeren</c> terug.
    /// </summary>
    [HttpPost("ImportControle")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(12 * 1024 * 1024)]
    [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
    public async Task<IActionResult> ImportControle(int projectId, IFormFile? bestand)
    {
        if (bestand == null || bestand.Length == 0) return Json(new FacadeCore.PlanningImportBestand { Fout = "Kies een bestand." }, JsonOpties);
        if (bestand.Length > 10 * 1024 * 1024) return Json(new FacadeCore.PlanningImportBestand { Fout = "Het bestand is groter dan 10 MB." }, JsonOpties);
        var naam = Path.GetFileName(bestand.FileName);
        if (naam.EndsWith(".mpp", StringComparison.OrdinalIgnoreCase))
        {
            // .mpp: eerst omzetten naar MS Project-XML (apart proces, zie MppOmzetter), daarna dezelfde weg als een XML-bestand.
            var logger = HttpContext.RequestServices.GetRequiredService<ILogger<ProjectPlanningController>>();
            using var mpp = bestand.OpenReadStream();
            var (xmlPad, fout) = await CPMCore.Services.Planning.MppOmzetter.Zet(mpp, logger, HttpContext.RequestAborted);
            if (fout != null) return Json(new FacadeCore.PlanningImportBestand { Bestandsnaam = naam, Fout = fout }, JsonOpties);
            try
            {
                FacadeCore.PlanningImportBestand omgezet;
                using (var xml = System.IO.File.OpenRead(xmlPad!)) omgezet = ServiceCore.Planning.MsProjectXmlParser.Lees(xml, naam);
                return await MetBedrijven(projectId, omgezet);
            }
            finally { try { System.IO.File.Delete(xmlPad!); } catch { /* tijdelijk bestand */ } }
        }
        var isTabel = naam.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) || naam.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) || naam.EndsWith(".txt", StringComparison.OrdinalIgnoreCase);
        if (!naam.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) && !isTabel)
            return Json(new FacadeCore.PlanningImportBestand { Bestandsnaam = naam, Fout = "Je kan een MS Project-XML (.xml), een Excel-bestand (.xlsx) of een CSV-bestand (.csv) inlezen." }, JsonOpties);
        using var stream = bestand.OpenReadStream();
        var uitkomst = isTabel ? ServiceCore.Planning.PlanningTabelParser.Lees(stream, naam) : ServiceCore.Planning.MsProjectXmlParser.Lees(stream, naam);
        return await MetBedrijven(projectId, uitkomst);
    }

    /// <summary>Heeft het bestand resources, dan krijgt het voorbeeld de bedrijven met een contract in dit project om ze aan te koppelen.</summary>
    private async Task<IActionResult> MetBedrijven(int projectId, FacadeCore.PlanningImportBestand uitkomst)
    {
        if (uitkomst.Ok && uitkomst.Resources.Count > 0)
        {
            // Bedrijven om resources aan te koppelen: enkel die met een contract in dit project.
            var inProject = await _db.Contract.AsNoTracking().Where(c => c.ProjectId == projectId).Select(c => c.CompanyId).Distinct().ToListAsync();
            var bedrijven = await _db.CompanyInfo.AsNoTracking().Where(c => inProject.Contains(c.CompanyId) && c.BedrijfsNaam != null && c.BedrijfsNaam != "")
                .OrderBy(c => c.BedrijfsNaam).Select(c => new { c.CompanyId, c.BedrijfsNaam }).ToListAsync();
            uitkomst.Bedrijven = bedrijven.Select(b => new FacadeCore.PlanningUitvoerderOptie { Id = b.CompanyId, Naam = b.BedrijfsNaam!, InProject = true }).ToList();
        }
        return Json(uitkomst, JsonOpties);
    }

    [HttpGet("Staat")]
    public async Task<IActionResult> Staat(int projectId, int? planningId = null) => Json(await _planning.Laad(projectId, planningId), JsonOpties);
}

public sealed class AannemerMailVerzoek
{
    public int BedrijfId { get; set; }
    public string? Aan { get; set; }
    public string? Onderwerp { get; set; }
    public string? Bericht { get; set; }
    public bool Voorgaand { get; set; } = true;
    public bool VanafVandaag { get; set; }
}
