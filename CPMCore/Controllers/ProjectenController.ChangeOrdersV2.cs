using BOCore;
using CPMCore.Configuration;
using CPMCore.Models.Projecten;
using DALCore.Models;
using FacadeCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ServiceCore.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CPMCore.Controllers
{
    /// <summary>gl-v2 "Offertes & wijzigingen" (design-handoff 20b) — de hub-lijst: één gecombineerde
    /// worklist voor offertes (ChangeOrder.IsQuote) en wijzigingsopdrachten, rond dezelfde
    /// statuspijplijn als ChangeOrderDetailV2 (20d). Eigen bestand naast de legacy
    /// DetailsChangeOrder-actie, die ongewijzigd blijft.</summary>
    public partial class ProjectenController
    {
        [HttpGet]
        public async Task<IActionResult> ChangeOrdersV2(int projectid)
        {
            var _ps = HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            var canWrite = _ps.HasWrite(PermissionCodes.ProjectsChangeOrders);

            var projectResponse = _projectService.GetProjectByID(projectid);
            if (!projectResponse.Success || projectResponse.Value is null) return NotFound();
            var project = projectResponse.Value;

            var vm = new ChangeOrdersV2Vm { ProjectId = projectid, ProjectName = project.Name, CanWrite = canWrite };

            var Index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var projectenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten") { Parent = Index };
            var projectDetail = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", vm.ProjectName) { Parent = projectenIndex, RouteValues = new { projectid = projectid } };
            ViewData["BreadcrumbNode"] = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode(nameof(ChangeOrdersV2), "Projecten", "Offertes & wijzigingen") { Parent = projectDetail, RouteValues = new { projectid = projectid } };

            var orders = await _db.ChangeOrder.AsNoTracking()
                .Where(c => c.ProjectId == projectid)
                .Include(c => c.ChangeOrderDetail)
                .Include(c => c.ChangeOrderPaymentTerm)
                .Include(c => c.ClientAccount)
                .Include(c => c.ContractActivity).ThenInclude(a => a.Contract).ThenInclude(k => k.Company)
                .Include(c => c.Groups).ThenInclude(g => g.SupplierCompany)
                .Include(c => c.Groups).ThenInclude(g => g.ContractActivity).ThenInclude(a => a.Contract).ThenInclude(k => k.Company)
                .OrderByDescending(c => c.Date)
                .ToListAsync();

            var today = DateOnly.FromDateTime(DateTime.Today);

            // Zelfde statusfeiten als het scherm per stap (ChangeOrderFlowV2.cs) — één bron, zodat de
            // lijst en het detail nooit een andere status tonen.
            var facts = await LoadChangeOrderFlowFactsAsync(projectid, orders);
            vm.SigningEnabled = facts.SigningEnabled;
            var convertedTo = orders.Where(o => o.SourceKind == 3 && o.SourceChangeOrderId.HasValue)
                .GroupBy(o => o.SourceChangeOrderId!.Value)
                .ToDictionary(g => g.Key, g => g.Max(o => o.Id));

            var supplierNames = new Dictionary<int, string>();

            foreach (var co in orders)
            {
                facts.LatestCase.TryGetValue(co.Id, out var signingCase);
                facts.Invoices.TryGetValue(co.Id, out var invoices);
                var status = ComputeFlowStatus(co, facts, today);

                var amount = co.ChangeOrderDetail.Sum(d => d.Number * d.Price * (1 + d.Commission / 100m));
                var companyName = co.ContractActivity?.Contract?.Company?.BedrijfsNaam;
                var suppliers = co.Groups.OrderBy(g => g.SortOrder)
                    .Select(g => g.SupplierCompany ?? g.ContractActivity?.Contract?.Company)
                    .Append(co.ContractActivity?.Contract?.Company)
                    .Where(s => s != null)
                    .DistinctBy(s => s!.CompanyId)
                    .ToList();
                foreach (var s in suppliers) supplierNames[s!.CompanyId] = s.BedrijfsNaam ?? "";
                var unitName = ResolveUnitNameForAccount(co.ClientAccountId, projectid);
                var parties = signingCase?.Parties;
                var signedCount = parties?.Count(p => p.Status == (int)SigningPartyStatus.Signed) ?? 0;
                var anyOverdue = invoices?.Any(i => i.IsOverdue) == true;

                convertedTo.TryGetValue(co.Id, out var convertedToId);
                var isConverted = co.IsQuote && (convertedToId > 0 || co.QuoteConvertedAt.HasValue);
                var row = new ChangeOrderRowV2
                {
                    Number = co.PublicNumber,
                    Id = co.Id,
                    ClientAccountId = co.ClientAccountId,
                    SupplierIds = suppliers.Select(s => s!.CompanyId).ToList(),
                    SupplierNames = suppliers.Select(s => s!.BedrijfsNaam ?? "").ToList(),
                    IsQuote = co.IsQuote,
                    ConvertedToId = convertedToId > 0 ? convertedToId : null,
                    ConvertedToNumber = convertedToId > 0 ? CoNo(convertedToId) : null,
                    ClientName = co.ClientAccount?.Name ?? "",
                    UnitName = unitName,
                    Description = co.Description,
                    Subject = co.Subject,
                    ProjectName = project.Name,
                    SupplierName = companyName ?? suppliers.FirstOrDefault()?.BedrijfsNaam,
                    Amount = amount,
                    Status = status,
                    Steps = ChangeOrderStepsBuilder.BuildRow(status, co.Id),
                    SigningCaseId = signingCase?.CaseId,
                    CanRemind = status == ChangeOrderStatus.Verzonden && signingCase?.Status == (int)SigningCaseStatus.Open,
                    ExpirationDate = co.ExpirationDate,
                };

                // Statuspil: zelfde woorden en kleuren als het scherm per stap (28) en de lijst in 29a.
                (row.PillLabel, row.PillTone) = status switch
                {
                    _ when isConverted => ("Offerte · omgezet", "is-positive"),
                    ChangeOrderStatus.Offerte when co.DateSendToClient.HasValue => ("Offerte · verzonden", "is-attention"),
                    ChangeOrderStatus.Offerte => ("Offerte · concept", "is-neutral"),
                    ChangeOrderStatus.Verlopen => ("Offerte · verlopen", "is-blocked"),
                    ChangeOrderStatus.Opgemaakt => ("Opgemaakt", "is-neutral"),
                    ChangeOrderStatus.Geannuleerd => ("Ingetrokken", "is-neutral"),
                    ChangeOrderStatus.Geweigerd => ("Geweigerd", "is-blocked"),
                    ChangeOrderStatus.Verzonden when signingCase?.Status == (int)SigningCaseStatus.Expired => ("Niet ondertekend", "is-blocked"),
                    ChangeOrderStatus.Verzonden => (signedCount > 0 ? "Wacht op handtekening" : "Verzonden", "is-attention"),
                    ChangeOrderStatus.Ondertekend or ChangeOrderStatus.Factureerbaar => (anyOverdue ? "Vervallen" : "Goedgekeurd", anyOverdue ? "is-blocked" : "is-positive"),
                    ChangeOrderStatus.Gefactureerd => (anyOverdue ? "Vervallen" : "Gefactureerd", anyOverdue ? "is-blocked" : "is-positive"),
                    ChangeOrderStatus.Betaald => ("Betaald", "is-solid"),
                    _ => (ChangeOrderStatusHelper.DisplayName(status), "is-neutral"),
                };

                row.IsArchived = co.ArchivedAt.HasValue;
                row.CanArchive = !row.IsArchived && !isConverted && IsExpiredChangeOrder(status, signingCase?.Status);
                if (row.IsArchived) (row.PillLabel, row.PillTone) = ("Gearchiveerd", "is-neutral");

                if (co.IsQuote)
                {
                    row.SubText = isConverted ? $"omgezet naar {CoNo(convertedToId)}"
                        : status == ChangeOrderStatus.Verlopen ? $"geldig tot {co.ExpirationDate:dd/MM/yyyy} — verlopen"
                        : $"{co.ChangeOrderDetail.Count} {(co.ChangeOrderDetail.Count == 1 ? "regel" : "regels")}"
                          + (co.DateSendToClient.HasValue ? $" · gemaild {co.DateSendToClient:dd/MM/yyyy}" : "");
                    row.SubTextIsWarning = !isConverted && status == ChangeOrderStatus.Verlopen;
                    row.Hint = isConverted ? null : co.DateSendToClient.HasValue ? "wacht op akkoord klant" : "nog te verzenden";
                    row.IsOpen = !isConverted && status != ChangeOrderStatus.Verlopen;
                    row.QuoteStatusKey = isConverted ? "omgezet" : status == ChangeOrderStatus.Verlopen ? "verlopen" : co.DateSendToClient.HasValue ? "verzonden" : "concept";
                    if (row.IsArchived)
                    {
                        row.IsOpen = false;
                        row.Hint = null;
                        row.QuoteStatusKey = "gearchiveerd";
                    }
                    vm.Quotes.Add(row);
                }
                else
                {
                    row.SubText = status switch
                    {
                        ChangeOrderStatus.Verzonden => $"verzonden {co.DateSendToClient:dd/MM/yyyy}" + (signingCase != null ? " via klantenportaal" : ""),
                        ChangeOrderStatus.Ondertekend or ChangeOrderStatus.Factureerbaar => $"ondertekend {co.DateAgreement:dd/MM/yyyy}",
                        ChangeOrderStatus.Gefactureerd or ChangeOrderStatus.Betaald => $"ondertekend {co.DateAgreement:dd/MM/yyyy}",
                        ChangeOrderStatus.Geweigerd => "geweigerd door de klant",
                        ChangeOrderStatus.Geannuleerd => "ondertekening ingetrokken — opnieuw te verzenden",
                        _ => amount < 0 ? "minwerk · aan kostprijs, zonder commissie" : null,
                    };
                    row.SubTextIsWarning = status == ChangeOrderStatus.Verzonden && signingCase != null && signingCase.CreatedAt < DateTime.Now.AddDays(-7);
                    if (row.SubTextIsWarning) row.SubText = $"wacht {(DateTime.Now - signingCase!.CreatedAt).Days} dagen op handtekening";
                    row.Hint = status switch
                    {
                        ChangeOrderStatus.Opgemaakt or ChangeOrderStatus.Geannuleerd => "nog te verzenden",
                        ChangeOrderStatus.Verzonden when signingCase?.Status == (int)SigningCaseStatus.Expired => "opnieuw te verzenden",
                        ChangeOrderStatus.Verzonden when parties is { Count: > 0 } => $"{signedCount} van {parties.Count} getekend",
                        ChangeOrderStatus.Factureerbaar => "klaar om te factureren",
                        ChangeOrderStatus.Gefactureerd => anyOverdue ? "betaling te laat" : "wacht op betaling",
                        _ => null,
                    };
                    if (co.SourceChangeOrderId.HasValue)
                        row.SourceReference = co.SourceKind == 3 ? $"uit {CoNo(co.SourceChangeOrderId)}"
                            : (co.SourceKind == 2 ? "versie van " : "kopie van ") + $"{CoNo(co.SourceChangeOrderId)}";
                    row.IsOpen = status is not (ChangeOrderStatus.Betaald or ChangeOrderStatus.Geweigerd);
                    if (row.IsArchived)
                    {
                        row.IsOpen = false;
                        row.Hint = null;
                    }
                    vm.Orders.Add(row);
                }
            }

            var accountIds = orders.Select(o => o.ClientAccountId).Distinct().ToList();
            var accountUnits = (await _db.Units.AsNoTracking()
                    .Where(u => u.ProjectId == projectid && u.ClientAccountId != null && accountIds.Contains(u.ClientAccountId.Value))
                    .OrderBy(u => u.Type!.GroupId).ThenBy(u => u.Name)
                    .Select(u => new { AccountId = u.ClientAccountId!.Value, TypeName = u.Type!.Name, u.Name })
                    .ToListAsync())
                .ToLookup(u => u.AccountId, u => $"{u.TypeName} {u.Name}".Trim());
            vm.UnitOptions = orders.GroupBy(o => o.ClientAccountId)
                .Select(g => new ChangeOrderFilterOptionV2(g.Key.ToString(),
                    string.Join(" · ", new[] { string.Join(", ", accountUnits[g.Key]), g.First().ClientAccount?.Name }.Where(s => !string.IsNullOrWhiteSpace(s)))))
                .OrderBy(o => o.Text, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
            vm.SupplierOptions = supplierNames
                .Select(s => new ChangeOrderFilterOptionV2(s.Key.ToString(), s.Value))
                .OrderBy(o => o.Text, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            vm.Quotes = vm.Quotes.OrderByDescending(r => r.Status == ChangeOrderStatus.Offerte).ThenBy(r => r.ExpirationDate).ToList();
            vm.Orders = vm.Orders.OrderBy(r => ChangeOrderStepsBuilder.RowPosition(r.Status)).ThenByDescending(r => r.Id).ToList();

            var all = vm.Quotes.Concat(vm.Orders).Where(r => !r.IsArchived).ToList();
            vm.Funnel = new List<ChangeOrderFunnelStepV2>
            {
                new() { Label = "Offerte", Count = vm.Quotes.Count(r => r.IsOpen) },   // gearchiveerd is nooit open
                new() { Label = "Opgemaakt", Count = all.Count(r => r.Status == ChangeOrderStatus.Opgemaakt) },
                new() { Label = "Verzonden", Count = all.Count(r => r.Status == ChangeOrderStatus.Verzonden), IsHighlighted = true },
                new() { Label = "Ondertekend", Count = all.Count(r => r.Status == ChangeOrderStatus.Ondertekend || r.Status == ChangeOrderStatus.Factureerbaar) },
                new() { Label = "Gefactureerd", Count = all.Count(r => r.Status == ChangeOrderStatus.Gefactureerd) },
                new() { Label = "Betaald", Count = all.Count(r => r.Status == ChangeOrderStatus.Betaald) },
            };

            ViewData["HelpScreenId"] = "wijzigingen-opmaken,wijzigingen-overzicht";
            return View(vm);
        }

        /// <summary>"Verlopen": een offerte voorbij haar geldigheidsdatum, of een verzonden wijzigingsopdracht waarvan de ondertekenlink vervallen is.</summary>
        private static bool IsExpiredChangeOrder(ChangeOrderStatus status, int? signingCaseStatus) =>
            status == ChangeOrderStatus.Verlopen
            || (status == ChangeOrderStatus.Verzonden && signingCaseStatus == (int)SigningCaseStatus.Expired);

        /// <summary>Archiveren (enkel als verlopen) en terugzetten, voor iedereen met schrijfrecht op wijzigingen.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeOrderArchiveV2(int projectId, int changeOrderId, bool archive)
        {
            var back = RedirectToAction(nameof(ChangeOrdersV2), new { projectid = projectId });
            if (!HttpContext.RequestServices.GetRequiredService<IPermissionService>().HasWrite(PermissionCodes.ProjectsChangeOrders))
            {
                AddMessage("error", "U hebt geen rechten om dit te wijzigen.", "Geen toegang");
                return back;
            }

            var co = await _db.ChangeOrder.AsNoTracking()
                .Include(c => c.ChangeOrderPaymentTerm)
                .FirstOrDefaultAsync(c => c.Id == changeOrderId && c.ProjectId == projectId);
            if (co is null) return back;

            if (archive)
            {
                var facts = await LoadChangeOrderFlowFactsAsync(projectId, new List<ChangeOrder> { co });
                facts.LatestCase.TryGetValue(co.Id, out var signingCase);
                var status = ComputeFlowStatus(co, facts, DateOnly.FromDateTime(DateTime.Today));
                if (!IsExpiredChangeOrder(status, signingCase?.Status))
                {
                    AddMessage("error", "Enkel een verlopen offerte of wijzigingsopdracht kan gearchiveerd worden.", "Niet gearchiveerd");
                    return back;
                }
            }

            DateTime? archivedAt = archive ? DateTime.Now : null;
            await _db.ChangeOrder.Where(c => c.Id == changeOrderId)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.ArchivedAt, archivedAt));
            AddMessage("success", archive ? $"{co.PublicNumber} is gearchiveerd." : $"{co.PublicNumber} staat terug in de lijst.", archive ? "Gearchiveerd" : "Teruggezet");
            return back;
        }

        private string? ResolveUnitNameForAccount(int clientAccountId, int projectId)
        {
            var unit = _db.Units.AsNoTracking()
                .Where(u => u.ProjectId == projectId && u.ClientAccountId == clientAccountId)
                .Include(u => u.Type)
                .FirstOrDefault();
            if (unit is null) return null;
            return unit.Type != null ? $"{unit.Type.Name} {unit.Name}".Trim() : unit.Name;
        }
    }
}
