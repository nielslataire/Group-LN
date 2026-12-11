using CPMCore.Helpers;
using CPMCore.Models.Projecten;
using CPMCore.Services.Security;
using DALCore.Models;
using FacadeCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CPMCore.Controllers
{
    /// <summary>Verkoop- en uitvoeringsplannen bij de documenten, en een plan vervangen (ook vanaf het eenheidsformulier).
    /// De actienaam bevat "Document", zodat PermissionResolver het recht ProjectsDocuments vraagt.</summary>
    public partial class ProjectenController
    {
        /// <summary>Zet de plannen bij hun map (uitvoeringsplannen bij Plannen, verkoopplannen bij Verkoop): ze tellen mee in de rail
        /// en staan in de tabel, per project en per eenheid.</summary>
        private async Task AddPlansToDocOverview(DocsV2PageVm vm)
        {
            var ov = vm.Overview;
            var all = await BuildDocPlans(ov.ProjectId, vm.FilterUnitId);
            static string FolderOf(DocPlanRow p) => p.Kind == "verkoop" ? DocsV2PageVm.SalesFolder : DocsV2PageVm.PlansFolder;
            foreach (var f in ov.Folders) f.Count += all.Count(p => FolderOf(p) == f.Code);
            var nav = ov.Folders.FirstOrDefault(f => f.Code == vm.Folder);
            if (!vm.PlansView || nav == null) return;
            var plans = all.Where(p => FolderOf(p) == nav.Code).ToList();

            var planRows = new List<DocRow>();
            foreach (var p in plans)
            {
                var sales = p.Kind == "verkoop";
                var row = new DocRow
                {
                    Kind = "plan", Id = sales ? -p.Id : p.Id, Name = p.Name, Ext = p.Ext, FolderCode = nav.Code, FolderName = nav.Name,
                    SubLine = sales ? "zichtbaar voor de klant" : "uitvoeringsplan",
                    RevLabel = sales ? "—" : "v" + p.Versie, UpdatedDate = p.Date, ShareClient = sales,
                    Audiences = sales ? "intern klant" : "intern", Scopes = p.UnitId.HasValue ? "units" : "project",
                    SearchText = $"{p.Name} {p.UnitName}".ToLowerInvariant(),
                };
                if (p.UnitId.HasValue) row.Chips.Add(new DocChip { Type = "unit", Id = p.UnitId, Label = p.UnitName });
                else row.Chips.Add(new DocChip { Type = "project", Label = "Project" });
                vm.PlanRows[row.Id] = p;
                planRows.Add(row);
            }

            var rows = planRows.Concat(ov.Groups.SelectMany(g => g.Rows)).ToList();
            var project = new DocGroup { Key = "project", Kind = "project", Label = "Project" };
            var units = new Dictionary<int, DocGroup>();
            foreach (var r in rows)
            {
                var chips = r.Chips.Where(c => c.Type == "unit" && c.Id.HasValue).ToList();
                if (chips.Count == 0) { project.Rows.Add(r); continue; }
                foreach (var c in chips)
                {
                    if (!units.TryGetValue(c.Id!.Value, out var g))
                        units[c.Id.Value] = g = new DocGroup { Key = "unit-" + c.Id, Kind = "unit", Label = c.Label };
                    g.Rows.Add(r);
                }
            }
            ov.Groups = new List<DocGroup>();
            if (project.Rows.Count > 0) ov.Groups.Add(project);
            ov.Groups.AddRange(units.Values.OrderBy(g => System.Text.RegularExpressions.Regex.Replace(g.Label, @"\d+", m => m.Value.PadLeft(8, '0')), StringComparer.OrdinalIgnoreCase));
            ov.RowCount = rows.Count;
            ov.Scope = new DocScopeCounts
            {
                All = rows.Count,
                Project = rows.Count(r => r.Scopes.Contains("project")),
                Units = rows.Count(r => r.Scopes.Contains("units")),
                Clients = rows.Count(r => r.Scopes.Contains("clients")),
                Suppliers = rows.Count(r => r.Scopes.Contains("suppliers"))
            };
        }

        private async Task<List<DocPlanRow>> BuildDocPlans(int projectId, int? unitFilter)
        {
            var units = await _db.Units.AsNoTracking().Where(u => u.ProjectId == projectId).OrderBy(u => u.Name)
                .Select(u => new { u.Id, u.Name, u.Plan }).ToListAsync();
            var unitIds = units.Select(u => u.Id).ToList();
            var plans = await _db.UnitExecutionPlan.AsNoTracking()
                .Where(p => p.DeletedDate == null && ((p.UnitId != null && unitIds.Contains(p.UnitId.Value)) || (p.UnitId == null && p.ProjectId == projectId)))
                .ToListAsync();
            var openPins = await OpenPinsPerPlan(projectId);

            var rows = new List<DocPlanRow>();
            void AddExecution(int? unitId, string unitName)
            {
                foreach (var family in plans.Where(p => p.UnitId == unitId).GroupBy(p => p.Name.ToLowerInvariant()).OrderBy(g => g.Key))
                {
                    var latest = family.OrderByDescending(p => p.Versie).ThenByDescending(p => p.Id).First();
                    var older = family.Where(p => p.Id != latest.Id).Sum(p => openPins.GetValueOrDefault(p.Id));
                    rows.Add(new DocPlanRow
                    {
                        Kind = "uitvoering", Id = latest.Id, UnitId = unitId, UnitName = unitName, Name = latest.Name, Versie = latest.Versie,
                        Date = latest.CreatedDate, Ext = PlanExt(latest.FileId), Url = GetSignedAssetUrlByFileName(latest.FileId, "plans"),
                        OpenPins = openPins.GetValueOrDefault(latest.Id), PinsOnOlderVersion = older,
                        TransferUrl = older > 0 ? PlanTransferUrl(projectId, unitId, latest.Id) : null,
                    });
                }
            }

            if (unitFilter == null) AddExecution(null, "Project");
            foreach (var u in units.Where(u => unitFilter == null || u.Id == unitFilter))
            {
                if (!string.IsNullOrWhiteSpace(u.Plan))
                    rows.Add(new DocPlanRow { Kind = "verkoop", Id = u.Id, UnitId = u.Id, UnitName = u.Name, Name = "Verkoopplan", Ext = PlanExt(u.Plan), Url = GetSignedAssetUrlByFileName(u.Plan, "plans") });
                AddExecution(u.Id, u.Name);
            }
            return rows;
        }

        /// <summary>Een plan definitief weg: bij een uitvoeringsplan alle versies. De bestanden gaan ook van de opslag.
        /// De regel van een uitvoeringsplan blijft als verwijderd staan, zodat punten die ernaar verwijzen niet breken.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DocumentPlanDeleteV2(int projectid, string? kind, int id)
        {
            IActionResult Fail(string error) => Json(new { ok = false, error });
            var files = new List<string>();
            if (kind == "verkoop")
            {
                var unit = await _db.Units.FirstOrDefaultAsync(u => u.Id == id && u.ProjectId == projectid);
                if (unit == null) return Fail("Eenheid niet gevonden.");
                if (!string.IsNullOrWhiteSpace(unit.Plan)) files.Add(unit.Plan);
                unit.Plan = null;
            }
            else
            {
                var plan = await _db.UnitExecutionPlan.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id && p.DeletedDate == null);
                if (plan == null) return Fail("Plan niet gevonden.");
                var belongs = plan.UnitId == null ? plan.ProjectId == projectid : await _db.Units.AnyAsync(u => u.Id == plan.UnitId && u.ProjectId == projectid);
                if (!belongs) return Fail("Plan niet gevonden.");
                var family = await _db.UnitExecutionPlan
                    .Where(p => p.UnitId == plan.UnitId && (plan.UnitId != null || p.ProjectId == projectid) && p.Name.ToLower() == plan.Name.ToLower())
                    .ToListAsync();
                foreach (var version in family)
                {
                    version.DeletedDate ??= DateTime.UtcNow;
                    version.DeletedByUserId ??= User.FindFirst(CpmClaims.UserId)?.Value;
                    if (!string.IsNullOrWhiteSpace(version.FileId)) files.Add(version.FileId);
                }
            }
            await _db.SaveChangesAsync();

            var baseUrl = Configuration["StorageApi:BaseUrl"]?.TrimEnd('/') ?? "";
            var key = Configuration["StorageApi:WriteApiKey"] ?? "";
            var left = 0;
            foreach (var file in files.Distinct())
            {
                // hetzelfde bestand kan ook bij een ander plan horen: dan blijft het staan
                if (await _db.UnitExecutionPlan.AnyAsync(p => p.DeletedDate == null && p.FileId == file) || await _db.Units.AnyAsync(u => u.Plan == file)) continue;
                if (!await DeleteStorageFileAsync(baseUrl, key, "plans", file)) left++;
            }
            return Json(new { ok = true, warning = left > 0 ? "Het plan is verwijderd, maar het bestand kon niet van de server gewist worden." : null });
        }

        /// <summary>Detailpaneel van een plan. id = DocRow.Id: negatief is het verkoopplan van die eenheid, anders het uitvoeringsplan.</summary>
        [HttpGet]
        public async Task<IActionResult> DocumentPlanPanelV2(int projectid, int id)
        {
            var plan = (await BuildDocPlans(projectid, null)).FirstOrDefault(p => id < 0 ? p.Kind == "verkoop" && p.Id == -id : p.Kind == "uitvoering" && p.Id == id);
            if (plan == null) return NotFound();
            return PartialView("Partials/_DocPlanPanelV2", new DocPlanPanelVm { ProjectId = projectid, Plan = plan, CanWrite = DocCanWrite });
        }

        private static string PlanExt(string? file) => Path.GetExtension(file ?? "").TrimStart('.').ToUpperInvariant() is { Length: > 0 } e ? e : "PDF";

        /// <summary>Aantal open punten met een pin, per uitvoeringsplan.</summary>
        private async Task<Dictionary<int, int>> OpenPinsPerPlan(int projectId)
        {
            var pins = await _db.ConstructionIssue.AsNoTracking()
                .Where(i => i.ProjectId == projectId && i.PlanDocumentId != null && i.PlanXnormalized != null)
                .Select(i => new { PlanId = i.PlanDocumentId!.Value, i.Status }).ToListAsync();
            return pins.Where(p => !PuntenWeergave.IsClosed(p.Status)).GroupBy(p => p.PlanId).ToDictionary(g => g.Key, g => g.Count());
        }

        private string? PlanTransferUrl(int projectId, int? unitId, int planId) =>
            Url.Action("PlanV2", "ProjectsIssues", new { projectId, key = unitId.HasValue ? $"u{unitId}:{planId}" : "a:" + planId, transfer = 1 });

        /// <summary>Een uitvoeringsplan opladen vanuit "Document uploaden", bij een eenheid (planUnitId) of bij het project (0).
        /// Dezelfde naam als een bestaand plan op die plek = nieuwe versie.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(200_000_000)]
        public async Task<IActionResult> DocumentPlanUploadV2(int projectid, int planUnitId, string? name, IFormFile? file)
        {
            IActionResult Fail(string message) => Json(new { ok = false, message });
            if (file == null || file.Length == 0) return Fail("Kies eerst een bestand.");
            if (Path.GetExtension(file.FileName).ToLowerInvariant() is not (".pdf" or ".png" or ".jpg" or ".jpeg"))
                return Fail("Een uitvoeringsplan moet een PDF, PNG of JPG zijn.");
            int? unitId = planUnitId > 0 ? planUnitId : null;
            if (unitId != null && !await _db.Units.AnyAsync(u => u.Id == unitId && u.ProjectId == projectid)) return Fail("Eenheid niet gevonden.");
            name = string.IsNullOrWhiteSpace(name) ? Path.GetFileNameWithoutExtension(file.FileName) : name.Trim();

            var lower = name.ToLower();
            var family = await _db.UnitExecutionPlan.AsNoTracking()
                .Where(p => p.DeletedDate == null && p.UnitId == unitId && (unitId != null || p.ProjectId == projectid) && p.Name.ToLower() == lower)
                .Select(p => new { p.Id, p.Versie, p.Soort, p.Niveau }).ToListAsync();
            var fileId = await UploadAssetToStorageAsync(file, "plans");
            if (string.IsNullOrWhiteSpace(fileId)) return Fail("Uploaden van het plan is mislukt.");
            var previous = family.OrderByDescending(p => p.Versie).FirstOrDefault();
            var plan = new UnitExecutionPlan
            {
                UnitId = unitId, ProjectId = unitId == null ? projectid : null, Name = name, Soort = previous?.Soort, Niveau = previous?.Niveau,
                Versie = (previous?.Versie ?? 0) + 1, FileId = fileId, CreatedDate = DateTime.UtcNow,
                CreatedByUserId = User.FindFirst(CpmClaims.UserId)?.Value
            };
            _db.UnitExecutionPlan.Add(plan);
            await _db.SaveChangesAsync();

            var pins = await OpenPinsPerPlan(projectid);
            var waiting = family.Sum(p => pins.GetValueOrDefault(p.Id));
            return Json(new
            {
                ok = true, name = plan.Name, versie = plan.Versie, openPins = waiting,
                transferUrl = waiting > 0 ? PlanTransferUrl(projectid, unitId, plan.Id) : null,
                redirect = Url.Action("DetailDocs", "Projecten", new { projectid, folder = DocsV2PageVm.PlansFolder })
            });
        }

        /// <summary>Een nieuw bestand voor een bestaand plan. kind "verkoop": id = eenheid, het bestand wordt vervangen.
        /// kind "uitvoering": id = plan, er komt een nieuwe versie bij en het antwoord zegt hoeveel open punten nog op een oudere versie staan.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(200_000_000)]
        public async Task<IActionResult> DocumentPlanReplaceV2(int projectid, string? kind, int id, IFormFile? file)
        {
            IActionResult Fail(string error) => Json(new { ok = false, error });
            if (file == null || file.Length == 0) return Fail("Kies eerst een bestand.");
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (kind == "verkoop")
            {
                if (ext != ".pdf") return Fail("Het verkoopplan moet een pdf zijn.");
                var unit = await _db.Units.FirstOrDefaultAsync(u => u.Id == id && u.ProjectId == projectid);
                if (unit == null) return Fail("Eenheid niet gevonden.");
                var stored = await UploadAssetToStorageAsync(file, "plans");
                if (string.IsNullOrWhiteSpace(stored)) return Fail("Uploaden van het plan is mislukt.");
                unit.Plan = stored;
                await _db.SaveChangesAsync();
                return Json(new { ok = true, url = GetSignedAssetUrlByFileName(stored, "plans"), openPins = 0 });
            }

            if (ext is not (".pdf" or ".png" or ".jpg" or ".jpeg")) return Fail("Enkel PDF, PNG of JPG zijn toegelaten.");
            var old = await _db.UnitExecutionPlan.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id && p.DeletedDate == null);
            if (old == null) return Fail("Plan niet gevonden.");
            var belongs = old.UnitId == null ? old.ProjectId == projectid : await _db.Units.AnyAsync(u => u.Id == old.UnitId && u.ProjectId == projectid);
            if (!belongs) return Fail("Plan niet gevonden.");

            var fileId = await UploadAssetToStorageAsync(file, "plans");
            if (string.IsNullOrWhiteSpace(fileId)) return Fail("Uploaden van het plan is mislukt.");
            var family = await _db.UnitExecutionPlan.AsNoTracking()
                .Where(p => p.DeletedDate == null && p.UnitId == old.UnitId && (old.UnitId != null || p.ProjectId == projectid) && p.Name.ToLower() == old.Name.ToLower())
                .Select(p => new { p.Id, p.Versie }).ToListAsync();
            var plan = new UnitExecutionPlan
            {
                UnitId = old.UnitId, ProjectId = old.ProjectId, Name = old.Name, Soort = old.Soort, Niveau = old.Niveau,
                Versie = family.Max(p => p.Versie) + 1, FileId = fileId, CreatedDate = DateTime.UtcNow,
                CreatedByUserId = User.FindFirst(CpmClaims.UserId)?.Value
            };
            _db.UnitExecutionPlan.Add(plan);
            await _db.SaveChangesAsync();

            var pins = await OpenPinsPerPlan(projectid);
            var waiting = family.Sum(p => pins.GetValueOrDefault(p.Id));
            return Json(new
            {
                ok = true, id = plan.Id, name = plan.Name, versie = plan.Versie, url = GetSignedAssetUrlByFileName(fileId, "plans"),
                openPins = waiting, transferUrl = waiting > 0 ? PlanTransferUrl(projectid, plan.UnitId, plan.Id) : null
            });
        }
    }
}
