using BOCore;
using CPMCore.Documents;
using CPMCore.Helpers;
using CPMCore.Models;
using CPMCore.Models.Invoicing;
using CPMCore.Models.Klanten;
using CPMCore.Models.Leveranciers;
using CPMCore.Models.Projecten;
using FacadeCore;
using DALCore;
using DALCore.Models;
using FluentFTP;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Rotativa.AspNetCore;
using Rotativa.AspNetCore.Options;
using ServiceCore;
using ServiceCore.Budget;
using ServiceCore.Invoicing;
using BOCore.Budget;
using CPMCore.Models.Budget;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;
using ClosedXML.Excel;
using SmartBreadcrumbs.Attributes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace CPMCore.Controllers
{
    /// <summary>Het project zelf: overzicht/zoeken, toevoegen, detail, bewerken, standaardfoto. Opgesplitst uit ProjectenController.cs (okt. 2026, "views/controllers/models structureren") — views in Views/Projecten/Core/. Zelfde partial class: alle private velden/services van ProjectenController.cs blijven gewoon bruikbaar.</summary>
    public partial class ProjectenController
    {
        // ========== PROJECT DETAIL ==========
        [Breadcrumb("Projecten", FromController = typeof(HomeController), FromAction = nameof(HomeController.Index))]
        public async Task<IActionResult> Index(bool showAll = false)
        {
            SetPageHeader("bx bx-building-house", "Projecten");
            var _ps = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            ViewBag.CanReadProjectsForSale = _ps.HasRead(PermissionCodes.ProjectsForSale);
            ViewBag.CanWriteProject = _ps.HasWrite(PermissionCodes.ProjectsDetail);
            var model = new ShowProjectsModel();
            var service = _projectService;

            var response = service.GetProjectsForList();
            if (response.Success && response.Values is not null)
            {
                const int initialLimit = 30;
                const int batchSize = 12;

                // Voortgang voor álle projecten: de standaardsortering (fase, van
                // begin naar einde) leunt erop, niet enkel de zichtbare pagina.
                var voortgangAll = _voortgangService.GetForProjects(response.Values.Select(p => p.Id));
                var orderedProjects = OrderProjectsForList(response.Values, voortgangAll);

                model.InitialLimit = initialLimit;
                model.BatchSize = batchSize;
                model.TotalProjectCount = orderedProjects.Count;
                model.Projects = orderedProjects.Take(initialLimit).ToList();
                model.VisibleProjectCount = model.Projects.Count;
                model.Voortgang = voortgangAll;

                var ids = model.Projects.Select(p => p.Id).ToList();
                (model.Planning, model.MagPlanning) = await PlanningVoorKaarten(ids);
                if (ids.Count > 0)
                {
                    var salesResponse = service.GetProjectSalesData(ids);
                    if (salesResponse.Success && salesResponse.Values is not null)
                    {
                        model.SalesData = salesResponse.Values
                            .GroupBy(v => v.ProjectId)
                            .ToDictionary(g => g.Key, g => g.First());
                    }
                }
            }

            var statusResponse = service.GetStatuses();
            if (statusResponse.Success && statusResponse.Values is not null)
            {
                model.Statuses = statusResponse.Values;
            }

            // Design-handoff punt 41d — koppelt dit scherm aan het Helpcentrum-zijpaneel.
            ViewData["HelpScreenId"] = "projecten-algemeen";

            return View(ViewData["UseGlV2Layout"] as bool? == true ? "IndexV2" : "Index", model);
        }

        [HttpGet]
        public IActionResult QuickSearch(string q)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
                return Json(Array.Empty<object>());

            var results = _uow.Projects.GetNoTracking()
                .Where(p => p.ProjectName.Contains(q)
                            || p.Street.Contains(q)
                            || p.PostalCode.Gemeente.Contains(q)
                            || p.PostalCode.Postcode.Contains(q))
                .OrderBy(p => p.ProjectName)
                .Take(10)
                .Select(p => new { id = p.ProjectId, name = p.ProjectName })
                .ToList();

            return Json(results);
        }

        [HttpGet]
        [Breadcrumb("Eigen projecten", FromAction = nameof(Index))]
        public async Task<IActionResult> ProjectsByUserId(string userId)
        {
            SetPageHeader("bx bx-building-house", "Projecten");
            var _ps = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            ViewBag.CanReadProjectsForSale = _ps.HasRead(PermissionCodes.ProjectsForSale);
            var model = new ShowProjectsModel();
            var service = _projectService;

            var response = service.GetProjectsForList(0, 0, userId);
            if (response.Success && response.Values is not null)
            {
                var orderedProjects = response.Values
                    .OrderByDescending(m => m.DeliveryDate == null)
                    .ThenByDescending(m => m.DeliveryDate)
                    .ToList();

                model.Projects = orderedProjects;

                model.TotalProjectCount = model.Projects.Count;
                model.VisibleProjectCount = model.Projects.Count;
                model.InitialLimit = model.Projects.Count;
                model.BatchSize = 0;

                var ids = model.Projects.Select(p => p.Id).ToList();
                if (ids.Count > 0)
                {
                    var salesResponse = service.GetProjectSalesData(ids);
                    if (salesResponse.Success && salesResponse.Values is not null)
                    {
                        model.SalesData = salesResponse.Values
                            .GroupBy(v => v.ProjectId)
                            .ToDictionary(g => g.Key, g => g.First());
                    }

                    model.Voortgang = _voortgangService.GetForProjects(ids);
                    (model.Planning, model.MagPlanning) = await PlanningVoorKaarten(ids);
                }
            }

            var statusResponse = service.GetStatuses();
            if (statusResponse.Success && statusResponse.Values is not null)
            {
                model.Statuses = statusResponse.Values;
            }

            ViewData["SubTitle"] = "Alle projecten";
            ViewData["SubTitleText"] = "Overzicht van alle projecten binnen CPM.";

            ViewData["HelpScreenId"] = "projecten-algemeen";
            return View(ViewData["UseGlV2Layout"] as bool? == true ? "IndexV2" : "Index", model);
        }

        [HttpGet]
        public async Task<IActionResult> LoadMoreProjects(int skip, int take = 3)
        {
            if (skip < 0)
            {
                skip = 0;
            }

            if (take <= 0)
            {
                take = 3;
            }

            var _ps = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            ViewBag.CanReadProjectsForSale = _ps.HasRead(PermissionCodes.ProjectsForSale);
            var service = _projectService;

            var response = service.GetProjectsForList();
            if (!response.Success || response.Values is null)
            {
                return Content(string.Empty);
            }

            // Zelfde sortering als Index, anders springt "Laad meer" door elkaar.
            var voortgangAll = _voortgangService.GetForProjects(response.Values.Select(p => p.Id));
            var orderedProjects = OrderProjectsForList(response.Values, voortgangAll);

            var projects = orderedProjects.Skip(skip).Take(take).ToList();
            if (projects.Count == 0)
            {
                return Content(string.Empty);
            }

            var statusResponse = service.GetStatuses();
            var statuses = statusResponse.Success && statusResponse.Values is not null
                ? statusResponse.Values
                : new List<ProjectStatusBO>();

            Dictionary<int, ProjectSalesDataBO> salesData = new();
            var ids = projects.Select(p => p.Id).ToList();
            if (ids.Count > 0)
            {
                var salesResponse = service.GetProjectSalesData(ids);
                if (salesResponse.Success && salesResponse.Values is not null)
                {
                    salesData = salesResponse.Values
                        .GroupBy(v => v.ProjectId)
                        .ToDictionary(g => g.Key, g => g.First());
                }
            }

            var model = new ProjectGridRenderModel
            {
                Projects = projects,
                Statuses = statuses,
                SalesData = salesData,
                Voortgang = voortgangAll
            };
            (model.Planning, model.MagPlanning) = await PlanningVoorKaarten(ids);

            return PartialView(ViewData["UseGlV2Layout"] as bool? == true ? "_ProjectGridItemsV2" : "_ProjectGridItems", model);
        }

        /// <summary>De termijnlijn op de projectkaarten (design-handoff 1d): enkel op de gl-v2-lijst en met leesrecht op de planning.</summary>
        private async Task<(Dictionary<int, PlanningDashboardProject>, bool)> PlanningVoorKaarten(IReadOnlyCollection<int> projectIds)
        {
            var rechten = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            if (ViewData["UseGlV2Layout"] as bool? != true || projectIds.Count == 0 || !rechten.HasRead(PermissionCodes.ProjectsPlanning))
                return (new(), false);
            var kaarten = await CPMCore.Services.PlanningKaartLader.Laad(HttpContext.RequestServices.GetRequiredService<IPlanningService>(), projectIds,
                HttpContext.RequestServices.GetRequiredService<ILogger<ProjectenController>>());
            return (kaarten, rechten.HasWrite(PermissionCodes.ProjectsPlanning));
        }

        /// <summary>
        /// Standaardvolgorde voor de projectenlijst: eerst op fase (in uitvoering →
        /// opstart → afgewerkt → opgeleverd → stopgezet, zie <see cref="ProjectPhase"/>),
        /// daarbinnen projecten zonder opleverdatum eerst en dan op opleverdatum aflopend.
        /// </summary>
        private static List<ProjectBO> OrderProjectsForList(
            IEnumerable<ProjectBO> projects, IDictionary<int, ProjectVoortgangBO> voortgang)
        {
            return projects
                .OrderBy(p => ProjectPhase.SortKey(
                    p, voortgang.TryGetValue(p.Id, out var vg) ? vg : null))
                .ThenByDescending(p => p.DeliveryDate == null)
                .ThenByDescending(p => p.DeliveryDate)
                .ToList();
        }

        [HttpGet]
        [Breadcrumb("Project toevoegen", FromAction = nameof(Index))]
        /// <summary>De projectsjablonen voor de keuzelijst bij het aanmaken; leeg als de gebruiker de planning niet mag wijzigen (E1).</summary>
        private async Task<List<FacadeCore.ProjectSjabloonKeuze>> SjabloonKeuzesVoorAanmaken()
        {
            if (!HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasWrite(PermissionCodes.ProjectsPlanning)) return new();
            var sjablonen = HttpContext.RequestServices.GetService<FacadeCore.IProjectSjabloonService>();
            return sjablonen == null ? new() : await sjablonen.Keuzes();
        }

        public async Task<IActionResult> Toevoegen()
        {
            SetPageHeader("bx bx-building-house", "Project toevoegen");
            var referrer = Request.Headers["Referer"].ToString();
            TempData["Referrer"] = string.IsNullOrEmpty(referrer)
                ? Url.Action("Index", "Projecten")
                : referrer;

            var model = new ProjectModel();
            model.Project.Postalcode.Country.CountryId = 19;
            model.Project.Postalcode.Country.ISOCode = "BE";
            model.SelectedCountry = 19;
            model.SjabloonKeuzes = await SjabloonKeuzesVoorAanmaken();

            FillInAddSelectLists(model);
            FillInAvailableUsers(model);
            model.Users = GetOrderedUsers();

            SetToevoegenBreadcrumbV2();
            // Design-handoff punt 41d — koppelt dit scherm aan het Helpcentrum-zijpaneel.
            ViewData["HelpScreenId"] = "projecten-toevoegen";
            return View(ViewData["UseGlV2Layout"] as bool? == true ? "ToevoegenV2" : "Toevoegen", model);
        }

        // gl-v2 (design-handoff punt 19): titel "Nieuw project" — de kruimel stopt bij "Projecten" i.p.v.
        // "Project toevoegen" te herhalen (zelfde titel/kruimel-regel als de rest van gl-v2).
        private void SetToevoegenBreadcrumbV2()
        {
            if (ViewData["UseGlV2Layout"] as bool? != true) return;
            var home = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            ViewData["BreadcrumbNode"] = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten") { Parent = home };
            // "Projecten" is hier de laatste kruimel, maar niet de huidige pagina — dus klikbaar (→ Projecten/Index).
            ViewData["BreadcrumbLastIsLink"] = true;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Breadcrumb("Project toevoegen", FromAction = nameof(Index))]
        public async Task<IActionResult> Toevoegen(ProjectModel model)
        {
            SetPageHeader("bx bx-building-house", "Project toevoegen");
            if (!ModelState.IsValid)
            {
                model.SjabloonKeuzes = await SjabloonKeuzesVoorAanmaken();
                FillInAddSelectLists(model);
                FillInAvailableUsers(model);
                model.Users = GetOrderedUsers();
                SetToevoegenBreadcrumbV2();
                ViewData["HelpScreenId"] = "projecten-toevoegen";
                return View(ViewData["UseGlV2Layout"] as bool? == true ? "ToevoegenV2" : "Toevoegen", model);
            }

            model.Project.Postalcode.Country.CountryId = model.SelectedCountry;
            // Geen gemeente gekozen -> null bewaren i.p.v. 0 (0 is geen geldige FK en
            // liet Detail crashen op (int)PostcodeId).
            model.Project.Postalcode.PostcodeId = model.SelectedPostalcode > 0 ? model.SelectedPostalcode : (int?)null;
            model.Project.Status.Id = model.Project.Status.Id == 0 ? 1 : model.Project.Status.Id;
            model.Project.Slug = GetSlugForPostcodeId(model.SelectedPostalcode, model.Project.Name ?? string.Empty);

            // Routeberekening voor coördinatieproject
            if (model.Project.CoordinationIssuerCompanyId.HasValue && model.SelectedPostalcode > 0)
            {
                var (distKm, durSec) = await _projectService.CalculateRouteAsync(
                    model.Project.CoordinationIssuerCompanyId.Value,
                    model.SelectedPostalcode);
                if (distKm.HasValue)
                {
                    model.Project.ProjectDistanceKm    = distKm;
                    model.Project.RouteDurationSeconds = durSec;
                }
            }

            if (model.StandardFotoUpload != null && model.StandardFotoUpload.Length > 0)
            {
                var stdFilename = await ProcessStandardFotoUploadAsync(model.StandardFotoUpload);
                if (stdFilename != null)
                    model.Project.StandardFotoName = stdFilename;
                else
                    AddMessage("warning", "Standaard foto kon niet worden opgeslagen.", "Waarschuwing");
            }

            var service = _projectService;
            var response = service.InsertUpdate(model.Project);

            if (response.Success)
            {
                var newProjectId = model.Project.Id;

                // Sla contract schijven op
                if (model.Project.IsCoordinationProject && model.ContractSlices?.Count > 0)
                    service.SaveContractSlices(newProjectId, model.ContractSlices.Select(s => new ProjectContractSliceBO
                    {
                        Description = s.Description,
                        Percentage = s.Percentage
                    }).ToList());

                // Sla uurtarieven op
                if (model.Project.IsCoordinationProject && model.HourlyRates?.Count > 0)
                    service.SaveProjectHourlyRates(newProjectId, model.HourlyRates.Select(r => new ProjectHourlyRateBO
                    {
                        UserId = r.UserId,
                        HourlyRate = r.HourlyRate
                    }).ToList());

                // Gekozen projectsjabloon (E1): de keuze en de antwoorden bewaren en het traject meteen aanmaken; planning en schijven blijven een bewuste actie
                if (model.SjabloonId is int sjabloonId and > 0
                    && HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasWrite(PermissionCodes.ProjectsPlanning))
                {
                    var sjablonen = HttpContext.RequestServices.GetService<FacadeCore.IProjectSjabloonService>();
                    if (sjablonen != null)
                    {
                        var antw = new FacadeCore.ProjectSjabloonAntwoorden { Verdiepingen = Math.Max(1, model.SjabloonVerdiepingen), Kelder = model.SjabloonKelder, Dak = string.IsNullOrWhiteSpace(model.SjabloonDak) ? null : model.SjabloonDak };
                        var sj = await sjablonen.BewaarProjectKeuze(newProjectId, sjabloonId, antw, true, User.FindFirst(CpmClaims.UserId)?.Value);
                        if (!sj.Ok) AddMessage("warning", sj.Fout ?? "Het projectsjabloon kon niet bewaard worden.", "Projectsjabloon");
                        else
                        {
                            foreach (var stap in sj.Stappen) AddMessage("success", stap, "Projectsjabloon");
                            foreach (var opm in sj.Opmerkingen) AddMessage("warning", opm, "Projectsjabloon");
                        }
                    }
                }

                // Minimale aanmaak -> meteen door naar Bewerken om de rest aan te vullen.
                AddMessage("success", $"Project {model.Project.Name} is aangemaakt — vul de overige gegevens aan.", "Geslaagd!");
                return RedirectToAction("Edit", new { projectid = newProjectId });
            }

            AddMessage("error", $"Het project {model.Project.Name} is NIET toegevoegd", "Fout!");

            FillInAddSelectLists(model);
            FillInAvailableUsers(model);
            model.Users = GetOrderedUsers();
            ViewData["HelpScreenId"] = "projecten-toevoegen";
            SetToevoegenBreadcrumbV2();
            return View(ViewData["UseGlV2Layout"] as bool? == true ? "ToevoegenV2" : "Toevoegen", model);
        }


        /// <summary>Kiest een projectsjabloon voor een bestaand project (E1): bewaart de keuze met de standaardantwoorden van het sjabloon en maakt het traject aan als het er nog niet is.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsPlanning)]
        public async Task<IActionResult> ProjectSjabloonKiezen(int projectid, int sjabloonId)
        {
            var sjablonen = HttpContext.RequestServices.GetRequiredService<FacadeCore.IProjectSjabloonService>();
            var keuze = (await sjablonen.Keuzes()).FirstOrDefault(k => k.Id == sjabloonId);
            if (keuze == null) { AddMessage("warning", "Dit projectsjabloon bestaat niet meer of is inactief.", "Projectsjabloon"); return RedirectToAction(nameof(Detail), new { projectid }); }
            var antw = new FacadeCore.ProjectSjabloonAntwoorden { Verdiepingen = keuze.Verdiepingen, Kelder = keuze.Kelder, Dak = keuze.Dak };
            var res = await sjablonen.BewaarProjectKeuze(projectid, sjabloonId, antw, true, User.FindFirst(CpmClaims.UserId)?.Value);
            if (!res.Ok) AddMessage("warning", res.Fout ?? "Het projectsjabloon kon niet bewaard worden.", "Projectsjabloon");
            else
            {
                foreach (var stap in res.Stappen) AddMessage("success", stap, "Projectsjabloon");
                foreach (var opm in res.Opmerkingen) AddMessage("warning", opm, "Projectsjabloon");
            }
            return RedirectToAction(nameof(Detail), new { projectid });
        }

        /// <summary>Planningskaart van het projectdetail (D3 + E5), apart geladen zodat de pagina niet op de planning moet wachten.</summary>
        [HttpGet]
        public async Task<IActionResult> PlanningKaartV2(int projectid)
        {
            var vm = new ProjectPlanningKaartVm { ProjectId = projectid };
            if (HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasRead(PermissionCodes.ProjectsPlanning))
            {
                try
                {
                    var planningService = HttpContext.RequestServices.GetService<FacadeCore.IPlanningService>();
                    if (planningService != null)
                    {
                        var ps0 = await planningService.Laad(projectid);
                        if (ps0.HeeftPlanning)
                        {
                            var zichtbaar = ps0.Planningen.Count(p => !p.Verborgen);
                            vm.Aantal = zichtbaar;
                            vm.Deadlines = ps0.Deadlines;
                            vm.Kop = zichtbaar > 1 ? (await planningService.Laad(projectid, ServiceCore.Planning.PlanningService.GlobaalId)).Kop : ps0.Kop;
                        }
                    }
                }
                catch { /* de kaart is een extra: een fout in de planning mag het projectdetail niet breken */ }
            }
            return PartialView("~/Views/Projecten/Core/_PlanningKaartV2.cshtml", vm);
        }

        [HttpGet]
        //[Breadcrumb("Info")]
        [Breadcrumb("Info", FromAction = "Index")]
        public async Task<ActionResult> Detail(int projectid, bool EditGeneralData = false)
        {


            //NEXT

            ViewBag.sidebarcollapsed = "sidebar-left-collapsed";
            var __lapSw = System.Diagnostics.Stopwatch.StartNew(); void Lap(string n) { CPMCore.Services.Diagnostics.RequestTiming.Current?.Mark(n, __lapSw.ElapsedMilliseconds); __lapSw.Restart(); }
            var _ps = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            ViewBag.CanWriteProject = _ps.HasWrite(PermissionCodes.ProjectsDetail);
            ViewBag.CanDeleteProject = _ps.HasDelete(PermissionCodes.ProjectsDetail);
            ShowProjectDetail model = new ShowProjectDetail();
            var Service = _projectService;
            var cservice = _clientService;
            var response = Service.GetProjectByID(projectid);
            if ((response.Success))
                model.Project = response.Value;
            model.Project.Postalcode.Country.CountryId = 19;
            model.Project.Postalcode.Country.ISOCode = "BE";
            model.ProjectName = model.Project.Name;
            Lap("project");
            FillInAddSelectListsDetail(ref model);
            model.GeneralDataEditMode = EditGeneralData;
            model.SelectedPostalcode = model.Project.Postalcode.PostcodeId ?? 0;
            model.Docs = Service.GetProjectDocs(projectid).Values;
            Lap("docs");
            model.Users = GetOrderedUsers();
            if (!model.Project.ExecutionDays.HasValue || model.Project.ExecutionDays.Value == 0)
                model.ExecutionDays = Service.GetProjectExecutionDays(model.Project.Id);
            else
                model.ExecutionDays = model.Project.ExecutionDays.Value;
            if (model.Project.StartDateConstruction is not null)
                model.StartDate = (DateOnly)model.Project.StartDateConstruction;
            else
                model.StartDate = Service.GetProjectStartDateConstruction(model.Project.Id);
            Lap("dagen");
            model.WeatherStationMissing = Service.GetProjectWeatherstation(model.Project.Id) == 0;
            // Kaart met de planning (D3): start, einde, werkdagen en marge; bij meerdere plannings de globale samenvatting
            Lap("weer");
            // De planningskaart (start, einde, marge, deadlines) laadt apart via PlanningKaartV2, met een skeleton: de planning laden kost het meeste van deze pagina.
            model.ToonPlanningKaart = _ps.HasRead(PermissionCodes.ProjectsPlanning);
            // Het gekozen projectsjabloon (E1), enkel voor wie de planning mag wijzigen
            Lap("planning");
            if (_ps.HasWrite(PermissionCodes.ProjectsPlanning))
            {
                var sjabloonService = HttpContext.RequestServices.GetService<FacadeCore.IProjectSjabloonService>();
                if (sjabloonService != null)
                {
                    model.ProjectSjabloonKeuze = await sjabloonService.ProjectKeuze(model.Project.Id);
                    if (model.ProjectSjabloonKeuze.SjabloonId == null) model.SjabloonOpties = await sjabloonService.Keuzes();
                }
            }
            Lap("sjabloon");
            model.WorkingDaysLeft = -9999;
            if (model.ExecutionDays != 0 && model.StartDate != DateOnly.MinValue)
            {
                model.FinalConstructionDate = Service.GetFinalConstructionDay(model.Project.Id, model.StartDate, model.ExecutionDays);
                if (model.FinalConstructionDate != DateOnly.MinValue)
                    model.WorkingDaysLeft = Service.GetWorkingDaysLeft(model.FinalConstructionDate, model.Project.Id);
            }
            Lap("werkdagen");
            var response2 = cservice.GetClientAccountsByProjectIdLast5(projectid);
            if ((response2.Success))
                model.RecentClients = response2.Values;
            var response3 = Service.GetLatestProjectNews(1, projectid);
            if ((response3.Success))
                model.LatestNews = response3.Values.FirstOrDefault();
            if (model.LatestNews is not null)
            {
                if (model.LatestNews.TextNL is not null & model.LatestNews.TextNL.Length > 250)
                    model.LatestNews.TextNL = model.LatestNews.TextNL.Substring(0, 250).ToString() + " ...";
            }
            Lap("klantennieuws");
            var response4 = Service.GetPicturesByProjectId(projectid);
            if ((response4.Success))
            {
                var allPics = response4.Values.OrderByDescending(p => p.DateTimeUploaded).ToList();
                model.LatestPictures = allPics.Take(4).ToList();
                model.TotalPictureCount = allPics.Count;
            }
            Lap("fotos");
            var response5 = Service.GetLatestProjectDocs(5, projectid);
            if ((response5.Success))
                model.LatestDocs = response5.Values;

            // Voortgang: dezelfde databron als de projectenlijst (Index) en het
            // projectleider-dashboard, hier voor het eerst op de project-hub zelf
            // getoond i.p.v. enkel op de kaart-overzichten.
            Lap("docs5");
            _voortgangService.GetForProjects(new[] { projectid }).TryGetValue(projectid, out var voortgang);
            model.Voortgang = voortgang;

            // Punten: enkel de statussen die elders in de app al als "actief" gelden
            // (zie ProjectIssuesController.SendPreview's activeStatuses) — Search()
            // zonder statusfilter geeft alles terug, inclusief Opgelost/Afgesloten/
            // Afgewezen, die geen aandacht meer vragen op een opvolgingspaneel.
            Lap("voortgang");
            var activeIssueStatuses = new HashSet<int> { 0, 2, 3, 7 }; // Open, Gepland, WaitingInspection, Reopened
            var allIssues = await _issueService.Search(projectid, new ConstructionIssueFilterBO());
            model.OpenIssues = allIssues.Where(i => activeIssueStatuses.Contains(i.Status))
                .OrderByDescending(i => i.Priority)
                .ThenBy(i => i.DueDate)
                .ToList();
            model.OpenIssuesCount = model.OpenIssues.Count;

            // Mijlpalen: enkel de nog niet bereikte/n.v.t. mijlpalen van dit project, voor het
            // aandachtspaneel (achterstallig = urgent, binnen 14 dagen = op te lossen) — zelfde
            // statusuitsluiting als ProjectTraject/Index.cshtml en _MijnKeypointsWidget.
            Lap("punten");
            var alleMijlpalen = await _mijlpaalService.SearchPortfolio(new[] { projectid }, new MijlpaalFilterBO { ProjectId = projectid });
            model.AttentionMijlpalen = alleMijlpalen
                .Where(m => m.Status != (int)MijlpaalStatus.Bereikt && m.Status != (int)MijlpaalStatus.NietVanToepassing)
                .Where(m => (m.Doeldatum ?? m.DoeldatumBerekend) != null)
                .ToList();

            // Contracten: opvolging die nog actie vraagt (niet getekend / waarborg ontbreekt).
            Lap("mijlpalen");
            var contractsResp = Service.GetProjectContracts(projectid);
            var contracts = contractsResp.Success ? contractsResp.Values : new List<ContractBO>();
            model.UnsignedContracts = contracts.Where(c => !c.ContractSigned).ToList();
            model.GuaranteeMissingContracts = contracts.Where(c => c.GuaranteeDocumentMissing).ToList();

            // Offertes en wijzigingsopdrachten zonder contract (het contract is optioneel, migratie 131): waarschuwing
            // tot ze gekoppeld zijn. Een omgezette offerte telt niet mee — de wijzigingsopdracht ervan staat er al.
            Lap("contracten");
            var noContract = await _db.ChangeOrder.AsNoTracking()
                // Meerdere leveranciers (migratie 140): ook een groep zonder contract telt; de eerste groep spiegelt ContractActivityId.
                .Where(c => c.ProjectId == projectid && (c.ContractActivityId == null || c.Groups.Any(g => g.ContractActivityId == null)) && !c.QuoteConvertedAt.HasValue)
                .OrderBy(c => c.Id)
                .Select(c => new { c.Id, c.IsQuote, c.Description, c.NumberYear, c.NumberSeq, c.VersionNo, c.NumberProjectTag })
                .ToListAsync();
            model.ChangeOrdersWithoutContract = noContract.Select(c => new ChangeOrderNoContractItem
            {
                Id = c.Id,
                IsQuote = c.IsQuote,
                Description = c.Description ?? "",
                Number = ChangeOrderNumbering.Format(c.IsQuote, c.NumberYear, c.NumberSeq, c.VersionNo, c.Id, c.NumberProjectTag),
            }).ToList();

            // Verzekeringen: CheckInsurances() heeft geen project-specifieke overload,
            // dus alle projecten ophalen en hier filteren (zelfde aanpak als HomeController
            // voor het projectleider-dashboard).
            Lap("offertes");
            var insuranceResp = _insuranceService.CheckInsurances();
            model.ProjectInsuranceWarnings = insuranceResp.Success
                ? insuranceResp.Values.Where(w => w.ProjectId == projectid).ToList()
                : new List<WarningBO>();

            // Verzekeringen: de 3 reële polistypes (ABR/Brand/10-jarige) met hun
            // eigen start-/einddatum, voor de kaart met status-chips op de hub
            // (los van de globale waarschuwingenlijst hierboven).
            var insurancesResp = Service.GetProjectInsurances(projectid);
            model.Insurances = insurancesResp.Success ? insurancesResp.Values : new List<InsuranceBO>();

            // Verkoop-KPI's: hergebruikt dezelfde aggregatie als de projectenlijst
            // (Index) — percentage/waarde verkocht, geen eigen berekening nodig.
            Lap("verzekeringen");
            var salesDataResp = Service.GetProjectSalesData(new List<int> { projectid });
            model.SalesData = salesDataResp.Success ? salesDataResp.Values.FirstOrDefault() : null;

            // Eenheden & verkoopstatus: per-lot rij met status (Beschikbaar/Optie/
            // Verkocht/Akte verleden) en klantnaam, via een reverse unit->klant
            // lookup (er bestaat geen klaar-voor-gebruik unit->klant join).
            Lap("verkoop");
            var unitsResp = _unitService.GetUnitsWithAttachedByProjectId(projectid);
            if (unitsResp.Success && unitsResp.Values is not null)
            {
                var clientsWithUnitsResp = cservice.GetClientAccountsByProjectIdWithUnits(projectid);
                var clientByUnitId = new Dictionary<int, ClientAccountWithUnitsBO>();
                if (clientsWithUnitsResp.Success && clientsWithUnitsResp.Values is not null)
                {
                    foreach (var cwu in clientsWithUnitsResp.Values)
                        foreach (var u in cwu.Units ?? new List<UnitBO>())
                            clientByUnitId[u.Id] = cwu;
                }

                // Namen van de afwerkingen in één query (de rijen tonen ze per eenheid).
                var rowUnitIds = unitsResp.Values.Select(x => x.Unit.Id).ToList();
                var optionNames = _db.UnitFinishingOption.AsNoTracking()
                    .Where(o => rowUnitIds.Contains(o.UnitId))
                    .ToDictionary(o => o.Id, o => o.Name);

                model.UnitRows = unitsResp.Values.Select(u =>
                {
                    // Verkocht: exact dezelfde waarde als op Klanten/Detail per eenheid
                    // (UnitBO.TotalValueSold = grondwaarde verkocht + som van alle
                    // ValueSold-bouwwaarden). Bij een verkocht pand zit de afwerking
                    // al in ValueSold verrekend, dus geen aparte afwerkingsopties.
                    // Nog te koop: basis-bouwwaarde (rijen zonder FinishingOptionId)
                    // apart van de afwerkingsopties (rijen mét FinishingOptionId),
                    // die elk apart getoond worden.
                    bool isSold = u.Unit.ClientAccountId is not null;
                    var constructionValues = u.Unit.ConstructionValues ?? new List<UnitConstructionValueBO>();
                    // Constructieprijs volgens ServiceCore.Helpers.UnitPricing (dezelfde regel als de
                    // publieke site): zonder afwerkingen alle constructieprijzen samen; met afwerkingen is
                    // elke afwerking een volledig alternatief. De views tellen Vraagprijs + Afwerking.Cost
                    // op, dus bij afwerkingen is Vraagprijs enkel de grondwaarde en Cost het totaal van
                    // die afwerking (i.p.v. één losse bouwwaarderegel).
                    var pricing = ServiceCore.Helpers.UnitPricing.Compute(constructionValues.Select(cv => (cv.FinishingOptionId, cv.Value ?? 0m)));

                    decimal prijs = isSold
                        ? u.Unit.TotalValueSold
                        : (u.Unit.LandValue ?? 0m) + (pricing.HasOptions ? 0m : pricing.From);

                    var afwerkingen = isSold || !pricing.HasOptions
                        ? new List<(string Description, decimal Cost)>()
                        : constructionValues
                            .Where(cv => cv.FinishingOptionId is not null)
                            .GroupBy(cv => cv.FinishingOptionId!.Value)
                            .Select(g => (
                                Description: optionNames.TryGetValue(g.Key, out var optionName) && !string.IsNullOrWhiteSpace(optionName) ? optionName : "Afwerking",
                                Cost: g.Sum(cv => cv.Value ?? 0m)))
                            .OrderBy(a => a.Cost)
                            .ToList();

                    clientByUnitId.TryGetValue(u.Unit.Id, out var clientWithUnits);
                    var client = clientWithUnits?.Client;

                    // Geen van deze statussen is een fout, dus geen alarm-rood:
                    // Beschikbaar = Sage (open), In optie = Oker (opvolgen),
                    // Verkocht = groen (goede afloop), Akte verleden = Ink (afgesloten).
                    string status; string statusVariant;
                    if (client is not null && client.DateDeedOfSale.HasValue) { status = "Akte verleden"; statusVariant = "dark"; }
                    else if (isSold) { status = "Verkocht"; statusVariant = "primary"; }
                    else if (u.Unit.IsOption) { status = "In optie"; statusVariant = "warning"; }
                    else { status = "Beschikbaar"; statusVariant = "secondary"; }

                    return new ProjectDetailUnitRowVM
                    {
                        UnitId = u.Unit.Id,
                        Naam = u.Unit.Name,
                        TypeName = u.Unit.Type?.Name,
                        Oppervlakte = u.Unit.Surface,
                        Vraagprijs = prijs,
                        Afwerkingen = afwerkingen,
                        Status = status,
                        StatusVariant = statusVariant,
                        KlantNaam = client?.DisplayName,
                        ClientId = client?.Id
                    };
                }).ToList();
            }

            // Facturatie: recentste vorderingsstaten van dit project + openstaand
            // bedrag (dezelfde "openstaand"-definitie als de Boekhouding/CEO-
            // dashboards, hier voor één project).
            Lap("eenheden");
            model.RecentInvoices = (await _invoiceQueryService.GetByProjectAsync(projectid))
                .Take(5).ToList();
            model.ProjectInvoiceSummary = await _invoiceQueryService.GetDashboardSummaryForProjectAsync(projectid);
            Lap("facturen");
            //BREADCRUMBS
            // Kruimelpad stopt bij "Projecten" (wáár dit zit) i.p.v. nog een "Detail"-knoop toe te
            // voegen die letterlijk model.Project.Name herhaalt — exact wat SetPageHeader hieronder al
            // als paginatitel zet. Design-handoff punt 13 "Topbar met lange namen", regel 2: het
            // laatste kruimelitem is nooit de titel zelf. Dit is de projecthub-pagina zelf: er is geen
            // aparte "wát"-identiteit onder de projectnaam (in tegenstelling tot bv. een factuur met
            // een eigen nummer) — de titel IS al "waar je naar kijkt", het pad hoeft dat niet nog eens
            // te zeggen. Gevonden bij een projectbrede sweep na dezelfde fix op Invoices/DetailV2 en
            // Projecten/IncommingInvoiceDetailV2 — dit was de eerste en meest gebruikte pagina die de
            // regel nog schond.
            var Index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var projectenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten")
            {
                Parent = Index,
            };

            ViewData["BreadcrumbNode"] = projectenIndex;
            // "Projecten" is de laatste kruimel (het pad herhaalt de titel niet, punt 13) maar niet de huidige pagina: dus klikbaar naar de projectenlijst.
            ViewData["BreadcrumbLastIsLink"] = true;

            SetPageHeader("bx bx-building-house", model.Project.Name);

            // Design-handoff punt 41d — koppelt dit scherm aan het Helpcentrum-zijpaneel.
            ViewData["HelpScreenId"] = "projecten-detail";

            return View(ViewData["UseGlV2Layout"] as bool? == true ? "DetailV2" : "Detail", model);
        }
        [HttpGet]
        public IActionResult ModalDeleteProject(int id)
        {
            var model = new ProjectBO();

            if (id != 0)
            {
                var service = _projectService;
                var response = service.GetProjectByID(id);

                if (response.Success && response.Value is not null)
                {
                    model = response.Value;
                }
                else
                {
                    model.Id = id;
                }
            }

            return PartialView("Modals/_ModalDeleteProject", model);
        }

        [CPMCore.Filters.PermissionDelete(PermissionCodes.ProjectsDetail)]
        public IActionResult DeleteProject(int id)
        {
            if (id == 0)
            {
                AddMessage("error", "Het project kon niet verwijderd worden.", "Fout!");
                return RedirectToAction("Index");
            }

            var service = _projectService;
            var response = service.Delete(new List<int> { id });

            if (response.Success)
            {
                AddMessage("success", "Het project is verwijderd", "Geslaagd!");
                return RedirectToAction("Index");
            }

            AddMessage("error", "Het project kon niet verwijderd worden.", "Fout!");
            return RedirectToAction("Detail", new { projectid = id });
        }

        [HttpGet]
        [Breadcrumb("Project bewerken", FromAction = nameof(Index))]
        public IActionResult Edit(int projectid)
        {
            var _ps = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            ViewBag.CanWriteProject = _ps.HasWrite(PermissionCodes.ProjectsDetail);

            var referrer = Request.Headers["Referer"].ToString();
            TempData["Referrer"] = string.IsNullOrEmpty(referrer)
                ? Url.Action("Detail", "Projecten", new { projectid })
                : referrer;

            var model = new EditProjectDetail();
            var service = _projectService;
            var response = service.GetProjectByID(projectid);

            if (!response.Success || response.Value == null)
            {
                AddMessage("error", "Project niet gevonden", "Fout!");
                return RedirectToAction("Index");
            }

            model.Project = response.Value;
            model.Website = service.GetProjectWebsite(projectid).Value ?? new FacadeCore.ProjectWebsiteDto { ProjectId = projectid, Present = true };
            // Gemeente voor "Wil je weten of … bij je past?": standaard die van het project (aanpasbaar)
            if (string.IsNullOrWhiteSpace(model.Website.LocationMunicipality)) model.Website.LocationMunicipality = model.Project.Postalcode?.Gemeente;
            model.Docs = service.GetProjectDocs(projectid).Values;
            model.Project.Postalcode.Country.CountryId = model.Project.Postalcode.Country.CountryId == 0 ? 19 : model.Project.Postalcode.Country.CountryId;
            model.Project.Postalcode.Country.ISOCode = string.IsNullOrWhiteSpace(model.Project.Postalcode.Country.ISOCode) ? "BE" : model.Project.Postalcode.Country.ISOCode;
            model.SelectedCountry = model.Project.Postalcode.Country.CountryId;
            model.SelectedPostalcode = model.Project.Postalcode.PostcodeId.HasValue ? (int)model.Project.Postalcode.PostcodeId.Value : 0;
            model.SelectedStatus = model.Project.Status.Id;

            FillInAddSelectListsDetailEdit(model);
            FillInAvailableUsers(model);

            model.Users = GetOrderedUsers();

            // Laad schijven en uurtarieven
            if (model.Project.CoordinationIssuerCompanyId.HasValue)
            {
                var slicesResp = _projectService.GetContractSlices(projectid);
                if (slicesResp.Success)
                    model.ContractSlices = slicesResp.Values.Select(s => new ProjectContractSliceVM
                    {
                        Id = s.Id,
                        Description = s.Description,
                        Percentage = s.Percentage
                    }).ToList();

                var ratesResp = _projectService.GetProjectHourlyRates(projectid);
                if (ratesResp.Success)
                    model.HourlyRates = ratesResp.Values.Select(r => new ProjectHourlyRateVM
                    {
                        UserId = r.UserId,
                        UserFullName = r.UserFullName,
                        HourlyRate = r.HourlyRate
                    }).ToList();
            }

            // BREADCRUMBS: Home / Projecten / {projectnaam} / Gegevens bewerken
            var bcHome = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var bcProjecten = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten") { Parent = bcHome };
            var bcDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", model.Project.Name)
            {
                Parent = bcProjecten,
                RouteValues = new { projectid = projectid }
            };
            var bcEdit = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Edit", "Projecten", "Gegevens bewerken")
            {
                Parent = bcDetail,
                RouteValues = new { projectid = projectid }
            };
            // gl-v2 (punt 19): titel "Project bewerken" — de kruimel stopt bij de projectnaam i.p.v. een
            // "Gegevens bewerken"-blad toe te voegen dat de titel herhaalt.
            ViewData["BreadcrumbNode"] = ViewData["UseGlV2Layout"] as bool? == true ? bcDetail : bcEdit;
            ViewData["ProjectUnitCount"] = _db.Set<DALCore.Models.Units>().Count(u => u.ProjectId == projectid);
            ViewData["WebsiteUnits"] = LoadWebsiteUnits(projectid);

            SetPageHeader("bx bx-building-house", $"{model.Project.Name} — gegevens bewerken");

            // Design-handoff punt 41d — koppelt dit scherm aan het Helpcentrum-zijpaneel.
            ViewData["HelpScreenId"] = "projecten-bewerken";

            return View(ViewData["UseGlV2Layout"] as bool? == true ? "EditV2" : "Edit", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Breadcrumb("Project bewerken", FromAction = nameof(Index))]
        public async Task<IActionResult> Edit(EditProjectDetail model)
        {
            // Opgeleverd kan enkel met een datum voorlopige oplevering (de realisatiepagina van de website rekent erop).
            if (model.SelectedStatus == (int)ProjectStatusType.Opgeleverd && model.Project.DeliveryDate == null)
                ModelState.AddModelError("Project.DeliveryDate", "Vul de datum van de voorlopige oplevering in: die is verplicht bij de status Opgeleverd.");

            if (!ModelState.IsValid)
            {
                SetPageHeader("bx bx-building-house", $"Project - {model.Project.Name}");
                FillInAddSelectListsDetailEdit(model);
                FillInAvailableUsers(model);
                ViewData["HelpScreenId"] = "projecten-bewerken";
                model.Users = GetOrderedUsers();
                SetEditBreadcrumbV2(model);
                return View(ViewData["UseGlV2Layout"] as bool? == true ? "EditV2" : "Edit", model);
            }

            model.Project.Postalcode.Country.CountryId = model.SelectedCountry;
            // Geen gemeente gekozen -> null bewaren i.p.v. 0 (0 is geen geldige FK).
            model.Project.Postalcode.PostcodeId = model.SelectedPostalcode > 0 ? model.SelectedPostalcode : (int?)null;
            model.Project.Status.Id = model.SelectedStatus;
            // Slug: de ingevulde waarde (handmatig aanpasbaar, altijd door dezelfde opschoning als de automatische);
            // leeg = automatisch uit projectnaam + gemeente. De vorige slug gaat naar de historiek (oude link verwijst door).
            var oudeSlug = _projectService.GetProjectSlugById(model.Project.Id);
            model.Project.Slug = string.IsNullOrWhiteSpace(model.Project.Slug)
                ? GetSlugForPostcodeId(model.SelectedPostalcode, model.Project.Name ?? string.Empty)
                : _projectService.GenerateSlug(model.Project.Slug);
            if (string.IsNullOrWhiteSpace(model.Project.Slug))
                model.Project.Slug = GetSlugForPostcodeId(model.SelectedPostalcode, model.Project.Name ?? string.Empty);

            // De slug is de link op de website: twee projecten mogen er niet dezelfde hebben.
            var slugKey = model.Project.Slug;
            var projectIdForSlug = model.Project.Id;
            if (_db.Set<DALCore.Models.Project>().Any(p => p.Slug == slugKey && p.ProjectId != projectIdForSlug))
            {
                ModelState.AddModelError("Project.Slug", "Deze slug is al in gebruik door een ander project.");
                SetPageHeader("bx bx-building-house", $"Project - {model.Project.Name}");
                FillInAddSelectListsDetailEdit(model);
                FillInAvailableUsers(model);
                ViewData["HelpScreenId"] = "projecten-bewerken";
                model.Users = GetOrderedUsers();
                SetEditBreadcrumbV2(model);
                return View(ViewData["UseGlV2Layout"] as bool? == true ? "EditV2" : "Edit", model);
            }

            // Routeberekening bij wijziging coördinatieproject-instellingen
            if (model.Project.CoordinationIssuerCompanyId.HasValue && model.SelectedPostalcode > 0)
            {
                var (distKm, durSec) = await _projectService.CalculateRouteAsync(
                    model.Project.CoordinationIssuerCompanyId.Value,
                    model.SelectedPostalcode);
                if (distKm.HasValue)
                {
                    model.Project.ProjectDistanceKm    = distKm;
                    model.Project.RouteDurationSeconds = durSec;
                }
            }

            if (model.StandardFotoUpload != null && model.StandardFotoUpload.Length > 0)
            {
                var stdFilename = await ProcessStandardFotoUploadAsync(model.StandardFotoUpload);
                if (stdFilename != null)
                    model.Project.StandardFotoName = stdFilename;
                else
                    AddMessage("warning", "Standaard foto kon niet worden opgeslagen.", "Waarschuwing");
            }

            var service = _projectService;
            var response = service.InsertUpdate(model.Project);

            if (response.Success)
            {
                var projectId = model.Project.Id;

                await BewaarOudeSlugAsync(projectId, oudeSlug, model.Project.Slug);

                // Sla contract schijven op
                service.SaveContractSlices(projectId, model.ContractSlices?.Select(s => new ProjectContractSliceBO
                {
                    Id = s.Id, // behoudt factuurkoppeling/Progress; de lijstpositie wordt de SortOrder
                    Description = s.Description,
                    Percentage = s.Percentage
                }).ToList() ?? new List<ProjectContractSliceBO>());

                // Makelaars van het project (tabblad Partners van het nieuwe scherm)
                if (model.BrokersPosted)
                    await HttpContext.RequestServices.GetRequiredService<CPMCore.Services.Contacten.CrmContactService>().SaveProjectBrokersAsync(projectId, model.BrokerIds ?? new List<int>());

                // Website-inhoud (enkel wanneer het formulier ze meestuurt: het oude scherm wist ze niet)
                if (model.Website?.Present == true)
                {
                    // Nog geen kaartpunt: automatisch uit het adres van het project (stil, mislukt = leeg laten)
                    if (string.IsNullOrWhiteSpace(model.Website.LocationLat) && string.IsNullOrWhiteSpace(model.Website.LocationLng))
                    {
                        try
                        {
                            var geo = await GeocodeProjectAddressAsync(model.Project);
                            if (geo != null)
                            {
                                model.Website.LocationLat = geo.Value.Lat.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture);
                                model.Website.LocationLng = geo.Value.Lon.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture);
                            }
                        }
                        catch { /* geen kaartpunt: kan later handmatig of via de knop */ }
                    }
                    service.SaveProjectWebsite(projectId, model.Website);
                }

                // Sla uurtarieven op
                service.SaveProjectHourlyRates(projectId, model.HourlyRates?.Select(r => new ProjectHourlyRateBO
                {
                    UserId = r.UserId,
                    HourlyRate = r.HourlyRate
                }).ToList() ?? new List<ProjectHourlyRateBO>());

                AddMessage("success", $"{model.Project.Name} is bijgewerkt", "Geslaagd!");
                return RedirectToAction("Detail", new { projectid = model.Project.Id });
            }

            AddMessage("error", $"{model.Project.Name} is NIET bijgewerkt", "Fout!");

            FillInAddSelectListsDetailEdit(model);
            FillInAvailableUsers(model);
            ViewData["HelpScreenId"] = "projecten-bewerken";
            model.Users = GetOrderedUsers();
            SetEditBreadcrumbV2(model);
            return View(ViewData["UseGlV2Layout"] as bool? == true ? "EditV2" : "Edit", model);
        }

        // De slug wordt bij elk opslaan opnieuw gemaakt (naam + gemeente). Verandert hij, dan bewaren we de oude in
        // dbo.ProjectSlugHistory (migratie 148) zodat de website een oude link permanent doorverwijst. Keert een
        // project terug naar een eerdere slug, dan verdwijnt die uit de historiek (anders verwees hij naar zichzelf).
        // Mislukt dit (bv. tabel nog niet aangemaakt), dan loopt het opslaan van het project gewoon door.
        private async Task BewaarOudeSlugAsync(int projectId, string oudeSlug, string nieuweSlug)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(nieuweSlug))
                    await _db.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM dbo.ProjectSlugHistory WHERE Slug = {nieuweSlug.ToLowerInvariant()}");
                if (!string.IsNullOrWhiteSpace(oudeSlug) && !string.Equals(oudeSlug, nieuweSlug, StringComparison.OrdinalIgnoreCase))
                    await _db.Database.ExecuteSqlInterpolatedAsync($@"IF NOT EXISTS (SELECT 1 FROM dbo.ProjectSlugHistory WHERE Slug = {oudeSlug.ToLowerInvariant()})
                        INSERT INTO dbo.ProjectSlugHistory (ProjectId, Slug) VALUES ({projectId}, {oudeSlug.ToLowerInvariant()})");
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Oude slug van project {ProjectId} niet bewaard (migratie 148 gedraaid?)", projectId);
            }
        }

        // Herweergave na een mislukte Edit-POST: de gl-v2-view heeft de kruimel (tot de projectnaam) en
        // het eenhedenaantal voor het dossiermenu opnieuw nodig — de GET zet ze, de POST niet.
        private void SetEditBreadcrumbV2(EditProjectDetail model)
        {
            if (ViewData["UseGlV2Layout"] as bool? != true) return;
            var pid = model.Project.Id;
            var home = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var list = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten") { Parent = home };
            ViewData["BreadcrumbNode"] = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", model.Project.Name ?? "Project")
            {
                Parent = list,
                RouteValues = new { projectid = pid }
            };
            ViewData["ProjectUnitCount"] = _db.Set<DALCore.Models.Units>().Count(u => u.ProjectId == pid);
            ViewData["WebsiteUnits"] = LoadWebsiteUnits(pid);
            model.Docs = _projectService.GetProjectDocs(pid).Values;
            var ps = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            ViewBag.CanWriteProject = ps.HasWrite(PermissionCodes.ProjectsDetail);
        }
        // Adres van het project -> coördinaat (OpenStreetMap Nominatim), met afnemend nauwkeurige pogingen
        private static async Task<(double Lat, double Lon, string? Label)?> GeocodeProjectAddressAsync(BOCore.ProjectBO p)
        {
            var postcode = p.Postalcode?.Postcode; var gemeente = p.Postalcode?.Gemeente;
            var street = $"{p.Street} {p.HouseNumber}".Trim();
            var attempts = new[]
            {
                string.Join(", ", new[] { street, $"{postcode} {gemeente}".Trim(), "België" }.Where(x => !string.IsNullOrWhiteSpace(x))),
                string.Join(", ", new[] { p.Street, $"{postcode} {gemeente}".Trim(), "België" }.Where(x => !string.IsNullOrWhiteSpace(x))),
                string.Join(", ", new[] { $"{postcode} {gemeente}".Trim(), "België" }.Where(x => !string.IsNullOrWhiteSpace(x)))
            }.Distinct().Where(x => x.Length > 8);
            foreach (var a in attempts)
            {
                var g = await ServiceCore.Helpers.GeocodingHelper.GeocodeAsync(a);
                if (g != null) return (g.Lat, g.Lon, g.DisplayName);
                await Task.Delay(1100); // Nominatim: max 1 aanvraag per seconde
            }
            return null;
        }

        // Knop "Zoek via adres" in de tab SEO & website (blok Ligging)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GeocodeWebsiteLocation(int projectId)
        {
            var response = _projectService.GetProjectByID(projectId);
            if (!response.Success || response.Value == null) return Json(new { ok = false, error = "Project niet gevonden." });
            var geo = await GeocodeProjectAddressAsync(response.Value);
            if (geo == null) return Json(new { ok = false, error = "Dit adres werd niet gevonden. Controleer straat, huisnummer en gemeente van het project, of vul het kaartpunt zelf in." });
            return Json(new
            {
                ok = true,
                lat = geo.Value.Lat.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture),
                lng = geo.Value.Lon.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture),
                label = geo.Value.Label
            });
        }

        // Knop "Voorzieningen voorstellen": scholen, winkels, openbaar vervoer, groen en sport in de buurt (OpenStreetMap)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuggestWebsitePois(string lat, string lng)
        {
            if (!double.TryParse((lat ?? "").Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var la) ||
                !double.TryParse((lng ?? "").Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var lo))
                return Json(new { ok = false, error = "Vul eerst het kaartpunt van het project in." });
            try
            {
                var pois = await ServiceCore.Helpers.PoiSuggester.SuggestAsync(la, lo);
                return Json(new
                {
                    ok = true,
                    items = pois.Select(p => new
                    {
                        category = p.Category,
                        name = p.Name,
                        lat = p.Lat.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture),
                        lng = p.Lng.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture),
                        distance = p.Distance,
                        time = p.Time
                    })
                });
            }
            catch (Exception)
            {
                return Json(new { ok = false, error = "De voorzieningen konden niet opgehaald worden (de kaartdienst antwoordt niet). Probeer het later opnieuw of voeg ze zelf toe." });
            }
        }

        // Woningen (eenheidstype 2) van het project voor de projectkaart-editor (omtrek per eenheid).
        private List<IdNameBO> LoadWebsiteUnits(int projectId) =>
            _db.Set<DALCore.Models.Units>()
                .Where(u => u.ProjectId == projectId && u.TypeId == 2)
                .OrderBy(u => u.Name)
                .Select(u => new IdNameBO { ID = u.Id, Display = u.Name })
                .ToList();

        private async Task<string?> ProcessStandardFotoUploadAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;
            if (!_validImageTypes.Contains(file.ContentType)) return null;

            var ts       = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
            var tempRoot = Path.Combine(Path.GetTempPath(), "cpmcore-pictures");
            Directory.CreateDirectory(tempRoot);

            var rawPath  = Path.Combine(tempRoot, $"std_raw_{ts}{Path.GetExtension(file.FileName)}");
            var path447  = Path.Combine(tempRoot, $"std_447_{ts}.webp");
            var path800  = Path.Combine(tempRoot, $"std_800_{ts}.webp");
            var pathFull = Path.Combine(tempRoot, $"std_full_{ts}.webp");
            var webpName = $"std_{ts}.webp";

            try
            {
                using (var stream = System.IO.File.Create(rawPath))
                    await file.CopyToAsync(stream);

                System.IO.File.Copy(rawPath, path447,  overwrite: true);
                System.IO.File.Copy(rawPath, path800,  overwrite: true);
                System.IO.File.Copy(rawPath, pathFull, overwrite: true);

                ScaleAndCropImage(path447, 447, 447);
                ScaleAndCropImage(path800, 800, 800);
                ScaleImage(pathFull, 1280, 960);

                path447  = Path.ChangeExtension(path447,  ".webp");
                path800  = Path.ChangeExtension(path800,  ".webp");
                pathFull = Path.ChangeExtension(pathFull, ".webp");

                var uploadFull = await UploadAssetFileToStorageAsync(pathFull, "pictures",     webpName, "image/webp");
                var upload447  = await UploadAssetFileToStorageAsync(path447,  "pictures/447", webpName, "image/webp");
                var upload800  = await UploadAssetFileToStorageAsync(path800,  "pictures/800", webpName, "image/webp");

                if (string.IsNullOrWhiteSpace(uploadFull) || string.IsNullOrWhiteSpace(upload447) || string.IsNullOrWhiteSpace(upload800))
                    return null;

                return webpName;
            }
            finally
            {
                TryDeleteTempFile(rawPath);
                TryDeleteTempFile(path447);
                TryDeleteTempFile(path800);
                TryDeleteTempFile(pathFull);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadProjectStandardFoto(int projectId, IFormFile file)
        {
            var filename = await ProcessStandardFotoUploadAsync(file);
            if (filename == null)
                return Json(new { success = false, error = "Upload mislukt of ongeldig bestandstype (jpg/png/webp vereist)." });

            var response = _projectService.GetProjectByID(projectId);
            if (!response.Success || response.Value == null)
                return Json(new { success = false, error = "Project niet gevonden." });

            var project = response.Value;
            project.StandardFotoName = filename;
            _projectService.InsertUpdate(project);

            return Json(new { success = true, filename, url = Configuration["URL:ImageWebUrl"] + "pictures/447/" + filename });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveProjectStandardFoto(int projectId)
        {
            var response = _projectService.GetProjectByID(projectId);
            if (!response.Success || response.Value == null)
                return Json(new { success = false, error = "Project niet gevonden." });

            var project = response.Value;
            project.StandardFotoName = null;
            _projectService.InsertUpdate(project);

            return Json(new { success = true });
        }

        private IEnumerable<CpmUserOption> GetOrderedUsers()
        {
            // Alle actieve interne medewerkers (interne gebruiker = geen
            // UserCompanyAccess, d.w.z. geen externe aannemer-/leverancierslogin).
            // Vroeger beperkt tot wie een PermissionPerUser-rij had — dat sloot
            // geldige medewerkers (bv. verkoopverantwoordelijken) ten onrechte uit.
            var externeIds = CPMCore.Services.ExterneGebruikers.Ids(_db);
            var users = _db.Users
                .AsNoTracking()
                .Where(u => u.IsActive && !externeIds.Contains(u.Id))
                .OrderBy(user => user.Familienaam)
                .ThenBy(user => user.Voornaam)
                .Select(user => new
                {
                    user.UserId,
                    user.Voornaam,
                    user.Familienaam
                })
                .ToList();

            return users.Select(user => new CpmUserOption
            {
                Id = user.UserId ?? string.Empty,
                DisplayName = string.Join(' ', new[] { user.Voornaam, user.Familienaam }
                        .Where(value => !string.IsNullOrWhiteSpace(value)))
            })
                .ToList();
        }


    }
}
