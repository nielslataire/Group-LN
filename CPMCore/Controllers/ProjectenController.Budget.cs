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
    /// <summary>Budget-wizard (BudgetIndex t/m DownloadBudgetExcel). Opgesplitst uit ProjectenController.cs (okt. 2026, "views/controllers/models structureren") — views in Views/Projecten/Budget/. Zelfde partial class: alle private velden/services van ProjectenController.cs blijven gewoon bruikbaar.</summary>
    public partial class ProjectenController
    {
        // ── Budget Wizard ────────────────────────────────────────────────────

        /// <summary>
        /// Zet topbar-titel + volledige broodkruimel voor een budgetpagina.
        /// Zonder versie: Home / Projecten / {projectnaam} / Budgetten / {stap}.
        /// Met versie:    … / Budgetten / {versie} / {stap}.
        /// </summary>
        private void SetBudgetPageContext(int projectId, string projectName, string stepAction, string stepLabel,
            object stepRoute = null, int? versieId = null, string versieLabel = null)
        {
            var naam = string.IsNullOrWhiteSpace(projectName) ? "Project" : projectName;

            var bcHome = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var bcProjecten = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten") { Parent = bcHome };
            var bcDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", naam)
            {
                Parent = bcProjecten,
                RouteValues = new { projectid = projectId }
            };

            SmartBreadcrumbs.Nodes.MvcBreadcrumbNode current;
            if (stepAction == nameof(BudgetIndex))
            {
                current = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("BudgetIndex", "Projecten", "Budgetten")
                {
                    Parent = bcDetail,
                    RouteValues = new { projectId }
                };
            }
            else
            {
                SmartBreadcrumbs.Nodes.MvcBreadcrumbNode parent = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("BudgetIndex", "Projecten", "Budgetten")
                {
                    Parent = bcDetail,
                    RouteValues = new { projectId }
                };

                if (versieId.HasValue)
                {
                    parent = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("BudgetGegevens", "Projecten",
                        string.IsNullOrWhiteSpace(versieLabel) ? $"Versie {versieId.Value}" : versieLabel)
                    {
                        Parent = parent,
                        RouteValues = new { versieId = versieId.Value }
                    };
                }

                current = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode(stepAction, "Projecten", stepLabel)
                {
                    Parent = parent,
                    RouteValues = stepRoute
                };
            }

            ViewData["BreadcrumbNode"] = current;
            SetPageHeader("bx bx-euro", string.IsNullOrWhiteSpace(projectName) ? stepLabel : $"{projectName} — {stepLabel}");
        }

        [HttpGet]
        public async Task<IActionResult> BudgetIndex(int projectId, int? vergelijk = null)
        {
            var projectNaamLite = _projectService.GetProjectNameById(projectId);
            if (string.IsNullOrEmpty(projectNaamLite)) return NotFound();

            var mastersResponse = _budgetService.GetBudgetMasters(projectId);

            var model = new BudgetIndexModel
            {
                ProjectId    = projectId,
                ProjectName  = projectNaamLite,
                BudgetMasters = mastersResponse.Success ? mastersResponse.Values : new List<BudgetMasterBO>()
            };

            SetBudgetPageContext(model.ProjectId, model.ProjectName, nameof(BudgetIndex), "Budgetten");
            if (GebruikGlV2)
            {
                ViewData["HelpScreenId"] = "budget-index";
                ViewData["VergelijkVoorselectie"] = vergelijk;   // opent de vergelijkmodal met deze versie aangevinkt
                await VulBudgetIndexV2Async(model);
                return View("BudgetIndexV2", model);
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult BudgetMasterAanmaken(int projectId)
        {
            var projectNaamLite = _projectService.GetProjectNameById(projectId);
            if (string.IsNullOrEmpty(projectNaamLite)) return NotFound();

            var model = new BudgetMasterAanmakenModel
            {
                ProjectId   = projectId,
                ProjectName = projectNaamLite
            };

            SetBudgetPageContext(model.ProjectId, model.ProjectName, nameof(BudgetMasterAanmaken), "Nieuw budget", new { projectId = model.ProjectId });
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BudgetMasterAanmaken(BudgetMasterAanmakenModel model)
        {
            if (!ModelState.IsValid)
            {
                // gl-v2: terug naar het overzicht met de reden, niet naar de klassieke pagina
                if (GebruikGlV2)
                {
                    TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).DefaultIfEmpty("Het budget kon niet aangemaakt worden."));
                    return RedirectToAction(nameof(BudgetIndex), new { projectId = model.ProjectId });
                }
                SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Budgetmaster aanmaken");
                return View(model);
            }

            var userId = _db.Users.FirstOrDefault(u => u.Email == User.Identity.Name)?.Id ?? 0;

            var bo = new BudgetMasterBO
            {
                ProjectId   = model.ProjectId,
                Naam        = model.Naam,
                Omschrijving = model.Omschrijving
            };

            var response = _budgetService.CreateBudgetMaster(bo, userId);
            if (!response.Success)
            {
                foreach (var msg in response.Messages.Where(m => m.Type == MessageType.Error))
                    ModelState.AddModelError(string.Empty, msg.Message);
                if (GebruikGlV2) { TempData["Error"] = string.Join(" ", response.Messages.Select(m => m.Message)); return RedirectToAction(nameof(BudgetIndex), new { projectId = model.ProjectId }); }
                SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Budgetmaster aanmaken");
                return View(model);
            }

            var versieId = response.InsertedId;

            // 39l "Meteen actief budget maken": zonder die keuze blijft het huidige actieve budget actief (het eerste budget van een project is wel meteen actief).
            var nieuweVersie = _db.BudgetVersie.AsNoTracking().FirstOrDefault(x => x.Id == versieId);
            if (nieuweVersie != null)
            {
                var nieuwMaster = _db.BudgetMaster.FirstOrDefault(m => m.Id == nieuweVersie.BudgetMasterId);
                var andere = _db.BudgetMaster.Where(m => m.ProjectId == model.ProjectId && m.Id != nieuweVersie.BudgetMasterId).ToList();
                if (nieuwMaster != null && andere.Count > 0)
                {
                    nieuwMaster.IsActief = model.ActiefMaken;
                    if (model.ActiefMaken) foreach (var m in andere) m.IsActief = false;
                    _db.SaveChanges();
                }
            }

            // 39l "Nieuw budget — leeg of als kopie van een bestaand budget": enkel de aangevinkte stappen komen mee, de rest begint leeg.
            var stappen = model.OvernemenIngevuld
                ? new HashSet<string>((model.Overnemen ?? new List<string>()).Where(k => ServiceCore.BudgetWizardService.KopieStappen.Contains(k)))
                : null;
            if (model.KopieVanVersieId is > 0)
            {
                var kopie = _budgetService.KopieerVersieInhoud(model.KopieVanVersieId.Value, versieId, stappen);
                if (!kopie.Success) TempData["Error"] = "Budget aangemaakt, maar de kopie mislukte: " + kopie.Messages.FirstOrDefault()?.Message;
            }

            // EENHEDEN: een leeg budget (of een kopie zonder oppervlaktes) krijgt de eenheden van het project, tenzij je "leeg" kiest.
            var oppervlaktesGekopieerd = model.KopieVanVersieId is > 0 && (stappen == null || stappen.Contains("oppervlaktes"));
            if (!oppervlaktesGekopieerd && !string.Equals(model.EenhedenBron, "leeg", StringComparison.OrdinalIgnoreCase))
                _budgetService.SeedOppervlaktesUitProject(versieId, model.ProjectId);

            // INDEX: standaard de nieuwste S- en I-index; "bron" houdt die van de gekopieerde versie (enkel zinvol als de gegevens meekomen).
            if (!string.Equals(model.IndexBron, "bron", StringComparison.OrdinalIgnoreCase) || !(model.KopieVanVersieId is > 0 && (stappen == null || stappen.Contains("gegevens"))))
            {
                var gegevens = _db.BudgetGegevens.FirstOrDefault(x => x.BudgetVersieId == versieId);
                if (gegevens != null)
                {
                    var s = _bouwIndex.GetActieveIndexAsync("S").GetAwaiter().GetResult();
                    var i = _bouwIndex.GetActieveIndexAsync("I2021").GetAwaiter().GetResult();
                    gegevens.SIndexHuidig = s; gegevens.IIndexHuidig = i;
                    if ((gegevens.SIndexStart ?? 0m) == 0m) gegevens.SIndexStart = s;
                    if ((gegevens.IIndexStart ?? 0m) == 0m) gegevens.IIndexStart = i;
                    _db.SaveChanges();
                }
            }

            return RedirectToAction(nameof(BudgetGegevens), new { versieId });
        }

        [HttpGet]
        public async Task<IActionResult> BudgetGegevens(int versieId)
        {
            var versieEntity = _uow.BudgetVersies.GetNoTracking()
                .Where(v => v.Id == versieId)
                .Include(v => v.BudgetMaster)
                .SingleOrDefault();

            if (versieEntity == null)
                return NotFound();

            var projectNaamLite = _projectService.GetProjectNameById(versieEntity.ProjectId);
            if (string.IsNullOrEmpty(projectNaamLite)) return NotFound();

            var gegevensResponse = _budgetService.GetBudgetGegevens(versieId);
            var gegevens = gegevensResponse.Success ? gegevensResponse.Value : new BudgetGegevensBO();

            if (gegevens.SIndexHuidig == null || gegevens.SIndexHuidig == 0)
                gegevens.SIndexHuidig = await _bouwIndex.GetActieveIndexAsync("S");
            if (gegevens.IIndexHuidig == null || gegevens.IIndexHuidig == 0)
                gegevens.IIndexHuidig = await _bouwIndex.GetActieveIndexAsync("I2021");

            var bouwheerOptions = new List<SelectListItem>
            {
                new SelectListItem("— geen —", "")
            };
            var companyList = _uow.CompanyInfo.GetNoTracking()
                .OrderBy(c => c.BedrijfsNaam)
                .Select(c => new { c.CompanyId, c.BedrijfsNaam })
                .ToList();
            bouwheerOptions.AddRange(companyList.Select(c => new SelectListItem(c.BedrijfsNaam, c.CompanyId.ToString())));

            var versieBO = new BudgetVersieBO
            {
                Id           = versieEntity.Id,
                BudgetMasterId = versieEntity.BudgetMasterId,
                ProjectId    = versieEntity.ProjectId,
                Versienummer = versieEntity.Versienummer,
                VersieNaam   = versieEntity.VersieNaam,
                Status       = versieEntity.Status,
                IsHuidig     = versieEntity.IsHuidig,
                CreatedAt    = versieEntity.CreatedAt
            };

            var formulaCtx = await _formulaService.BuildContextAsync(versieId, gegevens);
            var formulaVoorstellingen = _formulaService.BerekenAlle(formulaCtx);

            var model = new BudgetGegevensModel
            {
                VersieId      = versieId,
                MasterId      = versieEntity.BudgetMasterId,
                ProjectId     = versieEntity.ProjectId,
                ProjectName   = projectNaamLite,
                VersieLabel   = versieBO.VersieLabel,
                VersieStatus  = versieEntity.Status,
                MasterNaam    = versieEntity.BudgetMaster?.Naam,
                VersieCreatedAt = versieEntity.CreatedAt,
                Gegevens      = gegevens,
                BouwheerOptions = bouwheerOptions,
                FormulaVoorstellingen = formulaVoorstellingen
            };

            ViewBag.Breadcrumbs = new List<Breadcrumb>
            {
                new Breadcrumb("Home",      nameof(HomeController.Index),        "Home",       true),
                new Breadcrumb("Projecten", nameof(ProjectenController.Index),   "Projecten",  true),
                new Breadcrumb("Detail",    nameof(ProjectenController.Detail),  "Projecten",  true),
                new Breadcrumb("Budgetten", nameof(BudgetIndex),                 "Projecten",  true),
                new Breadcrumb("Gegevens",  nameof(BudgetGegevens),              "Projecten",  false),
            };

            SetBudgetPageContext(model.ProjectId, model.ProjectName, nameof(BudgetGegevens), "Gegevens", new { versieId }, versieId: versieId, versieLabel: model.VersieLabel);
            if (GebruikGlV2)
            {
                await PrepareWizardV2(versieId, 1);
                // Peildatum + bron van de gekozen indexwaarde (39b: "peildatum 01/09/2026 · bron FOD Economie")
                string IndexInfo(string type, decimal? waarde)
                {
                    if (!waarde.HasValue) return "";
                    var rij = ServiceCore.Budget.BudgetControleService.ZoekIndexRij(_uow.BouwIndex.GetNoTracking().Where(x => x.IndexType == type).ToList(), waarde.Value);
                    if (rij == null) return "handmatig ingevuld";
                    var peil = rij.GeldigVanaf?.ToString("dd/MM/yyyy") ?? (rij.Jaar.HasValue ? (rij.Maand.HasValue ? $"{rij.Maand:00}/{rij.Jaar}" : rij.Jaar.ToString()) : null);
                    return string.Join(" · ", new[] { peil != null ? "peildatum " + peil : null, string.IsNullOrWhiteSpace(rij.Bron) ? null : "bron " + rij.Bron }.Where(x => x != null));
                }
                ViewData["SIndexInfo"] = IndexInfo("S", gegevens.SIndexHuidig);
                ViewData["IIndexInfo"] = IndexInfo("I2021", gegevens.IIndexHuidig);
                ViewData["PoortWaarschuwing"] = await HttpContext.RequestServices.GetRequiredService<ServiceCore.Budget.BudgetActivityFormuleService>().IsPoortWaarschuwingAsync(versieId);
                return View("BudgetGegevensV2", model);
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BudgetGegevens(BudgetGegevensModel model, string submitAction)
        {
            if (!ModelState.IsValid)
            {
                SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Budget gegevens");
                return View(model);
            }

            var response = _budgetService.SaveBudgetGegevens(model.Gegevens, model.VersieId);
            if (!response.Success)
            {
                foreach (var msg in response.Messages.Where(m => m.Type == MessageType.Error))
                    ModelState.AddModelError(string.Empty, msg.Message);
                SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Budget gegevens");
                return View(model);
            }

            if (submitAction == "next")
                return RedirectToAction(nameof(BudgetOppervlaktes), new { versieId = model.VersieId });

            return RedirectToAction(nameof(BudgetGegevens), new { versieId = model.VersieId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BudgetGegevensOpslaan(BudgetGegevensModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false });

            var response = _budgetService.SaveBudgetGegevens(model.Gegevens, model.VersieId);
            return Json(new { success = response.Success });
        }

        // ── BudgetOppervlaktes ────────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> BudgetOppervlaktes(int versieId)
        {
            var versieEntity = _uow.BudgetVersies.GetNoTracking()
                .Where(v => v.Id == versieId)
                .Include(v => v.BudgetMaster)
                .SingleOrDefault();

            if (versieEntity == null) return NotFound();

            var projectNaamLite = _projectService.GetProjectNameById(versieEntity.ProjectId);
            if (string.IsNullOrEmpty(projectNaamLite)) return NotFound();

            var rijResp     = _budgetService.GetBudgetOppervlaktes(versieId);
            var totaalResp  = _budgetService.GetBudgetOppervlaktesTotaal(versieId);

            var groupOptions = new List<SelectListItem> { new SelectListItem("— kies type —", "") };
            var dbGroupTypes = _uow.UnitGroupTypes.GetNoTracking()
                .Where(g => g.Selectable)
                .OrderBy(g => g.Name == "Wooneenheid" ? 0 : 1)
                .ThenBy(g => g.Name)
                .Select(g => new { g.Id, g.Name })
                .ToList();
            groupOptions.AddRange(dbGroupTypes.Select(g => new SelectListItem(g.Name, g.Id.ToString())));

            var allTypesBos = _uow.UnitTypes.GetNoTracking()
                .Where(t => t.Selectable != false)
                .Select(t => new UnitTypeBO { Id = t.Id, Name = t.Name, Shortcode = t.Shortcode, GroupId = t.GroupId })
                .ToList();

            var versieBO = new BudgetVersieBO
            {
                Id           = versieEntity.Id,
                BudgetMasterId = versieEntity.BudgetMasterId,
                ProjectId    = versieEntity.ProjectId,
                Versienummer = versieEntity.Versienummer,
                VersieNaam   = versieEntity.VersieNaam,
                Status       = versieEntity.Status,
                IsHuidig     = versieEntity.IsHuidig,
                CreatedAt    = versieEntity.CreatedAt
            };

            var model = new BudgetOppervlaktesModel
            {
                VersieId    = versieId,
                MasterId    = versieEntity.BudgetMasterId,
                ProjectId   = versieEntity.ProjectId,
                ProjectName = projectNaamLite,
                VersieLabel = versieBO.VersieLabel,
                MasterNaam  = versieEntity.BudgetMaster?.Naam,
                Rijen       = rijResp.Success ? rijResp.Values : new List<BudgetOppervlaktesBO>(),
                Totalen     = totaalResp.Success ? totaalResp.Value : new BudgetOppervlaktesTotaalBO(),
                GroupTypes  = groupOptions,
                AllTypes    = allTypesBos
            };

            ViewBag.Breadcrumbs = new List<Breadcrumb>
            {
                new Breadcrumb("Home",          nameof(HomeController.Index),       "Home",       true),
                new Breadcrumb("Projecten",     nameof(ProjectenController.Index),  "Projecten",  true),
                new Breadcrumb("Detail",        nameof(ProjectenController.Detail), "Projecten",  true),
                new Breadcrumb("Budgetten",     nameof(BudgetIndex),                "Projecten",  true),
                new Breadcrumb("Oppervlaktes",  nameof(BudgetOppervlaktes),         "Projecten",  false),
            };

            SetBudgetPageContext(model.ProjectId, model.ProjectName, nameof(BudgetOppervlaktes), "Oppervlaktes", new { versieId }, versieId: versieId, versieLabel: model.VersieLabel);
            if (GebruikGlV2)
            {
                await PrepareWizardV2(versieId, 2);
                ViewData["Factoren"] = _budgetService.GetVmswFactoren(versieId);
                return View("BudgetOppervlaktesV2", model);
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult BudgetOppervlaktesRijToevoegen(int versieId, string eenheidNaam, int? groupTypeId, int? typeId, bool v2 = false)
        {
            var rij = new BudgetOppervlaktesBO
            {
                BudgetVersieId  = versieId,
                EenheidNaam     = eenheidNaam ?? "",
                UnitGroupTypeId = groupTypeId,
                UnitTypeId      = typeId
            };

            if (groupTypeId.HasValue)
            {
                var grp = _uow.UnitGroupTypes.GetNoTracking().SingleOrDefault(g => g.Id == groupTypeId.Value);
                rij.GroupTypeName = grp?.Name;
            }
            if (typeId.HasValue)
            {
                var tp = _uow.UnitTypes.GetNoTracking().SingleOrDefault(t => t.Id == typeId.Value);
                rij.TypeName      = tp?.Name;
                rij.TypeShortcode = tp?.Shortcode;
            }

            var response = _budgetService.AddBudgetOppervlaktesRij(rij, versieId);
            if (!response.Success)
                return BadRequest(response.Messages.FirstOrDefault()?.Message);

            rij.Id = response.InsertedId;
            if (v2)
            {
                rij.Factoren = _budgetService.GetVmswFactoren(versieId);
                ViewData["GroupTypes"] = _uow.UnitGroupTypes.GetNoTracking().Where(g => g.Selectable).OrderBy(g => g.Name == "Wooneenheid" ? 0 : 1).ThenBy(g => g.Name).Select(g => new SelectListItem(g.Name, g.Id.ToString())).ToList();
                ViewData["AllTypes"] = _uow.UnitTypes.GetNoTracking().Where(t => t.Selectable != false).Select(t => new UnitTypeBO { Id = t.Id, Name = t.Name, Shortcode = t.Shortcode, GroupId = t.GroupId }).ToList();
                return PartialView("~/Views/Projecten/Budget/V2/_BwOppRij.cshtml", rij);
            }
            return PartialView("Partials/_BudgetOppervlaktesRij", rij);
        }

        [HttpPost]
        public IActionResult BudgetOppervlaktesRijOpslaan([FromBody] BudgetOppervlaktesRijModel model)
        {
            var bo = new BudgetOppervlaktesBO
            {
                Id                      = model.RijId,
                BudgetVersieId          = model.VersieId,
                EenheidNaam             = model.EenheidNaam ?? "",
                UnitGroupTypeId         = model.UnitGroupTypeId,
                UnitTypeId              = model.UnitTypeId,
                BewoonbareOpp           = model.BewoonbareOpp,
                Tuin                    = model.Tuin,
                TerrasPrefab            = model.TerrasPrefab,
                TerrasGelijkvloers      = model.TerrasGelijkvloers,
                Dakterras               = model.Dakterras,
                GaragesParkingsBovenGr  = model.GaragesParkingsBovenGr,
                GarBergOndergronds      = model.GarBergOndergronds,
                BergGelijkvloers        = model.BergGelijkvloers,
                Carports                = model.Carports,
                Poorten                 = (int)Math.Max(0m, Math.Round(model.Poorten)),
                DoorritGVL              = model.DoorritGVL,
                Zolder                  = model.Zolder,
                GemeenschappelijkeDelen = model.GemeenschappelijkeDelen,
                Wegenis                 = model.Wegenis,
                Grondopp                = model.Grondopp,
                GrondoppAgrarisch       = model.GrondoppAgrarisch
            };

            var response = _budgetService.UpdateBudgetOppervlaktesRij(bo);
            if (!response.Success)
                return Json(new { success = false, error = response.Messages.FirstOrDefault()?.Message });

            var totalen = _budgetService.GetBudgetOppervlaktesTotaal(model.VersieId);
            var t = totalen.Value ?? new BudgetOppervlaktesTotaalBO();

            return Json(new
            {
                success           = true,
                oppGereduceerd    = bo.OppGereduceerd,
                formula           = bo.FormulaOppGereduceerd,
                totalen = new
                {
                    aantalWooneenheden    = t.AantalWooneenheden,
                    aantalParkeerplaatsen = t.AantalParkeerplaatsen,
                    aantalCommercieel     = t.AantalCommercieel,
                    aantalTotaal          = t.AantalTotaal,
                    totaalBewoonbaar      = t.TotaalBewoonbaar,
                    totaalGereduceerd     = t.TotaalGereduceerd,
                    gemiddeldeM2PerEenheid = t.GemiddeldeM2PerEenheid,
                    totaalGrondopp        = t.TotaalGrondopp
                }
            });
        }

        [HttpPost]
        public IActionResult BudgetOppervlaktesRijVerwijderen(int rijId, int versieId)
        {
            var response = _budgetService.DeleteBudgetOppervlaktesRij(rijId, versieId);
            if (!response.Success)
                return Json(new { success = false, error = response.Messages.FirstOrDefault()?.Message });

            var totalen = _budgetService.GetBudgetOppervlaktesTotaal(versieId);
            var t = totalen.Value ?? new BudgetOppervlaktesTotaalBO();

            return Json(new
            {
                success = true,
                totalen = new
                {
                    aantalWooneenheden    = t.AantalWooneenheden,
                    aantalParkeerplaatsen = t.AantalParkeerplaatsen,
                    aantalCommercieel     = t.AantalCommercieel,
                    aantalTotaal          = t.AantalTotaal,
                    totaalBewoonbaar      = t.TotaalBewoonbaar,
                    totaalGereduceerd     = t.TotaalGereduceerd,
                    gemiddeldeM2PerEenheid = t.GemiddeldeM2PerEenheid,
                    totaalGrondopp        = t.TotaalGrondopp
                }
            });
        }

        [HttpPost]
        public IActionResult BudgetOppervlaktesVolgorde(int versieId, [FromBody] int[] orderedIds)
        {
            var response = _budgetService.ReorderBudgetOppervlaktes(orderedIds?.ToList() ?? new List<int>(), versieId);
            return Json(new { success = response.Success });
        }

        [HttpPost]
        public IActionResult BudgetNieuweVersie(int masterId, string versieNaam, string notitie)
        {
            var userId = _db.Users.FirstOrDefault(u => u.Email == User.Identity.Name)?.Id ?? 0;
            var response = _budgetService.CreateNieuweVersie(masterId, versieNaam, notitie, userId);

            var versienummer = 0;
            if (response.Success)
            {
                var versie = _uow.BudgetVersies.GetNoTracking()
                    .SingleOrDefault(v => v.Id == response.InsertedId);
                versienummer = versie?.Versienummer ?? 0;
            }

            return Json(new { success = response.Success, newVersieId = response.InsertedId, versienummer });
        }

        [HttpPost]
        public IActionResult BudgetVersieActiveren(int versieId)
        {
            var response = _budgetService.ActiveerVersie(versieId);
            return Json(new { success = response.Success });
        }

        // ── BudgetSanitair ────────────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> BudgetSanitair(int versieId)
        {
            var versieEntity = _uow.BudgetVersies.GetNoTracking()
                .Where(v => v.Id == versieId)
                .Include(v => v.BudgetMaster)
                .SingleOrDefault();

            if (versieEntity == null) return NotFound();

            var projectNaamLite = _projectService.GetProjectNameById(versieEntity.ProjectId);
            if (string.IsNullOrEmpty(projectNaamLite)) return NotFound();

            _budgetService.SyncSanitairVanOppervlaktes(versieId);

            var rijResp    = _budgetService.GetBudgetSanitair(versieId);
            var totaalResp = _budgetService.GetBudgetSanitairTotaal(versieId);

            var versieBO = new BudgetVersieBO
            {
                Id             = versieEntity.Id,
                BudgetMasterId = versieEntity.BudgetMasterId,
                ProjectId      = versieEntity.ProjectId,
                Versienummer   = versieEntity.Versienummer,
                VersieNaam     = versieEntity.VersieNaam,
                Status         = versieEntity.Status,
                IsHuidig       = versieEntity.IsHuidig,
                CreatedAt      = versieEntity.CreatedAt
            };

            var model = new BudgetSanitairModel
            {
                VersieId    = versieId,
                MasterId    = versieEntity.BudgetMasterId,
                ProjectId   = versieEntity.ProjectId,
                ProjectName = projectNaamLite,
                VersieLabel = versieBO.VersieLabel,
                MasterNaam  = versieEntity.BudgetMaster?.Naam,
                Rijen       = rijResp.Success ? rijResp.Values : new List<BudgetSanitairBO>(),
                Totaal      = totaalResp.Success ? totaalResp.Value : new BudgetSanitairTotaalBO()
            };

            ViewBag.Breadcrumbs = new List<Breadcrumb>
            {
                new Breadcrumb("Home",       nameof(HomeController.Index),      "Home",       true),
                new Breadcrumb("Projecten",  nameof(ProjectenController.Index), "Projecten",  true),
                new Breadcrumb("Detail",     nameof(ProjectenController.Detail),"Projecten",  true),
                new Breadcrumb("Budgetten",  nameof(BudgetIndex),               "Projecten",  true),
                new Breadcrumb("Sanitair",   nameof(BudgetSanitair),            "Projecten",  false),
            };

            SetBudgetPageContext(model.ProjectId, model.ProjectName, nameof(BudgetSanitair), "Sanitair", new { versieId }, versieId: versieId, versieLabel: model.VersieLabel);
            if (GebruikGlV2) { await PrepareWizardV2(versieId, 3); return View("BudgetSanitairV2", model); }
            return View(model);
        }

        [HttpPost]
        public IActionResult BudgetSanitairRijToevoegen(int versieId, string eenheidNaam, int? unitTypeId)
        {
            var rij = new BudgetSanitairBO
            {
                BudgetVersieId = versieId,
                EenheidNaam    = eenheidNaam ?? "",
                UnitTypeId     = unitTypeId
            };

            var response = _budgetService.AddBudgetSanitairRij(rij, versieId);
            if (!response.Success)
                return BadRequest(response.Messages.FirstOrDefault()?.Message);

            rij.Id = response.InsertedId;
            return PartialView("Partials/_BudgetSanitairRij", rij);
        }

        [HttpPost]
        public IActionResult BudgetSanitairRijOpslaan([FromBody] BudgetSanitairRijModel model)
        {
            var bo = new BudgetSanitairBO
            {
                Id                  = model.RijId,
                BudgetVersieId      = model.VersieId,
                EenheidNaam         = model.EenheidNaam,
                UnitTypeId          = model.UnitTypeId,
                Badkamer            = model.Badkamer,
                ToiletInBadkamer    = model.ToiletInBadkamer,
                AfzonderlijkToilet  = model.AfzonderlijkToilet,
                DoucheInBadkamer    = model.DoucheInBadkamer,
                Douchekamer         = model.Douchekamer
            };

            var response = _budgetService.UpdateBudgetSanitairRij(bo);
            if (!response.Success)
                return Json(new { success = false, error = response.Messages.FirstOrDefault()?.Message });

            var totaalResp = _budgetService.GetBudgetSanitairTotaal(model.VersieId);
            var t = totaalResp.Value ?? new BudgetSanitairTotaalBO();

            return Json(new
            {
                success = true,
                totaal = new
                {
                    totaalBadkamers             = t.TotaalBadkamers,
                    totaalToilettenInBadkamer   = t.TotaalToilettenInBadkamer,
                    totaalAfzonderlijkeToiletten = t.TotaalAfzonderlijkeToiletten,
                    totaalDouchesInBadkamer     = t.TotaalDouchesInBadkamer,
                    totaalDouchekamers          = t.TotaalDouchekamers,
                    aantalEenheden              = t.AantalEenheden
                }
            });
        }

        [HttpPost]
        public IActionResult BudgetSanitairRijVerwijderen(int rijId, int versieId)
        {
            var response = _budgetService.DeleteBudgetSanitairRij(rijId, versieId);
            if (!response.Success)
                return Json(new { success = false, error = response.Messages.FirstOrDefault()?.Message });

            var totaalResp = _budgetService.GetBudgetSanitairTotaal(versieId);
            var t = totaalResp.Value ?? new BudgetSanitairTotaalBO();

            return Json(new
            {
                success = true,
                totaal = new
                {
                    totaalBadkamers             = t.TotaalBadkamers,
                    totaalToilettenInBadkamer   = t.TotaalToilettenInBadkamer,
                    totaalAfzonderlijkeToiletten = t.TotaalAfzonderlijkeToiletten,
                    totaalDouchesInBadkamer     = t.TotaalDouchesInBadkamer,
                    totaalDouchekamers          = t.TotaalDouchekamers,
                    aantalEenheden              = t.AantalEenheden
                }
            });
        }

        // ── BudgetGevels ─────────────────────────────────────────────────────

        private static readonly string[] GevelTypes = { "GevelNieuwbouw", "GevelBestaand", "RaamNieuwbouw", "RaamBestaand", "Ballustrade", "Zichtscherm", "Leien" };

        [HttpGet]
        public async Task<IActionResult> BudgetGevels(int versieId)
        {
            var versieEntity = _uow.BudgetVersies.GetNoTracking()
                .Where(v => v.Id == versieId)
                .Include(v => v.BudgetMaster)
                .SingleOrDefault();

            if (versieEntity == null) return NotFound();

            var projectNaamLite = _projectService.GetProjectNameById(versieEntity.ProjectId);
            if (string.IsNullOrEmpty(projectNaamLite)) return NotFound();

            var elementenResp = _budgetService.GetBudgetGevelElementen(versieId);
            var totaalResp    = _budgetService.GetBudgetGevelTotaal(versieId);

            var versieBO = new BudgetVersieBO
            {
                Id           = versieEntity.Id,
                Versienummer = versieEntity.Versienummer,
                VersieNaam   = versieEntity.VersieNaam
            };

            var elementen = (elementenResp.Success ? elementenResp.Values : new List<BudgetGevelElementBO>())
                .Where(e => GevelTypes.Contains(e.ElementType))
                .GroupBy(e => e.ElementType)
                .ToDictionary(g => g.Key, g => g.ToList());

            var model = new BudgetGevelsDakModel
            {
                VersieId    = versieId,
                MasterId    = versieEntity.BudgetMasterId,
                ProjectId   = versieEntity.ProjectId,
                ProjectName = projectNaamLite,
                VersieLabel = versieBO.VersieLabel,
                MasterNaam  = versieEntity.BudgetMaster?.Naam,
                Elementen   = elementen,
                Totaal      = totaalResp.Success ? totaalResp.Value : new BudgetGevelTotaalBO()
            };

            ViewBag.Breadcrumbs = new List<Breadcrumb>
            {
                new Breadcrumb("Home",       nameof(HomeController.Index),      "Home",       true),
                new Breadcrumb("Projecten",  nameof(ProjectenController.Index), "Projecten",  true),
                new Breadcrumb("Detail",     nameof(ProjectenController.Detail),"Projecten",  true),
                new Breadcrumb("Budgetten",  nameof(BudgetIndex),               "Projecten",  true),
                new Breadcrumb("Gevels",     nameof(BudgetGevels),              "Projecten",  false),
            };

            SetBudgetPageContext(model.ProjectId, model.ProjectName, nameof(BudgetGevels), "Gevels & ramen", new { versieId }, versieId: versieId, versieLabel: model.VersieLabel);
            if (GebruikGlV2) { await PrepareWizardV2(versieId, 4); return View("BudgetGevelsV2", model); }
            return View(model);
        }

        // ── BudgetDakAfbraak ──────────────────────────────────────────────────

        private static readonly string[] DakAfbraakTypes = { "PlatDak", "HellendDak", "GroenDak", "Dakoversteken", "OnderkantDoorrit", "Afbraak" };

        [HttpGet]
        public async Task<IActionResult> BudgetDakAfbraak(int versieId)
        {
            var versieEntity = _uow.BudgetVersies.GetNoTracking()
                .Where(v => v.Id == versieId)
                .Include(v => v.BudgetMaster)
                .SingleOrDefault();

            if (versieEntity == null) return NotFound();

            var projectNaamLite = _projectService.GetProjectNameById(versieEntity.ProjectId);
            if (string.IsNullOrEmpty(projectNaamLite)) return NotFound();

            var elementenResp = _budgetService.GetBudgetGevelElementen(versieId);
            var totaalResp    = _budgetService.GetBudgetGevelTotaal(versieId);

            var versieBO = new BudgetVersieBO
            {
                Id           = versieEntity.Id,
                Versienummer = versieEntity.Versienummer,
                VersieNaam   = versieEntity.VersieNaam
            };

            var elementen = (elementenResp.Success ? elementenResp.Values : new List<BudgetGevelElementBO>())
                .Where(e => DakAfbraakTypes.Contains(e.ElementType))
                .GroupBy(e => e.ElementType)
                .ToDictionary(g => g.Key, g => g.ToList());

            var gegevens = _uow.BudgetGegevens.GetNoTracking()
                .FirstOrDefault(g => g.BudgetVersieId == versieId);

            var model = new BudgetGevelsDakModel
            {
                VersieId      = versieId,
                MasterId      = versieEntity.BudgetMasterId,
                ProjectId     = versieEntity.ProjectId,
                ProjectName   = projectNaamLite,
                VersieLabel   = versieBO.VersieLabel,
                MasterNaam    = versieEntity.BudgetMaster?.Naam,
                Elementen     = elementen,
                Totaal        = totaalResp.Success ? totaalResp.Value : new BudgetGevelTotaalBO(),
                AantalVeluxen = gegevens?.AantalVeluxen ?? 0
            };

            ViewBag.Breadcrumbs = new List<Breadcrumb>
            {
                new Breadcrumb("Home",         nameof(HomeController.Index),        "Home",       true),
                new Breadcrumb("Projecten",    nameof(ProjectenController.Index),   "Projecten",  true),
                new Breadcrumb("Detail",       nameof(ProjectenController.Detail),  "Projecten",  true),
                new Breadcrumb("Budgetten",    nameof(BudgetIndex),                 "Projecten",  true),
                new Breadcrumb("Dak & Afbraak",nameof(BudgetDakAfbraak),            "Projecten",  false),
            };

            SetBudgetPageContext(model.ProjectId, model.ProjectName, nameof(BudgetDakAfbraak), "Dak & afbraak", new { versieId }, versieId: versieId, versieLabel: model.VersieLabel);
            if (GebruikGlV2) { await PrepareWizardV2(versieId, 5); return View("BudgetDakAfbraakV2", model); }
            return View(model);
        }

        [HttpPost]
        public IActionResult BudgetGevelElementToevoegen(int versieId, string elementType,
            string eenheidNaam, string beschrijving, bool v2 = false)
        {
            var bo = new BudgetGevelElementBO
            {
                BudgetVersieId = versieId,
                ElementType    = elementType ?? "GevelNieuwbouw",
                EenheidNaam    = eenheidNaam,
                Beschrijving   = beschrijving,
                Aantal         = 1m
            };

            var response = _budgetService.AddBudgetGevelElement(bo, versieId);
            if (!response.Success)
                return BadRequest(response.Messages.FirstOrDefault()?.Message);

            bo.Id = response.InsertedId;
            ViewBag.VersieId = versieId;
            if (v2) return PartialView("~/Views/Projecten/Budget/V2/_BwGevelRij.cshtml", bo);
            return PartialView("Partials/_BudgetGevelRij", bo);
        }

        [HttpPost]
        public IActionResult BudgetGevelElementOpslaan([FromBody] BudgetGevelElementModel model)
        {
            var bo = new BudgetGevelElementBO
            {
                Id           = model.ElementId,
                BudgetVersieId = model.VersieId,
                ElementType  = model.ElementType,
                EenheidNaam  = model.EenheidNaam,
                Beschrijving = model.Beschrijving,
                Aantal       = model.Aantal,
                Breedte      = model.Breedte,
                Hoogte       = model.Hoogte,
                Lengte       = model.Lengte
            };

            var response = _budgetService.UpdateBudgetGevelElement(bo);
            if (!response.Success)
                return Json(new { success = false, error = response.Messages.FirstOrDefault()?.Message });

            var totaal = _budgetService.GetBudgetGevelTotaal(model.VersieId);
            var t = totaal.Value ?? new BudgetGevelTotaalBO();

            return Json(new
            {
                success      = true,
                resultaatM2  = bo.ResultaatM2,
                resultaatLm  = bo.ResultaatLm,
                formula      = bo.FormulaResultaat,
                totaal = new
                {
                    totaalGevelNieuwbouw   = t.TotaalGevelNieuwbouw,
                    totaalGevelBestaand    = t.TotaalGevelBestaand,
                    totaalRaamNieuwbouw    = t.TotaalRaamNieuwbouw,
                    totaalRaamBestaand     = t.TotaalRaamBestaand,
                    totaalBallustrade      = t.TotaalBallustrade,
                    totaalZichtscherm      = t.TotaalZichtscherm,
                    totaalLeien            = t.TotaalLeien,
                    totaalPlatDak          = t.TotaalPlatDak,
                    totaalHellendDak       = t.TotaalHellendDak,
                    totaalGroenDak         = t.TotaalGroenDak,
                    totaalDakoversteken    = t.TotaalDakoversteken,
                    totaalOnderkantDoorrit = t.TotaalOnderkantDoorrit,
                    totaalAfbraak          = t.TotaalAfbraak,
                    totaalGevelCombineerd  = t.TotaalGevelCombineerd,
                    totaalRaamCombineerd   = t.TotaalRaamCombineerd,
                    totaalDakCombineerd    = t.TotaalDakCombineerd
                }
            });
        }

        [HttpPost]
        public IActionResult BudgetGevelElementVerwijderen(int elementId, int versieId)
        {
            var response = _budgetService.DeleteBudgetGevelElement(elementId, versieId);
            if (!response.Success)
                return Json(new { success = false, error = response.Messages.FirstOrDefault()?.Message });

            var totaal = _budgetService.GetBudgetGevelTotaal(versieId);
            var t = totaal.Value ?? new BudgetGevelTotaalBO();

            return Json(new
            {
                success = true,
                totaal = new
                {
                    totaalGevelNieuwbouw   = t.TotaalGevelNieuwbouw,
                    totaalGevelBestaand    = t.TotaalGevelBestaand,
                    totaalRaamNieuwbouw    = t.TotaalRaamNieuwbouw,
                    totaalRaamBestaand     = t.TotaalRaamBestaand,
                    totaalBallustrade      = t.TotaalBallustrade,
                    totaalZichtscherm      = t.TotaalZichtscherm,
                    totaalLeien            = t.TotaalLeien,
                    totaalPlatDak          = t.TotaalPlatDak,
                    totaalHellendDak       = t.TotaalHellendDak,
                    totaalGroenDak         = t.TotaalGroenDak,
                    totaalDakoversteken    = t.TotaalDakoversteken,
                    totaalOnderkantDoorrit = t.TotaalOnderkantDoorrit,
                    totaalAfbraak          = t.TotaalAfbraak,
                    totaalGevelCombineerd  = t.TotaalGevelCombineerd,
                    totaalRaamCombineerd   = t.TotaalRaamCombineerd,
                    totaalDakCombineerd    = t.TotaalDakCombineerd
                }
            });
        }

        [HttpPost]
        public IActionResult BudgetAantalVeluxenOpslaan(int versieId, int aantalVeluxen)
        {
            var entity = _uow.BudgetGegevens.GetNormal()
                .FirstOrDefault(g => g.BudgetVersieId == versieId);
            if (entity == null)
                return Json(new { success = false });

            entity.AantalVeluxen = aantalVeluxen;
            _uow.SaveChanges();
            return Json(new { success = true });
        }

        // ── BudgetActivityLijnen ──────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> BudgetActivityLijnen(int versieId)
        {
            var versie = _uow.BudgetVersies.GetNoTracking()
                .Where(v => v.Id == versieId)
                .Include(v => v.BudgetMaster)
                .Include(v => v.BudgetGegevens)
                .SingleOrDefault();

            if (versie == null) return NotFound();

            var projectNaamLite = _projectService.GetProjectNameById(versie.BudgetMaster.ProjectId);

            var lotGroepen = await _budgetActivityService.GetLotGroepenAsync(versieId);

            // Totalen rekenen per woon-/commerciële eenheid
            var aantalEenheden = await _budgetActivityService.GetAantalWoonCommEenhedenAsync(versieId);

            var totaalGBA = _uow.BudgetOppervlaktes.GetNoTracking()
                .Where(o => o.BudgetVersieId == versieId)
                .Sum(o => (decimal?)o.BewoonbareOpp) ?? 0m;

            // Nacalc: referentieprijs per activiteit uit de gekozen referentieprojecten (geïndexeerd naar de huidige index van de versie)
            var referentieIds = await _referentieProjectService.GetReferentieIdsVoorVersieAsync(versieId);
            var referentie    = await _referentieProjectService.BerekenReferentieAsync(versieId);
            foreach (var lijn in lotGroepen.SelectMany(g => g.Lijnen))
            {
                if (!referentie.TryGetValue(lijn.ActivityId, out var r)) continue;
                lijn.ReferentiePrijsPerEenheid = r.PrijsPerEenheid;
                lijn.ReferentiePrijsPerM2      = r.PrijsPerM2;
                lijn.ReferentieAantalProjecten = r.AantalProjecten;
                lijn.ReferentieMinPerEenheid   = r.MinPerEenheid;
                lijn.ReferentieMaxPerEenheid   = r.MaxPerEenheid;
            }

            var model = new BudgetActivityLijnenModel
            {
                BudgetVersieId       = versieId,
                ProjectId            = versie.BudgetMaster.ProjectId,
                ProjectName          = projectNaamLite,
                BudgetNaam           = versie.BudgetMaster.Naam,
                Versienummer         = versie.Versienummer,
                VersieLabel          = string.IsNullOrWhiteSpace(versie.VersieNaam)
                                           ? $"v{versie.Versienummer}"
                                           : $"v{versie.Versienummer} • {versie.VersieNaam}",
                VersieStatus         = versie.Status,
                LotGroepen           = lotGroepen,
                AantalEenheden       = aantalEenheden,
                OppervlakteGBA       = totaalGBA,
                SIndexStart          = versie.BudgetGegevens?.SIndexStart  ?? 0m,
                SIndexHuidig         = versie.BudgetGegevens?.SIndexHuidig ?? 0m,
                IIndexStart          = versie.BudgetGegevens?.IIndexStart  ?? 0m,
                IIndexHuidig         = versie.BudgetGegevens?.IIndexHuidig ?? 0m,
                Referenties          = await _referentieProjectService.GetAlleAsync(),
                GeselecteerdeReferentieIds = referentieIds
            };

            ViewData["Referrer"] = Request.Headers["Referer"].ToString();

            SetBudgetPageContext(model.ProjectId, model.ProjectName, nameof(BudgetActivityLijnen), "Activiteiten", new { versieId }, versieId: versieId, versieLabel: model.VersieLabel);
            if (GebruikGlV2) { ViewData["BwGebruiker"] = User.GetCpmDisplayName(); await PrepareWizardV2(versieId, 6); return View("BudgetActivityLijnenV2", model); }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveActivityLijnen([FromBody] SaveActivityLijnenRequest request)
        {
            if (request == null)
                return Json(new { success = false, message = "Ongeldig verzoek." });

            var lijnen = request.Lijnen?.Select(dto => new BudgetActivityLijnBO
            {
                ActivityId                  = dto.ActivityId,
                AlternatievePrijsPerEenheid = dto.AlternatievePrijsPerEenheid ?? 0m,
                NacalcPrijsPerEenheid       = dto.NacalcPrijsPerEenheid       ?? 0m,
                Correctiefactor             = dto.Correctiefactor,
                IsManueel                   = dto.IsManueel,
                Opmerking                   = dto.Opmerking
            }).ToList() ?? new List<BudgetActivityLijnBO>();

            var response = await _budgetActivityService.SaveLijnenAsync(request.BudgetVersieId, lijnen, User.GetCpmDisplayName());

            return Json(new { success = response.Success, message = response.Messages.FirstOrDefault()?.Message });
        }

        // POST /Projecten/SetNacalcReferenties — welke referentieprojecten deze versie vergelijkt op stap 6.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetNacalcReferenties(int versieId, int[] referentieIds)
        {
            if (!_uow.BudgetVersies.GetNoTracking().Any(v => v.Id == versieId)) return NotFound();
            var r = await _referentieProjectService.SetReferentiesVoorVersieAsync(versieId, referentieIds ?? Array.Empty<int>());
            TempData[r.Success ? "Message" : "Error"] = string.Join(" ", r.Messages.Select(m => m.Message));
            return RedirectToAction(nameof(BudgetActivityLijnen), new { versieId });
        }

        [HttpGet]
        public async Task<IActionResult> GetBouwIndexen(string type)
        {
            var lijst = await _bouwIndex.GetAlleIndexenAsync(type);
            return Json(lijst.Select(x => new {
                id = x.Id,
                jaar = x.Jaar,
                maand = x.Maand,
                indexWaarde = x.IndexWaarde,
                isActief = x.IsActief
            }));
        }

        // ── BudgetParams (stap 7) ─────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> BudgetParams(int versieId)
        {
            var versie = _uow.BudgetVersies.GetNoTracking()
                .Include(v => v.BudgetMaster)
                .Include(v => v.BudgetGegevens)
                .FirstOrDefault(v => v.Id == versieId);

            if (versie == null) return NotFound();

            var budgetParams = await _berekeningService.GetOrCreateParamsAsync(versieId);

            var aantalEenh = _uow.BudgetOppervlaktes.GetNoTracking()
                .Count(o => o.BudgetVersieId == versieId);

            // Zelfde bouwkost als stap 6: effectief bedrag per activiteit (opgeslagen alt.prijs
            // óf het voorstel/formule-bedrag), per woon-/comm. eenheid, met de correctie-%.
            var totaalBouw = await _budgetActivityService.GetTotaalGecorrigeerdeBouwAsync(versieId, alsPercentageBasis: true);

            var projectNaam = _projectService.GetProjectNameById(versie.ProjectId);

            var model = new BudgetParamsModel
            {
                BudgetVersieId = versieId,
                ProjectId      = versie.ProjectId,
                ProjectName    = projectNaam,
                BudgetNaam     = versie.BudgetMaster?.Naam ?? string.Empty,
                Versienummer   = versie.Versienummer,
                VersieLabel    = string.IsNullOrWhiteSpace(versie.VersieNaam)
                                     ? $"v{versie.Versienummer}"
                                     : $"v{versie.Versienummer} • {versie.VersieNaam}",
                VersieStatus   = versie.Status,
                Params         = budgetParams,
                TotaalBouw     = totaalBouw,
                AantalEenheden = aantalEenh,
                AantalLiften   = versie.BudgetGegevens?.AantalLiften ?? 0
            };

            SetBudgetPageContext(model.ProjectId, projectNaam, nameof(BudgetParams), "Parameters", new { versieId }, versieId: versieId, versieLabel: model.VersieLabel);
            if (GebruikGlV2)
            {
                await PrepareWizardV2(versieId, 7);
                ViewData["DecennaleBevestigd"] = ServiceCore.Budget.BudgetControleService.ParseGenegeerd(versie.WaarschuwingenBevestigd).ContainsKey("decennale");
                return View("BudgetParamsV2", model);
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BudgetParams(BudgetParamsModel model,
            decimal? pctProjectcoord, decimal? pctArchitect, decimal? pctIngenieur,
            decimal? pctDoelmarge, decimal? pctGrondmarge,
            decimal? pctVeiligheid, decimal? pctDecennale, decimal? pctABR, decimal? pctOnvoorzien, decimal? pctOpmeting, decimal? pctSondering, decimal? pctRegistratie, decimal? pctPubliciteit, decimal? pctMakelaar, decimal? pctAgrarisch,
            decimal? pctWetBreyne, decimal? pctSlGebouw, decimal? pctSlGrond, decimal? pctOpstalReg = null, decimal? pctOpstalTussen = null)
        {
            // Alle percentages worden in procentpunten ingevoerd (2,00) en als fractie bewaard (0,02) — voordien stond de ene helft
            // in procentpunten en de andere helft als fractie, wat tot tienvoudige fouten leidde (okt. 2026).
            static decimal Fractie(decimal? pct) => Math.Round((pct ?? 0m) / 100m, 6);
            static decimal? FractieOfNull(decimal? pct) => pct.GetValueOrDefault() == 0m ? (decimal?)null : Fractie(pct);
            model.Params.VeiligheidscoordEPBPerc  = FractieOfNull(pctVeiligheid);
            model.Params.DecennaleGeslRuwbouwPerc = FractieOfNull(pctDecennale);
            model.Params.ABRPlaatsbeschrPerc      = FractieOfNull(pctABR);
            model.Params.OpmetingPerc             = FractieOfNull(pctOpmeting);
            model.Params.SonderingPerc            = FractieOfNull(pctSondering);
            model.Params.RegistratierechtenPerc   = FractieOfNull(pctRegistratie);
            model.Params.PubliciteitPerc          = FractieOfNull(pctPubliciteit);
            model.Params.MakelaarsCommissiePerc   = FractieOfNull(pctMakelaar);
            model.Params.GrondAgrarischPerc       = FractieOfNull(pctAgrarisch);
            model.Params.OpstalRegistratierechtPerc = FractieOfNull(pctOpstalReg);
            model.Params.OpstalAandeelTussen        = FractieOfNull(pctOpstalTussen);
            if (model.Params.VerwervingswijzeGrond != 1) model.Params.VerwervingswijzeGrond = 0;
            // Aankoop in delen: het totaal van de delen is de aankoopprijs; zonder delen blijft het ingevulde totaal staan (één akte).
            {
                var delen = ServiceCore.Budget.NotarisTarief.Aankopen(model.Params.GrondAankopenJson, 0m);
                model.Params.GrondAankopenJson = delen.Count > 0 ? ServiceCore.Budget.NotarisTarief.NaarJson(delen) : null;
                if (delen.Count > 0) model.Params.AankoopprijsGrond = delen.Sum(d => d.P);
            }
            model.Params.OnvoorzienPerc           = Fractie(pctOnvoorzien);
            model.Params.WetBreynePerc            = Fractie(pctWetBreyne);
            model.Params.StraightloanGebouwPerc   = Fractie(pctSlGebouw);
            model.Params.StraightloanGrondPerc    = Fractie(pctSlGrond);

            // Projectcoördinatie / Architect / Ingenieur worden in procentpunten (5,25)
            // ingevoerd maar als fractie bewaard. Leeg of 0 bij architect/ingenieur =
            // "niet overschreven" (null) → blijft de standaard uit Instellingen volgen.
            model.Params.ProjectcoordinatiePerc = Math.Round((pctProjectcoord ?? 0m) / 100m, 6);
            model.Params.ArchitectPerc = pctArchitect.GetValueOrDefault() == 0m ? (decimal?)null : Math.Round(pctArchitect.Value / 100m, 6);
            model.Params.StudieIRPerc  = pctIngenieur.GetValueOrDefault() == 0m ? (decimal?)null : Math.Round(pctIngenieur.Value / 100m, 6);
            // Marges voor het verkoopvoorstel: zelfde conventie (procentpunten in, fractie opgeslagen, leeg = standaard).
            model.Params.DoelMargePerc  = pctDoelmarge.GetValueOrDefault()  == 0m ? (decimal?)null : Math.Round(pctDoelmarge.Value  / 100m, 6);
            model.Params.GrondMargePerc = pctGrondmarge.GetValueOrDefault() == 0m ? (decimal?)null : Math.Round(pctGrondmarge.Value / 100m, 6);

            var bestaand = await _db.BudgetParams
                .FirstOrDefaultAsync(p => p.BudgetVersieId == model.BudgetVersieId);

            if (bestaand == null)
            {
                model.Params.BudgetVersieId = model.BudgetVersieId;
                _db.BudgetParams.Add(model.Params);
            }
            else
            {
                bestaand.ProjectcoordinatiePerc  = model.Params.ProjectcoordinatiePerc;
                bestaand.ArchitectPerc           = model.Params.ArchitectPerc;
                bestaand.VeiligheidscoordEPBPerc = model.Params.VeiligheidscoordEPBPerc;
                bestaand.VentVerslaggeverForfait  = model.Params.VentVerslaggeverForfait;
                bestaand.StudieIRPerc             = model.Params.StudieIRPerc;
                bestaand.OpmetingSonderingForfait = model.Params.OpmetingSonderingForfait;
                bestaand.OpmetingPerc             = model.Params.OpmetingPerc;
                bestaand.SonderingPerc            = model.Params.SonderingPerc;
                bestaand.RegistratierechtenPerc   = model.Params.RegistratierechtenPerc;
                bestaand.PubliciteitPerc          = model.Params.PubliciteitPerc;
                bestaand.MakelaarsCommissiePerc   = model.Params.MakelaarsCommissiePerc;
                bestaand.OverigeVerkoopkosten     = model.Params.OverigeVerkoopkosten;
                bestaand.GrondAgrarischPerc       = model.Params.GrondAgrarischPerc;
                bestaand.GrondAankopenJson        = model.Params.GrondAankopenJson;
                bestaand.AktekostenPerAkte        = model.Params.AktekostenPerAkte;
                bestaand.DecennaleGeslRuwbouwPerc = model.Params.DecennaleGeslRuwbouwPerc;
                bestaand.ABRPlaatsbeschrPerc      = model.Params.ABRPlaatsbeschrPerc;
                bestaand.InfrastructuurForfait    = model.Params.InfrastructuurForfait;
                bestaand.LiftPrijsPerStuk         = model.Params.LiftPrijsPerStuk;
                bestaand.WetBreynePerc            = model.Params.WetBreynePerc;
                bestaand.WetBreyneMaanden         = model.Params.WetBreyneMaanden;
                bestaand.StraightloanGebouwPerc   = model.Params.StraightloanGebouwPerc;
                bestaand.StraightloanGebouwMaanden= model.Params.StraightloanGebouwMaanden;
                bestaand.StraightloanGrondPerc    = model.Params.StraightloanGrondPerc;
                bestaand.StraightloanGrondMaanden = model.Params.StraightloanGrondMaanden;
                bestaand.AankoopprijsGrond        = model.Params.AankoopprijsGrond;
                bestaand.OnvoorzienPerc           = model.Params.OnvoorzienPerc;
                bestaand.PubliciteitForfait       = model.Params.PubliciteitForfait;
                bestaand.DoelMargePerc            = model.Params.DoelMargePerc;
                bestaand.GrondMargePerc           = model.Params.GrondMargePerc;
                // Het klassieke (niet-gl-v2) formulier kent het recht van opstal niet en post die velden niet: dan blijven ze zoals ze waren.
                if (Request.Form.ContainsKey("Params.VerwervingswijzeGrond"))
                {
                    bestaand.VerwervingswijzeGrond      = model.Params.VerwervingswijzeGrond;
                    bestaand.OpstalAankoopprijsGrond    = model.Params.OpstalAankoopprijsGrond;
                    bestaand.OpstalMaandenTotAankoop    = model.Params.OpstalMaandenTotAankoop;
                    bestaand.OpstalCanonPerJaar         = model.Params.OpstalCanonPerJaar;
                    bestaand.OpstalVergoedingEenmalig   = model.Params.OpstalVergoedingEenmalig;
                    bestaand.OpstalRegistratierechtPerc = model.Params.OpstalRegistratierechtPerc;
                    bestaand.OpstalAktekosten           = model.Params.OpstalAktekosten;
                    bestaand.OpstalAandeelTussen        = model.Params.OpstalAandeelTussen;
                    bestaand.OpstalMaandenNaAankoop     = model.Params.OpstalMaandenNaAankoop;
                }
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(BudgetVerkoop), new { versieId = model.BudgetVersieId });
        }

        // ── BudgetVerkoop (stap 8) ────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> BudgetVerkoop(int versieId)
        {
            var versie = _uow.BudgetVersies.GetNoTracking()
                .Include(v => v.BudgetMaster)
                .FirstOrDefault(v => v.Id == versieId);

            if (versie == null) return NotFound();

            var lijnen = await _db.BudgetVerkoopLijn
                .Where(l => l.BudgetVersieId == versieId)
                .OrderBy(l => l.SortOrder)
                .ToListAsync();

            var eenheden = await _db.BudgetOppervlaktes
                .Where(o => o.BudgetVersieId == versieId)
                .Select(o => o.EenheidNaam)
                .Distinct()
                .ToListAsync();

            var projectNaam = _projectService.GetProjectNameById(versie.ProjectId);

            var voorstel = await _verkoopVoorstelService.BerekenAsync(versieId);
            var unitOptions = BuildVerkoopUnitOptions(versie.ProjectId);
            ViewData["UnitOptions"] = unitOptions;

            var refBouw = await _db.BudgetPrijsReferentie
                .Where(p => p.PrijsType == "Bouw" && !p.Gearchiveerd && (p.ProjectId == null || p.ProjectId == versie.ProjectId))
                .OrderBy(p => p.Code).ThenBy(p => p.ProjectId.HasValue).ToListAsync();
            var refGrond = await _db.BudgetPrijsReferentie
                .Where(p => p.PrijsType == "Grond" && !p.Gearchiveerd && (p.ProjectId == null || p.ProjectId == versie.ProjectId))
                .OrderBy(p => p.Code).ThenBy(p => p.ProjectId.HasValue).ToListAsync();
            ViewData["RefBouw"]  = refBouw;
            ViewData["RefGrond"] = refGrond;

            var model = new BudgetVerkoopModel
            {
                Voorstel              = voorstel,
                UnitOptions           = unitOptions,
                EenhedenInfo          = BuildVerkoopEenhedenInfo(voorstel),
                BudgetVersieId        = versieId,
                ProjectId             = versie.ProjectId,
                ProjectName           = projectNaam,
                BudgetNaam            = versie.BudgetMaster?.Naam ?? string.Empty,
                Versienummer          = versie.Versienummer,
                VersieLabel           = string.IsNullOrWhiteSpace(versie.VersieNaam)
                                            ? $"v{versie.Versienummer}"
                                            : $"v{versie.Versienummer} • {versie.VersieNaam}",
                VersieStatus          = versie.Status,
                Lijnen                = lijnen,
                PrijsReferentiesBouw  = refBouw,
                PrijsReferentiesGrond = refGrond,
                BeschikbareEenheden   = eenheden
            };

            SetBudgetPageContext(model.ProjectId, projectNaam, nameof(BudgetVerkoop), "Verkoop", new { versieId }, versieId: versieId, versieLabel: model.VersieLabel);
            if (GebruikGlV2)
            {
                await PrepareWizardV2(versieId, 8);
                return View("BudgetVerkoopV2", model);
            }
            return View(model);
        }

        /// <summary>Oppervlaktes en voorstelbedragen per eenheid (sleutel = naam, hoofdletterongevoelig) voor de rekenregels op stap 8.</summary>
        private static Dictionary<string, VerkoopEenheidInfo> BuildVerkoopEenhedenInfo(BOCore.Budget.BudgetVerkoopVoorstelBO voorstel)
        {
            var info = new Dictionary<string, VerkoopEenheidInfo>(StringComparer.OrdinalIgnoreCase);
            if (voorstel?.Eenheden == null) return info;
            foreach (var e in voorstel.Eenheden)
            {
                if (string.IsNullOrWhiteSpace(e.EenheidNaam)) continue;
                info[e.EenheidNaam.Trim()] = new VerkoopEenheidInfo
                {
                    OppGereduceerd = e.OppGereduceerd,
                    Grondopp       = e.Grondopp,
                    BewoonbareOpp  = e.BewoonbareOpp,
                    VoorstelGrond  = Math.Round(e.Grondwaarde, 0),
                    VoorstelBouw   = Math.Round(e.Bouwwaarde, 0),
                    Minimum        = Math.Round(e.MinimumVerkoopprijs, 0),
                    Markt          = e.MarktPrijs,
                    MarktPerM2     = e.MarktMediaanPerM2
                };
            }
            return info;
        }

        [HttpPost]
        public async Task<IActionResult> SaveBudgetVerkoop([FromBody] SaveVerkoopRequest req)
        {
            try
            {
                var bestaand = await _db.BudgetVerkoopLijn
                    .Where(l => l.BudgetVersieId == req.BudgetVersieId).ToListAsync();
                _db.BudgetVerkoopLijn.RemoveRange(bestaand);

                // Server-kant van de rekenregels (zelfde als het JS op de pagina): €/m² × oppervlakte of omgekeerd, vraagprijs = som.
                var oppResp = _budgetService.GetBudgetOppervlaktes(req.BudgetVersieId);
                var oppervlaktes = (oppResp.Success && oppResp.Values != null ? oppResp.Values : new List<BOCore.BudgetOppervlaktesBO>())
                    .Where(o => !string.IsNullOrWhiteSpace(o.EenheidNaam))
                    .GroupBy(o => o.EenheidNaam.Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

                var nieuw = new List<BudgetVerkoopLijn>();
                for (int i = 0; i < req.Lijnen.Count; i++)
                {
                    var lijn = req.Lijnen[i].NaarEntiteit(req.BudgetVersieId, i);
                    var naam = (lijn.EenheidNaam ?? "").Trim();
                    if (oppervlaktes.TryGetValue(naam, out var opp))
                        ServiceCore.Budget.VerkoopLijnRekenregel.Herbereken(lijn, opp.OppGereduceerd, opp.Grondopp, opp.GrondoppAgrarisch);
                    else
                        ServiceCore.Budget.VerkoopLijnRekenregel.Herbereken(lijn, 0m, 0m);
                    nieuw.Add(lijn);
                }
                _db.BudgetVerkoopLijn.AddRange(nieuw);
                await _db.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult BlankVerkoopRij(int versieId, string eenheidNaam)
        {
            var projectId = _uow.BudgetVersies.GetNoTracking()
                .Where(v => v.Id == versieId).Select(v => (int?)v.ProjectId).FirstOrDefault();
            ViewData["UnitOptions"] = projectId.HasValue ? BuildVerkoopUnitOptions(projectId.Value) : new List<SelectListItem>();
            ViewData["RefBouw"]  = _db.BudgetPrijsReferentie.AsNoTracking()
                .Where(p => p.PrijsType == "Bouw" && !p.Gearchiveerd && (p.ProjectId == null || p.ProjectId == projectId)).OrderBy(p => p.Code).ToList();
            ViewData["RefGrond"] = _db.BudgetPrijsReferentie.AsNoTracking()
                .Where(p => p.PrijsType == "Grond" && !p.Gearchiveerd && (p.ProjectId == null || p.ProjectId == projectId)).OrderBy(p => p.Code).ToList();

            var lijn = new BudgetVerkoopLijn
            {
                BudgetVersieId = versieId,
                EenheidNaam    = eenheidNaam
            };
            return PartialView("Partials/_VerkoopRij", lijn);
        }

        // POST /Projecten/BudgetPrijsReferentieToevoegen — projectspecifieke prijscode (€/m²) vanaf stap 8; algemene codes via Instellingen › Budget.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BudgetPrijsReferentieToevoegen(int versieId, string prijsType, int code, decimal prijsPerM2, string omschrijving, DateTime? datum, string bron)
        {
            var versie = _uow.BudgetVersies.GetNoTracking().FirstOrDefault(v => v.Id == versieId);
            if (versie == null) return NotFound();

            var r = _prijsReferentieService.InsertUpdate(new BOCore.Budget.BudgetPrijsReferentieBO
            {
                ProjectId = versie.ProjectId, PrijsType = prijsType, Code = code, PrijsPerM2 = prijsPerM2,
                Omschrijving = omschrijving, Datum = datum, Bron = bron
            });
            TempData[r.Success ? "Message" : "Error"] = string.Join(" ", r.Messages.Select(m => m.Message));
            return RedirectToAction(nameof(BudgetVerkoop), new { versieId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BudgetPrijsReferentieVerwijderen(int versieId, int id)
        {
            var versie = _uow.BudgetVersies.GetNoTracking().FirstOrDefault(v => v.Id == versieId);
            if (versie == null) return NotFound();
            // Enkel codes van dit project; algemene codes worden in Instellingen beheerd.
            var eigen = _db.BudgetPrijsReferentie.AsNoTracking().Any(p => p.Id == id && p.ProjectId == versie.ProjectId);
            var r = eigen ? _prijsReferentieService.Delete(id) : new Response();
            if (!eigen) r.AddError("Alleen projectspecifieke codes kunnen hier verwijderd worden.");
            TempData[r.Success ? "Message" : "Error"] = string.Join(" ", r.Messages.Select(m => m.Message));
            return RedirectToAction(nameof(BudgetVerkoop), new { versieId });
        }

        private List<SelectListItem> BuildVerkoopUnitOptions(int projectId)
        {
            var resp = _unitService.GetUnitsByProjectIdForSelect(projectId, false);
            var items = new List<SelectListItem> { new SelectListItem("— geen eenheid —", "") };
            if (resp.Success && resp.Values != null)
                items.AddRange(resp.Values.Select(u => new SelectListItem(u.Display, u.ID.ToString())));
            return items;
        }

        // POST /Projecten/DoorzettenVerkoopNaarUnits — grond-/bouwwaarde van de verkooplijnen naar de Units.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoorzettenVerkoopNaarUnits(int versieId)
        {
            var response = await _verkoopVoorstelService.DoorzettenNaarUnitsAsync(versieId);
            return Json(new
            {
                success  = response.Success,
                messages = response.Messages.Select(m => new { type = m.Type.ToString(), text = m.Message }).ToList()
            });
        }

        // ── BudgetResultaat (stap 9) ──────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> BudgetResultaat(int versieId)
        {
            var versie = _uow.BudgetVersies.GetNoTracking()
                .Include(v => v.BudgetMaster)
                .Include(v => v.BudgetGegevens)
                .FirstOrDefault(v => v.Id == versieId);

            if (versie == null) return NotFound();

            var resultaat = await _berekeningService.BerekenAsync(versieId);
            resultaat.Verkoop = await _verkoopVoorstelService.SamenvattingAsync(versieId);
            resultaat.VersieNaam   = versie.VersieNaam   ?? string.Empty;
            resultaat.Versienummer = versie.Versienummer;

            // Lijnprijzen zijn per woon-/commerciële eenheid
            var aantalEenh = await _budgetActivityService.GetAantalWoonCommEenhedenAsync(versieId);

            // Dezelfde bouwkost als in de kostprijs (gecorrigeerde bedragen, incl. voorstellen van nog niet opgeslagen lijnen) —
            // voordien telde deze KPI de ruwe alt.-prijzen zonder correctie, waardoor twee verschillende "bouwkosten" op één pagina stonden.
            var altBouw = resultaat.TotaalBouw;

            var nacBouw = _uow.BudgetActivityLijnen.GetNoTracking()
                .Where(l => l.BudgetVersieId == versieId)
                .AsEnumerable()
                .Sum(l => (l.NacalcPrijsPerEenheid ?? 0m) * aantalEenh);

            var sStart  = versie.BudgetGegevens?.SIndexStart  ?? 100m;
            var sHuidig = versie.BudgetGegevens?.SIndexHuidig ?? await _bouwIndex.GetActieveIndexAsync("S");
            var iStart  = versie.BudgetGegevens?.IIndexStart  ?? 100m;
            var iHuidig = versie.BudgetGegevens?.IIndexHuidig ?? await _bouwIndex.GetActieveIndexAsync("I2021");
            var gewogen = _bouwIndex.BerekenGewogenFactor(sStart, sHuidig, iStart, iHuidig);

            var andereVersies = _uow.BudgetVersies.GetNoTracking()
                .Where(v => v.BudgetMasterId == versie.BudgetMasterId && v.Id != versieId)
                .OrderByDescending(v => v.Versienummer)
                .ToList();

            var projectNaam = _projectService.GetProjectNameById(versie.ProjectId);

            var voorstel = await _verkoopVoorstelService.BerekenAsync(versieId);

            // Verkoop t.o.v. kostprijs: vastgelegde vraagprijzen - verkoopkosten (makelaar + overige) - totale kostprijs
            var verkoopParams = await _berekeningService.GetOrCreateParamsAsync(versieId);
            var verkoopLijnen = await _verkoopVoorstelService.HerberekendeLijnenAsync(versieId);
            var verkoopResultaat = ServiceCore.Budget.VerkoopResultaat.Bereken(resultaat.Verkoop, voorstel, verkoopLijnen, verkoopParams.MakelaarsCommissiePerc ?? 0m, verkoopParams.OverigeVerkoopkosten ?? 0m, resultaat.TotaalKosten);

            var verkoopResultaatVolledig = verkoopResultaat;
            // Recht van opstal: de kaart toont het actieve scenario (B), zonder het deel van de grond dat rechtstreeks naar de eigenaar gaat
            if (ServiceCore.Budget.OpstalScenario.IsOpstal(verkoopParams))
                verkoopResultaat = ServiceCore.Budget.OpstalScenario.Verkoop(verkoopResultaat, verkoopParams, resultaat.Scenario);

            var model = new BudgetResultaatModel
            {
                Voorstel             = voorstel,
                VerkoopResultaat     = verkoopResultaat,
                BudgetVersieId       = versieId,
                ProjectId            = versie.ProjectId,
                ProjectName          = projectNaam,
                BudgetNaam           = versie.BudgetMaster?.Naam ?? string.Empty,
                Versienummer         = versie.Versienummer,
                VersieLabel          = string.IsNullOrWhiteSpace(versie.VersieNaam)
                                           ? $"v{versie.Versienummer}"
                                           : $"v{versie.Versienummer} • {versie.VersieNaam}",
                VersieStatus         = versie.Status,
                BudgetMasterId       = versie.BudgetMasterId,
                Resultaat            = resultaat,
                Scenarios            = ServiceCore.Budget.OpstalScenario.IsOpstal(verkoopParams) ? await _berekeningService.BerekenScenariosAsync(versieId) : new List<BOCore.Budget.BudgetResultaatBO>(),
                TotaalBouwAlternatief = altBouw,
                // De bewaarde nacalc per lijn is al geïndexeerd naar de huidige index (stap 6, referentieprojecten): niet nog eens indexeren.
                TotaalBouwNacalc     = nacBouw,
                GewogenFactor        = gewogen,
                AndereVersies        = andereVersies
            };

            foreach (var sc in model.Scenarios)
                model.ScenarioWinsten[sc.Scenario] = ServiceCore.Budget.OpstalScenario.Winst(verkoopParams, sc.Scenario, sc.TotaalKosten, verkoopResultaatVolledig);

            SetBudgetPageContext(model.ProjectId, projectNaam, nameof(BudgetResultaat), "Resultaat", new { versieId }, versieId: versieId, versieLabel: model.VersieLabel);
            if (GebruikGlV2)
            {
                await PrepareWizardV2(versieId, 9);
                // Aantal units dat bij "Definitief maken" bijgewerkt kan worden (verkooplijn met gekoppelde unit en een grond- of bouwwaarde).
                ViewBag.DoorzetbareUnits = await _db.BudgetVerkoopLijn.AsNoTracking()
                    .Where(l => l.BudgetVersieId == versieId && l.UnitId != null && (l.Grondwaarde != null || l.Bouwwaarde != null))
                    .Select(l => l.UnitId).Distinct().CountAsync();
                return View("BudgetResultaatV2", model);
            }
            return View(model);
        }

        // ── BudgetVergelijken ─────────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> BudgetVergelijken(int masterId)
        {
            var master = await _db.BudgetMaster
                .Include(m => m.BudgetVersies)
                .FirstOrDefaultAsync(m => m.Id == masterId);

            if (master == null) return NotFound();

            // gl-v2: de vergelijking start vanuit het overzicht (modal 39m), met de huidige versie van dit budget al aangevinkt
            if (GebruikGlV2)
            {
                var huidigId = master.BudgetVersies.OrderByDescending(v => v.IsHuidig).ThenByDescending(v => v.Versienummer).Select(v => (int?)v.Id).FirstOrDefault();
                return RedirectToAction(nameof(BudgetIndex), new { projectId = master.ProjectId, vergelijk = huidigId });
            }

            var project = await _db.Project.FindAsync(master.ProjectId);

            var model = new BudgetVergelijkenModel
            {
                BudgetMasterId = masterId,
                ProjectId      = master.ProjectId,
                ProjectName    = project?.ProjectName ?? string.Empty,
                BudgetNaam     = master.Naam,
                AlleVersies    = master.BudgetVersies
                                    .OrderByDescending(v => v.Versienummer)
                                    .ToList()
            };

            SetBudgetPageContext(model.ProjectId, model.ProjectName, nameof(BudgetVergelijken), "Versies vergelijken", new { masterId });
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> VergelijkenResultaat([FromBody] VergelijkRequest req)
        {
            if (req?.VersieIds == null || !req.VersieIds.Any())
                return Json(new { success = false, message = "Geen versies geselecteerd." });

            var resultaten = await _berekeningService.GetVergelijkingAsync(req.VersieIds);
            foreach (var r in resultaten)
            {
                try { r.Verkoop = await _verkoopVoorstelService.SamenvattingAsync(r.BudgetVersieId); }
                catch { r.Verkoop = null; }
            }
            return Json(new { success = true, resultaten });
        }

        [HttpPost]
        public async Task<IActionResult> HerstelVersie(int versieId)
        {
            var bron = _uow.BudgetVersies.GetNoTracking()
                .Include(v => v.BudgetGegevens)
                .FirstOrDefault(v => v.Id == versieId);

            if (bron == null)
                return Json(new { success = false, message = "Versie niet gevonden." });

            var maxVersie = _uow.BudgetVersies.GetNoTracking()
                .Where(v => v.BudgetMasterId == bron.BudgetMasterId)
                .Max(v => (int?)v.Versienummer) ?? 0;

            var nieuw = new BudgetVersie
            {
                BudgetMasterId = bron.BudgetMasterId,
                ProjectId      = bron.ProjectId,
                Versienummer   = maxVersie + 1,
                VersieNaam     = $"Herstel van v{bron.Versienummer}",
                Status         = "Concept",
                IsHuidig       = false,
                CreatedAt      = DateTime.Now
            };
            _db.BudgetVersie.Add(nieuw);
            await _db.SaveChangesAsync();

            // Volledige kopie via dezelfde helper als "Nieuwe versie" (okt. 2026): elk veld van elke budgettabel.
            var kopie = _budgetService.KopieerVersieInhoud(versieId, nieuw.Id);
            if (!kopie.Success)
                return Json(new { success = false, message = kopie.Messages.FirstOrDefault()?.Message ?? "Kopiëren mislukt." });

            return Json(new { success = true, nieuweVersieId = nieuw.Id, versienummer = nieuw.Versienummer });
        }

        // ── DownloadBudgetPDF ─────────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> DownloadBudgetPDF(int versieId)
        {
            var versie = _uow.BudgetVersies.GetNoTracking()
                .Include(v => v.BudgetMaster)
                .Include(v => v.BudgetGegevens)
                .FirstOrDefault(v => v.Id == versieId);

            if (versie == null) return NotFound();

            var resultaat = await _berekeningService.BerekenAsync(versieId);
            resultaat.Verkoop = await _verkoopVoorstelService.SamenvattingAsync(versieId);

            var sStart  = versie.BudgetGegevens?.SIndexStart  ?? 100m;
            var sHuidig = versie.BudgetGegevens?.SIndexHuidig ?? await _bouwIndex.GetActieveIndexAsync("S");
            var iStart  = versie.BudgetGegevens?.IIndexStart  ?? 100m;
            var iHuidig = versie.BudgetGegevens?.IIndexHuidig ?? await _bouwIndex.GetActieveIndexAsync("I2021");
            var gewogen = _bouwIndex.BerekenGewogenFactor(sStart, sHuidig, iStart, iHuidig);

            var activiteitLijnen = _uow.BudgetActivityLijnen.GetNoTracking()
                .Where(l => l.BudgetVersieId == versieId).ToList();

            var activiteiten = _uow.Activities.GetNoTracking().ToList();
            var groepen      = _uow.ActivityGroups.GetNoTracking().OrderBy(g => g.Lot).ToList();
            var oppervlaktes = _uow.BudgetOppervlaktes.GetNoTracking()
                .Where(o => o.BudgetVersieId == versieId).OrderBy(o => o.SortOrder).ToList();

            var document = new BudgetDocument(resultaat, versie, activiteitLijnen, activiteiten, groepen, oppervlaktes, gewogen);
            var pdfBytes = document.GeneratePdf();

            var bestandsnaam = $"Budget_{versie.VersieNaam}_v{versie.Versienummer}_{DateTime.Now:yyyyMMdd}.pdf"
                .Replace(Path.GetInvalidFileNameChars(), '_');

            return File(pdfBytes, "application/pdf", bestandsnaam);
        }

        // ── DownloadBudgetPdfV2 — budget in de gl-v2-layout (design-handoff 35q intern, 35r bank) ──────

        [HttpGet]
        public async Task<IActionResult> DownloadBudgetPdfV2(int versieId, bool intern = true, string scenario = null)
        {
            var builder = HttpContext.RequestServices.GetRequiredService<CPMCore.Services.BudgetPdfBuilder>();
            var gebruiker = _db.Users.AsNoTracking().FirstOrDefault(u => u.Email == User.Identity.Name);
            var naam = gebruiker == null ? "" : $"{gebruiker.Voornaam} {gebruiker.Familienaam}".Trim();
            var res = await builder.RenderAsync(versieId, intern, naam, HttpContext.RequestAborted, scenario);
            if (res is null) return NotFound();
            try
            {
                using var ms = new MemoryStream(res.Value.Pdf);
                using var doc = PdfSharpCore.Pdf.IO.PdfReader.Open(ms, PdfSharpCore.Pdf.IO.PdfDocumentOpenMode.Import);
                Response.Headers["X-Pagina-Aantal"] = doc.PageCount.ToString();
            }
            catch { /* paginatelling is enkel voor de klaar-pagina */ }
            Response.Headers["X-Bestandsnaam"] = res.Value.Bestandsnaam;
            return File(res.Value.Pdf, "application/pdf", res.Value.Bestandsnaam);
        }

        /// <summary>Maakt de budget-PDF op (design 44d/44e) en bewaart hem in Documenten › Budgetten (44f). POST omdat er een document wordt aangemaakt;
        /// lukt het bewaren niet, dan komt de PDF toch terug (X-Bewaard: 0).</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> BudgetPdfMaken(int versieId, bool intern = true, string scenario = null)
        {
            var builder = HttpContext.RequestServices.GetRequiredService<CPMCore.Services.BudgetPdfBuilder>();
            var gebruiker = _db.Users.AsNoTracking().FirstOrDefault(u => u.Email == User.Identity.Name);
            var naam = gebruiker == null ? "" : $"{gebruiker.Voornaam} {gebruiker.Familienaam}".Trim();
            var res = await builder.RenderAsync(versieId, intern, naam, HttpContext.RequestAborted, scenario);
            if (res is null) return NotFound();
            try
            {
                using var ms = new MemoryStream(res.Value.Pdf);
                using var doc = PdfSharpCore.Pdf.IO.PdfReader.Open(ms, PdfSharpCore.Pdf.IO.PdfDocumentOpenMode.Import);
                Response.Headers["X-Pagina-Aantal"] = doc.PageCount.ToString();
            }
            catch { /* paginatelling is enkel voor de klaar-pagina */ }
            Response.Headers["X-Bestandsnaam"] = res.Value.Bestandsnaam;
            Response.Headers["X-Bewaard"] = await BewaarBudgetBestandAsync(versieId, intern ? "Budget intern" : "Budget bank", res.Value.Pdf, res.Value.Bestandsnaam, "application/pdf") ? "1" : "0";
            return File(res.Value.Pdf, "application/pdf", res.Value.Bestandsnaam);
        }

        /// <summary>Bewaart de PDF of Excel in de documentenmodule (map Budgetten, of Overige als die map nog niet bestaat). Geen koppelingen, dus nooit zichtbaar voor klanten of op de website.</summary>
        private async Task<bool> BewaarBudgetBestandAsync(int versieId, string soortNaam, byte[] pdf, string bestandsnaam, string contentType)
        {
            try
            {
                var versie = await _db.BudgetVersie.AsNoTracking().Include(v => v.BudgetMaster).FirstOrDefaultAsync(v => v.Id == versieId);
                if (versie == null) return false;
                using var stream = new MemoryStream(pdf);
                var stored = await UploadAssetToStorageAsync(stream, bestandsnaam, contentType, "docs");
                if (string.IsNullOrWhiteSpace(stored)) return false;
                try { await GenerateDocThumbnailViaStorageAsync(stored); }
                catch (Exception ex) { _logger.LogWarning(ex, "Thumbnail voor {File} kon niet gemaakt worden.", stored); }

                var map = await _db.DocumentFolders.AsNoTracking().Where(f => f.Code == "budgetten").Select(f => (int?)f.Id).FirstOrDefaultAsync();
                var budgetNaam = string.IsNullOrWhiteSpace(versie.BudgetMaster?.Naam) ? "Budget" : versie.BudgetMaster!.Naam;
                var naam = $"{soortNaam} — {budgetNaam} v{versie.Versienummer}";
                var up = await DocsSvc.Upload(new FacadeCore.DocUploadDto
                {
                    ProjectId = versie.ProjectId, Mode = "new", Name = naam, FolderId = map,
                    DocDate = DateOnly.FromDateTime(DateTime.Today), UploaderKind = DocumentUploaderKind.Intern,
                    StoredFilename = stored, OriginalFilename = bestandsnaam, SizeBytes = pdf.Length,
                    Status = DocumentStatus.Goedgekeurd, UserId = DocUserId, UserName = DocUserName
                });
                return up.Ok;
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Budget-PDF kon niet in Documenten bewaard worden."); return false; }
        }

        // ── BudgetPdfOpmaken — volle pagina tijdens het opmaken (design-handoff 44d intern, 44e bank, 44f klaar) ──

        [HttpGet]
        public async Task<IActionResult> BudgetPdfOpmaken(int versieId, bool intern = true, string scenario = null)
        {
            var versie = _uow.BudgetVersies.GetNoTracking()
                .Include(v => v.BudgetMaster).Include(v => v.Project)
                .FirstOrDefault(v => v.Id == versieId);
            if (versie == null) return NotFound();
            var model = new CPMCore.Models.Budget.BudgetPdfOpmakenModel
            {
                BudgetVersieId = versieId,
                ProjectId = versie.ProjectId,
                ProjectName = versie.Project?.ProjectName ?? "",
                Intern = intern,
                BudgetNaam = string.IsNullOrWhiteSpace(versie.BudgetMaster?.Naam) ? "Budget" : versie.BudgetMaster!.Naam,
                Versienummer = versie.Versienummer
            };
            // Recht van opstal: de interne PDF toont alle scenario's; voor de bankversie kies je eerst één scenario.
            var opstalParams = await _berekeningService.GetOrCreateParamsAsync(versieId);
            if (!intern && ServiceCore.Budget.OpstalScenario.IsOpstal(opstalParams))
            {
                model.ScenarioOpties = ServiceCore.Budget.OpstalScenario.Alle.Select(c => (c, ServiceCore.Budget.OpstalScenario.KortLabel(c, opstalParams))).ToList();
                if (string.IsNullOrWhiteSpace(scenario)) model.ToonScenarioKeuze = true;
                else model.Scenario = ServiceCore.Budget.OpstalScenario.Normaliseer(scenario, opstalParams);
            }
            SetBudgetOpmakenBreadcrumb(versie);
            ViewData["HelpScreenId"] = "budget-pdf-opmaken";
            return View("BudgetPdfOpmakenV2", model);
        }

        /// <summary>
        /// Breadcrumb voor de opmaakpagina's (PDF/Excel): Dashboard / Projecten / {project} / Budgetten / {versie} / Resultaat. Stopt bij de ouder (Resultaat, waar je
        /// vandaan komt): de paginatitel ("… opmaken") is het huidige scherm en mag niet in het kruimelpad herhaald worden, dus de laatste kruimel blijft klikbaar.
        /// </summary>
        private void SetBudgetOpmakenBreadcrumb(DALCore.Models.BudgetVersie versie)
        {
            var label = string.IsNullOrWhiteSpace(versie.VersieNaam) ? $"v{versie.Versienummer}" : $"v{versie.Versienummer} • {versie.VersieNaam}";
            SetBudgetPageContext(versie.ProjectId, versie.Project?.ProjectName, nameof(BudgetResultaat), "Resultaat", new { versieId = versie.Id }, versieId: versie.Id, versieLabel: label);
            ViewData["BreadcrumbLastIsLink"] = true;
        }

        // ── DownloadBudgetExcel ───────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> DownloadBudgetExcel(int versieId)
        {
            var res = await BouwBudgetExcelAsync(versieId);
            if (res is null) return NotFound();
            return File(res.Value.Bytes, ExcelContentType, res.Value.Bestandsnaam);
        }

        private const string ExcelContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        private async Task<(byte[] Bytes, string Bestandsnaam)?> BouwBudgetExcelAsync(int versieId)
        {
            var versie = _uow.BudgetVersies.GetNoTracking()
                .Include(v => v.BudgetMaster)
                .Include(v => v.BudgetGegevens)
                .FirstOrDefault(v => v.Id == versieId);

            if (versie == null) return null;

            var resultaat = await _berekeningService.BerekenAsync(versieId);
            resultaat.Verkoop = await _verkoopVoorstelService.SamenvattingAsync(versieId);

            var sStart  = versie.BudgetGegevens?.SIndexStart  ?? 100m;
            var sHuidig = versie.BudgetGegevens?.SIndexHuidig ?? await _bouwIndex.GetActieveIndexAsync("S");
            var iStart  = versie.BudgetGegevens?.IIndexStart  ?? 100m;
            var iHuidig = versie.BudgetGegevens?.IIndexHuidig ?? await _bouwIndex.GetActieveIndexAsync("I2021");
            var gewogen = _bouwIndex.BerekenGewogenFactor(sStart, sHuidig, iStart, iHuidig);

            var activiteitLijnen = _uow.BudgetActivityLijnen.GetNoTracking()
                .Where(l => l.BudgetVersieId == versieId).ToList();

            var activiteiten = _uow.Activities.GetNoTracking().ToList();
            var groepen      = _uow.ActivityGroups.GetNoTracking().OrderBy(g => g.Lot).ToList();
            var oppervlaktes = _uow.BudgetOppervlaktes.GetNoTracking()
                .Where(o => o.BudgetVersieId == versieId).OrderBy(o => o.SortOrder).ToList();

            var verkoopParams = await _berekeningService.GetOrCreateParamsAsync(versieId);
            var verkoopResultaat = VerkoopResultaat.Bereken(resultaat.Verkoop, await _verkoopVoorstelService.BerekenAsync(versieId), await _verkoopVoorstelService.HerberekendeLijnenAsync(versieId),
                verkoopParams.MakelaarsCommissiePerc ?? 0m, verkoopParams.OverigeVerkoopkosten ?? 0m, resultaat.TotaalKosten);

            var excelBytes = _excelService.GenereerBudgetExcel(
                resultaat, versie, activiteitLijnen, activiteiten, groepen, oppervlaktes, gewogen, verkoopResultaat);

            var bestandsnaam = $"Budget_{versie.VersieNaam}_v{versie.Versienummer}_{DateTime.Now:yyyyMMdd}.xlsx"
                .Replace(Path.GetInvalidFileNameChars(), '_');

            return (excelBytes, bestandsnaam);
        }

        // ── BudgetExcelOpmaken — dezelfde volle pagina als bij de PDF (design 44d–f), nu voor de Excel ──

        [HttpGet]
        public IActionResult BudgetExcelOpmaken(int versieId)
        {
            var versie = _uow.BudgetVersies.GetNoTracking().Include(v => v.BudgetMaster).Include(v => v.Project).FirstOrDefault(v => v.Id == versieId);
            if (versie == null) return NotFound();
            SetBudgetOpmakenBreadcrumb(versie);
            ViewData["HelpScreenId"] = "budget-pdf-opmaken";
            return View("BudgetPdfOpmakenV2", new CPMCore.Models.Budget.BudgetPdfOpmakenModel
            {
                BudgetVersieId = versieId, ProjectId = versie.ProjectId, ProjectName = versie.Project?.ProjectName ?? "", Intern = true, Excel = true,
                BudgetNaam = string.IsNullOrWhiteSpace(versie.BudgetMaster?.Naam) ? "Budget" : versie.BudgetMaster!.Naam, Versienummer = versie.Versienummer
            });
        }

        /// <summary>Maakt de Excel op en bewaart hem in Documenten › Budgetten (zoals de PDF). Een fout komt als tekst in de body terug (status 500) zodat de pagina ze kan tonen.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> BudgetExcelMaken(int versieId)
        {
            try
            {
                var res = await BouwBudgetExcelAsync(versieId);
                if (res is null) return NotFound();
                Response.Headers["X-Bestandsnaam"] = res.Value.Bestandsnaam;
                Response.Headers["X-Bewaard"] = await BewaarBudgetBestandAsync(versieId, "Budget Excel", res.Value.Bytes, res.Value.Bestandsnaam, ExcelContentType) ? "1" : "0";
                return File(res.Value.Bytes, ExcelContentType, res.Value.Bestandsnaam);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Budget-Excel opmaken mislukt voor versie {Versie}", versieId);
                return StatusCode(500, ex.GetType().Name + ": " + ex.Message);
            }
        }
    }
}
