using BOCore;
using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceCore.IncomingInvoices
{
    public class IncomingInvoiceService : IIncomingInvoiceService
    {
        private readonly cpmRunningContext _db;
        private readonly ILogger<IncomingInvoiceService> _logger;
        private readonly IOctopusIncomingInvoiceSyncService _syncService;
        private readonly IRetainmentCheckService _retainment;

        public IncomingInvoiceService(
            cpmRunningContext db,
            ILogger<IncomingInvoiceService> logger,
            IOctopusIncomingInvoiceSyncService syncService,
            IRetainmentCheckService retainment)
        {
            _db = db;
            _logger = logger;
            _syncService = syncService;
            _retainment = retainment;
        }

        public async Task<IncomingInvoicePagedResultVm> GetPagedAsync(IncomingInvoiceFilterVm filter, CancellationToken ct = default)
        {
            // IncommingInvoices gebruikt: Date=factuurdatum, Price=totaal, ExternalId=factuurnummer
            var query = _db.IncommingInvoices
                .Include(i => i.IssuerCompany)
                .Include(i => i.Project)
                .Where(i => i.IssuerCompanyId != null) // enkel documentencentrum-records
                .AsNoTracking()
                .AsQueryable();

            if (filter.IssuerCompanyId.HasValue)
                query = query.Where(i => i.IssuerCompanyId == filter.IssuerCompanyId.Value);

            if (!string.IsNullOrWhiteSpace(filter.SupplierName))
                query = query.Where(i => i.SupplierName.Contains(filter.SupplierName));

            if (!string.IsNullOrWhiteSpace(filter.InvoiceNumber))
                query = query.Where(i => i.ExternalId.Contains(filter.InvoiceNumber));

            if (filter.StatusId.HasValue)
                query = query.Where(i => i.StatusId == filter.StatusId.Value);

            if (!string.IsNullOrWhiteSpace(filter.DocumentType))
                query = query.Where(i => i.DocumentType == filter.DocumentType);

            if (filter.DateFrom.HasValue)
                query = query.Where(i => i.Date >= filter.DateFrom.Value);

            if (filter.DateTo.HasValue)
                query = query.Where(i => i.Date <= filter.DateTo.Value);

            if (filter.ProjectId.HasValue)
                query = query.Where(i => i.ProjectId == filter.ProjectId.Value);

            if (filter.HasWarnings == true)
                query = query.Where(i => i.Warnings.Any(w => !w.IsResolved));

            if (!string.IsNullOrWhiteSpace(filter.CostContextType))
                query = query.Where(i => i.CostContextType == filter.CostContextType);

            if (!string.IsNullOrWhiteSpace(filter.AssignedToUserId))
                query = query.Where(i => i.AssignedToUserId == filter.AssignedToUserId);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(i => i.Date)
                .ThenByDescending(i => i.Id)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(i => new IncomingInvoiceListItemVm
                {
                    Id = i.Id,
                    IssuerCompanyId = i.IssuerCompanyId ?? 0,
                    IssuerCompanyName = i.IssuerCompany != null ? i.IssuerCompany.Name : string.Empty,
                    SupplierName = i.SupplierName,
                    SupplierVatNumber = i.SupplierVatNumber,
                    InvoiceNumber = i.ExternalId,
                    InvoiceDate = i.Date,
                    DueDate = i.DueDate,
                    TotalAmountInclVat = i.Price,
                    CurrencyCode = i.CurrencyCode,
                    StatusId = i.StatusId,
                    StatusLabel = IncomingInvoiceStatus.Label(i.StatusId),
                    StatusBadgeClass = IncomingInvoiceStatus.BadgeClass(i.StatusId),
                    DocumentType = i.DocumentType,
                    Source = i.Source,
                    ProjectName = i.Project != null ? i.Project.ProjectName : null,
                    SuggestedProjectName = i.Enrichment != null && i.ProjectId == null
                        ? i.Enrichment.SuggestedProjectName
                        : null,
                    IsEnriched = i.Enrichment != null,
                    AssignedToName = i.AssignedToName,
                    AssignedToUserId = i.AssignedToUserId,
                    CostContextType = i.CostContextType ?? BOCore.CostContextType.Unknown,
                    CostContextLabel = BOCore.CostContextType.Label(i.CostContextType ?? BOCore.CostContextType.Unknown),
                    CostContextBadgeClass = BOCore.CostContextType.BadgeClass(i.CostContextType ?? BOCore.CostContextType.Unknown),
                    HasAttachments = i.IncomingInvoiceAttachments.Any(a => a.AttachmentType == "PDF"),
                    FirstPdfAttachmentId = i.IncomingInvoiceAttachments
                        .Where(a => a.AttachmentType == "PDF")
                        .Select(a => (int?)a.Id)
                        .FirstOrDefault(),
                    CreatedAt = i.CreatedAt ?? DateTime.UtcNow,
                    SyncedAt = i.SyncedAt,
                    ReasonFlags = i.Enrichment != null ? i.Enrichment.ReasonFlags : 0,
                    HasWarnings = i.Warnings.Any(w => !w.IsResolved),
                    WarningChips = BuildWarningChips(
                        i.Enrichment != null ? i.Enrichment.ReasonFlags : 0,
                        i.DueDate,
                        i.Warnings.Any(w => !w.IsResolved)),
                    ContractId = i.ContractId
                })
                .ToListAsync(ct);

            await EnrichWithContractDataAsync(items, ct);

            return new IncomingInvoicePagedResultVm
            {
                Items = items,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<IncomingInvoiceDetailVm> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var entity = await _db.IncommingInvoices
                .Include(i => i.IssuerCompany)
                .Include(i => i.Project)
                .Include(i => i.IncomingInvoiceAttachments)
                .Include(i => i.IncommingInvoiceDetail)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id, ct);

            if (entity == null)
                return null;

            var vm = MapToDetail(entity);

            // Laad verrijkingsresultaat
            var enrichment = await _db.IncomingInvoiceEnrichment
                .Include(e => e.SuggestedProject)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.IncomingInvoiceId == id, ct);

            // Intelligence data laden
            if (vm.ProjectId.HasValue)
            {
                var sibling = await _db.IncommingInvoices
                    .Where(i => i.ProjectId == vm.ProjectId && i.Id != id && i.IssuerCompanyId != null)
                    .CountAsync(ct);
                vm.PreviousInvoicesOnProject = sibling;
            }
            if (vm.ContractId.HasValue)
            {
                var contractTotal = await _db.IncommingInvoices
                    .Where(i => i.ContractId == vm.ContractId
                             && i.Id != id
                             && i.StatusId >= IncomingInvoiceStatus.PendingApproval)
                    .SumAsync(i => (decimal?)i.Price, ct) ?? 0m;
                vm.ContractInvoicedTotal = contractTotal;

                var contractAmt = await _db.ContractActivity
                    .Where(ca => ca.ContractId == vm.ContractId)
                    .SumAsync(ca => (decimal?)ca.Price, ct);
                // Bijbestellingen op de loten tellen mee in het gecontracteerde totaal.
                var contractExtra = await _db.ContractAdditionalOrder
                    .Where(o => o.ContractActivity.ContractId == vm.ContractId)
                    .SumAsync(o => (decimal?)o.Price, ct);
                vm.ContractTotalAmount = (contractAmt.HasValue || contractExtra.HasValue)
                    ? (contractAmt ?? 0m) + (contractExtra ?? 0m)
                    : (decimal?)null;
            }
            if (!string.IsNullOrEmpty(vm.SupplierVatNumber))
            {
                var supplierInvoices = await _db.IncommingInvoices
                    .Where(i => i.SupplierVatNumber == vm.SupplierVatNumber
                             && i.Id != id
                             && i.IssuerCompanyId != null
                             && i.StatusId >= IncomingInvoiceStatus.Approved)
                    .Select(i => i.Price)
                    .ToListAsync(ct);
                if (supplierInvoices.Count > 0)
                {
                    var avg = supplierInvoices.Average();
                    vm.AverageInvoiceAmountSupplier = avg;
                    if (avg > 0)
                        vm.InvoiceDeviationPercent = Math.Round((vm.TotalAmountInclVat - avg) / avg * 100, 1);
                }
                vm.PreviousGeneralInvoicesSupplier = supplierInvoices.Count;
            }

            if (enrichment != null)
            {
                var warnings = await _db.IncomingInvoiceWarning
                    .AsNoTracking()
                    .Where(w => w.IncomingInvoiceId == id && !w.IsResolved)
                    .Select(w => new InvoiceWarningVm
                    {
                        Id = w.Id,
                        Code = w.WarningCode,
                        Message = w.WarningMessage,
                        Severity = w.Severity,
                        Source = w.Source,
                        IsResolved = w.IsResolved
                    })
                    .ToListAsync(ct);

                var ublLines = entity.IncommingInvoiceDetail
                    .Select(d => (d.Description, d.Price))
                    .ToList();

                vm.Enrichment = MapEnrichmentToVm(enrichment, warnings, ublLines);
            }

            return vm;
        }

        public async Task LinkToContractAsync(IncomingInvoiceLinkContractRequest request, CancellationToken ct = default)
        {
            var entity = await _db.IncommingInvoices.FindAsync(new object[] { request.IncomingInvoiceId }, ct)
                ?? throw new InvalidOperationException($"IncomingInvoice {request.IncomingInvoiceId} niet gevonden.");

            entity.ContractId = request.ContractId;
            entity.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
        }

        public async Task LinkToProjectAsync(IncomingInvoiceLinkProjectRequest request, CancellationToken ct = default)
        {
            var entity = await _db.IncommingInvoices.FindAsync(new object[] { request.IncomingInvoiceId }, ct)
                ?? throw new InvalidOperationException($"IncomingInvoice {request.IncomingInvoiceId} niet gevonden.");

            entity.ProjectId = request.ProjectId;
            entity.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            _logger.LogInformation("IncomingInvoice {Id} gekoppeld aan project {ProjectId}.", request.IncomingInvoiceId, request.ProjectId);
        }

        public async Task UpdateStatusAsync(IncomingInvoiceUpdateStatusRequest request, CancellationToken ct = default)
        {
            var entity = await _db.IncommingInvoices.FindAsync(new object[] { request.IncomingInvoiceId }, ct)
                ?? throw new InvalidOperationException($"IncomingInvoice {request.IncomingInvoiceId} niet gevonden.");

            entity.StatusId = request.StatusId;
            if (!string.IsNullOrWhiteSpace(request.Notes))
                entity.Notes = request.Notes;
            entity.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            _logger.LogInformation("IncomingInvoice {Id} status gewijzigd naar {Status}.",
                request.IncomingInvoiceId, IncomingInvoiceStatus.Label(request.StatusId));
        }

        public async Task<byte[]> GetAttachmentContentAsync(int attachmentId, CancellationToken ct = default)
        {
            var attachment = await _db.IncomingInvoiceAttachments
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == attachmentId, ct);

            return attachment?.Content;
        }

        public async Task<IncomingInvoiceSyncResultVm> SyncFromOctopusAsync(int issuerCompanyId, DateTime? modifiedSinceOverride = null, CancellationToken ct = default)
        {
            try
            {
                return await _syncService.SyncAsync(issuerCompanyId, modifiedSinceOverride, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sync vanuit Octopus mislukt voor IssuerCompany {Id}.", issuerCompanyId);
                return new IncomingInvoiceSyncResultVm
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    SyncedAt = DateTime.UtcNow
                };
            }
        }

        public async Task<BulkActionResult> BulkUpdateStatusAsync(BulkActionRequest request, CancellationToken ct = default)
        {
            int success = 0, errors = 0;
            foreach (var id in request.Ids)
            {
                try
                {
                    await UpdateStatusAsync(new IncomingInvoiceUpdateStatusRequest
                    {
                        IncomingInvoiceId = id,
                        StatusId = request.StatusId,
                        Notes = request.Notes
                    }, ct);
                    success++;
                }
                catch (Exception ex)
                {
                    errors++;
                    _logger.LogWarning(ex, "Bulk-statuswijziging mislukt voor invoice {Id}.", id);
                }
            }
            return new BulkActionResult { SuccessCount = success, ErrorCount = errors };
        }

        public async Task AssignToUserAsync(AssignToUserRequest request, CancellationToken ct = default)
        {
            var entity = await _db.IncommingInvoices.FindAsync(new object[] { request.IncomingInvoiceId }, ct)
                ?? throw new InvalidOperationException($"IncomingInvoice {request.IncomingInvoiceId} niet gevonden.");

            entity.AssignedToUserId = request.UserId;
            entity.AssignedToName = request.UserName;
            entity.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("IncomingInvoice {Id} toegewezen aan {User}.", request.IncomingInvoiceId, request.UserName);
        }

        public async Task SetCostContextAsync(SetCostContextRequest request, CancellationToken ct = default)
        {
            var entity = await _db.IncommingInvoices.FindAsync(new object[] { request.IncomingInvoiceId }, ct)
                ?? throw new InvalidOperationException($"IncomingInvoice {request.IncomingInvoiceId} niet gevonden.");

            entity.CostContextType = request.CostContextType;
            entity.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
        }

        public async Task<IncomingInvoiceDetailVm> UploadManualAsync(UploadManualRequest request, CancellationToken ct = default)
        {
            var entity = new IncommingInvoices
            {
                IssuerCompanyId = request.IssuerCompanyId,
                SupplierName = request.SupplierName,
                SupplierVatNumber = request.SupplierVatNumber,
                DocumentType = request.DocumentType ?? "Invoice",
                Date = request.InvoiceDate,
                ExternalId = request.InvoiceNumber,
                Price = request.TotalAmountInclVat,
                CurrencyCode = "EUR",
                Source = "Manual",
                StatusId = IncomingInvoiceStatus.New,
                CostContextType = BOCore.CostContextType.Unknown,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.IncommingInvoices.Add(entity);
            await _db.SaveChangesAsync(ct);

            if (request.FileContent != null && request.FileContent.Length > 0)
            {
                var attachment = new IncomingInvoiceAttachments
                {
                    IncomingInvoiceId = entity.Id,
                    FileName = request.FileName ?? "upload.pdf",
                    ContentType = request.ContentType ?? "application/pdf",
                    AttachmentType = "PDF",
                    Content = request.FileContent,
                    FileSizeBytes = request.FileContent.Length,
                    CreatedAt = DateTime.UtcNow
                };
                _db.IncomingInvoiceAttachments.Add(attachment);
                await _db.SaveChangesAsync(ct);
            }

            _logger.LogInformation("Handmatige upload: IncomingInvoice {Id} aangemaakt door {User}.", entity.Id, request.UploadedBy);

            // Elke ontvangen factuur: inhoudingsplicht van de leverancier controleren (een nog geldige controle wordt hergebruikt). Mislukt dit, dan blijft de factuur gewoon bewaard.
            if (_retainment.IsConfigured && !string.IsNullOrWhiteSpace(entity.SupplierVatNumber))
            {
                try
                {
                    await _retainment.EnsureCheckedAsync(new RetainmentCheckInput { SupplierName = entity.SupplierName, Identifier = entity.SupplierVatNumber }, entity.Id, request.UploadedBy, ct);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Controle inhoudingsplicht voor handmatige factuur {Id} mislukt.", entity.Id);
                }
            }

            return await GetByIdAsync(entity.Id, ct);
        }

        public async Task<IncomingInvoiceDetailVm> UploadUblAsync(UploadUblRequest request, CancellationToken ct = default)
        {
            UblFactuur ubl;
            try { ubl = UblInvoiceParser.Parse(request.XmlContent); }
            catch (Exception ex) when (ex is System.Xml.XmlException or FormatException or ArgumentException)
            {
                throw new InvoiceUploadException($"Dit bestand is geen leesbare UBL-factuur: {ex.Message}");
            }

            var type = ubl.IsCreditnota ? "CreditNote" : "Invoice";

            // Hetzelfde document twee keer inlezen mag niet: leverancier + nummer + type, binnen hetzelfde facturatiebedrijf.
            if (!string.IsNullOrWhiteSpace(ubl.Nummer) && !string.IsNullOrWhiteSpace(ubl.LeverancierBtw))
            {
                var bestaand = await _db.IncommingInvoices
                    .Where(i => i.IssuerCompanyId == request.IssuerCompanyId
                             && i.SupplierVatNumber == ubl.LeverancierBtw
                             && i.ExternalId == ubl.Nummer
                             && i.DocumentType == type)
                    .Select(i => (int?)i.Id).FirstOrDefaultAsync(ct);
                if (bestaand != null)
                    throw new InvoiceUploadException($"Dit document is al ingelezen (factuur {ubl.Nummer} van {ubl.LeverancierNaam}).", bestaand);
            }

            var notities = new List<string>();
            var issuerBtw = await _db.IssuerCompany.Where(c => c.Id == request.IssuerCompanyId).Select(c => c.VatNumber).FirstOrDefaultAsync(ct);
            if (ubl.KlantBtw != null && UblInvoiceParser.NormaliseerBtw(issuerBtw) is { } eigen && eigen != ubl.KlantBtw)
                notities.Add($"Let op: de factuur is gericht aan {ubl.KlantNaam} ({ubl.KlantBtw}), niet aan het gekozen facturatiebedrijf.");
            if (ubl.Verlegging) notities.Add("Verlegging van heffing: de leverancier rekent geen btw aan.");
            if (!string.IsNullOrWhiteSpace(ubl.VerwijstNaarFactuur)) notities.Add($"Verwijst naar factuur {ubl.VerwijstNaarFactuur}.");
            notities.AddRange(ubl.Waarschuwingen);

            var nu = DateTime.UtcNow;
            var entity = new IncommingInvoices
            {
                IssuerCompanyId = request.IssuerCompanyId,
                SupplierName = ubl.LeverancierNaam,
                SupplierVatNumber = ubl.LeverancierBtw,
                CompanyId = await SupplierCompanyLookup.FindCompanyIdAsync(_db, ubl.LeverancierBtw, ct),
                DocumentType = type,
                Date = ubl.Factuurdatum ?? DateOnly.FromDateTime(DateTime.Today),
                DueDate = ubl.Vervaldatum,
                ExternalId = ubl.Nummer,
                Price = ubl.Totaal,
                NetAmount = ubl.Netto,
                VatAmount = ubl.Btw,
                CurrencyCode = ubl.Valuta,
                PaymentReference = ubl.BetalingsMededeling,
                SupplierIban = ubl.LeverancierIban,
                SupplierReference = ubl.BestelReferentie,
                Source = "PeppolUbl",
                StatusId = IncomingInvoiceStatus.New,
                CostContextType = BOCore.CostContextType.Unknown,
                Notes = notities.Count > 0 ? string.Join("\n", notities) : null,
                CreatedAt = nu,
                UpdatedAt = nu
            };
            // De factuurregels uit het xml, zodat de verrijking en de weergave echte omschrijvingen hebben.
            foreach (var regel in ubl.Regels.Where(r => !string.IsNullOrWhiteSpace(r.Omschrijving)))
                entity.IncommingInvoiceDetail.Add(new IncommingInvoiceDetail { Description = regel.Omschrijving, Price = regel.Netto, Type = 0m });
            _db.IncommingInvoices.Add(entity);

            // Het originele xml blijft bewaard (de verrijking leest de regels eruit), de PDF komt er apart bij voor de weergave en voor Octopus.
            var basisNaam = System.IO.Path.GetFileNameWithoutExtension(request.FileName ?? "factuur");
            _db.IncomingInvoiceAttachments.Add(new IncomingInvoiceAttachments
            {
                IncomingInvoice = entity,
                FileName = string.IsNullOrWhiteSpace(request.FileName) ? basisNaam + ".xml" : request.FileName,
                ContentType = "application/xml",
                AttachmentType = "UBL",
                Content = request.XmlContent,
                FileSizeBytes = request.XmlContent.Length,
                CreatedAt = nu
            });
            var heeftLossePdf = request.PdfContent is { Length: > 0 };
            if (heeftLossePdf)
            {
                _db.IncomingInvoiceAttachments.Add(new IncomingInvoiceAttachments
                {
                    IncomingInvoice = entity,
                    FileName = string.IsNullOrWhiteSpace(request.PdfFileName) ? basisNaam + ".pdf" : request.PdfFileName,
                    ContentType = "application/pdf",
                    AttachmentType = "PDF",
                    Content = request.PdfContent,
                    FileSizeBytes = request.PdfContent.Length,
                    CreatedAt = nu
                });
            }
            foreach (var b in ubl.Bijlagen)
            {
                var isPdf = b == ubl.Pdf;
                if (isPdf && heeftLossePdf) continue;   // de losse PDF vervangt de ingebedde
                _db.IncomingInvoiceAttachments.Add(new IncomingInvoiceAttachments
                {
                    IncomingInvoice = entity,
                    FileName = b.FileName,
                    ContentType = b.ContentType,
                    AttachmentType = isPdf ? "PDF" : "Other",
                    Content = b.Content,
                    FileSizeBytes = b.Content.Length,
                    CreatedAt = nu
                });
            }
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("UBL-upload: IncomingInvoice {Id} aangemaakt door {User}.", entity.Id, request.UploadedBy);

            if (_retainment is { IsConfigured: true } && !string.IsNullOrWhiteSpace(entity.SupplierVatNumber))
            {
                try
                {
                    await _retainment.EnsureCheckedAsync(new RetainmentCheckInput { SupplierName = entity.SupplierName, Identifier = entity.SupplierVatNumber }, entity.Id, request.UploadedBy, ct);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Controle inhoudingsplicht voor UBL-factuur {Id} mislukt.", entity.Id);
                }
            }

            return await GetByIdAsync(entity.Id, ct);
        }

        public async Task DeleteUblAsync(int incomingInvoiceId, CancellationToken ct = default)
        {
            var inv = await _db.IncommingInvoices.FirstOrDefaultAsync(i => i.Id == incomingInvoiceId, ct)
                ?? throw new InvoiceUploadException("Dit document bestaat niet meer.");
            if (inv.Source != "PeppolUbl")
                throw new InvoiceUploadException("Enkel ingelezen Peppol-facturen kunnen hier verwijderd worden.");
            if (await _db.IncommingInvoiceInhouding.AnyAsync(h => h.IncommingInvoiceId == incomingInvoiceId, ct))
                throw new InvoiceUploadException("Er is een inhouding op dit document geregistreerd. Verwijder die eerst.");

            _db.IncomingInvoiceAttachments.RemoveRange(_db.IncomingInvoiceAttachments.Where(a => a.IncomingInvoiceId == incomingInvoiceId));
            _db.IncomingInvoiceEnrichment.RemoveRange(_db.IncomingInvoiceEnrichment.Where(e => e.IncomingInvoiceId == incomingInvoiceId));
            _db.IncomingInvoiceWarning.RemoveRange(_db.IncomingInvoiceWarning.Where(w => w.IncomingInvoiceId == incomingInvoiceId));
            _db.IncommingInvoiceDetail.RemoveRange(_db.IncommingInvoiceDetail.Where(d => d.IncommingInvoiceId == incomingInvoiceId));
            // De controle van de inhoudingsplicht blijft als bewijs bestaan, maar hangt niet meer aan dit document.
            foreach (var c in await _db.SupplierRetainmentCheck.Where(c => c.IncomingInvoiceId == incomingInvoiceId).ToListAsync(ct))
                c.IncomingInvoiceId = null;
            _db.IncommingInvoices.Remove(inv);
            try { await _db.SaveChangesAsync(ct); }
            catch (DbUpdateException ex)
            {
                _logger.LogWarning(ex, "Verwijderen van UBL-factuur {Id} mislukt.", incomingInvoiceId);
                throw new InvoiceUploadException("Het document kon niet verwijderd worden omdat er nog iets aan gekoppeld is.");
            }
            _logger.LogInformation("UBL-factuur {Id} verwijderd.", incomingInvoiceId);
        }

        private async Task EnrichWithContractDataAsync(List<IncomingInvoiceListItemVm> items, CancellationToken ct)
        {
            var contractIds = items
                .Where(x => x.ContractId.HasValue)
                .Select(x => x.ContractId.Value)
                .Distinct()
                .ToList();

            if (!contractIds.Any()) return;

            var contractTotals = await _db.ContractActivity
                .Where(ca => contractIds.Contains(ca.ContractId))
                .GroupBy(ca => ca.ContractId)
                .Select(g => new { ContractId = g.Key, Total = g.Sum(ca => (decimal?)ca.Price) ?? 0m })
                .ToDictionaryAsync(x => x.ContractId, x => x.Total, ct);

            // Bijbestellingen per contract (via lot) — tellen mee in het gecontracteerde totaal.
            var contractExtraTotals = await _db.ContractAdditionalOrder
                .Where(o => contractIds.Contains(o.ContractActivity.ContractId))
                .GroupBy(o => o.ContractActivity.ContractId)
                .Select(g => new { ContractId = g.Key, Total = g.Sum(o => (decimal?)o.Price) ?? 0m })
                .ToDictionaryAsync(x => x.ContractId, x => x.Total, ct);

            var contractNames = await _db.Contract
                .Where(c => contractIds.Contains(c.Id))
                .Select(c => new { c.Id, c.ContractName })
                .ToDictionaryAsync(x => x.Id, x => x.ContractName, ct);

            var contractInvoicedAll = await _db.IncommingInvoices
                .Where(x => x.ContractId != null
                         && contractIds.Contains(x.ContractId.Value)
                         && x.IssuerCompanyId != null)
                .GroupBy(x => x.ContractId.Value)
                .Select(g => new { ContractId = g.Key, Total = g.Sum(x => (decimal?)x.Price) ?? 0m })
                .ToDictionaryAsync(x => x.ContractId, x => x.Total, ct);

            foreach (var item in items)
            {
                if (!item.ContractId.HasValue) continue;
                var cid = item.ContractId.Value;
                item.ContractName = contractNames.TryGetValue(cid, out var name) ? name : null;
                var hasBase = contractTotals.TryGetValue(cid, out var total);
                var hasExtra = contractExtraTotals.TryGetValue(cid, out var extra);
                item.ContractTotalAmount = (hasBase || hasExtra) ? total + extra : (decimal?)null;
                if (contractInvoicedAll.TryGetValue(cid, out var invoicedAll))
                    item.ContractInvoicedBefore = invoicedAll - item.TotalAmountInclVat;
            }
        }

        private static IReadOnlyList<string> BuildWarningChips(long reasonFlags, DateOnly? dueDate, bool hasWarnings)
        {
            var chips = new List<string>();
            var flags = (BOCore.InvoiceReasonFlags)reasonFlags;

            if ((flags & BOCore.InvoiceReasonFlags.DuplicateSuspected) != 0)
                chips.Add("Mogelijk duplicaat");
            if ((flags & BOCore.InvoiceReasonFlags.BtwnumberMismatch) != 0)
                chips.Add("BTW afwijking");
            if ((flags & BOCore.InvoiceReasonFlags.AmountMismatch) != 0)
                chips.Add("Bedrag afwijkt");
            if ((flags & BOCore.InvoiceReasonFlags.MissingInvoiceNumber) != 0)
                chips.Add("Geen factuurnr.");
            if ((flags & BOCore.InvoiceReasonFlags.ContractInactive) != 0)
                chips.Add("Contract inactief");
            if ((flags & BOCore.InvoiceReasonFlags.InvoiceDateOutsideProjectPeriod) != 0)
                chips.Add("Datum buiten project");
            if ((flags & BOCore.InvoiceReasonFlags.ProjectUncertain) != 0)
                chips.Add("Project onzeker");

            if (dueDate.HasValue)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var daysLeft = dueDate.Value.DayNumber - today.DayNumber;
                if (daysLeft < 0)
                    chips.Add("Vervallen");
                else if (daysLeft <= 7)
                    chips.Add($"Vervalt over {daysLeft}d");
            }

            return chips;
        }

        private static InvoiceEnrichmentVm MapEnrichmentToVm(
            IncomingInvoiceEnrichment e,
            List<InvoiceWarningVm> warnings,
            List<(string Description, decimal? Price)> ublLines = null)
        {
            List<ProjectMatchResult> altProjects = null;
            if (!string.IsNullOrWhiteSpace(e.AltProjectCandidatesJson))
            {
                try { altProjects = System.Text.Json.JsonSerializer.Deserialize<List<ProjectMatchResult>>(e.AltProjectCandidatesJson); }
                catch { /* ignore */ }
            }

            List<ContractMatchResult> altContracts = null;
            if (!string.IsNullOrWhiteSpace(e.AltContractCandidatesJson))
            {
                try { altContracts = System.Text.Json.JsonSerializer.Deserialize<List<ContractMatchResult>>(e.AltContractCandidatesJson); }
                catch { /* ignore */ }
            }

            // Lees HasWeakUblLines en ProposedPdfLines uit opgeslagen ExtractionResultJson
            bool hasWeakUblLines = false;
            List<ProposedInvoiceLine> proposedPdfLines = null;
            if (!string.IsNullOrWhiteSpace(e.ExtractionResultJson))
            {
                try
                {
                    using var doc = System.Text.Json.JsonDocument.Parse(e.ExtractionResultJson);
                    if (doc.RootElement.TryGetProperty("HasWeakUblLines", out var wkProp))
                        hasWeakUblLines = wkProp.GetBoolean();
                    if (doc.RootElement.TryGetProperty("ProposedPdfLines", out var linesProp)
                        && linesProp.ValueKind == System.Text.Json.JsonValueKind.Array)
                        proposedPdfLines = System.Text.Json.JsonSerializer
                            .Deserialize<List<ProposedInvoiceLine>>(linesProp.GetRawText());
                }
                catch { /* defensive */ }
            }

            // Bouw DisplayLines: UBL als bruikbaar, anders PDF-voorstel
            var (displayLines, displayFromPdf) = BuildDisplayLines(
                ublLines ?? new List<(string, decimal?)>(),
                hasWeakUblLines,
                proposedPdfLines);

            return new InvoiceEnrichmentVm
            {
                IncomingInvoiceId = e.IncomingInvoiceId,
                EnrichedAt = e.EnrichedAt,
                DocumentClassification = e.DocumentClassification,
                SupplierMatch = new SupplierMatchInfo
                {
                    Iban = e.SupplierIban,
                    Confidence = e.SupplierMatchConfidence,
                    MatchReason = e.SupplierMatchReason
                },
                SuggestedProject = e.SuggestedProjectId.HasValue ? new ProjectMatchResult
                {
                    ProjectId = e.SuggestedProjectId.Value,
                    ProjectName = e.SuggestedProjectName,
                    Score = e.SuggestedProjectScore,
                    ConfidenceLevel = e.SuggestedProjectConfidence,
                    MatchReason = e.SuggestedProjectMatchReason,
                    MatchedFields = e.SuggestedProjectMatchedFields
                } : null,
                AlternativeProjects = altProjects ?? new List<ProjectMatchResult>(),
                SuggestedContract = e.SuggestedContractId.HasValue ? new ContractMatchResult
                {
                    ContractId = e.SuggestedContractId.Value,
                    ContractName = e.SuggestedContractName,
                    Score = e.SuggestedContractScore,
                    ConfidenceLevel = e.SuggestedContractConfidence
                } : null,
                AlternativeContracts = altContracts ?? new List<ContractMatchResult>(),
                AccountingSuggestion = !string.IsNullOrWhiteSpace(e.SuggestedAccountingCode) ? new AccountingSuggestion
                {
                    AccountingCode = e.SuggestedAccountingCode,
                    Description = e.SuggestedAccountingDescription,
                    Source = e.SuggestedAccountingSource,
                    IsGeneralCost = e.IsGeneralCostSuggested,
                    Confidence = "Medium"
                } : null,
                ReasonFlags = e.ReasonFlags,
                IsDuplicateSuspected = e.IsDuplicateSuspected,
                DuplicateSuspectInvoiceId = e.DuplicateSuspectInvoiceId,
                Warnings = warnings,
                UserReviewedAt = e.UserReviewedAt,
                UserReviewedBy = e.UserReviewedBy,
                UserConfirmedProjectId = e.UserConfirmedProjectId,
                UserConfirmedContractId = e.UserConfirmedContractId,
                UserConfirmedAccountingCode = e.UserConfirmedAccountingCode,
                UserNotes = e.UserNotes,
                HasWeakUblLines     = hasWeakUblLines,
                ProposedPdfLines    = proposedPdfLines ?? new List<ProposedInvoiceLine>(),
                DisplayLines        = displayLines,
                DisplayLinesFromPdf = displayFromPdf
            };
        }

        private static (IReadOnlyList<DisplayInvoiceLine> lines, bool fromPdf) BuildDisplayLines(
            List<(string Description, decimal? Price)> ublLines,
            bool hasWeakUbl,
            List<ProposedInvoiceLine> proposedPdf)
        {
            if (!hasWeakUbl && ublLines.Any())
            {
                var display = ublLines
                    .Select(l => new DisplayInvoiceLine
                    {
                        Description = l.Description,
                        LineTotal   = l.Price,
                        Source      = "UBL"
                    })
                    .ToList();
                return (display, false);
            }

            if (proposedPdf != null && proposedPdf.Any())
            {
                var display = proposedPdf
                    .Select(l => new DisplayInvoiceLine
                    {
                        Description = l.Description,
                        Quantity    = l.Quantity,
                        Unit        = l.Unit,
                        UnitPrice   = l.UnitPrice,
                        VatRate     = l.VatRate,
                        LineTotal   = l.LineTotal,
                        Source      = "PDF"
                    })
                    .ToList();
                return (display, true);
            }

            return (Array.Empty<DisplayInvoiceLine>(), false);
        }

        private static IncomingInvoiceDetailVm MapToDetail(IncommingInvoices entity) => new()
        {
            Id = entity.Id,
            IssuerCompanyId = entity.IssuerCompanyId ?? 0,
            IssuerCompanyName = entity.IssuerCompany?.Name ?? string.Empty,
            SupplierName = entity.SupplierName,
            SupplierVatNumber = entity.SupplierVatNumber,
            SupplierCompanyInfoId = entity.CompanyId,
            OctopusSupplierRelationKey = entity.OctopusSupplierRelationKey,
            InvoiceNumber = entity.ExternalId,
            InvoiceDate = entity.Date,
            DueDate = entity.DueDate,
            TotalAmountInclVat = entity.Price,
            VatAmount = entity.VatAmount,
            NetAmount = entity.NetAmount,
            CurrencyCode = entity.CurrencyCode,
            StatusId = entity.StatusId,
            StatusLabel = IncomingInvoiceStatus.Label(entity.StatusId),
            StatusBadgeClass = IncomingInvoiceStatus.BadgeClass(entity.StatusId),
            DocumentType = entity.DocumentType,
            Source = entity.Source,
            ProjectId = entity.ProjectId,
            ProjectName = entity.Project?.ProjectName,
            ContractId = entity.ContractId,
            Notes = entity.Notes,
            PaymentReference = entity.PaymentReference,
            SupplierIban = entity.SupplierIban,
            SupplierReference = entity.SupplierReference,
            OctopusExternalId = entity.OctopusExternalId,
            SyncedAt = entity.SyncedAt,
            SyncError = entity.SyncError,
            OctopusBookyearId = entity.OctopusBookyearId,
            OctopusJournalKey = entity.OctopusJournalKey,
            OctopusDocumentSequenceNr = entity.OctopusDocumentSequenceNr,
            OctopusBookedAt = entity.OctopusBookedAt,
            OctopusBookedBy = entity.OctopusBookedBy,
            OctopusBookingStatus = entity.OctopusBookingStatus,
            CostContextType = entity.CostContextType ?? BOCore.CostContextType.Unknown,
            AssignedToUserId = entity.AssignedToUserId,
            AssignedToName = entity.AssignedToName,
            CreatedAt = entity.CreatedAt ?? DateTime.UtcNow,
            UpdatedAt = entity.UpdatedAt ?? DateTime.UtcNow,
            Attachments = entity.IncomingInvoiceAttachments.Select(a => new IncomingInvoiceAttachmentVm
            {
                Id = a.Id,
                FileName = a.FileName,
                ContentType = a.ContentType,
                AttachmentType = a.AttachmentType,
                FileSizeBytes = a.FileSizeBytes,
                CreatedAt = a.CreatedAt
            }).ToList(),
            Lines = entity.IncommingInvoiceDetail
                .OrderBy(l => l.Id)
                .Select(l => new IncomingInvoiceLineVm
                {
                    Id = l.Id,
                    Description = l.Description,
                    Price = l.Price
                }).ToList()
        };
    }
}
