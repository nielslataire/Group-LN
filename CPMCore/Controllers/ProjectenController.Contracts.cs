using BOCore;
using CPMCore.Documents;
using CPMCore.Helpers;
using CPMCore.Models;
using CPMCore.Models.GlV2;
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
    /// <summary>Leveranciers/contracten van een project: contractoverzicht en -detail, toevoegen/bewerken, bijbestellingen, nacalculatie en printlijsten, calculatie-instellingen. Opgesplitst uit ProjectenController.cs (okt. 2026, "views/controllers/models structureren") — views in Views/Projecten/Contracts/. Zelfde partial class: alle private velden/services van ProjectenController.cs blijven gewoon bruikbaar.</summary>
    public partial class ProjectenController
    {
        // ========== PROJECT DETAIL CONTRACTEN ==========
        [HttpGet]
        //[Breadcrumb("Leveranciers")]
        [Breadcrumb("Leveranciers", FromAction = "Detail")]
        public ActionResult DetailContracts(int projectid)
        {
            ViewBag.sidebarcollapsed = "sidebar-left-collapsed";

            var model = new DetailContractsModel();
            var service = _projectService;
            var response = service.GetProjectContracts(projectid);

            if (response.Success)
            {
                model.Contracts = response.Values;
            }

            var invoiceSummaryResponse = service.GetProjectIncommingInvoiceCompanySummaries(projectid);
            var invoiceSummaries = invoiceSummaryResponse.Success ? invoiceSummaryResponse.Values : new List<CompanyInvoiceSummaryBO>();
            var contractCompanyIds = model.Contracts
                .Where(c => c.Company != null)
                .Select(c => c.Company.ID)
                .ToHashSet();

            var rows = new List<ContractSupplierRowModel>();

            // Groepeer contracten per leverancier (één rij per bedrijf)
            var contractsByCompany = model.Contracts
                .Where(c => c.Company != null)
                .GroupBy(c => c.Company.ID)
                .ToList();

            foreach (var group in contractsByCompany)
            {
                var company = group.First().Company;
                var summary = invoiceSummaries.FirstOrDefault(s => s.Company?.ID == company.ID);
                rows.Add(new ContractSupplierRowModel
                {
                    Contracts = group.ToList(),
                    Company = company,
                    TotalInvoiced = summary?.TotalInvoiced ?? 0
                });
            }

            foreach (var summary in invoiceSummaries.Where(s => s.Company != null && !contractCompanyIds.Contains(s.Company.ID)))
            {
                rows.Add(new ContractSupplierRowModel
                {
                    Contracts = new List<ContractBO>(),
                    Company = summary.Company,
                    TotalInvoiced = summary.TotalInvoiced
                });
            }

            model.SupplierRows = rows.OrderBy(r => r.Company?.Display).ToList();
            FillSupplierRowContacts(model.SupplierRows);
            var canWriteSuppliers = HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasWrite(PermissionCodes.ProjectsSuppliers);
            FillSupplierRowMeldingen(projectid, model.SupplierRows, canWriteSuppliers);
            var projectForCode = service.GetProjectByID(projectid);
            model.ProjectCode = projectForCode.Success ? projectForCode.Value?.ProjectCode : null;


            model.ProjectId = projectid;
            model.ProjectName = service.GetProjectNameById(projectid);

            //BREADCRUMBS
            var Index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var projectenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten")
            {
                Parent = Index,
            };
            var projectDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", model.ProjectName)
            {
                Parent = projectenIndex,
                RouteValues = new { projectid = projectid }
            };
            // DESIGN.md regel 2: het kruimelpad mag deze pagina zelf nooit als laatste item vermelden
            // (dat zou de titel dupliceren) — stopt daarom bij het project, niet bij een "Leveranciers"-
            // blad. Diepere pagina's (DetailContract/DetailSupplier/EditContract) bouwen intern nog wel
            // hun eigen "Leveranciers"-tussenknoop (met deze Action/RouteValues) als ECHTE voorouder —
            // dat is geen fout, enkel deze actie s' eigen blad mag het niet meer zijn.
            ViewData["BreadcrumbNode"] = projectDetail;
            var _ps = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            ViewBag.CanWriteProjectSuppliers = _ps.HasWrite(PermissionCodes.ProjectsSuppliers);
            ViewBag.CanDeleteProjectSuppliers = _ps.HasDelete(PermissionCodes.ProjectsSuppliers);
            SetPageHeader("ph ph-hard-hat", $"{model.ProjectName} - Leveranciers");
            ViewData["HelpScreenId"] = "projecten-leveranciers";
            return View(ViewData["UseGlV2Layout"] as bool? == true ? "DetailContractsV2" : "DetailContracts", model);
        }

        [HttpGet]
        [Breadcrumb("Leverancier detail", FromAction = "DetailContracts")]
        public ActionResult DetailContract(int projectid, int contractid)
        {
            ViewBag.sidebarcollapsed = "sidebar-left-collapsed";

            var model = new ProjectContractDetailModel();
            var projectService = _projectService;
            var companyService = _companyService;

            model.ProjectId = projectid;
            model.ProjectName = projectService.GetProjectNameById(projectid);

            var contractResponse = projectService.GetContract(contractid);
            if (contractResponse.Success)
            {
                model.Contract = contractResponse.Value;
            }
            else
            {
                model.Contract = null;
            }

            // Alle contracten van dit project — nodig voor zowel deze leverancier se eigen
            // contractenlijst als de inner-menu "Leveranciers"-teller (GetProjectSupplierCount), zodat
            // dat laatste geen tweede round-trip naar dezelfde data vraagt.
            var allContractsResponse = projectService.GetProjectContracts(projectid);
            var allContracts = allContractsResponse.Success ? allContractsResponse.Values : new List<ContractBO>();

            var companyId = model.Contract?.Company?.ID ?? 0;
            if (companyId > 0)
            {
                var companyResponse = companyService.GetCompanyByID(companyId);
                if (companyResponse.Success)
                {
                    model.Company = companyResponse.Value;
                }

                var invoiceResponse = projectService.GetProjectIncommingInvoicesByCompany(projectid, companyId);
                if (invoiceResponse.Success)
                {
                    model.IncommingInvoices = invoiceResponse.Values
                        .OrderByDescending(m => m.IncommingInvoiceDate)
                        .ToList();
                }

                // Laad alle contracten van deze leverancier voor dit project
                model.Contracts = allContracts
                    .Where(c => c.Company?.ID == companyId)
                    .ToList();
            }

            model.HasContract = model.Contracts.Any();
            model.SupplierCount = GetProjectSupplierCount(projectid, allContracts);
            FillSiteManagerInfo(model);
            FillSupplierTabs(model);
            model.Attesten = LaadContractAttesten(projectid);
            model.WerkenAfgerondOp = WerkenAfgerondOp(projectid, model.Company?.CompanyId ?? 0);

            var index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var projectenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten")
            {
                Parent = index,
            };
            var projectDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", model.ProjectName)
            {
                Parent = projectenIndex,
                RouteValues = new { projectid = projectid }
            };
            var projectContracts = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("DetailContracts", "Projecten", "Leveranciers")
            {
                Parent = projectDetail,
                RouteValues = new { projectid = projectid }
            };
            // DESIGN.md regel 2: geen eigen blad hier — de titel (companyName) zou anders letterlijk
            // herhaald worden als laatste kruimel. Stopt bij "Leveranciers", een echte voorouder.
            ViewData["BreadcrumbNode"] = projectContracts;

            // gl-v2 (DetailContractV2): DetailContracts is de enige actie in deze groep die deze
            // permissievlaggen al zette — het legacy DetailContract.cshtml gebruikt ze wel (Bewerken/
            // Verwijderen-knoppen) maar kreeg ze hier nooit gevuld, dus die knoppen renderden op deze
            // pagina altijd als verborgen. Zelfde berekening als DetailContracts, nu ook hier.
            var _psDetail = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            ViewBag.CanWriteProjectSuppliers = _psDetail.HasWrite(PermissionCodes.ProjectsSuppliers);
            ViewBag.CanDeleteProjectSuppliers = _psDetail.HasDelete(PermissionCodes.ProjectsSuppliers);

            SetPageHeader("bx bx-building-house", $"{model.ProjectName} - {model.Company?.Bedrijfsnaam ?? "Leverancier detail"}");
            ViewData["HelpScreenId"] = "projecten-leverancier-detail";
            return View(ViewData["UseGlV2Layout"] as bool? == true ? "DetailContractV2" : "DetailContract", model);
        }

        /// <summary>Wie je belt/mailt per leverancier en wat die doet (gsm-lijst, design-handoff 64g/64h): voorkeur voor de werfleider van het contract,
        /// anders de eerste contactpersoon met een nummer, anders het nummer van de fiche. Eén query per tabel, geen N+1.</summary>
        private void FillSupplierRowContacts(List<ContractSupplierRowModel> rows)
        {
            var ids = rows.Where(r => r.Company != null).Select(r => r.Company.ID).Distinct().ToList();
            if (ids.Count == 0) return;
            var infos = _db.CompanyInfo.AsNoTracking().Where(c => ids.Contains(c.CompanyId))
                .Select(c => new { c.CompanyId, c.Email, c.Telefoon1, c.Gsm }).ToList().ToDictionary(c => c.CompanyId);
            var contacts = _db.CompanyContacts.AsNoTracking().Where(c => ids.Contains(c.CompanyId)).ToList()
                .GroupBy(c => c.CompanyId).ToDictionary(g => g.Key, g => g.ToList());
            string? Pick(string? a, string? b) => !string.IsNullOrWhiteSpace(a) ? a.Trim() : (string.IsNullOrWhiteSpace(b) ? null : b.Trim());
            foreach (var row in rows)
            {
                if (row.Company == null) continue;
                infos.TryGetValue(row.Company.ID, out var info);
                contacts.TryGetValue(row.Company.ID, out var list);
                list ??= new();
                var smId = row.Contracts.Select(c => c.SiteManagerContactId).FirstOrDefault(x => x.HasValue && x.Value > 0);
                var person = (smId.HasValue ? list.FirstOrDefault(c => c.ContactId == smId.Value) : null)
                    ?? list.FirstOrDefault(c => !string.IsNullOrWhiteSpace(c.Gsm) || !string.IsNullOrWhiteSpace(c.Telefoon));
                row.Phone = Pick(person?.Gsm, person?.Telefoon) ?? Pick(info?.Gsm, info?.Telefoon1);
                row.ContactName = person == null ? null : ((person.ContactVoornaam ?? "") + " " + (person.ContactNaam ?? "")).Trim();
                if (string.IsNullOrWhiteSpace(row.ContactName)) row.ContactName = null;
                row.Email = Pick(info?.Email, person?.Email) ?? list.Select(c => c.Email).FirstOrDefault(e => !string.IsNullOrWhiteSpace(e))?.Trim();
                var names = row.Contracts.SelectMany(c => c.Activities ?? new List<ContractActivityBO>()).Select(a => a.Activity?.Name)
                    .Where(n => !string.IsNullOrWhiteSpace(n)).Distinct().Take(2).ToList();
                row.Subtitle = names.Count > 0 ? string.Join(", ", names) : row.Contracts.Select(c => c.ContractName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n));
            }
        }

        /// <summary>Stand van de verzekeringsattesten per contract, met dezelfde regels als Verzekeringen en de dashboardmeldingen.</summary>
        private Dictionary<int, VzAttestRij> LaadContractAttesten(int projectid)
        {
            try
            {
                var svc = HttpContext.RequestServices.GetRequiredService<CPMCore.Services.Verzekeringen.VerzekeringService>();
                var overzicht = svc.GetOverzichtAsync(projectid, "attesten", false, false, metBudget: false).GetAwaiter().GetResult();
                return overzicht.Attesten.ToDictionary(a => a.ContractId);
            }
            catch (Exception ex)
            {
                // De leverancierspagina's mogen niet stuklopen op de verzekeringen.
                HttpContext.RequestServices.GetRequiredService<ILogger<ProjectenController>>().LogError(ex, "Verzekeringsattesten van project {ProjectId} niet geladen", projectid);
                return new();
            }
        }

        /// <summary>Is de aannemer klaar volgens de planning? Dat is zo als hij minstens één taak heeft (zelf als uitvoerder, of geërfd van de fase)
        /// in een actieve planning van dit project en al die taken afgerond zijn. Geeft dan de datum van de laatste, anders null.</summary>
        private DateOnly? WerkenAfgerondOp(int projectid, int companyid)
        {
            if (companyid <= 0) return null;
            var secties = _db.PlanningSectie.AsNoTracking()
                .Where(s => s.ProjectId == projectid && s.IsActief && (s.BouwPlanningId == null || s.BouwPlanning.IsActief))
                .Select(s => new { s.Id, s.ParentSectieId, s.UitvoerderCompanyId })
                .ToList()
                .ToDictionary(s => s.Id);
            if (secties.Count == 0) return null;
            var sectieIds = secties.Keys.ToList();
            var taken = _db.PlanningTaak.AsNoTracking()
                .Where(t => sectieIds.Contains(t.PlanningSectieId))
                .Select(t => new { t.PlanningSectieId, t.UitvoerderCompanyId, t.IsAfgerond, t.AfgerondOp, t.Einddatum })
                .ToList();

            int? VanFase(int? sectieId)
            {
                // De teller beschermt tegen een lus in de fasestructuur.
                for (var i = 0; i < 20 && sectieId.HasValue && secties.TryGetValue(sectieId.Value, out var s); i++, sectieId = s.ParentSectieId)
                    if (s.UitvoerderCompanyId.HasValue) return s.UitvoerderCompanyId;
                return null;
            }

            var eigen = taken.Where(t => (t.UitvoerderCompanyId ?? VanFase(t.PlanningSectieId)) == companyid).ToList();
            if (eigen.Count == 0 || eigen.Any(t => !t.IsAfgerond)) return null;
            return eigen.Max(t => t.AfgerondOp ?? t.Einddatum) ?? DateOnly.FromDateTime(DateTime.Today);
        }

        /// <summary>De open punten per leverancier: die van elk contract, plus de inhoudingsplicht uit de laatste controle.</summary>
        private void FillSupplierRowMeldingen(int projectid, List<ContractSupplierRowModel> rows, bool canWrite)
        {
            var attesten = LaadContractAttesten(projectid);
            foreach (var row in rows)
            {
                var meervoud = row.Contracts.Count > 1;
                foreach (var c in row.Contracts)
                {
                    attesten.TryGetValue(c.Id, out var attest);
                    var naam = string.IsNullOrWhiteSpace(c.ContractName) ? "Contract" : c.ContractName;
                    row.Meldingen.AddRange(ContractMeldingen.Voor(c, attest, canWrite)
                        .Select(m => meervoud ? m with { Titel = $"{m.Titel} ({naam})" } : m));
                }
            }

            try
            {
                var open = HttpContext.RequestServices.GetRequiredService<IRetainmentCheckService>().GetOpenObligationsAsync(HttpContext.RequestAborted).GetAwaiter().GetResult();
                if (open.Count == 0) return;
                // Vergelijken op de 10 cijfers van het ondernemingsnummer, los van "BE", punten en spaties.
                string Cijfers(string? s)
                {
                    var d = new string((s ?? "").Where(char.IsDigit).ToArray());
                    return d.Length == 9 ? "0" + d : d;
                }
                var teHouden = open.Select(o => Cijfers(string.IsNullOrWhiteSpace(o.EnterpriseNumber) ? o.EnterpriseIdentifier : o.EnterpriseNumber))
                    .Where(n => n.Length == 10).ToHashSet();
                var ids = rows.Where(r => r.Company != null).Select(r => r.Company.ID).ToList();
                var nummers = _db.CompanyInfo.AsNoTracking().Where(c => ids.Contains(c.CompanyId))
                    .Select(c => new { c.CompanyId, c.VatNumber, c.Ondernemingsnummer }).ToList();
                var metPlicht = nummers.Where(n => teHouden.Contains(Cijfers(string.IsNullOrWhiteSpace(n.VatNumber) ? n.Ondernemingsnummer : n.VatNumber)))
                    .Select(n => n.CompanyId).ToHashSet();
                foreach (var row in rows.Where(r => r.Company != null && metPlicht.Contains(r.Company.ID)))
                    row.Meldingen.Insert(0, new ContractMelding("Inhoudingsplicht: inhouden bij betaling", "", "ph-shield-warning", true));
            }
            catch { /* een storing bij de inhoudingsplicht mag het overzicht nooit stukmaken */ }
        }

        /// <summary>Naam, functie, gsm en e-mail van de werfleiders van de contracten op de detailpagina
        /// (kaart "Werfleider aannemer", design-handoff 14i). Komt uit de contactpersonen van de leverancier.</summary>
        private void FillSiteManagerInfo(ProjectContractDetailModel model)
        {
            var ids = model.Contracts
                .Where(c => c.SiteManagerContactId.HasValue && c.SiteManagerContactId.Value > 0)
                .Select(c => c.SiteManagerContactId!.Value)
                .Distinct()
                .ToList();
            if (ids.Count == 0) return;

            foreach (var c in _db.CompanyContacts.AsNoTracking().Where(c => ids.Contains(c.ContactId)).ToList())
            {
                model.SiteManagers[c.ContactId] = new SiteManagerInfo
                {
                    ContactId = c.ContactId,
                    Name = ((c.ContactVoornaam ?? "") + " " + (c.ContactNaam ?? "")).Trim(),
                    Role = string.IsNullOrWhiteSpace(c.Functie) ? null : c.Functie.Trim(),
                    Phone = !string.IsNullOrWhiteSpace(c.Gsm) ? c.Gsm.Trim() : (string.IsNullOrWhiteSpace(c.Telefoon) ? null : c.Telefoon.Trim()),
                    Email = string.IsNullOrWhiteSpace(c.Email) ? null : c.Email.Trim()
                };
            }
        }

        /// <summary>Gegevens voor de tabbladen Leverancier en Portaaltoegang (design-handoff 14g/14h): de
        /// contactpersonen met hun portaalstatus en alle contracten van de leverancier (ook in andere projecten).
        /// Alles uit bestaande tabellen; er is geen eigen opslag voor dit scherm.</summary>
        private void FillSupplierTabs(ProjectContractDetailModel model)
        {
            var companyId = model.Company?.CompanyId ?? 0;
            if (companyId <= 0) return;

            model.CanEditSupplier = HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasWrite(PermissionCodes.Suppliers);

            var siteManagerIds = model.Contracts
                .Where(c => c.SiteManagerContactId.HasValue && c.SiteManagerContactId.Value > 0)
                .Select(c => c.SiteManagerContactId!.Value).ToHashSet();

            var rawContacts = _db.CompanyContacts.AsNoTracking()
                .Where(c => c.CompanyId == companyId)
                .OrderBy(c => c.ContactNaam).ThenBy(c => c.ContactVoornaam)
                .ToList();

            var emails = rawContacts.Where(c => !string.IsNullOrWhiteSpace(c.Email))
                .Select(c => c.Email!.Trim().ToLower()).Distinct().ToList();
            var users = emails.Count == 0
                ? new List<Users>()
                : _db.Users.AsNoTracking().Where(u => u.Email != null && emails.Contains(u.Email.Trim().ToLower())).ToList();
            var userIds = users.Select(u => u.Id).ToList();
            var invites = _db.UserGuestInvitation.AsNoTracking().Where(i => userIds.Contains(i.UserId)).ToList();
            var access = _db.UserCompanyAccess.AsNoTracking().Where(a => a.CompanyId == companyId && userIds.Contains(a.UserId)).ToList();

            model.Contacts = rawContacts.Select(c =>
            {
                var mail = c.Email?.Trim().ToLower();
                var user = mail == null ? null : users.FirstOrDefault(u => u.Email?.Trim().ToLower() == mail);
                var invite = user == null ? null : invites.FirstOrDefault(i => i.UserId == user.Id);
                var acc = user == null ? null : access.FirstOrDefault(a => a.UserId == user.Id);
                return new SupplierTabContact
                {
                    ContactId = c.ContactId,
                    Name = ((c.ContactVoornaam ?? "") + " " + (c.ContactNaam ?? "")).Trim(),
                    Role = string.IsNullOrWhiteSpace(c.Functie) ? null : c.Functie.Trim(),
                    Phone = !string.IsNullOrWhiteSpace(c.Gsm) ? c.Gsm.Trim() : (string.IsNullOrWhiteSpace(c.Telefoon) ? null : c.Telefoon.Trim()),
                    Email = string.IsNullOrWhiteSpace(c.Email) ? null : c.Email.Trim(),
                    IsSiteManager = siteManagerIds.Contains(c.ContactId),
                    PortalStatus = invite?.InvitationStatus,
                    IsFullCompanyAdmin = acc?.Role == CPMCore.Services.ContractorAccessRole.VolledigVerantwoordelijk,
                    LinkedUserId = user?.Id,
                    LastLoginAt = invite?.LastLoginAt
                };
            }).ToList();

            // Inhoudingsplicht: de laatste geslaagde controle, zoals op de leveranciersfiche. Nooit de pagina laten stuklopen op deze externe bron.
            try
            {
                var retainment = HttpContext.RequestServices.GetRequiredService<IRetainmentCheckService>();
                var ci = _db.CompanyInfo.AsNoTracking().Where(c => c.CompanyId == companyId).Select(c => new { c.VatNumber, c.Ondernemingsnummer }).FirstOrDefault();
                var identifier = !string.IsNullOrWhiteSpace(ci?.VatNumber) ? ci!.VatNumber : ci?.Ondernemingsnummer;
                model.RetainmentConfigured = retainment.IsConfigured;
                model.RetainmentHasIdentifier = !string.IsNullOrWhiteSpace(identifier);
                if (model.RetainmentHasIdentifier)
                {
                    model.LastRetainment = retainment.GetHistoryForEnterpriseAsync(identifier!, 5, HttpContext.RequestAborted).GetAwaiter().GetResult().FirstOrDefault(h => !h.Failed);
                }
                model.CanCheckRetainment = HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasWrite(PermissionCodes.Invoicing);
            }
            catch { /* een storing bij de RSZ-bron mag het contract nooit stukmaken */ }

            // Contractprijs = loten + bijbestellingen, zoals op de contractpagina zelf.
            var contracts = _db.Contract.AsNoTracking()
                .Where(c => c.CompanyId == companyId)
                .OrderBy(c => c.ProjectId).ThenBy(c => c.Id)
                .Select(c => new
                {
                    c.Id,
                    c.ProjectId,
                    ProjectName = c.Project != null ? c.Project.ProjectName : "",
                    c.ContractName,
                    Signed = c.ContractSigned == true,
                    Lots = c.ContractActivity.Sum(a => (decimal?)a.Price) ?? 0m
                })
                .ToList();
            var contractIds = contracts.Select(c => c.Id).ToList();
            var extras = _db.ContractAdditionalOrder.AsNoTracking()
                .Where(o => contractIds.Contains(o.ContractActivity.ContractId))
                .GroupBy(o => o.ContractActivity.ContractId)
                .Select(g => new { ContractId = g.Key, Total = g.Sum(o => o.Price) })
                .ToDictionary(x => x.ContractId, x => x.Total);

            model.OtherContracts = contracts.Select(c => new SupplierTabContract
            {
                ContractId = c.Id,
                ProjectId = c.ProjectId,
                ProjectName = c.ProjectName,
                ContractName = c.ContractName,
                Signed = c.Signed,
                Price = c.Lots + (extras.TryGetValue(c.Id, out var extra) ? extra : 0m)
            }).ToList();
        }

        [HttpGet]
        [Breadcrumb("Leverancier detail", FromAction = "DetailContracts")]
        public ActionResult DetailSupplier(int projectid, int companyid)
        {
            ViewBag.sidebarcollapsed = "sidebar-left-collapsed";

            var model = new ProjectContractDetailModel();
            var projectService = _projectService;
            var companyService = _companyService;

            model.ProjectId = projectid;
            model.ProjectName = projectService.GetProjectNameById(projectid);
            model.Contract = null;

            var companyResponse = companyService.GetCompanyByID(companyid);
            if (companyResponse.Success)
            {
                model.Company = companyResponse.Value;
            }

            var invoiceResponse = projectService.GetProjectIncommingInvoicesByCompany(projectid, companyid);
            if (invoiceResponse.Success)
            {
                model.IncommingInvoices = invoiceResponse.Values
                    .OrderByDescending(m => m.IncommingInvoiceDate)
                    .ToList();
            }

            // Laad alle contracten van dit project — voor deze leverancier se eigen contractenlijst
            // én (ongefilterd) voor de inner-menu "Leveranciers"-teller hieronder.
            var allContractsResponse = projectService.GetProjectContracts(projectid);
            var allContracts = allContractsResponse.Success ? allContractsResponse.Values : new List<ContractBO>();
            model.Contracts = allContracts
                .Where(c => c.Company?.ID == companyid)
                .ToList();
            model.HasContract = model.Contracts.Any();
            model.SupplierCount = GetProjectSupplierCount(projectid, allContracts);
            FillSiteManagerInfo(model);
            FillSupplierTabs(model);
            model.Attesten = LaadContractAttesten(projectid);
            model.WerkenAfgerondOp = WerkenAfgerondOp(projectid, model.Company?.CompanyId ?? 0);

            var index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var projectenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten")
            {
                Parent = index,
            };
            var projectDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", model.ProjectName)
            {
                Parent = projectenIndex,
                RouteValues = new { projectid = projectid }
            };
            var projectContracts = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("DetailContracts", "Projecten", "Leveranciers")
            {
                Parent = projectDetail,
                RouteValues = new { projectid = projectid }
            };
            // DESIGN.md regel 2: zelfde reden als DetailContract hierboven — geen eigen blad, dat zou
            // de titel (companyName) herhalen. Stopt bij "Leveranciers".
            ViewData["BreadcrumbNode"] = projectContracts;

            // gl-v2: zelfde ontbrekende-vlaggen-fix als DetailContract hierboven — deze actie deelt
            // exact dezelfde view (met of zonder een specifiek contractid binnengekomen).
            var _psSupplier = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            ViewBag.CanWriteProjectSuppliers = _psSupplier.HasWrite(PermissionCodes.ProjectsSuppliers);
            ViewBag.CanDeleteProjectSuppliers = _psSupplier.HasDelete(PermissionCodes.ProjectsSuppliers);

            SetPageHeader("bx bx-building-house", $"{model.ProjectName} - {model.Company?.Bedrijfsnaam ?? "Leverancier detail"}");
            ViewData["HelpScreenId"] = "projecten-leverancier-detail";
            return View(ViewData["UseGlV2Layout"] as bool? == true ? "DetailContractV2" : "DetailContract", model);
        }

        [HttpGet]
        //[Breadcrumb("Nacalculatie")]
        [Breadcrumb("Nacalculatie", FromAction = "Detail")]
        public ActionResult Recalculation(int projectid)
        {
            ViewBag.sidebarcollapsed = "sidebar-left-collapsed";
            ProjectContractsModel model = new ProjectContractsModel();
            var service = _projectService;
            var aservice = _activityService;
            model.ProjectId = projectid;
            model.ProjectName = service.GetProjectNameById(projectid);
            // Get Units
            var response = aservice.GetActivityGroups();
            model.ActivityGroups = response.Values;
            var response2 = service.GetProjectContracts(projectid);
            model.Contracts = response2.Values;
            var response3 = service.GetProjectBudget(projectid);
            model.BudgetActivities = response3.Values;
            var response4 = service.GetProjectIncommingInvoicesForRecalculation(projectid);
            model.IncommingInvoicesActivities = response4.Values;

            //BREADCRUMBS
            var Index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var projectenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten")
            {
                Parent = Index,
            };
            var projectDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", model.ProjectName)
            {
                Parent = projectenIndex,
                RouteValues = new { projectid = projectid }
            };
            var projectRecalc = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Recalculation", "Projecten", "Nacalculatie")
            {
                Parent = projectDetail,
                RouteValues = new { projectid = projectid }
            };
            ViewData["BreadcrumbNode"] = projectRecalc;
            var _ps = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            var canWriteCalc = _ps.HasWrite(PermissionCodes.ProjectsPostCalculation);
            ViewBag.CanWriteProjectCalculation = canWriteCalc;

            SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Nacalculatie");
            if (ViewData["UseGlV2Layout"] as bool? == true)
            {
                var indexVm = BuildRecalculationIndexV2Vm(model, canWriteCalc);
                indexVm.BorgenNuVrij = BorgSvc.GetOverzichtAsync(projectid).GetAwaiter().GetResult().AantalNuVrij;
                ViewData["HelpScreenId"] = "nacalculatie-overzicht";
                return View("RecalculationV2", indexVm);
            }
            return View(model);
        }

        /// <summary>Gedeelde sommen voor heel de Nacalculatie V2 (42a/42b/42c/42f) — zelfde formules als
        /// Recalculation.cshtml (legacy). Instance-methodes (niet lokale functies) zodat zowel
        /// <see cref="BuildRecalculationIndexV2Vm"/> als <see cref="BuildRecalculationDetailV2Vm"/> ze kunnen
        /// delen i.p.v. elk hun eigen kopie te laten verschillen.</summary>
        private static decimal RecalcContractSom(IEnumerable<ContractBO> contracten, int? groupId, int? activityId) => contracten
            .SelectMany(c => c.Activities)
            .Where(a => groupId == null || a.Activity.Group.ID == groupId)
            .Where(a => activityId == null || a.Activity.ID == activityId)
            .Sum(a => a.EffectivePrice);
        private static decimal RecalcFactuurSom(IEnumerable<IncommingInvoiceActivityBO> facturen, int? groupId, int? activityId, bool meerwerkKlant) => facturen
            .Where(f => meerwerkKlant ? f.IncommingInvoiceType == IncommingInvoiceType.Meerwerk_Klant : f.IncommingInvoiceType != IncommingInvoiceType.Meerwerk_Klant)
            .Where(f => groupId == null || f.Activity.Group.ID == groupId)
            .Where(f => activityId == null || f.Activity.ID == activityId)
            .Sum(f => f.SignedPrice);
        /// <summary>Begroot-bron (design-handoff 42e punt 01): ofwel een rij per legacy BudgetActivityBO, ofwel
        /// een rij per budgetflow-lijn van het definitief budget — zie <see cref="GetBegrootRegelsV2"/>. De rest
        /// van de Nacalculatie-sommen weet niet (en moet niet weten) welke van de twee het is.</summary>
        private readonly record struct BegrootRegel(int ActivityId, int GroupId, decimal Bedrag);

        private static decimal RecalcBudgetSom(IEnumerable<BegrootRegel> begroot, int? groupId, int? activityId) => begroot
            .Where(b => groupId == null || b.GroupId == groupId)
            .Where(b => activityId == null || b.ActivityId == activityId)
            .Sum(b => b.Bedrag);
        private static string RecalcGeld(decimal v) => $"€ {v:N2}";

        /// <summary>Begroot-bron bepalen: het definitief budget (via de budgetflow-module, design-handoff 42e
        /// punt 01) als er één bestaat voor dit project, anders het oude, eenvoudige per-activiteit-budget
        /// (Model.BudgetActivities, zoals CalculationSettings dat nog steeds alleen gebruikt/bewerkt — dat
        /// scherm en de legacy Recalculation-pagina's blijven dus ongewijzigd werken). <c>.GetAwaiter().GetResult()</c>
        /// i.p.v. de hele actie async maken: één disjuncte call, geen SynchronizationContext-risico onder Kestrel.</summary>
        private (List<BegrootRegel> Regels, string? BronLabel) GetBegrootRegelsV2(int projectId, List<BudgetActivityBO> legacyBudget)
        {
            var definitief = _uow.BudgetVersies.GetNoTracking()
                .Where(v => v.ProjectId == projectId && v.Status == DALCore.Models.BudgetVersie.StatusDefinitief)
                .Select(v => new { v.Id, v.Versienummer, Naam = v.BudgetMaster.Naam })
                .FirstOrDefault();
            if (definitief != null)
            {
                var regels = GetDefinitiefBegrootRegels(definitief.Id);
                // Handmatige regels (42d "Budget instellen") overschrijven het definitieve bedrag per activiteit;
                // een handmatige activiteit die niet in het definitief budget staat komt er gewoon bij.
                var aangepast = legacyBudget.Select(b => b.Activity.ID).Distinct().ToList();
                if (aangepast.Count > 0)
                {
                    regels = regels.Where(r => !aangepast.Contains(r.ActivityId))
                        .Concat(legacyBudget.Select(b => new BegrootRegel(b.Activity.ID, b.Activity.Group.ID, b.Price))).ToList();
                    return (regels, $"{definitief.Naam} v{definitief.Versienummer} · {aangepast.Count} aangepast");
                }
                return (regels, $"{definitief.Naam} v{definitief.Versienummer}");
            }
            return (legacyBudget.Select(b => new BegrootRegel(b.Activity.ID, b.Activity.Group.ID, b.Price)).ToList(), null);
        }

        /// <summary>Het begroot van een definitief budget per activiteit, zoals het budget zelf rekent (stap 6 en stap 9):
        /// (1) elke activiteitenlijn tegen het gecorrigeerde bedrag (alt. prijs x correctie per activiteit, 0 telt als geen kost,
        /// lijnen zonder bedrag tellen niet mee), en (2) de kostenposten van het resultaat die een eigen activiteit hebben
        /// (projectcoördinatie, architect, ingenieur, decennale + ABR, opmeting, sondering, Wet Breyne en straight loan).
        /// Posten waarvan de activiteit al als lijn in stap 6 staat worden niet nog eens opgeteld. Onvoorzien, grondkosten, forfaits
        /// en publiciteit hebben in het budget geen activiteit en komen dus niet in de nacalculatie.</summary>
        private List<BegrootRegel> GetDefinitiefBegrootRegels(int versieId)
        {
            var groepen = _budgetActivityService.GetLotGroepenAsync(versieId).GetAwaiter().GetResult();
            var regels = groepen.SelectMany(g => g.Lijnen)
                .Where(l => l.TotaalAlternatief > 0m)
                .Select(l => new BegrootRegel(l.ActivityId, l.GroupId, l.TotaalAlternatief * (l.Correctiefactor < 0m ? 1m : l.Correctiefactor)))
                .ToList();

            var resultaat = _berekeningService.BerekenAsync(versieId).GetAwaiter().GetResult();
            var reedsAanwezig = regels.Select(r => r.ActivityId).ToHashSet();
            var posten = resultaat.KostenOpBouw.Concat(resultaat.Financiering)
                .Where(k => k.ActivityId.HasValue && k.Bedrag != 0m && !reedsAanwezig.Contains(k.ActivityId.Value))
                .GroupBy(k => k.ActivityId!.Value)
                .ToDictionary(g => g.Key, g => g.Sum(k => k.Bedrag));
            if (posten.Count > 0)
            {
                var groepPerActiviteit = _db.Activity.AsNoTracking()
                    .Where(a => posten.Keys.Contains(a.ActivityId))
                    .ToDictionary(a => a.ActivityId, a => a.GroupId);
                foreach (var p in posten)
                    if (groepPerActiviteit.TryGetValue(p.Key, out var groepId))
                        regels.Add(new BegrootRegel(p.Key, groepId, p.Value));
            }
            return regels;
        }

        /// <summary>Categorieën + per-activiteit-rijen met badges/voortgang — exact de 42a-tabel-logica,
        /// hier gedeeld zodat 42b/42f se tier-1 tabbar (enkel de signaaldots) dezelfde badges toont.</summary>
        private static List<RecalculationCategoryV2> BuildCategorieenV2(List<ActivityGroupBO> groepen, List<ContractBO> contracten, List<BegrootRegel> begroot, List<IncommingInvoiceActivityBO> facturen)
        {
            var categorieen = new List<RecalculationCategoryV2>();
            foreach (var groep in groepen)
            {
                var activiteiten = groep.Activities
                    .Where(a => contracten.Any(c => c.Activities.Any(ca => ca.Activity.ID == a.ID))
                             || begroot.Any(b => b.ActivityId == a.ID)
                             || facturen.Any(f => f.Activity.ID == a.ID))
                    .OrderBy(a => a.Name)
                    .ToList();

                var rijen = activiteiten.Select(a =>
                {
                    var heeftBudget = begroot.Any(b => b.ActivityId == a.ID);
                    var gecontracteerd = RecalcContractSom(contracten, null, a.ID);
                    var gefactureerd = RecalcFactuurSom(facturen, null, a.ID, meerwerkKlant: false);
                    var (status, tone) = gefactureerd == gecontracteerd ? ("Volledig", "is-positive")
                        : gefactureerd < gecontracteerd ? ("Gedeeltelijk", "is-neutral")
                        : ("Over", "is-blocked");
                    return new RecalculationActivityRowV2
                    {
                        ActivityId = a.ID, Naam = a.Name,
                        Begroot = heeftBudget ? RecalcBudgetSom(begroot, null, a.ID) : null,
                        Gecontracteerd = gecontracteerd, Gefactureerd = gefactureerd,
                        MeerwerkKlant = RecalcFactuurSom(facturen, null, a.ID, meerwerkKlant: true),
                        Status = status, StatusTone = tone,
                    };
                }).ToList();

                categorieen.Add(new RecalculationCategoryV2
                {
                    GroupId = groep.ID, Naam = groep.Name,
                    Begroot = RecalcBudgetSom(begroot, groep.ID, null), Gecontracteerd = RecalcContractSom(contracten, groep.ID, null),
                    Gefactureerd = RecalcFactuurSom(facturen, groep.ID, null, meerwerkKlant: false),
                    MeerwerkKlant = RecalcFactuurSom(facturen, groep.ID, null, meerwerkKlant: true),
                    Activiteiten = rijen,
                });
            }
            return categorieen;
        }

        /// <summary>Zelfde sommen/statuslogica als Recalculation.cshtml (legacy) — enkel herschikt in een
        /// Vm i.p.v. in de view uitgerekend, zodat RecalculationV2.cshtml dun blijft (gl-v2-conventie).</summary>
        private RecalculationIndexV2Vm BuildRecalculationIndexV2Vm(ProjectContractsModel m, bool canWrite)
        {
            var (begroot, bronLabel) = GetBegrootRegelsV2(m.ProjectId, m.BudgetActivities);
            var begrootTotaal = RecalcBudgetSom(begroot, null, null);
            var contractTotaal = RecalcContractSom(m.Contracts, null, null);
            var factuurTotaal = RecalcFactuurSom(m.IncommingInvoicesActivities, null, null, meerwerkKlant: false);
            var meerwerkTotaal = RecalcFactuurSom(m.IncommingInvoicesActivities, null, null, meerwerkKlant: true);
            var verschilBegrootContract = begrootTotaal - contractTotaal;
            var nogTeFactureren = contractTotaal - factuurTotaal;
            var pctGecontracteerdVanBegroot = begrootTotaal > 0 ? contractTotaal / begrootTotaal * 100m : 0m;
            var pctGefactureerdVanContract = contractTotaal > 0 ? factuurTotaal / contractTotaal * 100m : 0m;

            // Exacte labels/volgorde/hints — design-handoff 42a (KPI-rij): Begroot · Gecontracteerd · Gefactureerd ·
            // Meerwerk klanten · Begroot – contract · Nog te factureren. "Begroot" se hint toont de echte bron
            // (design-handoff 42e punt 01: "Vergeleken met [definitief budget]") zodra er een Definitief budget
            // bestaat voor dit project — anders geen hint, net als vroeger (het oude per-activiteit-budget).
            var kpis = new List<GlV2KpiItemVm>
            {
                new() { Label = "Begroot", Value = RecalcGeld(begrootTotaal), IconClass = "ph-wallet", Hint = bronLabel, HintInline = true },
                new() { Label = "Gecontracteerd", Value = RecalcGeld(contractTotaal), IconClass = "ph-file-text", Hint = $"{pctGecontracteerdVanBegroot:N0} % van begroot", HintInline = true },
                new() { Label = "Gefactureerd", Value = RecalcGeld(factuurTotaal), IconClass = "ph-receipt", Hint = $"{pctGefactureerdVanContract:N0} % van contract", HintInline = true },
                new() { Label = "Meerwerk klanten", Value = RecalcGeld(meerwerkTotaal), IconClass = "ph-user-plus", Hint = meerwerkTotaal == 0 ? "geen WO gefactureerd" : null, HintInline = true },
                new() { Label = "Begroot – contract", Value = (verschilBegrootContract < 0 ? "– " : "") + RecalcGeld(Math.Abs(verschilBegrootContract)), IconClass = "ph-scales", Tone = verschilBegrootContract < 0 ? GlV2KpiTone.Danger : GlV2KpiTone.Primary, Hint = verschilBegrootContract < 0 ? "boven budget" : "nog vrij", HintInline = true },
                new()
                {
                    Label = "Nog te factureren", Value = (nogTeFactureren < 0 ? "– " : "") + RecalcGeld(Math.Abs(nogTeFactureren)), IconClass = "ph-warning",
                    Tone = nogTeFactureren < 0 ? GlV2KpiTone.Danger : GlV2KpiTone.Primary, Hint = nogTeFactureren < 0 ? "overfacturatie" : "door leveranciers", HintInline = true,
                },
            };

            // Alle groepen tonen, ook zonder enige activiteit (bv. "Schilderwerken" in 42a) — die krijgt in de
            // view enkel een gedimde rij (RecalculationCategoryV2.IsLeeg), wordt niet uit de tabel weggelaten.
            var categorieen = BuildCategorieenV2(m.ActivityGroups, m.Contracts, begroot, m.IncommingInvoicesActivities);

            return new RecalculationIndexV2Vm { ProjectId = m.ProjectId, ProjectName = m.ProjectName, CanWrite = canWrite, Kpis = kpis, Categorieen = categorieen };
        }

        [HttpGet]
        public IActionResult PrintRecalculation(int projectid)
        {
            // 1) Haal het model op zoals je Recalculation-view dat ook doet
            ProjectContractsModel model = new ProjectContractsModel();
            var service = _projectService;
            var aservice = _activityService;
            model.ProjectId = projectid;
            model.ProjectName = service.GetProjectNameById(projectid);
            // Get Units
            var response = aservice.GetActivityGroups();
            model.ActivityGroups = response.Values;
            var response2 = service.GetProjectContracts(projectid);
            model.Contracts = response2.Values;
            var response3 = service.GetProjectBudget(projectid);
            model.BudgetActivities = response3.Values;
            var response4 = service.GetProjectIncommingInvoicesForRecalculation(projectid);
            model.IncommingInvoicesActivities = response4.Values;
            if (model == null)
                return NotFound();

            // 2) Logo laden
            byte[] logoBytes = null;
            var logoPath = Path.Combine(_env.WebRootPath, "Img", "logo.png");
            if (System.IO.File.Exists(logoPath))
                logoBytes = System.IO.File.ReadAllBytes(logoPath);

            // 3) Optioneel: Avenir registreren (indien TTF’s aanwezig)
            //    Plaats je TTF’s in: wwwroot/fonts/avenir/
            //    Pas bestandsnamen aan indien nodig.
            string fontFamily = null;

            var fontsRoot = Path.Combine(_env.WebRootPath, "fonts");
            var regular = Path.Combine(fontsRoot, "Avenir-Light.ttf");
            var bold = Path.Combine(fontsRoot, "Avenir-Heavy.ttf");
            var italic = Path.Combine(fontsRoot, "Avenir-LightOblique.ttf");
            var boldIt = Path.Combine(fontsRoot, "Avenir-HeavyOblique.ttf");


            try
            {
                if (System.IO.File.Exists(regular))
                    using (var stream = System.IO.File.OpenRead(regular))
                        FontManager.RegisterFont(stream);

                if (System.IO.File.Exists(bold))
                    using (var stream = System.IO.File.OpenRead(bold))
                        FontManager.RegisterFont(stream);

                if (System.IO.File.Exists(italic))
                    using (var stream = System.IO.File.OpenRead(italic))
                        FontManager.RegisterFont(stream);

                if (System.IO.File.Exists(boldIt))
                    using (var stream = System.IO.File.OpenRead(boldIt))
                        FontManager.RegisterFont(stream);

                fontFamily = "Avenir";   // moet exact overeenkomen met de internal name in het TTF
            }
            catch
            {
                // fallback naar default font
            }

            // 4) Document genereren (landscape + logo + fontFamily)
            var document = new RecalculationReportDocument(model, logoBytes, fontFamily);
            var pdfBytes = document.GeneratePdf();

            var safeProject = (model.ProjectName ?? "Project").Replace(Path.GetInvalidFileNameChars(), '_');
            var fileName = $"Nacalculatie_{safeProject}_{DateTime.Now:yyyyMMdd}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        // Aannemerslijst (werf) als PDF in de Group LN-huisstijl: PROJECTFICHE + tabel met
        // aannemers/studiebureaus/nutspartijen per lot. De vijf statuskolommen worden via
        // query-parameters aan/uit gezet.
        [HttpGet]
        public IActionResult PrintSupplierList(int projectid, bool sent = true, bool signed = true,
            bool vgm = true, bool notification = true, bool pid = true)
        {
            var project = _db.Project
                .Include(p => p.Builder)
                .Include(p => p.Architect)
                .Include(p => p.Engineer)
                .Include(p => p.EpbReporter)
                .Include(p => p.SecurityCoordinator)
                .Include(p => p.AspNetUser)
                .Include(p => p.PostalCode)
                .Include(p => p.Units).ThenInclude(u => u.Type)
                .AsNoTracking()
                .FirstOrDefault(p => p.ProjectId == projectid);

            var projectName = project?.ProjectName ?? _projectService.GetProjectNameById(projectid);

            var contractsResponse = _projectService.GetProjectContracts(projectid);
            var contracts = contractsResponse.Success ? contractsResponse.Values : new List<ContractBO>();

            // Rauwe bedrijfs- en contactgegevens ophalen voor de betrokken contracten.
            var companyIds = contracts.Select(c => c.Company?.ID ?? 0).Where(id => id > 0).Distinct().ToList();
            var contactIds = contracts.Where(c => c.SiteManagerContactId.HasValue)
                .Select(c => c.SiteManagerContactId.Value).Distinct().ToList();
            var companies = _db.CompanyInfo.AsNoTracking()
                .Where(c => companyIds.Contains(c.CompanyId)).ToDictionary(c => c.CompanyId);
            var contacts = _db.CompanyContacts.AsNoTracking()
                .Where(c => contactIds.Contains(c.ContactId)).ToDictionary(c => c.ContactId);

            string FmtVat(string nr)
            {
                var d = new string((nr ?? "").Where(char.IsDigit).ToArray());
                return d.Length == 10 ? $"{d[..4]}.{d.Substring(4, 3)}.{d.Substring(7, 3)}" : (nr ?? "").Trim();
            }
            string CompanyAddress(DALCore.Models.CompanyInfo ci) => ci == null ? null : string.Join("\n",
                new[]
                {
                    string.Join(" ", new[] { ci.Straat, ci.Huisnummer }.Where(s => !string.IsNullOrWhiteSpace(s))),
                    string.Join(" ", new[] { ci.Postcode, ci.Gemeente }.Where(s => !string.IsNullOrWhiteSpace(s)))
                }.Where(s => !string.IsNullOrWhiteSpace(s)));

            var model = new SupplierListModel { ProjectId = projectid, ProjectName = projectName };

            foreach (var contract in contracts)
            {
                var ci = contract.Company != null && companies.TryGetValue(contract.Company.ID, out var c) ? c : null;
                var companyName = ci?.BedrijfsNaam ?? contract.Company?.Display ?? string.Empty;
                var vat = FmtVat(ci?.Ondernemingsnummer ?? ci?.VatNumber);
                var address = CompanyAddress(ci);

                string contactName = null, contactPhone = null, contactEmail = null;
                var isGeneral = true;
                if (contract.SiteManagerContactId.HasValue &&
                    contacts.TryGetValue(contract.SiteManagerContactId.Value, out var ct))
                {
                    contactName = string.Join(" ", new[] { ct.ContactVoornaam, ct.ContactNaam }.Where(s => !string.IsNullOrWhiteSpace(s)));
                    contactPhone = string.IsNullOrWhiteSpace(ct.Gsm) ? ct.Telefoon : ct.Gsm;
                    contactEmail = ct.Email;
                    isGeneral = string.IsNullOrWhiteSpace(contactName) && string.IsNullOrWhiteSpace(contactPhone) && string.IsNullOrWhiteSpace(contactEmail);
                }
                if (isGeneral)
                {
                    contactPhone = string.IsNullOrWhiteSpace(ci?.Gsm) ? ci?.Telefoon1 : ci?.Gsm;
                    contactEmail = ci?.Email;
                }

                var activities = contract.Activities ?? new List<ContractActivityBO>();
                var buckets = activities.Count == 0
                    ? new List<(int Lot, string Name, int ActivityId, string Activity)> { (0, "ALGEMEEN", 0, "(geen lot gekoppeld)") }
                    : activities.Select(a => (
                        Lot: a.Activity?.Group?.Lot ?? 0,
                        Name: string.IsNullOrWhiteSpace(a.Activity?.Group?.Name) ? "ALGEMEEN" : a.Activity.Group.Name,
                        ActivityId: a.Activity?.ID ?? 0,
                        Activity: a.Activity?.Name ?? "(onbekende activiteit)")).ToList();

                foreach (var b in buckets)
                {
                    model.Rows.Add(new SupplierListRow
                    {
                        GroupLot = b.Lot,
                        GroupName = b.Name,
                        ActivityId = b.ActivityId,
                        ActivityName = b.Activity,
                        CompanyName = companyName,
                        Vat = vat,
                        Address = address,
                        ContactName = contactName,
                        ContactPhone = contactPhone,
                        ContactEmail = contactEmail,
                        ContactIsGeneral = isGeneral,
                        SentDate = contract.ContractSentDate,
                        SentNote = contract.ContractSentNote,
                        Signed = contract.ContractSigned,
                        Vgm = contract.VgmCharter,
                        Notification = contract.SiteNotification,
                        Pid = contract.PidAttest
                    });
                }
            }

            // Ontwerpteamrollen aanvullen uit de projectvelden wanneer er geen contractrij is.
            void AddTeamRow(string role, DALCore.Models.CompanyInfo ci)
            {
                if (ci == null) return;
                if (model.Rows.Any(r => string.Equals(r.ActivityName, role, StringComparison.OrdinalIgnoreCase))) return;
                model.Rows.Add(new SupplierListRow
                {
                    GroupLot = 0,
                    GroupName = "ALGEMEEN",
                    ActivityName = role,
                    CompanyName = ci.BedrijfsNaam,
                    Vat = FmtVat(ci.Ondernemingsnummer ?? ci.VatNumber),
                    Address = CompanyAddress(ci),
                    ContactPhone = string.IsNullOrWhiteSpace(ci.Gsm) ? ci.Telefoon1 : ci.Gsm,
                    ContactEmail = ci.Email,
                    ContactIsGeneral = true,
                    IsSynthesized = true
                });
            }
            AddTeamRow("Architect", project?.Architect);
            AddTeamRow("Ingenieur stabiliteit", project?.Engineer);
            AddTeamRow("EPB-verslaggever", project?.EpbReporter);
            AddTeamRow("Veiligheidscoördinatie", project?.SecurityCoordinator);

            model.Rows = model.Rows
                .OrderBy(r => r.GroupLot)
                .ThenBy(r => r.GroupName)
                .ThenBy(r => r.IsSynthesized)
                .ThenBy(r => r.ActivityName)
                .ThenBy(r => r.CompanyName)
                .ToList();

            // PROJECTFICHE
            string PostalLine(DALCore.Models.PostalCode pc) => pc == null ? null :
                string.Join(" ", new[] { pc.Postcode, pc.Gemeente }.Where(s => !string.IsNullOrWhiteSpace(s)));
            var aard = string.Join(" · ", (project?.Units ?? new List<DALCore.Models.Units>())
                .Where(u => !u.IsOption)
                .GroupBy(u => u.Type?.Name ?? "eenheid")
                .OrderByDescending(g => g.Count())
                .Select(g => $"{g.Count()}× {g.Key.ToLowerInvariant()}"));

            var pc2 = project?.PostalCode;
            var vc = project?.SecurityCoordinator;
            // Veiligheidscoördinator staat vaak enkel als contract/activiteit (Activiteit-ID 165) gekoppeld
            // en niet als apart projectveld ingevuld; val in dat geval terug op die contractrij voor de fiche.
            const int VeiligheidscoordinatieActivityId = 165;
            var vcRow = vc == null
                ? model.Rows.FirstOrDefault(r => !r.IsSynthesized && r.ActivityId == VeiligheidscoordinatieActivityId)
                : null;
            var bu = project?.Builder;
            var usr = project?.AspNetUser;
            model.Project = new SupplierListProjectInfo
            {
                ProjectName = projectName,
                AddressLine = string.Join(" ", new[] { project?.Street, project?.Number }.Where(s => !string.IsNullOrWhiteSpace(s))),
                CityLine = PostalLine(pc2),
                OpdrachtgeverName = bu?.BedrijfsNaam,
                OpdrachtgeverAddress = bu == null ? null : string.Join(" · ", new[]
                {
                    string.Join(", ", new[]
                    {
                        string.Join(" ", new[] { bu.Straat, bu.Huisnummer }.Where(s => !string.IsNullOrWhiteSpace(s))),
                        string.Join(" ", new[] { bu.Postcode, bu.Gemeente }.Where(s => !string.IsNullOrWhiteSpace(s)))
                    }.Where(s => !string.IsNullOrWhiteSpace(s))),
                    bu.Email
                }.Where(s => !string.IsNullOrWhiteSpace(s))),
                ProjectcoordinatieName = usr == null ? null : string.Join(" ", new[] { usr.Voornaam, usr.Familienaam }.Where(s => !string.IsNullOrWhiteSpace(s))),
                ProjectcoordinatiePhone = usr?.Gsm,
                ProjectcoordinatieEmail = usr?.Email,
                VeiligheidscoordinatorName = vc?.BedrijfsNaam ?? vcRow?.CompanyName,
                VeiligheidscoordinatorAddress = vc != null
                    ? string.Join(", ",
                        new[] { string.Join(" ", new[] { vc.Straat, vc.Huisnummer }.Where(s => !string.IsNullOrWhiteSpace(s))),
                                string.Join(" ", new[] { vc.Postcode, vc.Gemeente }.Where(s => !string.IsNullOrWhiteSpace(s))) }
                        .Where(s => !string.IsNullOrWhiteSpace(s)))
                    : vcRow?.Address?.Replace("\n", ", "),
                VeiligheidscoordinatorEmail = vc?.Email ?? vcRow?.ContactEmail,
                AardVanDeWerken = string.IsNullOrWhiteSpace(aard) ? null : aard,
                StartDatumWerf = project?.StartDateConstruction,
                WerfmeldingDate = project?.WerfmeldingDate,
                WerfmeldingDossier = project?.WerfmeldingDossier,
                AantalPartijen = model.Rows.Select(r => r.CompanyName).Where(n => !string.IsNullOrWhiteSpace(n))
                    .Distinct(StringComparer.OrdinalIgnoreCase).Count(),
                LaatstBijgewerktDoor = User.GetCpmDisplayName()
            };

            // Logo + Avenir-font (zoals PrintRecalculation)
            byte[] logoBytes = null;
            var logoPath = Path.Combine(_env.WebRootPath, "Img", "groupln-logo.png");
            if (System.IO.File.Exists(logoPath))
                logoBytes = System.IO.File.ReadAllBytes(logoPath);

            string fontFamily = null;
            var fontsRoot = Path.Combine(_env.WebRootPath, "fonts");
            try
            {
                foreach (var f in new[]
                {
                    "Avenir-Roman.ttf", "Avenir-Medium.ttf", "Avenir-Heavy.ttf", "Avenir-Black.ttf",
                    "Avenir-Oblique.ttf", "Avenir-MediumOblique.ttf", "Avenir-HeavyOblique.ttf", "Avenir-BlackOblique.ttf"
                })
                {
                    var fp = Path.Combine(fontsRoot, f);
                    if (System.IO.File.Exists(fp))
                        using (var stream = System.IO.File.OpenRead(fp))
                            FontManager.RegisterFont(stream);
                }
                fontFamily = "Avenir";
            }
            catch { /* fallback naar default font */ }

            var columns = new SupplierListColumns(sent, signed, vgm, notification, pid);
            var document = new SupplierListDocument(model, columns, logoBytes, fontFamily);

            byte[] pdfBytes;
            try
            {
                pdfBytes = document.GeneratePdf();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Aannemerslijst-PDF genereren mislukt voor project {ProjectId}", projectid);
                return StatusCode(500, "De aannemerslijst kon niet worden opgemaakt: " + ex.Message);
            }

            var safeProject = (projectName ?? "Project").Replace(Path.GetInvalidFileNameChars(), '_');
            var fileName = $"Aannemerslijst_{safeProject}_{DateTime.Now:yyyyMMdd}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        [HttpGet]
        public IActionResult PrintClientList(int projectid)
        {
            var project = _db.Project
                .Include(p => p.PostalCode)
                .Include(p => p.Builder)
                .Include(p => p.Units).ThenInclude(u => u.Type)
                .AsNoTracking()
                .FirstOrDefault(p => p.ProjectId == projectid);

            var projectName = project?.ProjectName ?? _projectService.GetProjectNameById(projectid);

            var clientsResponse = _clientService.GetClientAccountsByProjectIdWithUnits(projectid);
            var clientAccounts = clientsResponse.Success ? clientsResponse.Values : new List<ClientAccountWithUnitsBO>();

            string FormatAddress(string street, string housenumber, string busnumber, PostalCodeBO pc)
            {
                var line1 = string.Join(" ", new[] { street, housenumber }.Where(s => !string.IsNullOrWhiteSpace(s)));
                if (!string.IsNullOrWhiteSpace(busnumber)) line1 = string.IsNullOrWhiteSpace(line1) ? $"bus {busnumber}" : $"{line1} bus {busnumber}";
                var line2 = pc == null ? null : string.Join(" ", new[] { pc.Postcode, pc.Gemeente }.Where(s => !string.IsNullOrWhiteSpace(s)));
                return string.Join(", ", new[] { line1, line2 }.Where(s => !string.IsNullOrWhiteSpace(s)));
            }

            // Zelfde volgorde als de eenheden-kolommen op Projecten/DetailClients: Wooneenheid, Commerciële
            // ruimte, Parkeergelegenheid, Berging, en dan de rest.
            var unitGroupOrder = new Dictionary<int, int> { [1] = 0, [4] = 1, [3] = 2, [2] = 3 };
            string FormatUnit(UnitBO u) => string.Join(" ", new[] { u.Type?.Name, u.Name?.ToUpperInvariant() }.Where(s => !string.IsNullOrWhiteSpace(s)));

            string ClientDisplayName(ClientAccountBO cl) => cl == null ? "—"
                : string.Join(" ", new[] { cl.Salutation.GetDisplayName(), cl.DisplayName }.Where(s => !string.IsNullOrWhiteSpace(s)));
            string PersonDisplayName(ClientContactBO p) =>
                string.Join(" ", new[] { p.Salutation.GetDisplayName(), p.Firstname, p.Name }.Where(s => !string.IsNullOrWhiteSpace(s)));

            var model = new ClientListModel { ProjectId = projectid, ProjectName = projectName };

            // Klanten sorteren zoals op Projecten/DetailClients: op naam van hun wooneenheid (lot).
            var sortedClientAccounts = clientAccounts.OrderBy(
                m => m.Units.Where(a => a.Type.GroupId == 1).Count() > 0 ? m.Units.Where(a => a.Type.GroupId == 1).FirstOrDefault().Name : "",
                new ServiceCore.Helpers.AlphanumComparator());

            foreach (var ca in sortedClientAccounts)
            {
                var client = ca.Client;
                var row = new ClientListRow
                {
                    ClientName = ClientDisplayName(client),
                    Address = FormatAddress(client?.Street, client?.Housenumber, client?.Busnumber, client?.Postalcode),
                    Units = (ca.Units ?? new List<UnitBO>())
                        .Where(u => !u.IsOption)
                        .OrderBy(u => unitGroupOrder.TryGetValue(u.Type?.GroupId ?? -1, out var ord) ? ord : int.MaxValue)
                        .Select(FormatUnit)
                        .ToList()
                };

                foreach (var contact in client?.Contacts ?? new List<ClientContactBO>())
                {
                    row.Contacts.Add(new ClientListPerson
                    {
                        Name = PersonDisplayName(contact),
                        Phone = contact.Phone,
                        Cellphone = contact.Cellphone,
                        Email = contact.Email
                    });
                }

                foreach (var owner in client?.CoOwners ?? new List<ClientContactBO>())
                {
                    row.CoOwners.Add(new ClientListPerson
                    {
                        Name = PersonDisplayName(owner),
                        Address = FormatAddress(owner.Street, owner.Housenumber, owner.Busnumber, owner.Postalcode),
                        Phone = owner.Phone,
                        Email = owner.Email
                    });
                }

                model.Rows.Add(row);
            }

            var bu = project?.Builder;
            model.Project = new ClientListProjectInfo
            {
                ProjectName = projectName,
                AddressLine = string.Join(" ", new[] { project?.Street, project?.Number }.Where(s => !string.IsNullOrWhiteSpace(s))),
                CityLine = project?.PostalCode == null ? null : string.Join(" ", new[] { project.PostalCode.Postcode, project.PostalCode.Gemeente }.Where(s => !string.IsNullOrWhiteSpace(s))),
                OpdrachtgeverName = bu?.BedrijfsNaam,
                OpdrachtgeverAddress = bu == null ? null : string.Join(", ", new[]
                {
                    string.Join(" ", new[] { bu.Straat, bu.Huisnummer }.Where(s => !string.IsNullOrWhiteSpace(s))),
                    string.Join(" ", new[] { bu.Postcode, bu.Gemeente }.Where(s => !string.IsNullOrWhiteSpace(s)))
                }.Where(s => !string.IsNullOrWhiteSpace(s))),
                AantalKlanten = model.Rows.Count,
                AantalEenhedenTotaal = (project?.Units ?? new List<DALCore.Models.Units>()).Count(u => !u.IsOption),
                AantalEenhedenVerkocht = model.Rows.Sum(r => r.Units.Count),
                LaatstBijgewerktDoor = User.GetCpmDisplayName()
            };

            // Logo + Avenir-font (zoals PrintSupplierList)
            byte[] logoBytes = null;
            var logoPath = Path.Combine(_env.WebRootPath, "Img", "groupln-logo.png");
            if (System.IO.File.Exists(logoPath))
                logoBytes = System.IO.File.ReadAllBytes(logoPath);

            string fontFamily = null;
            var fontsRoot = Path.Combine(_env.WebRootPath, "fonts");
            try
            {
                foreach (var f in new[]
                {
                    "Avenir-Roman.ttf", "Avenir-Medium.ttf", "Avenir-Heavy.ttf", "Avenir-Black.ttf",
                    "Avenir-Oblique.ttf", "Avenir-MediumOblique.ttf", "Avenir-HeavyOblique.ttf", "Avenir-BlackOblique.ttf"
                })
                {
                    var fp = Path.Combine(fontsRoot, f);
                    if (System.IO.File.Exists(fp))
                        using (var stream = System.IO.File.OpenRead(fp))
                            FontManager.RegisterFont(stream);
                }
                fontFamily = "Avenir";
            }
            catch { /* fallback naar default font */ }

            var document = new ClientListDocument(model, logoBytes, fontFamily);

            byte[] pdfBytes;
            try
            {
                pdfBytes = document.GeneratePdf();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Klantenlijst-PDF genereren mislukt voor project {ProjectId}", projectid);
                return StatusCode(500, "De klantenlijst kon niet worden opgemaakt: " + ex.Message);
            }

            var safeClientProject = (projectName ?? "Project").Replace(Path.GetInvalidFileNameChars(), '_');
            var clientFileName = $"Klantenlijst_{safeClientProject}_{DateTime.Now:yyyyMMdd}.pdf";

            return File(pdfBytes, "application/pdf", clientFileName);
        }

        [HttpGet]
        public IActionResult ExportInvoicesExcel(int projectid)
        {
            var invoices = _projectService
                .GetProjectIncommingInvoicesForRecalculation(projectid)
                .Values;

            // Groepeer op InvoiceId → één rij per factuur, gesorteerd op datum (oud → nieuw)
            var rows = invoices
                .GroupBy(x => x.InvoiceId)
                .Select(g =>
                {
                    var first = g.First();
                    var omschrijvingen = g
                        .Where(x => !string.IsNullOrWhiteSpace(x.Description))
                        .Select(x => x.Description.Trim())
                        .Distinct()
                        .ToList();
                    return new
                    {
                        Datum        = first.Invoicedate,
                        Leverancier  = first.Company?.Display ?? "",
                        TotaalPrijs  = g.Sum(x => x.Price),
                        Omschrijving = omschrijvingen.Any() ? string.Join(" / ", omschrijvingen) : "",
                        ExterneRef   = first.ExternalInvoiceId ?? "",
                    };
                })
                .OrderBy(x => x.Datum)
                .ToList();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Inkomende facturen");

            // Koptekst
            ws.Cell(1, 1).Value = "Factuurdatum";
            ws.Cell(1, 2).Value = "Leverancier";
            ws.Cell(1, 3).Value = "Totaalprijs factuur";
            ws.Cell(1, 4).Value = "Omschrijving";
            ws.Cell(1, 5).Value = "Externe ref.";

            var headerRange = ws.Range("A1:E1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#0d6efd");
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

            // Data
            int rij = 2;
            foreach (var row in rows)
            {
                ws.Cell(rij, 1).Value = row.Datum.ToDateTime(TimeOnly.MinValue);
                ws.Cell(rij, 1).Style.NumberFormat.Format = "dd/MM/yyyy";
                ws.Cell(rij, 2).Value = row.Leverancier;
                ws.Cell(rij, 3).Value = (double)row.TotaalPrijs;
                ws.Cell(rij, 3).Style.NumberFormat.Format = "€ #,##0.00";
                ws.Cell(rij, 4).Value = row.Omschrijving;
                ws.Cell(rij, 5).Value = row.ExterneRef;
                rij++;
            }

            // Kolombreedte automatisch + minimum voor datum en bedrag
            ws.Columns().AdjustToContents();
            if (ws.Column(1).Width < 14) ws.Column(1).Width = 14;
            if (ws.Column(3).Width < 20) ws.Column(3).Width = 20;

            // Randen rond het datagebied
            if (rows.Any())
            {
                ws.Range(1, 1, rij - 1, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(1, 1, rij - 1, 5).Style.Border.InsideBorder  = XLBorderStyleValues.Hair;
            }

            using var ms = new MemoryStream();
            wb.SaveAs(ms);

            var projectName = _projectService.GetProjectNameById(projectid) ?? "Project";
            var safeName    = projectName.Replace(Path.GetInvalidFileNameChars(), '_');
            var fileName    = $"Inkomende_facturen_{safeName}_{DateTime.Now:yyyyMMdd}.xlsx";

            return File(
                ms.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

        [HttpGet]
        [Breadcrumb("Nacalculatie Detail", FromAction = "Recalculation")]
        //[Breadcrumb("Nacalculatie detail")]
        public ActionResult RecalculationDetail(int projectId, int activityId, int groupid)
        {
            ViewBag.sidebarcollapsed = "sidebar-left-collapsed";

            var model = new ProjectRecalculationDetailModel();
            var projectService = _projectService;
            var activityService = _activityService;

            model.ProjectId = projectId;
            model.ActivityID = activityId;
            model.GroupID = groupid;
            model.ProjectName = projectService.GetProjectNameById(projectId);

            //var node = SiteMaps.Current.CurrentNode;
            //if (node?.ParentNode?.ParentNode?.ParentNode != null)
            //{
            //    node.ParentNode.ParentNode.Title = projectService.GetProjectNameById(model.ProjectId);
            //}

            var activityResponse = activityService.GetActivitybyId(activityId);
            model.Activity = activityResponse.Value;

            var groupResponse = activityService.GetActivityGroups();
            model.ActivityGroups = groupResponse.Values;
            //if (node != null)
            //{
            //    node.Title = model.Activity.Name;
            //}

            var invoicesResponse = projectService.GetProjectIncommingInvoicesByGroup(projectId, groupid);
            model.IncommingInvoicesActivities = invoicesResponse.Values;
            var response2 = projectService.GetProjectContracts(projectId);
            model.Contracts = response2.Values;
            var response3 = projectService.GetProjectBudget(projectId);
            model.BudgetActivities = response3.Values;

            var contractsResponse = projectService.GetProjectContractsWithoutInvoices(projectId, activityId);
            model.ContractsWithoutInvoices = contractsResponse.Values;

            var contractActivitiesResponse = projectService.GetProjectContractActivitiesByActivityId(projectId, activityId);
            if (contractActivitiesResponse.Success)
            {
                model.ContractActivities = contractActivitiesResponse.Values;
            }

            string breadcrumbTitle;
                var group = model.ActivityGroups?.FirstOrDefault(g => g.ID == groupid);
                breadcrumbTitle = group != null
                    ? group.Name
                    : "Groep";

            //BREADCRUMBS
            var Index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var projectenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten")
            {
                Parent = Index,
            };
            var projectDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", model.ProjectName)
            {
                Parent = projectenIndex,
                RouteValues = new { projectid = projectId }
            };
            var projectRecalc = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Recalculation", "Projecten", "Nacalculatie")
            {
                Parent = projectDetail,
                RouteValues = new { projectid = projectId }
            };
            var projectRecalcAct = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("RecalculationDetail", "Projecten", breadcrumbTitle)
            {
                Parent = projectRecalc,
                RouteValues = new {
                    projectId = projectId,
                    activityId = activityId,
                    groupid = groupid
                }
            };
            ViewData["BreadcrumbNode"] = projectRecalcAct;

            SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Nacalculatie - {breadcrumbTitle}");
            if (ViewData["UseGlV2Layout"] as bool? == true)
            {
                var _ps2 = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
                var canWriteCalc2 = _ps2.HasWrite(PermissionCodes.ProjectsPostCalculation);
                // Enkel voor de V2-tier-1-tabbar (signaaldots op alle 11 categorieën) — ongeschaald, niet
                // de group-beperkte model.IncommingInvoicesActivities hierboven (die blijft voor de legacy
                // view, ongewijzigd qua gedrag/perf).
                var alleFacturenResponse = projectService.GetProjectIncommingInvoicesForRecalculation(projectId);
                ViewData["HelpScreenId"] = "nacalculatie-detail";
                return View("RecalculationDetailV2", BuildRecalculationDetailV2Vm(model, alleFacturenResponse.Values, canWriteCalc2));
            }
            return View(model);
        }

        /// <summary>Zelfde bron/sommen als 42b/42f (categorie/activiteit-detail) — zie <see cref="BuildCategorieenV2"/>
        /// voor de tier-1-badges en <see cref="BuildRecalculationIndexV2Vm"/> voor de gedeelde sommen.</summary>
        private RecalculationDetailV2Vm BuildRecalculationDetailV2Vm(ProjectRecalculationDetailModel m, List<IncommingInvoiceActivityBO> alleFacturen, bool canWrite)
        {
            var (begrootRegels, bronLabel) = GetBegrootRegelsV2(m.ProjectId, m.BudgetActivities);
            var borgOverzicht = BorgSvc.GetOverzichtAsync(m.ProjectId).GetAwaiter().GetResult();
            var groep = m.ActivityGroups.FirstOrDefault(g => g.ID == m.GroupID);
            var activiteitenInGroep = (groep?.Activities ?? new List<ActivityBO>())
                .Where(a => m.Contracts.Any(c => c.Activities.Any(ca => ca.Activity.ID == a.ID))
                         || begrootRegels.Any(b => b.ActivityId == a.ID)
                         || alleFacturen.Any(f => f.Activity.ID == a.ID))
                .OrderBy(a => a.Name)
                .ToList();

            // Tier-2 enkel bij >1 activiteit (design-handoff: "Bij Algemeen komt een tweede tabbar met de
            // activiteiten" — Bovenbouw, met 1 activiteit, toont er in 42b géén).
            var subTabs = new List<RecalcTabActiviteitV2>();
            if (activiteitenInGroep.Count > 1)
            {
                subTabs.Add(new RecalcTabActiviteitV2 { ActivityId = null, Naam = "Alle activiteiten", IsActief = m.ActivityID == 0, Aantal = activiteitenInGroep.Count });
                subTabs.AddRange(activiteitenInGroep.Select(a => new RecalcTabActiviteitV2
                {
                    ActivityId = a.ID, Naam = a.Name, IsActief = m.ActivityID == a.ID,
                    Aantal = alleFacturen.Count(f => f.Activity.ID == a.ID),
                }));
            }
            // Effectieve scope: een specifieke activiteit enkel als er een tier-2-tabbar is EN die activiteit
            // gekozen is, of als de categorie toevallig precies 1 activiteit heeft (dan is er geen keuze nodig).
            int? scopeActivityId = subTabs.Count > 0 ? (m.ActivityID != 0 ? m.ActivityID : null)
                : activiteitenInGroep.Count == 1 ? activiteitenInGroep[0].ID : null;
            var activityNaam = scopeActivityId.HasValue ? activiteitenInGroep.FirstOrDefault(a => a.ID == scopeActivityId)?.Name : null;

            var categorieen = BuildCategorieenV2(m.ActivityGroups, m.Contracts, begrootRegels, alleFacturen)
                .Select(c => new RecalcTabCategorieV2 { GroupId = c.GroupId, Naam = c.Naam, HeeftSignaal = c.BadgeLabel != null, IsActief = c.GroupId == m.GroupID })
                .ToList();

            var begroot = RecalcBudgetSom(begrootRegels, m.GroupID, scopeActivityId);
            var gecontracteerd = RecalcContractSom(m.Contracts, m.GroupID, scopeActivityId);
            var gefactureerd = RecalcFactuurSom(alleFacturen, m.GroupID, scopeActivityId, meerwerkKlant: false);
            var verschilBegrootContract = begroot - gecontracteerd;

            var kpis = new List<GlV2KpiItemVm>
            {
                new() { Label = "Begroot", Value = RecalcGeld(begroot), IconClass = "ph-wallet", Hint = scopeActivityId == null ? bronLabel : null, HintInline = true },
                new() { Label = "Gecontracteerd", Value = RecalcGeld(gecontracteerd), IconClass = "ph-file-text" },
                new()
                {
                    Label = "Gefactureerd", Value = RecalcGeld(gefactureerd), IconClass = "ph-receipt",
                    Tone = gecontracteerd > 0 && gefactureerd > gecontracteerd ? GlV2KpiTone.Danger : GlV2KpiTone.Primary,
                    Hint = gecontracteerd > 0 ? $"{(gefactureerd / gecontracteerd * 100m):N0} % van contract" : null, HintInline = true,
                },
                new() { Label = "Begroot – contract", Value = (verschilBegrootContract < 0 ? "– " : "") + RecalcGeld(Math.Abs(verschilBegrootContract)), IconClass = "ph-scales", Tone = verschilBegrootContract < 0 ? GlV2KpiTone.Danger : GlV2KpiTone.Primary, Hint = verschilBegrootContract < 0 ? "boven budget" : "nog vrij", HintInline = true },
            };
            // "Ingehouden borg" (5e KPI, enkel op categorieniveau — 42b) = som over alle contracten in scope van
            // (hun Contract+Meerwerk-gefactureerd-bedrag × GuaranteePercentage), enkel bij een financiële waarborg.
            if (scopeActivityId == null)
            {
                var contractenInScope = m.Contracts.Where(c => c.Activities.Any(ca => ca.Activity.Group.ID == m.GroupID));
                var borgRijenInScope = borgOverzicht.Rijen.Where(r => !r.IsBankwaarborg && contractenInScope.Any(c => c.Id == r.ContractId)).ToList();
                var borgTotaal = borgRijenInScope.Sum(r => Math.Max(0m, r.Open));
                var borgPcts = borgRijenInScope.Select(r => r.Percentage).Where(p => p.HasValue).Distinct().ToList();
                var borgKpiHint = borgPcts.Count == 1 ? $"{borgPcts[0]!.Value:0.##} % · vrij bij {(borgRijenInScope.Any(r => r.VoPercentage >= 100m) ? "VO" : "VO en DO")}" : "per leverancier, zie onder";
                kpis.Add(new GlV2KpiItemVm { Label = "Ingehouden borg", Value = RecalcGeld(borgTotaal), IconClass = "ph-vault", Hint = borgKpiHint, HintInline = true });
            }

            // 42f se eigen "Activiteiten"-kaart — enkel bij "Alle activiteiten" (en enkel als er een tier-2 is).
            var activiteitRijen = new List<RecalcActiviteitRijV2>();
            if (subTabs.Count > 0 && scopeActivityId == null)
            {
                activiteitRijen = activiteitenInGroep.Select(a => new RecalcActiviteitRijV2
                {
                    ActivityId = a.ID, Naam = a.Name,
                    Begroot = RecalcBudgetSom(begrootRegels, null, a.ID),
                    Gecontracteerd = RecalcContractSom(m.Contracts, null, a.ID),
                    Gefactureerd = RecalcFactuurSom(alleFacturen, null, a.ID, meerwerkKlant: false),
                    IsGegund = m.Contracts.Any(c => c.Activities.Any(ca => ca.Activity.ID == a.ID)),
                }).ToList();
            }

            // Leverancierskaarten: elk bedrijf met een contract OF factuur binnen deze scope (groep, of de
            // gekozen activiteit). Facturen voor "Meerwerk_Klant" tellen niet mee in Gefactureerd/Saldo van de
            // strook (die blijven, net als op 42a, een apart spoor) maar krijgen wel hun eigen factuurgroep.
            bool InScope(IncommingInvoiceActivityBO f) => scopeActivityId.HasValue ? f.Activity.ID == scopeActivityId : f.Activity.Group.ID == m.GroupID;
            bool ContractInScope(ContractBO c) => c.Activities.Any(ca => scopeActivityId.HasValue ? ca.Activity.ID == scopeActivityId : ca.Activity.Group.ID == m.GroupID);

            var facturenInScope = alleFacturen.Where(InScope).ToList();
            var contractenScope = m.Contracts.Where(ContractInScope).ToList();
            var companyIds = contractenScope.Select(c => c.Company?.ID ?? 0).Concat(facturenInScope.Select(f => f.Company?.ID ?? 0)).Where(id => id != 0).Distinct().ToList();

            var leveranciers = new List<RecalcLeverancierKaartV2>();
            foreach (var companyId in companyIds)
            {
                var contract = contractenScope.FirstOrDefault(c => c.Company?.ID == companyId);
                var facturenBedrijf = facturenInScope.Where(f => f.Company?.ID == companyId).ToList();
                var companyNaam = contract?.Company?.Display ?? facturenBedrijf.FirstOrDefault()?.Company?.Display ?? "";

                var kaart = new RecalcLeverancierKaartV2
                {
                    CompanyId = companyId, CompanyNaam = companyNaam,
                    ActiviteitNaam = activityNaam ?? groep?.Name ?? "",
                    HasContract = contract != null,
                };

                if (contract != null)
                {
                    var contractBedrag = contract.Activities
                        .Where(ca => scopeActivityId.HasValue ? ca.Activity.ID == scopeActivityId : ca.Activity.Group.ID == m.GroupID)
                        .Sum(ca => ca.EffectivePrice);
                    var meerwerkBedrag = facturenBedrijf.Where(f => f.ContractId == contract.Id && f.IncommingInvoiceType == IncommingInvoiceType.Meerwerk).Sum(f => f.SignedPrice);
                    var contractFacturenBedrag = facturenBedrijf.Where(f => f.ContractId == contract.Id && (f.IncommingInvoiceType == IncommingInvoiceType.Contract || f.IncommingInvoiceType == IncommingInvoiceType.Meerwerk)).Sum(f => f.SignedPrice);

                    kaart.ContractId = contract.Id;
                    kaart.ContractLabel = string.IsNullOrWhiteSpace(contract.ContractName) ? $"Contract #{contract.Id}" : contract.ContractName;
                    kaart.ContractSigned = contract.ContractSigned;
                    kaart.ContractSentDate = contract.ContractSentDate.HasValue ? DateOnly.FromDateTime(contract.ContractSentDate.Value) : null;
                    kaart.ContractBedrag = contractBedrag;
                    kaart.MeerwerkBedrag = meerwerkBedrag;
                    kaart.GefactureerdBedrag = contractFacturenBedrag;
                    kaart.BorgPercentage = contract.GuaranteeType == ContractGuaranteeType.FinancialGuarantee ? contract.GuaranteePercentage : null;
                    kaart.BorgIngehouden = kaart.BorgPercentage.HasValue ? contractFacturenBedrag * kaart.BorgPercentage.Value / 100m : 0m;
                    // Borg over het hele contract uit BorgService (zelfde cijfers als het Borgen-overzicht, 42i).
                    var borgRij = borgOverzicht.Rijen.FirstOrDefault(r => r.ContractId == contract.Id);
                    if (borgRij != null)
                    {
                        kaart.BorgPercentage = borgRij.Percentage;
                        kaart.BorgIngehouden = borgRij.Ingehouden;
                        kaart.BorgVrijgegeven = borgRij.Vrijgegeven;
                        kaart.BorgNuVrij = borgRij.NuVrij;
                        kaart.BorgIsBankwaarborg = borgRij.IsBankwaarborg;
                        kaart.BorgStatus = borgRij.Status;
                    }
                    kaart.BetaaltermijnTekst = contract.PaymentTerm.HasValue
                        ? $"{contract.PaymentTerm.Value:0} d" + (contract.CashDiscount == true && contract.CashDiscountPercentage.HasValue && contract.CashDiscountPaymentTerm.HasValue
                            ? $" · {contract.CashDiscountPercentage.Value:0.#}% / {contract.CashDiscountPaymentTerm.Value:0} d" : "")
                        : null;
                }

                RecalcFactuurRijV2 ToRij(IncommingInvoiceActivityBO f)
                {
                    var isPaid = f.StatusId == IncomingInvoiceStatus.Paid;
                    var isOverdue = !isPaid && f.DueDate.HasValue && f.DueDate.Value < DateOnly.FromDateTime(DateTime.Today);
                    string? kortingTekst = null;
                    if (!isPaid && !isOverdue && contract?.CashDiscount == true && contract.CashDiscountPaymentTerm.HasValue)
                    {
                        var kortingDatum = f.Invoicedate.AddDays((int)contract.CashDiscountPaymentTerm.Value);
                        if (kortingDatum >= DateOnly.FromDateTime(DateTime.Today))
                            kortingTekst = "Korting tot " + kortingDatum.ToString("dd/MM");
                    }
                    return new RecalcFactuurRijV2
                    {
                        InvoiceId = f.InvoiceId, FactuurNummer = f.ExternalInvoiceId, Datum = f.Invoicedate, Omschrijving = f.Description, Bedrag = f.SignedPrice,
                        IsCreditnota = f.Kind == IncommingInvoiceKind.Creditnota,
                        BetaalLabel = isPaid ? "Betaald" : isOverdue ? "Vervallen" : null,
                        BetaalTone = isPaid ? "is-positive" : "is-blocked",
                        KortingTekst = kortingTekst,
                    };
                }

                var groepen = new List<RecalcFactuurGroepV2>();
                void VoegGroepToe(string label, IncommingInvoiceType? type, bool? zonderContract = null)
                {
                    var rijen = facturenBedrijf.Where(f => zonderContract == true ? f.ContractId == 0 : f.IncommingInvoiceType == type && f.ContractId != 0)
                        .OrderByDescending(f => f.Invoicedate).Select(ToRij).ToList();
                    if (rijen.Count > 0)
                        groepen.Add(new RecalcFactuurGroepV2 { Label = label, Totaal = rijen.Sum(r => r.Bedrag), Rijen = rijen });
                }
                VoegGroepToe("CONTRACT", IncommingInvoiceType.Contract);
                VoegGroepToe("MEERWERK", IncommingInvoiceType.Meerwerk);
                VoegGroepToe("MEERWERK KLANT", IncommingInvoiceType.Meerwerk_Klant);
                VoegGroepToe("GEEN CONTRACT", null, zonderContract: true);
                kaart.FactuurGroepen = groepen;

                leveranciers.Add(kaart);
            }

            return new RecalculationDetailV2Vm
            {
                ProjectId = m.ProjectId, ProjectName = m.ProjectName, CanWrite = canWrite,
                GroupId = m.GroupID, GroupNaam = groep?.Name ?? "", ActivityId = scopeActivityId, ActivityNaam = activityNaam,
                Categorieen = categorieen, SubTabs = subTabs, Kpis = kpis, ActiviteitRijen = activiteitRijen,
                Leveranciers = leveranciers.OrderByDescending(l => l.GefactureerdBedrag + l.FactuurGroepen.Sum(g => g.Totaal)).ToList(),
            };
        }

        [HttpGet]
        [Breadcrumb("Contract toevoegen", FromAction = "DetailContracts")]
        //[Breadcrumb("Contract toevoegen")]
        public ActionResult AddContract(int projectid, int contractid = 0, int companyid = 0)
        {
            //Referrer
            var referrer = Request.Headers["Referer"].ToString();
            TempData["Referrer"] = referrer;
            //Sidebar collapse
            ViewBag.sidebarcollapsed = "sidebar-left-collapsed";
            //Fill model
            ProjectAddContractModel model = new ProjectAddContractModel();
            var service = _projectService;
            model.ProjectId = projectid;

            if (contractid == 0)
            {
                model.Contract.ProjectId = projectid;
                model.Contract.GuaranteeType = ContractGuaranteeType.NoGuarantee;

                // Vanuit de leverancierslijst (+ "Contract toevoegen" bij een bedrijf)
                // komt companyid mee: het nieuwe contract meteen aan diezelfde
                // leverancier koppelen zodat er niet opnieuw gezocht moet worden.
                if (companyid > 0)
                {
                    model.Contract.Company.ID = companyid;
                    model.Contract.Company.Display = _companyService.GetCompanyNameById(companyid);
                }
            }
            else
            {
                var cresponse = service.GetContract(contractid);
                if (cresponse.Success)
                    model.Contract = cresponse.Value;
            }
            model.ProjectName = service.GetProjectNameById(projectid);

            model.Insurance.Startdate = DateOnly.FromDateTime(DateTime.Now);
            var iservice = _insuranceService;
            var response = iservice.GetInsuranceCompaniesForSelect();
            if (response.Success)
                model.InsuranceCompanies = response.Values;

            PopulateAddContractLookups(model);

            //BREADCRUMBS
            var Index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var projectenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten")
            {
                Parent = Index,
            };
            var projectDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", model.ProjectName)
            {
                Parent = projectenIndex,
                RouteValues = new { projectid = projectid }
            };
            var projectContracts = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("DetailContracts", "Projecten", "Leveranciers")
            {
                Parent = projectDetail,
                RouteValues = new { projectid = projectid }
            };
            var projectContractsAdd = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("AddContract", "Projecten", "Toevoegen")
            {
                Parent = projectContracts
            };
            if (ViewData["UseGlV2Layout"] as bool? == true)
            {
                // DESIGN.md (One-Line Topbar Rule + Clickable-Crumb Rule): de titel "Contract toevoegen" wordt niet
                // herhaald in het kruimelpad; het pad stopt bij "Leveranciers" en die laatste kruimel blijft een link.
                ViewData["BreadcrumbNode"] = projectContracts;
                ViewData["BreadcrumbLastIsLink"] = true;
            }
            else ViewData["BreadcrumbNode"] = projectContractsAdd;

            SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Contract toevoegen");
            ViewData["HelpScreenId"] = "projecten-leverancier-toevoegen";
            return View(ViewData["UseGlV2Layout"] as bool? == true ? "AddContractV2" : "AddContract", model);
        }
        [HttpPost]
        public async Task<ActionResult> AddContract(ProjectAddContractModel model, List<ContractActivityBO> activities, List<ContractAdditionalOrderBO> additionalorders, IFormFile? guaranteeDoc)
        {
            model.SiteManagers = GetSiteManagersForCompany(model.Contract.Company.ID);
            var addAnother = Request.Form["saveAction"] == "addAnother";

            // model.ProjectId werd vroeger niet altijd mee gepost; val terug op het contract zelf.
            var projectId = model.ProjectId > 0 ? model.ProjectId : (model.Contract?.ProjectId ?? 0);
            model.ProjectId = projectId;
            if (model.Contract != null && model.Contract.ProjectId <= 0)
                model.Contract.ProjectId = projectId;

            // Bankwaarborg-document (pdf/jpg/jpeg) — optioneel, maar indien meegestuurd valideren.
            if (guaranteeDoc is { Length: > 0 } && !ValidateGuaranteeDoc(guaranteeDoc, out var guaranteeDocError))
                ModelState.AddModelError("guaranteeDoc", guaranteeDocError);

            // Server-vangnet voor het Foutoverzicht (DESIGN.md punt 24): dezelfde regels als de pagina-JS.
            if (model.Contract?.Company == null || model.Contract.Company.ID <= 0)
                ModelState.AddModelError("Contract.Company.ID", "Kies een leverancier.");
            if (!(activities?.Any() ?? false))
                ModelState.AddModelError("Activities", "Voeg minstens één lot toe.");

            // Inhoudingsplicht (30bis/30ter): een nieuw contract kan niet met een leverancier die vandaag een inhoudingsplicht heeft.
            // Een nog geldige controle wordt hergebruikt; lukt de bevraging niet, dan houdt dat het contract niet tegen (de planning controleert later opnieuw).
            if (ModelState.IsValid && model.Contract != null && model.Contract.Id == 0)
            {
                var retainment = HttpContext.RequestServices.GetRequiredService<IRetainmentCheckService>();
                if (retainment.IsConfigured)
                {
                    var supplier = await _db.CompanyInfo.AsNoTracking().Where(c => c.CompanyId == model.Contract.Company.ID).Select(c => new { Name = c.BedrijfsNaam, c.VatNumber }).FirstOrDefaultAsync();
                    if (supplier != null && !string.IsNullOrWhiteSpace(supplier.VatNumber))
                    {
                        var check = await retainment.EnsureCheckedAsync(new RetainmentCheckInput { SupplierName = supplier.Name, Identifier = supplier.VatNumber }, null, User.Identity?.Name);
                        if (check.HasObligation)
                        {
                            var parts = new List<string>();
                            if (check.SocialObligation) parts.Add($"sociale schulden bij de RSZ ({check.SocialWithholdingPercentage}%)");
                            if (check.FiscalObligation) parts.Add($"fiscale schulden bij de FOD Financiën ({check.FiscalWithholdingPercentage}%)");
                            ModelState.AddModelError("Contract.Company.ID", $"{supplier.Name} heeft een inhoudingsplicht: {string.Join(" en ", parts)}. Er kan geen contract mee afgesloten worden zolang dat zo is.");
                        }
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                ViewData["GlV2ErrorLocations"] = new Dictionary<string, string>
                {
                    ["Contract.Company.ID"] = "Algemeen · Leverancier",
                    ["Activities"] = "Loten & bijbestellingen",
                };
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault();
                AddMessage("error", firstError ?? "Controleer de ingevulde gegevens.", "Validatiefout");
                SetPageHeader("bx bx-building-house", $"{(string.IsNullOrWhiteSpace(model.ProjectName) ? _projectService.GetProjectNameById(projectId) : model.ProjectName)} - Contract toevoegen");
                PopulateAddContractLookups(model);
                ViewData["HelpScreenId"] = "projecten-leverancier-toevoegen";
                return View(ViewData["UseGlV2Layout"] as bool? == true ? "AddContractV2" : "AddContract", model);
            }

            if (guaranteeDoc is { Length: > 0 })
            {
                var storedName = await UploadAssetToStorageAsync(guaranteeDoc, "guarantees");
                if (string.IsNullOrWhiteSpace(storedName))
                {
                    AddMessage("error", "Het waarborgdocument kon niet naar de storage geüpload worden.", "Fout!");
                    SetPageHeader("bx bx-building-house", $"{(string.IsNullOrWhiteSpace(model.ProjectName) ? _projectService.GetProjectNameById(projectId) : model.ProjectName)} - Contract toevoegen");
                    PopulateAddContractLookups(model);
                    ViewData["HelpScreenId"] = "projecten-leverancier-toevoegen";
                    return View(ViewData["UseGlV2Layout"] as bool? == true ? "AddContractV2" : "AddContract", model);
                }
                model.Contract.GuaranteeDocFilename = storedName;
                model.Contract.GuaranteeDocUploadedAt = DateTime.Now;
            }
            else if (model.Contract.Id > 0)
            {
                // Geen nieuw bestand: bestaande waarborgdoc-gegevens behouden (die staan niet in het formulier).
                var existing = _projectService.GetContract(model.Contract.Id);
                if (existing.Success && existing.Value != null)
                {
                    model.Contract.GuaranteeDocFilename = existing.Value.GuaranteeDocFilename;
                    model.Contract.GuaranteeDocUploadedAt = existing.Value.GuaranteeDocUploadedAt;
                }
            }

            // Na opslaan altijd terug naar de leverancierslijst van het juiste project
            // (de oude "ga terug naar Referer"-logica landde bij een verloren project op een lege lijst).
            var backToList = Url.Action("DetailContracts", "Projecten", new { projectid = projectId });

            foreach (var contractactivity in activities ?? Enumerable.Empty<ContractActivityBO>())
            {
                if (contractactivity.Activity.ID == 142 && contractactivity.ContractId == 0)
                {
                    InsuranceBO i = new InsuranceBO();
                    i.Startdate = DateOnly.FromDateTime(DateTime.Now);
                    contractactivity.InsuranceData = i;
                }
                model.Contract.Activities.Add(contractactivity);
            }

            var service = _projectService;
            var response = service.InsertUpdateProjectContract(model.Contract);
            if (response.Success)
            {
                EnsureSupplierIssuerLink(model.Contract.Company.ID, projectId);
                AddMessage("success", "Het contract is toegevoegd aan het project " + model.ProjectName, "Geslaagd!");
                if (addAnother)
                {
                    return RedirectToAction(nameof(AddContract), new { projectid = projectId });
                }
                return Redirect(backToList);
            }
            else
            {
                var serviceError = response.Messages?.FirstOrDefault(m => m.Type == MessageType.Error)?.Message
                    ?? "Het contract is NIET toegevoegd aan het project " + model.ProjectName;
                AddMessage("error", serviceError, "Fout!");
                SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Contract toevoegen");
                PopulateAddContractLookups(model);
                ViewData["HelpScreenId"] = "projecten-leverancier-toevoegen";
                return View(ViewData["UseGlV2Layout"] as bool? == true ? "AddContractV2" : "AddContract", model);
            }
        }

        private void PopulateAddContractLookups(ProjectAddContractModel model)
        {
            model.AllActivities = _db.Activity
                .Select(a => new ActivityFilterItemViewModel
                {
                    Id = a.ActivityId,
                    Name = a.Omschrijving,
                    GroupName = a.Group != null ? a.Group.Name : null
                })
                .OrderBy(a => a.GroupName)
                .ThenBy(a => a.Name)
                .ToList();

            model.LegalForms = _db.CompanyLegalForm
                .Where(l => l.IsActive)
                .OrderBy(l => l.Name)
                .Select(l => new IdNameBO { ID = l.Id, Display = l.Abbreviation != null && l.Abbreviation != "" ? l.Name + " (" + l.Abbreviation + ")" : l.Name })
                .ToList();

            var countriesResponse = _countryService.GetVisibleCountriesForSelect();
            if (countriesResponse.Success)
                model.Countries = countriesResponse.Values;

            // Lotenkiezer: de activiteiten van de gekozen leverancier (leeg zolang er geen leverancier is).
            var companyId = model.Contract?.Company?.ID ?? 0;
            var companyActivities = new List<IdNameBO>();
            if (companyId > 0)
            {
                var activitiesResponse = _companyService.GetCompanyActivities(companyId);
                if (activitiesResponse.Success)
                    companyActivities = activitiesResponse.Values.Select(a => new IdNameBO { ID = a.ID, Display = a.Name, Group = "-Bedrijfsactiviteit-" }).ToList();
            }
            model.Activities = companyActivities;
            model.SiteManagers = GetSiteManagersForCompany(companyId);

            // Inner-menu "Leveranciers"-teller — op elk redisplay-pad opnieuw gevuld (zelfde
            // discipline als Klanten/EditProject se ProjectClientCount via FillInAddSelectListsEdit).
            var contractsResponse = _projectService.GetProjectContracts(model.ProjectId);
            model.SupplierCount = GetProjectSupplierCount(model.ProjectId, contractsResponse.Success ? contractsResponse.Values : new List<ContractBO>());
        }
        [HttpGet]
        //[Breadcrumb("Contract bewerken")]
        [Breadcrumb("Contract bewerken", FromAction = "DetailContracts")]
        public ActionResult EditContract(int projectid, int contractid = 0)
        {
            //Referrer
            var referrer = Request.Headers["Referer"].ToString();
            TempData["Referrer"] = referrer;
            //Sidebar collapse
            ViewBag.sidebarcollapsed = "sidebar-left-collapsed";
            //Fill model
            ProjectAddContractModel model = new ProjectAddContractModel();
            var service = _projectService;
            model.ProjectId = projectid;

            if (contractid == 0)
            {
                model.Contract.ProjectId = projectid;
                model.Contract.GuaranteeType = ContractGuaranteeType.NoGuarantee;
            }
            else
            {
                var cresponse = service.GetContract(contractid);
                if (cresponse.Success)
                    model.Contract = cresponse.Value;
            }
            model.ProjectName = service.GetProjectNameById(projectid);
            var pservice = _companyService;
            var presponse = pservice.GetCompanyActivities(model.Contract.Company.ID);
            var activitiesList = new List<IdNameBO>();

            if (presponse.Success)
            {
                foreach (var selectedActivity in presponse.Values)
                {
                    var singleActivity = new IdNameBO
                    {
                        ID = selectedActivity.ID,
                        Display = selectedActivity.Name,
                        Group = "-Bedrijfsactiviteit-"
                    };
                    activitiesList.Add(singleActivity);
                }
            }
            model.Activities = activitiesList;
            model.Insurance.Startdate = DateOnly.FromDateTime(DateTime.Now);
            model.SiteManagers = GetSiteManagersForCompany(model.Contract.Company.ID);
            var iservice = _insuranceService;
            var response = iservice.GetInsuranceCompaniesForSelect();
            if (response.Success)
                model.InsuranceCompanies = response.Values;

            // Inner-menu "Leveranciers"-teller — zelfde telling als DetailContracts/DetailContractV2.
            var allContractsResponse = service.GetProjectContracts(projectid);
            model.SupplierCount = GetProjectSupplierCount(projectid, allContractsResponse.Success ? allContractsResponse.Values : new List<ContractBO>());

            //BREADCRUMBS
            var Index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var projectenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten")
            {
                Parent = Index,
            };
            var projectDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", model.ProjectName)
            {
                Parent = projectenIndex,
                RouteValues = new { projectid = projectid }
            };
            var projectContracts = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("DetailContracts", "Projecten", "Leveranciers")
            {
                Parent = projectDetail,
                RouteValues = new { projectid = projectid }
            };
            var supplierName = string.IsNullOrWhiteSpace(model.Contract.Company?.Display) ? "Leverancier" : model.Contract.Company.Display;
            var supplierDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("DetailContract", "Projecten", supplierName)
            {
                Parent = projectContracts,
                RouteValues = new { projectid = projectid, contractid = contractid }
            };
            // DESIGN.md regel 2: geen eigen "Contract bewerken"-blad — dat zou de titel
            // ("Contract bewerken — " + companyName) herhalen. Stopt bij de leverancier zelf.
            ViewData["BreadcrumbNode"] = supplierDetail;

            SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Contract bewerken");
            ViewData["HelpScreenId"] = "projecten-leverancier-toevoegen";
            return View(ViewData["UseGlV2Layout"] as bool? == true ? "EditContractV2" : "EditContract", model);
        }
        [HttpPost]
        public async Task<ActionResult> EditContract(ProjectAddContractModel model, List<ContractActivityBO> activities, List<ContractAdditionalOrderBO> additionalorders, IFormFile? guaranteeDoc)
        {
            model.SiteManagers = GetSiteManagersForCompany(model.Contract.Company.ID);

            var projectId = model.ProjectId > 0 ? model.ProjectId : (model.Contract?.ProjectId ?? 0);
            model.ProjectId = projectId;
            if (model.Contract != null && model.Contract.ProjectId <= 0)
                model.Contract.ProjectId = projectId;

            // Bankwaarborg-document (pdf/jpg/jpeg) — optioneel, maar indien meegestuurd valideren.
            if (guaranteeDoc is { Length: > 0 } && !ValidateGuaranteeDoc(guaranteeDoc, out var guaranteeDocError))
                ModelState.AddModelError("guaranteeDoc", guaranteeDocError);

            if (!(activities?.Any() ?? false))
                ModelState.AddModelError("Activities", "Voeg minstens één lot toe.");

            if (!ModelState.IsValid)
            {
                ViewData["GlV2ErrorLocations"] = new Dictionary<string, string> { ["Activities"] = "Loten & bijbestellingen" };
                var firstError = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();
                AddMessage("error", firstError ?? "Controleer de ingevulde gegevens.", "Validatiefout");
                SetPageHeader("bx bx-building-house", $"{(string.IsNullOrWhiteSpace(model.ProjectName) ? _projectService.GetProjectNameById(projectId) : model.ProjectName)} - Contract bewerken");
                PopulateAddContractLookups(model);
                ViewData["HelpScreenId"] = "projecten-leverancier-toevoegen";
                return View(ViewData["UseGlV2Layout"] as bool? == true ? "EditContractV2" : "EditContract", model);
            }

            // Bestaande waarborgdoc-gegevens (staan niet in het formulier) — nodig om te
            // behouden bij geen upload, en om het oude bestand op te ruimen bij een vervanging.
            string? oldGuaranteeFile = null;
            if (model.Contract.Id > 0)
            {
                var existing = _projectService.GetContract(model.Contract.Id);
                if (existing.Success && existing.Value != null)
                {
                    oldGuaranteeFile = existing.Value.GuaranteeDocFilename;
                    model.Contract.GuaranteeDocFilename = existing.Value.GuaranteeDocFilename;
                    model.Contract.GuaranteeDocUploadedAt = existing.Value.GuaranteeDocUploadedAt;
                }
            }

            if (guaranteeDoc is { Length: > 0 })
            {
                var storedName = await UploadAssetToStorageAsync(guaranteeDoc, "guarantees");
                if (string.IsNullOrWhiteSpace(storedName))
                {
                    AddMessage("error", "Het waarborgdocument kon niet naar de storage geüpload worden.", "Fout!");
                    SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Contract bewerken");
                    PopulateAddContractLookups(model);
                    ViewData["HelpScreenId"] = "projecten-leverancier-toevoegen";
                    return View(ViewData["UseGlV2Layout"] as bool? == true ? "EditContractV2" : "EditContract", model);
                }
                model.Contract.GuaranteeDocFilename = storedName;
                model.Contract.GuaranteeDocUploadedAt = DateTime.Now;
            }

            var backToList = Url.Action("DetailContracts", "Projecten", new { projectid = projectId });
            foreach (var contractactivity in activities ?? Enumerable.Empty<ContractActivityBO>())
            {
                if (contractactivity.Activity.ID == 142 && contractactivity.ContractId == 0)
                {
                    InsuranceBO i = new InsuranceBO();
                    i.Startdate = DateOnly.FromDateTime(DateTime.Now);
                    contractactivity.InsuranceData = i;
                }
                model.Contract.Activities.Add(contractactivity);
            }

            var service = _projectService;
            var response = service.InsertUpdateProjectContract(model.Contract);
            if (response.Success)
            {
                // Vervangen waarborgdocument: het oude bestand uit de storage opruimen.
                if (!string.IsNullOrWhiteSpace(oldGuaranteeFile)
                    && !string.Equals(oldGuaranteeFile, model.Contract.GuaranteeDocFilename, StringComparison.OrdinalIgnoreCase))
                {
                    await DeleteGuaranteeDocFromStorageAsync(oldGuaranteeFile);
                }

                EnsureSupplierIssuerLink(model.Contract.Company.ID, projectId);
                AddMessage("success", "Het contract is bijgewerkt voor project " + model.ProjectName, "Geslaagd!");
                return Redirect(backToList);
            }

            AddMessage("error", "Het contract is NIET bijgewerkt voor project " + model.ProjectName, "Fout!");
            SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Contract bewerken");
            PopulateAddContractLookups(model);
            ViewData["HelpScreenId"] = "projecten-leverancier-toevoegen";
            return View(ViewData["UseGlV2Layout"] as bool? == true ? "EditContractV2" : "EditContract", model);
        }
        /// <summary>Werfleider van een contract kiezen uit de contactpersonen van de leverancier (gsm-blad "Werfleider kiezen", design-handoff 64j).
        /// Enkel contactpersonen van het bedrijf van dit contract zijn toegelaten; terug naar de contractpagina.</summary>
        [HttpPost]
        public async Task<ActionResult> SetContractSiteManager(int projectid, int contractid, int contactid)
        {
            var back = Url.Action("DetailContract", "Projecten", new { projectid, contractid });
            if (!HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasWrite(PermissionCodes.ProjectsSuppliers)) return Forbid();
            var contract = _db.Contract.FirstOrDefault(c => c.Id == contractid && c.ProjectId == projectid);
            if (contract == null) return NotFound();
            var contact = _db.CompanyContacts.AsNoTracking().FirstOrDefault(c => c.ContactId == contactid && c.CompanyId == contract.CompanyId);
            if (contact == null)
            {
                AddMessage("error", "Die contactpersoon hoort niet bij deze leverancier.", "Fout!");
                return Redirect(back!);
            }
            contract.SiteManagerContactId = contactid;
            await _db.SaveChangesAsync();
            AddMessage("success", ((contact.ContactVoornaam ?? "") + " " + (contact.ContactNaam ?? "")).Trim() + " is nu de werfleider van dit contract.", "Geslaagd!");
            return Redirect(back!);
        }
        [HttpGet]
        public ActionResult ModalDeleteContract(int id)
        {
            var viewModel = new ContractBO();

            if (id != 0)
            {
                var dservice = _projectService;
                var response = dservice.GetContract(id);

                if (response.Success && response.Values.Any())
                {
                    viewModel = response.Values.First();
                    ViewBag.CompanyName = GetCompanyName(viewModel.Company.ID);
                }
            }

            ViewBag.CanDelete = id == 0 || !_projectService.ContractHasLinkedData(id);
            return PartialView("_ModalDeleteContract", viewModel);
        }
        [HttpGet]
        public ActionResult ModalDeleteContractV2(int id)
        {
            var viewModel = new ContractBO();

            if (id != 0)
            {
                var dservice = _projectService;
                var response = dservice.GetContract(id);

                if (response.Success && response.Values.Any())
                {
                    viewModel = response.Values.First();
                    ViewBag.CompanyName = GetCompanyName(viewModel.Company.ID);
                }
            }

            ViewBag.CanDelete = id == 0 || !_projectService.ContractHasLinkedData(id);
            return PartialView("Modals/_ModalDeleteContractV2", viewModel);
        }
        [CPMCore.Filters.PermissionDelete(PermissionCodes.ProjectsSuppliers)]
        public ActionResult DeleteContract(int id, int projectid)
        {
            if (id != 0 && projectid != 0)
            {
                var service = _projectService;
                var ids = new List<int> { id };
                var response = service.DeleteContracts(ids);

                if (response.Success)
                {
                    AddMessage("success", "Het contract is verwijderd", "Geslaagd!");
                    return RedirectToAction("DetailContracts", "Projecten", new { projectid = projectid });
                }
                else
                {
                    AddMessage("error", "Het contract is niet verwijderd, gelieve opnieuw te proberen of contact op te nemen met de administrator", "Fout!");
                    return RedirectToAction("DetailContracts", "Projecten", new { projectid = projectid });
                }
            }

            return RedirectToAction("DetailContracts", "Projecten", new { projectid = projectid });
        }

        public ActionResult GetSubType(int id)
        {
            List<SelectListItem> items = new List<SelectListItem>();

            var service2 = _unitService;

            var responselevels = service2.GetUnitTypesByGroupId(id);
            List<IdNameBO> iList = new List<IdNameBO>();
            IdNameBO bo = new IdNameBO();
            if ((responselevels.Success))
            {
                foreach (var type in responselevels.Values)
                {
                    bo = new IdNameBO();
                    bo.ID = type.Id;
                    bo.Display = type.Name;
                    iList.Add(bo);
                }
            }
            return Json(iList);
        }
        [HttpPost]
        public JsonResult GetCompanyActivities(int companyid)
        {
            var pservice = _companyService;
            var presponse = pservice.GetCompanyActivities(companyid);

            var activitiesList = new List<Select2DTO>();

            if (presponse.Success)
            {
                foreach (var selectedActivity in presponse.Values)
                {
                    var singleActivity = new Select2DTO
                    {
                        id = selectedActivity.ID,
                        text = selectedActivity.Name,
                        group = "-Bedrijfsactiviteit-"
                    };
                    activitiesList.Add(singleActivity);
                }
            }

            return Json(activitiesList);
        }

        [HttpPost]
        public JsonResult GetContractActivities(int contractid)
        {
            var pservice = _projectService;
            var presponse = pservice.GetContract(contractid);

            var activitiesList = new List<Select2DTO>();

            if (presponse.Success)
            {
                foreach (var selectedActivity in presponse.Value.Activities)
                {
                    var singleActivity = new Select2DTO
                    {
                        id = selectedActivity.ContractActivityId,
                        text = selectedActivity.Activity.Name
                    };
                    activitiesList.Add(singleActivity);
                }
            }

            return Json(activitiesList);
        }
        [HttpPost]
        public PartialViewResult AddSelectedActivities(int ActivityId, string ActivityName)
        {
            var nContractActivity = new ContractActivityBO();
            var nActivity = new ActivityBO
            {
                ID = ActivityId,
                Name = ActivityName
            };
            nContractActivity.Activity = nActivity;

            ViewData["mode"] = "add";
            return PartialView(ViewData["UseGlV2Layout"] as bool? == true ? "_ActivityRowV2" : "_ActivityRow", nContractActivity);
        }
        [HttpPost]
        public PartialViewResult AddAdditionalOrders(int contractActivityId, string activityName)
        {
            var nAdditionalOrder = new ContractAdditionalOrderBO
            {
                ContractActivityId = contractActivityId,
                ActivityName = activityName
            };

            ViewData["mode"] = "add";
            return PartialView("_AdditionalOrderRow", nAdditionalOrder);
        }

        // ===== Bijbestellingen op een lot — directe AJAX-CRUD vanaf de contractdetailpagina =====
        // Prijs komt als invariante string (JS Number.toString, punt als decimaalteken)
        // binnen: de request-cultuur is nl-BE, dus decimal-modelbinding zou "1234.5"
        // fout lezen. Daarom hier expliciet invariant parsen.
        private static decimal ParseInvariantAmount(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return 0m;
            return decimal.TryParse(raw.Trim(), System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 0m;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsSuppliers)]
        public IActionResult AddContractAdditionalOrder(int contractActivityId, int contractId, int activityId, string description, string price)
        {
            // Geen bestaand lot gekozen maar wel contract + activiteit: het lot bestaat
            // (nog) niet op het contract -> aanmaken en daarop de bijbestelling zetten.
            if (contractActivityId <= 0 && contractId > 0 && activityId > 0)
                contractActivityId = _projectService.GetOrCreateContractActivity(contractId, activityId);

            var response = _projectService.AddContractAdditionalOrder(contractActivityId, description, ParseInvariantAmount(price));
            return Json(new { success = response.Success, error = response.Messages.FirstOrDefault(m => m.Type == MessageType.Error)?.Message });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsSuppliers)]
        public IActionResult UpdateContractAdditionalOrder(int id, string description, string price)
        {
            var response = _projectService.UpdateContractAdditionalOrder(id, description, ParseInvariantAmount(price));
            return Json(new { success = response.Success, error = response.Messages.FirstOrDefault(m => m.Type == MessageType.Error)?.Message });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CPMCore.Filters.PermissionDelete(PermissionCodes.ProjectsSuppliers)]
        public IActionResult DeleteContractAdditionalOrder(int id)
        {
            var response = _projectService.DeleteContractAdditionalOrder(id);
            return Json(new { success = response.Success, error = response.Messages.FirstOrDefault(m => m.Type == MessageType.Error)?.Message });
        }
        [Breadcrumb("Budget instellen", FromAction = "DetailContracts")]
        [HttpGet]
        public IActionResult CalculationSettings(int projectid)
        {
            //Referrer
            var referrer = Request.Headers["Referer"].ToString();
            TempData["Referrer"] = referrer;
            //Sidebar collapse
            ViewBag.sidebarcollapsed = "sidebar-left-collapsed";
            var model = new ProjectCalculationSettings
            {
                ProjectId = projectid,
                ProjectName = _projectService.GetProjectNameById(projectid)
            };

            // Groups
            var aservice = _activityService;
            var groupsResp = aservice.GetActivityGroups();
            model.ActivityGroups = groupsResp.Values?.ToList() ?? new();

            // Reeds ingestelde budgetregels
            var pservice = _projectService;
            var budgetResp = pservice.GetProjectBudget(projectid);
            model.BudgetActivities = budgetResp.Values?.ToList() ?? new();

            // Select2-lijst (als optgroups)
            var listResp = aservice.GetActivitiesForSelect();
            if (listResp.Success)
            {
                model.ListActivities = listResp.Values.Select(x => new IdNameBO
                {
                    ID = x.ID,
                    Display = x.Display,
                    Group = x.Group,
                    GroupId = x.GroupId
                }).ToList();
            }

            // Preselecteer wat al op budget staat
            if (model.BudgetActivities.Any())
                model.SelectedActivities = model.BudgetActivities.Select(b => b.Activity.ID).Distinct().ToList();

            //BREADCRUMBS
            var Index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var projectenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten")
            {
                Parent = Index,
            };
            var projectDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", model.ProjectName)
            {
                Parent = projectenIndex,
                RouteValues = new { projectid = projectid }
            };
            var projectRecalc = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Recalculation", "Projecten", "Nacalculatie")
            {
                Parent = projectDetail,
                RouteValues = new { projectid = projectid }
            };
            var projectRecalcAct = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("CalculationSettings", "Projecten", "Budget instellen")
            {
                Parent = projectRecalc,
                RouteValues = new
                {
                    projectId = projectid
                }
            };
            ViewData["BreadcrumbNode"] = projectRecalcAct;

            SetPageHeader("bx bx-building-house", $"{model.ProjectName} - Budget instellen");
            if (ViewData["UseGlV2Layout"] as bool? == true)
            {
                ViewData["HelpScreenId"] = "nacalculatie-budget";
                return View("CalculationSettingsV2", BuildCalculationSettingsV2Vm(model));
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult CalculationSettings(ProjectCalculationSettings model, List<BudgetActivityBO> budgetactivities)
        {
            if (!ModelState.IsValid)
            {
                SetPageHeader("bx bx-building-house", $"{(model.ProjectName ?? _projectService.GetProjectNameById(model.ProjectId))} - Budget instellen");
                return View(model);
            }

            // ProjectId meegeven aan alle regels
            if (budgetactivities != null)
            {
                // verwijder null items
                budgetactivities = budgetactivities
                    .Where(b => b != null)
                    .ToList();

                // projectId invullen
                budgetactivities.ForEach(b => b.ProjectId = model.ProjectId);
            }

            var service = _projectService;
            var resp = service.InsertUpdateProjectBudgetActivities(budgetactivities ?? new(), model.ProjectId);

            if (resp.Success)
            {
                TempData["MessageType"] = "success";
                TempData["MessageTitle"] = "Geslaagd!";
                TempData["Message"] = "De activiteiten zijn aan het budget toegevoegd.";
                return RedirectToAction("Recalculation", "Projecten", new { projectid = model.ProjectId });
            }

            TempData["MessageType"] = "error";
            TempData["MessageTitle"] = "Fout!";
            TempData["Message"] = "De activiteiten zijn NIET aan het budget toegevoegd.";
            SetPageHeader("bx bx-building-house", $"{(model.ProjectName ?? _projectService.GetProjectNameById(model.ProjectId))} - Budget instellen");
            return View(model);
        }

        [HttpPost]
        public IActionResult AddBudgetActivity(int actId)
        {
            var aservice = _activityService;
            var response = aservice.GetActivitybyId(actId);
            var act = response.Value;

            var budget = new BudgetActivityBO
            {
                Activity = act
            };

            return PartialView("_BudgetActivityRow", budget);
        }

    }
}
