using BOCore;
using CPMCore.Attributes;
using CPMCore.Models;
using CPMCore.Models.Home;
using CPMCore.Models.Instellingen;
using CPMCore.Models.Invoicing;
using CPMCore.Models.Projecten;
using FacadeCore;
using CPMCore.Services.Octopus;
using DALCore.Models;
using FacadeCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Build.Definition;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using ServiceCore.Invoicing.Pdf.Templates;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using SystemTextJsonSerializer = System.Text.Json.JsonSerializer;

namespace CPMCore.Controllers;

/// <summary>Facturatie-instellingen: facturerende bedrijven, factuurlay-outs, Octopus-koppeling, bankrekeningen, reeksen en nummering. Opgesplitst uit InstellingenController.cs (okt. 2026, structureren) - views in Views/Instellingen/Facturatie/. Zelfde partial class: alle private velden/services van InstellingenController.cs blijven gewoon bruikbaar.</summary>
public partial class InstellingenController
{
    //MIJN BEDRIJVEN
    // GET /Admin/IssuerCompanies
    [HttpGet("IssuerCompanies")]
    [CPMCore.Filters.PermissionRead(PermissionCodes.SettingsBillingCompanies)]
    public async Task<IActionResult> IssuerCompanies()
    {
        SetPageHeader("bx bx-cog", "Mijn bedrijven");

        var list = await _issuers.GetAllAsync();
        var vms = list.Select(x => new IssuerCompanyVM
        {
            Id = x.Id,
            Name = x.Name,
            LegalName = x.LegalName,
            VatNumber = x.VatNumber,
            EnterpriseNumber = x.EnterpriseNumber,
            AddressLine1 = x.AddressLine1,
            AddressLine2 = x.AddressLine2,
            PostalCode = x.PostalCode,
            City = x.City,
            CountryCode = x.CountryCode,
            Email = x.Email,
            Phone = x.Phone,
            Phone2 = x.Phone2,
            Website = x.Website,
            LogoPath = x.LogoPath,
            TemplateKey = x.TemplateKey,
            TemplateJson = x.TemplateJson,
            BrandPrimaryColor = x.BrandPrimaryColor,
            BrandSecondaryColor = x.BrandSecondaryColor,
            FontFamily = x.FontFamily,
            LogoBytes = x.LogoBytes,
            DefaultPaymentTermId = x.DefaultPaymentTermId,
            DefaultVatTypeId = x.DefaultVatTypeId,
            AkteGrondVatTypeId = x.AkteGrondVatTypeId,
            AkteGrondPaymentTermId = x.AkteGrondPaymentTermId,
            AkteKostenVatTypeId = x.AkteKostenVatTypeId,
            AkteKostenPaymentTermId = x.AkteKostenPaymentTermId,
            AkteWerkenPaymentTermId = x.AkteWerkenPaymentTermId,
            IsActive = x.IsActive,
            EInvoiceEnabled = x.EInvoiceEnabled,
            PeppolParticipantId = x.PeppolParticipantId,
            UblAttachPdf = x.UblAttachPdf,
            VatReturnFrequency = x.VatReturnFrequency,
            EmailSubjectTemplate = x.EmailSubjectTemplate,
            EmailBodyTemplate = x.EmailBodyTemplate,
            EmailPaidBodyTemplate = x.EmailPaidBodyTemplate,
            InvoiceFooterHtml = x.InvoiceFooterHtml,
            DefaultLanguage = x.DefaultLanguage,
            DefaultCurrency = x.DefaultCurrency,
            InvoiceNumberPattern = x.InvoiceNumberPattern,
            EpcQrEnabled = x.EpcQrEnabled,
            EpcBeneficiaryName = x.EpcBeneficiaryName,
            EpcIban = x.EpcIban,
            EpcBic = x.EpcBic,
            EpcRemittanceType = x.EpcRemittanceType,
            EpcRemittanceTemplate = x.EpcRemittanceTemplate,
            FooterLegalText = x.FooterLegalText,
            PeppolEnabled = x.PeppolEnabled,

        }).ToList();

        //BREADCRUMBS
        var Index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
        var instellingenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Instellingen", "Instellingen")
        {
            Parent = Index,
        };
        var InstellingenIssuer = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("IssuerCompanies", "Instellingen", "Mijn Bedrijven")
        {
            Parent = instellingenIndex,
        };

        ViewData["BreadcrumbNode"] = InstellingenIssuer;

        // gl-v2 (design-handoff punt 24b): "koppeling en standaarden per bedrijf in één oogopslag" —
        // standaardrekening en Octopus-status staan niet op de bestaande IssuerCompanyVM (de legacy
        // lijst toont ze niet), dus die twee kolommen worden hier apart opgebouwd per bedrijf; het
        // aantal eigen facturatiebedrijven is klein genoeg (het zijn "onze eigen" vennootschappen,
        // geen leverancierslijst) dat een los rekening-opzoekje per rij geen probleem is.
        if (ViewData["UseGlV2Layout"] as bool? == true)
        {
            static string LogoDataUri(byte[] bytes, string? fileName)
            {
                var ext = System.IO.Path.GetExtension(fileName ?? "").ToLowerInvariant();
                var mime = ext switch { ".svg" => "image/svg+xml", ".jpg" or ".jpeg" => "image/jpeg", ".gif" => "image/gif", ".webp" => "image/webp", _ => "image/png" };
                return $"data:{mime};base64,{Convert.ToBase64String(bytes)}";
            }
            // GetAllAsync laat de logo-bytes bewust weg (ook gebruikt voor keuzelijsten): de lijst haalt ze apart op, enkel voor wie er een heeft.
            using var logoScope = HttpContext.RequestServices.CreateScope();
            var logoDb = logoScope.ServiceProvider.GetRequiredService<DALCore.Models.cpmRunningContext>();
            var logos = logoDb.IssuerCompany.AsNoTracking().Where(c => c.LogoBytes != null).Select(c => new { c.Id, c.LogoBytes }).ToList()
                .ToDictionary(c => c.Id, c => c.LogoBytes!);
            var rows = new List<IssuerCompanyListItemV2Vm>();
            foreach (var x in list)
            {
                var bankAccounts = await _bank.ListByIssuerAsync(x.Id, ct: default);
                var defaultBank = bankAccounts.FirstOrDefault(b => b.IsDefault) ?? bankAccounts.FirstOrDefault();

                string octLabel; string octTone;
                if (string.IsNullOrWhiteSpace(x.OctopusDossierNumber))
                {
                    octLabel = "Niet gekoppeld"; octTone = "is-muted";
                }
                else if (!x.OctopusAuthenticateTokenValidUntil.HasValue || x.OctopusAuthenticateTokenValidUntil.Value < DateTime.Now)
                {
                    octLabel = "Token verlopen"; octTone = "is-warning";
                }
                else
                {
                    octLabel = "Gekoppeld"; octTone = "is-success";
                }

                rows.Add(new IssuerCompanyListItemV2Vm
                {
                    Id = x.Id,
                    Name = x.Name,
                    Sub = !string.IsNullOrWhiteSpace(x.LegalName) && x.LegalName != x.Name ? x.LegalName : null,
                    VatNumber = x.VatNumber,
                    Iban = defaultBank?.Iban ?? "—",
                    TemplateLabel = string.IsNullOrWhiteSpace(x.TemplateKey) ? "—" : x.TemplateKey,
                    OctopusLabel = octLabel,
                    OctopusTone = octTone,
                    IsActive = x.IsActive,
                    IsExternalCoordinationDefault = x.IsExternalCoordinationDefault,
                    EditUrl = Url.Action("IssuerCompaniesEdit", "Instellingen", new { id = x.Id }) ?? "#",
                    LogoDataUri = logos.TryGetValue(x.Id, out var lb) && lb.Length > 0 ? LogoDataUri(lb, x.LogoPath) : null
                });
            }
ViewData["HelpScreenId"] = "instellingen-bedrijven";
            return View("IssuerCompaniesV2", rows);
        }

        return View(vms);
    }

    // GET /Admin/IssuerCompanies/Create
    [HttpGet("IssuerCompanies/Create")]
    public async Task<IActionResult> IssuerCompaniesCreate()
    {
        var referrer = Request.Headers["Referer"].ToString();
        // Use the referrer URL as needed
        TempData["Referrer"] = referrer;
        ViewBag.PaymentTerms = await _issuers.GetPaymentTermOptionsAsync();
        ViewBag.CompanyLegalForms = await _issuers.ListLegalFormsAsync();
        var templates = await GetInvoiceTemplateOptionsAsync();


        //BREADCRUMBS
        var Index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
        var instellingenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Instellingen", "Instellingen")
        {
            Parent = Index,
        };
        var InstellingenIssuer = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("IssuerCompanies", "Instellingen", "Mijn Bedrijven")
        {
            Parent = instellingenIndex,
        };
        var InstellingenNewIssuer = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("IssuerCompaniesCreate", "Instellingen", "Nieuw")
        {
            Parent = InstellingenIssuer,
        };

        ViewData["BreadcrumbNode"] = InstellingenNewIssuer;

        var vm = new IssuerCompanyVM
        {
            InvoiceTemplates = templates
        };
        ApplyInvoiceTemplateDefaults(vm, templates);

        await PopulateInvoiceLayoutViewDataAsync();
        SetPageHeader("bx bx-cog", "Nieuw bedrijf");
        if (ViewData["UseGlV2Layout"] as bool? == true)
        {
            await PrepareIssuerCreateV2Async(vm);
            ViewData["BreadcrumbNode"] = InstellingenIssuer;
ViewData["HelpScreenId"] = "instellingen-bedrijven-bewerken";
            return View("IssuerCompaniesEditV2", vm);
        }
        return View(vm);
    }

    // gl-v2 "Nieuw bedrijf" hergebruikt IssuerCompaniesEditV2 met Id = 0: de partials tonen dan zelf wat pas na het aanmaken kan
    // (bankrekeningen, nummerreeksen, Octopus-acties). Hier enkel de lijsten die de view anders uit de bestaande rij haalt.
    private async Task PrepareIssuerCreateV2Async(IssuerCompanyVM vm)
    {
        ViewBag.PaymentTerms = await _issuers.GetPaymentTermOptionsAsync();
        ViewBag.CompanyLegalForms = await _issuers.ListLegalFormsAsync();
        ViewBag.InvoiceFieldOptions = GetInvoiceFieldOptions();
        vm.PaymentTerms ??= new List<PaymentTermVM>();
        vm.CustomFieldMappings ??= new List<OctopusCustomFieldMappingVM>();
        vm.UserRates ??= new List<IssuerUserRateVM>();
        using var scope = HttpContext.RequestServices.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DALCore.Models.cpmRunningContext>();
        var externeIds = CPMCore.Services.ExterneGebruikers.Ids(db);
        vm.AvailableUsers = db.Users.AsNoTracking().Where(u => u.IsActive && !externeIds.Contains(u.Id))
            .OrderBy(u => u.Familienaam).ThenBy(u => u.Voornaam)
            .Select(u => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = u.UserId, Text = (u.Voornaam + " " + u.Familienaam).Trim() })
            .ToList();
    }

    // POST /Admin/IssuerCompanies/Create
    [HttpPost("IssuerCompanies/Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssuerCompaniesCreate(IssuerCompanyVM vm)
    {
        if (string.Equals(vm.TemplateKey, "layoutB", StringComparison.OrdinalIgnoreCase)) ValidateTemplateJson(vm.TemplateJson); // de JSON telt enkel nog voor layoutB
        if (!ModelState.IsValid)
        {
            ViewBag.PaymentTerms = await _issuers.GetPaymentTermOptionsAsync();
            ViewBag.CompanyLegalForms = await _issuers.ListLegalFormsAsync();
            var templates = await GetInvoiceTemplateOptionsAsync();
            vm.InvoiceTemplates = templates;
            ApplyInvoiceTemplateDefaults(vm, templates);
            await PopulateInvoiceLayoutViewDataAsync();
            SetPageHeader("bx bx-cog", "Nieuw bedrijf");
            if (ViewData["UseGlV2Layout"] as bool? == true)
            {
                await PrepareIssuerCreateV2Async(vm);
                ViewData["BreadcrumbNode"] = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("IssuerCompanies", "Instellingen", "Mijn Bedrijven")
                {
                    Parent = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Instellingen", "Instellingen") { Parent = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard") }
                };
ViewData["HelpScreenId"] = "instellingen-bedrijven-bewerken";
                return View("IssuerCompaniesEditV2", vm);
            }
            return View(vm);
        }
        if (vm.LogoUpload != null && vm.LogoUpload.Length > 0)
        {
            using var ms = new MemoryStream();
            await vm.LogoUpload.CopyToAsync(ms);
            vm.LogoBytes = ms.ToArray();
            vm.LogoPath = vm.LogoUpload.FileName;
        }

        var bo = new IssuerCompanyBO
        {
            Name = vm.Name,
            LegalName = vm.LegalName,
            VatNumber = vm.VatNumber,
            EnterpriseNumber = vm.EnterpriseNumber,
            AddressLine1 = vm.AddressLine1,
            AddressLine2 = vm.AddressLine2,
            PostalCode = vm.PostalCode,
            City = vm.City,
            CountryCode = vm.CountryCode,
            Email = vm.Email,
            Phone = vm.Phone,
            Phone2 = vm.Phone2,
            LogoPath = vm.LogoPath,
            Website = vm.Website,
            TemplateKey = vm.TemplateKey,
            TemplateJson = vm.TemplateJson,
            BrandPrimaryColor = vm.BrandPrimaryColor,
            BrandSecondaryColor = vm.BrandSecondaryColor,
            FontFamily = vm.FontFamily,
            LogoBytes = vm.LogoBytes,
            DefaultPaymentTermId = vm.DefaultPaymentTermId,
            DefaultVatTypeId = vm.DefaultVatTypeId,
            AkteGrondVatTypeId = vm.AkteGrondVatTypeId,
            AkteGrondPaymentTermId = vm.AkteGrondPaymentTermId,
            AkteKostenVatTypeId = vm.AkteKostenVatTypeId,
            AkteKostenPaymentTermId = vm.AkteKostenPaymentTermId,
            AkteWerkenPaymentTermId = vm.AkteWerkenPaymentTermId,
            IsActive = vm.IsActive,
            IsExternalCoordinationDefault = vm.IsExternalCoordinationDefault,
            EInvoiceEnabled = vm.EInvoiceEnabled,
            PeppolParticipantId = vm.PeppolParticipantId,
            UblAttachPdf = vm.UblAttachPdf,
            VatReturnFrequency = vm.VatReturnFrequency,
            EmailSubjectTemplate = vm.EmailSubjectTemplate,
            EmailBodyTemplate = vm.EmailBodyTemplate,
            EmailPaidBodyTemplate = vm.EmailPaidBodyTemplate,
            InvoiceSendEmail = vm.InvoiceSendEmail,
            InvoiceFooterHtml = vm.InvoiceFooterHtml,
            DefaultLanguage = vm.DefaultLanguage,
            DefaultCurrency = vm.DefaultCurrency,
            InvoiceNumberPattern = vm.InvoiceNumberPattern,
            FooterLegalText = vm.FooterLegalText,
            PeppolEnabled = vm.PeppolEnabled,
            EpcQrEnabled = vm.EpcQrEnabled,
            EpcBeneficiaryName = vm.EpcBeneficiaryName,
            EpcIban = vm.EpcIban,
            EpcBic = vm.EpcBic,
            EpcRemittanceType = vm.EpcRemittanceType,
            EpcRemittanceTemplate = vm.EpcRemittanceTemplate,
            CompanyLegalFormId = vm.CompanyLegalFormId,
            OctopusUsername = vm.OctopusUsername,
            OctopusPassword = vm.OctopusPassword,
            OctopusAuthenticateToken = vm.OctopusAuthenticateToken,
            OctopusAuthenticateTokenValidUntil = vm.OctopusAuthenticateTokenValidUntil,
            OctopusDossierToken = vm.OctopusDossierToken,
            OctopusDossierTokenValidUntil = vm.OctopusDossierTokenValidUntil,
            OctopusDossierNumber = vm.OctopusDossierNumber,
            OctopusCustomFieldsJson = vm.OctopusCustomFieldsJson,
            OctopusCustomFieldMappingsJson = BuildCustomFieldMappingJson(vm.CustomFieldMappings),
            OctopusDownloadLinkCustomFieldKeyId = vm.OctopusDownloadLinkCustomFieldKeyId,
            OctopusPurchaseJournalKeyPrefix = vm.OctopusPurchaseJournalKeyPrefix,
        };
        var newId = await _issuers.CreateAsync(bo);

        // Wat de V2-pagina client-side meegeeft (betaaltermijnen, uurtarieven, km-tarief) kan pas nu, met het nieuwe Id.
        var newTerms = (vm.PaymentTerms ?? new List<PaymentTermVM>()).Where(t => !t.IsDeleted && !string.IsNullOrWhiteSpace(t.Name)).ToList();
        if (newTerms.Count > 0)
            await _issuers.SyncPaymentTermsAsync(newId, newTerms.Select(t => new PaymentTermBO
            {
                Id = 0,
                Name = t.Name ?? string.Empty,
                Days = t.Days,
                Description = t.Description,
                TermType = t.TermType,
                DisplayMode = t.DisplayMode,
                DisplayText = t.DisplayText,
                IssuerCompanyId = newId
            }));
        if (vm.UserRates?.Count > 0)
            await _issuers.SyncUserRatesAsync(newId, vm.UserRates.Select(r => new IssuerCompanyUserRateBO { IssuerCompanyId = newId, UserId = r.UserId, HourlyRate = r.HourlyRate }));
        if (vm.RatePerKm.HasValue)
            await _issuers.UpdateRatePerKmAsync(newId, vm.RatePerKm);

        AddMessage("success", "Mijn bedrijf " + vm.Name + " toegevoegd.", "Geslaagd!");
        // gl-v2: meteen door naar de bankrekening — nummerreeksen, bankrekeningen en Octopus kunnen pas nu het bedrijf bestaat.
        if (ViewData["UseGlV2Layout"] as bool? == true)
            return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = newId, tab = "bank" });
        return RedirectToAction(nameof(IssuerCompanies));
    }

    // GET /Admin/IssuerCompanies/Edit/5
    [HttpGet("IssuerCompanies/Edit/{id:int}")]
    public async Task<IActionResult> IssuerCompaniesEdit(int id, CancellationToken ct, bool classic = false, string? tab = null)
    {
        // gl-v2 IssuerCompaniesEditV2 (punt 24c) heeft vandaag enkel de tab "Algemeen" — de vijf
        // uitgestelde tabs linken elk naar dezelfde URL met ?classic=true, wat de globale
        // gl_v2_preview-cookie (BaseController.OnActionExecuting) hier expliciet overstemt zodat die
        // link ook echt de volledige klassieke pagina toont i.p.v. gewoon dezelfde gl-v2-pagina
        // opnieuw te laden.
        if (classic) ViewData["UseGlV2Layout"] = false;

        var referrer = Request.Headers["Referer"].ToString();
        // Use the referrer URL as needed
        TempData["Referrer"] = referrer;
        var bo = await _issuers.GetAsync(id, ct);
        if (bo == null) return NotFound();

        ViewBag.PaymentTerms = await _issuers.GetPaymentTermOptionsAsync(id, ct);
        ViewBag.BankAccounts = await _bank.ListByIssuerAsync(id, ct);
        ViewBag.InvoiceSeries = await _series.ListByIssuerAsync(id, ct);
        ViewBag.CompanyLegalForms = await _issuers.ListLegalFormsAsync(ct);
        ViewBag.OctopusBookyears = await _octopusBookyears.ListByIssuerAsync(id, ct);
        ViewBag.OctopusVatCodes = await _issuers.ListVatTypeAsync(id, ct);
        ViewBag.InvoiceFieldOptions = GetInvoiceFieldOptions();
        ViewBag.OctopusRelationSuggestions = ReadOctopusSuggestions();

        var customFields = await _issuers.ListOctopusCustomFieldsAsync(id, ct);
        var storedMappings = DeserializeCustomFieldMappings(bo?.OctopusCustomFieldMappingsJson);
        var vatTypes = (ViewBag.OctopusVatCodes as IReadOnlyList<VatTypeBO> ?? Array.Empty<VatTypeBO>()).ToList();
        var paymentTerms = await _issuers.ListPaymentTermsAsync(id, ct);
        var templates = await GetInvoiceTemplateOptionsAsync(ct);

        var vm = new IssuerCompanyVM
        {
            Id = bo.Id,
            Name = bo.Name,
            LegalName = bo.LegalName,
            VatNumber = bo.VatNumber,
            EnterpriseNumber = bo.EnterpriseNumber,
            AddressLine1 = bo.AddressLine1,
            AddressLine2 = bo.AddressLine2,
            PostalCode = bo.PostalCode,
            City = bo.City,
            CountryCode = bo.CountryCode,
            Email = bo.Email,
            Phone = bo.Phone,
            Phone2 = bo.Phone2,
            Website = bo.Website,
            LogoPath = bo.LogoPath,
            TemplateKey = bo.TemplateKey,
            TemplateJson = bo.TemplateJson,
            BrandPrimaryColor = bo.BrandPrimaryColor,
            BrandSecondaryColor = bo.BrandSecondaryColor,
            FontFamily = bo.FontFamily,
            LogoBytes = bo.LogoBytes,
            DefaultPaymentTermId = bo.DefaultPaymentTermId,
            DefaultVatTypeId = bo.DefaultVatTypeId,
            AkteGrondVatTypeId = bo.AkteGrondVatTypeId,
            AkteGrondPaymentTermId = bo.AkteGrondPaymentTermId,
            AkteKostenVatTypeId = bo.AkteKostenVatTypeId,
            AkteKostenPaymentTermId = bo.AkteKostenPaymentTermId,
            AkteWerkenPaymentTermId = bo.AkteWerkenPaymentTermId,
            IsActive = bo.IsActive,
            IsExternalCoordinationDefault = bo.IsExternalCoordinationDefault,
            EInvoiceEnabled = bo.EInvoiceEnabled,
            PeppolParticipantId = bo.PeppolParticipantId,
            UblAttachPdf = bo.UblAttachPdf,
            VatReturnFrequency = bo.VatReturnFrequency,
            EmailSubjectTemplate = bo.EmailSubjectTemplate,
            EmailBodyTemplate = bo.EmailBodyTemplate,
            EmailPaidBodyTemplate = bo.EmailPaidBodyTemplate,
            InvoiceSendEmail = bo.InvoiceSendEmail,
            InvoiceFooterHtml = bo.InvoiceFooterHtml,
            DefaultLanguage = bo.DefaultLanguage,
            DefaultCurrency = bo.DefaultCurrency,
            InvoiceNumberPattern = bo.InvoiceNumberPattern,
            FooterLegalText = bo.FooterLegalText,
            PeppolEnabled = bo.PeppolEnabled,
            EpcQrEnabled = bo.EpcQrEnabled,
            EpcBeneficiaryName = bo.EpcBeneficiaryName,
            EpcIban = bo.EpcIban,
            EpcBic = bo.EpcBic,
            EpcRemittanceType = bo.EpcRemittanceType,
            EpcRemittanceTemplate = bo.EpcRemittanceTemplate,
            CompanyLegalFormId = bo.CompanyLegalFormId,
            CompanyLegalFormAbbreviation = bo.CompanyLegalFormAbbreviation,
            OctopusUsername = bo.OctopusUsername,
            OctopusPassword = bo.OctopusPassword,
            OctopusAuthenticateToken = bo.OctopusAuthenticateToken,
            OctopusAuthenticateTokenValidUntil = bo.OctopusAuthenticateTokenValidUntil,
            OctopusDossierToken = bo.OctopusDossierToken,
            OctopusDossierTokenValidUntil = bo.OctopusDossierTokenValidUntil,
            OctopusDossierNumber = bo.OctopusDossierNumber,
            OctopusCustomFieldsJson = bo.OctopusCustomFieldsJson,
            OctopusCustomFieldMappingsJson = bo.OctopusCustomFieldMappingsJson,
            OctopusDownloadLinkCustomFieldKeyId = bo.OctopusDownloadLinkCustomFieldKeyId,
            CustomFieldMappings = BuildCustomFieldMappings(customFields, storedMappings),
            VatTypes = vatTypes.Select(v => new VatTypeVM
            {
                Id = v.Id,
                BasePercentage = v.BasePercentage,
                Code = v.Code,
                Description = v.Description,
                Type = v.Type,
                DefaultSellBookingAccountNr = v.DefaultSellBookingAccountNr,
                InvoiceMention = v.InvoiceMention
            }).ToList(),
            PaymentTerms = paymentTerms
                .Where(t => t.IssuerCompanyId == id)
                .Select(t => new PaymentTermVM
                {
                    Id = t.Id,
                    Name = t.Name,
                    Days = t.Days,
                    Description = t.Description,
                    TermType = t.TermType,
                    DisplayMode = t.DisplayMode,
                    DisplayText = t.DisplayText
                })
                .ToList()
        };
        vm.InvoiceTemplates = templates;
        ApplyInvoiceTemplateDefaults(vm, templates);

        // Standaard uurtarieven laden
        var userRates = await _issuers.GetUserRatesAsync(id, ct);
        vm.UserRates = userRates.Select(r => new IssuerUserRateVM
        {
            UserId = r.UserId,
            UserFullName = r.UserFullName,
            HourlyRate = r.HourlyRate
        }).ToList();

        // RatePerKm uit de BO (is al in GetAsync gemapt)
        vm.RatePerKm = bo.RatePerKm;

        // Beschikbare gebruikers voor de dropdown (via _projectService context)
        using var scope = HttpContext.RequestServices.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DALCore.Models.cpmRunningContext>();
        var externeIds = CPMCore.Services.ExterneGebruikers.Ids(db);
        vm.AvailableUsers = db.Users
            .AsNoTracking()
            .Where(u => u.IsActive && !externeIds.Contains(u.Id))
            .OrderBy(u => u.Familienaam).ThenBy(u => u.Voornaam)
            .Select(u => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = u.UserId,
                Text = (u.Voornaam + " " + u.Familienaam).Trim()
            })
            .ToList();

        if (TempData["OctopusDossiers"] is string dossiersJson && !string.IsNullOrWhiteSpace(dossiersJson))
        {
            ViewBag.OctopusDossiers = JsonConvert.DeserializeObject<List<OctopusDossierItem>>(dossiersJson) ?? new List<OctopusDossierItem>();
        }
        ViewBag.OctopusMessage = TempData["OctopusMessage"] as string;
        ViewBag.OctopusMessageType = TempData["OctopusMessageType"] as string;

        // gl-v2 (punt 24c): tab waar we na een actie (bankrekening, nummerreeks, Octopus) terugkomen + de laatste factuur van dit
        // bedrijf, voor het live voorbeeld op de tab "Lay-out & e-mail".
        ViewBag.StartTab = tab;
        ViewBag.LastInvoiceId = db.Invoices.AsNoTracking().Where(i => i.IssuerCompanyId == id).OrderByDescending(i => i.Id).Select(i => (int?)i.Id).FirstOrDefault();

        //BREADCRUMBS
        var Index = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
        var instellingenIndex = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Instellingen", "Instellingen")
        {
            Parent = Index,
        };
        var InstellingenIssuer = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("IssuerCompanies", "Instellingen", "Mijn Bedrijven")
        {
            Parent = instellingenIndex,
        };
        var InstellingenEditIssuer = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("IssuerCompaniesEdit", "Instellingen", "Bewerken " + vm.Name)
        {
            Parent = InstellingenIssuer,
        };

        ViewData["BreadcrumbNode"] = InstellingenEditIssuer;

        await PopulateInvoiceLayoutViewDataAsync(ct);
        SetPageHeader("bx bx-cog", $"Bedrijf bewerken — {vm.Name}");

        // gl-v2 (design-handoff punt 24c): zelfde vm + exact dezelfde ViewBag-opbouw hierboven (legal
        // forms, betaaltermijnen, bankrekeningen, factuurreeksen, Octopus-boekjaren/btw-codes,
        // custom-field-mappings) — enkel de weergave verschilt, de POST-actie hieronder blijft
        // ongewijzigd voor beide lay-outs.
        if (ViewData["UseGlV2Layout"] as bool? == true)
        {
            // gl-v2: de kruimel stopt bij "Mijn bedrijven" — "{naam} bewerken" is al de paginatitel (punt 13, regel 2).
            ViewData["BreadcrumbNode"] = InstellingenIssuer;
ViewData["HelpScreenId"] = "instellingen-bedrijven-bewerken";
            return View("IssuerCompaniesEditV2", vm);
        }

        return View(vm);
    }

    // POST /Instellingen/IssuerCompanies/Edit/5
    [HttpPost("IssuerCompanies/Edit/{id:int}", Name = "Instellingen_IssuerCompanies_Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssuerCompaniesEdit(int id, IssuerCompanyVM vm, CancellationToken ct)
    {
        if (id != vm.Id) return BadRequest();
        if (string.Equals(vm.TemplateKey, "layoutB", StringComparison.OrdinalIgnoreCase)) ValidateTemplateJson(vm.TemplateJson); // de JSON telt enkel nog voor layoutB

        // Het nummerpatroon ligt vast zodra er in het lopende boekjaar facturen genummerd zijn.
        var currentIssuer = await _issuers.GetAsync(id, ct);
        if (currentIssuer != null
            && !string.Equals((currentIssuer.InvoiceNumberPattern ?? "").Trim(), (vm.InvoiceNumberPattern ?? "").Trim(), StringComparison.Ordinal))
        {
            var patternDb = HttpContext.RequestServices.GetRequiredService<DALCore.Models.cpmRunningContext>();
            var fiscalYear = DateTime.Today.Year;
            var hasNumbered = await patternDb.Invoices.AsNoTracking()
                .AnyAsync(i => i.IssuerCompanyId == id && i.PublicId != null && i.PublicId != "" && i.FiscalYear == fiscalYear, ct);
            if (hasNumbered)
                ModelState.AddModelError(nameof(vm.InvoiceNumberPattern),
                    $"Het nummerpatroon kan niet meer gewijzigd worden: er zijn in {fiscalYear} al facturen genummerd. Wijzig het patroon bij de start van een nieuw boekjaar.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.PaymentTerms = await _issuers.GetPaymentTermOptionsAsync(id, ct);
            ViewBag.BankAccounts = await _bank.ListByIssuerAsync(id);
            ViewBag.InvoiceSeries = await _series.ListByIssuerAsync(id);
            ViewBag.CompanyLegalForms = await _issuers.ListLegalFormsAsync();
            ViewBag.OctopusVatCodes = await _issuers.ListVatTypeAsync(id);
            ViewBag.InvoiceFieldOptions = GetInvoiceFieldOptions();
            vm.CustomFieldMappings ??= new List<OctopusCustomFieldMappingVM>();
            vm.VatTypes = vm.VatTypes?.Any() == true
                ? vm.VatTypes
                : (ViewBag.OctopusVatCodes as IReadOnlyList<VatTypeBO> ?? Array.Empty<VatTypeBO>())
                    .Select(v => new VatTypeVM
                    {
                        Id = v.Id,
                        BasePercentage = v.BasePercentage,
                        Code = v.Code,
                        Description = v.Description,
                        Type = v.Type,
                        DefaultSellBookingAccountNr = v.DefaultSellBookingAccountNr,
                        InvoiceMention = v.InvoiceMention
                    })
                    .ToList();
            vm.PaymentTerms ??= new List<PaymentTermVM>();
            var templates = await GetInvoiceTemplateOptionsAsync(ct);
            vm.InvoiceTemplates = templates;
            ApplyInvoiceTemplateDefaults(vm, templates);
            await PopulateInvoiceLayoutViewDataAsync(ct);
            SetPageHeader("bx bx-cog", $"Bedrijf bewerken — {vm.Name}");
            if (ViewData["UseGlV2Layout"] as bool? == true)
            {
                // Zelfde schermen als de GET: ook hier de ontbrekende lijsten aanvullen en de V2-weergave tonen i.p.v. de klassieke.
                ViewBag.OctopusBookyears = await _octopusBookyears.ListByIssuerAsync(id, ct);
                var existingBo = await _issuers.GetAsync(id, ct);
                if (existingBo != null) { vm.LogoBytes ??= existingBo.LogoBytes; vm.LogoPath ??= existingBo.LogoPath; }
                using var errScope = HttpContext.RequestServices.CreateScope();
                var errDb = errScope.ServiceProvider.GetRequiredService<DALCore.Models.cpmRunningContext>();
                var externeIds = CPMCore.Services.ExterneGebruikers.Ids(errDb);
                vm.AvailableUsers = errDb.Users.AsNoTracking().Where(u => u.IsActive && !externeIds.Contains(u.Id))
                    .OrderBy(u => u.Familienaam).ThenBy(u => u.Voornaam)
                    .Select(u => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = u.UserId, Text = (u.Voornaam + " " + u.Familienaam).Trim() }).ToList();
                ViewBag.LastInvoiceId = errDb.Invoices.AsNoTracking().Where(i => i.IssuerCompanyId == id).OrderByDescending(i => i.Id).Select(i => (int?)i.Id).FirstOrDefault();
                var errCrumb = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("IssuerCompanies", "Instellingen", "Mijn Bedrijven")
                {
                    Parent = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Instellingen", "Instellingen") { Parent = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard") }
                };
                ViewData["BreadcrumbNode"] = errCrumb;
ViewData["HelpScreenId"] = "instellingen-bedrijven-bewerken";
                return View("IssuerCompaniesEditV2", vm);
            }
            return View(vm);
        }
        if (vm.LogoUpload != null && vm.LogoUpload.Length > 0)
        {
            using var ms = new MemoryStream();
            await vm.LogoUpload.CopyToAsync(ms);
            vm.LogoBytes = ms.ToArray();
            if (string.IsNullOrWhiteSpace(vm.LogoPath))
            {
                vm.LogoPath = vm.LogoUpload.FileName;
            }
        }
        else
        {
            var existing = await _issuers.GetAsync(vm.Id);
            if (existing != null)
            {
                vm.LogoBytes ??= existing.LogoBytes;
                if (string.IsNullOrWhiteSpace(vm.LogoPath))
                {
                    vm.LogoPath = existing.LogoPath;
                }
            }
        }

        var bo = new IssuerCompanyBO
        {
            Id = vm.Id,
            Name = vm.Name,
            LegalName = vm.LegalName,
            VatNumber = vm.VatNumber,
            EnterpriseNumber = vm.EnterpriseNumber,
            AddressLine1 = vm.AddressLine1,
            AddressLine2 = vm.AddressLine2,
            PostalCode = vm.PostalCode,
            City = vm.City,
            CountryCode = vm.CountryCode,
            Email = vm.Email,
            Phone = vm.Phone,
            Phone2 = vm.Phone2,
            LogoPath = vm.LogoPath,
            Website = vm.Website,
            TemplateKey = vm.TemplateKey,
            TemplateJson = vm.TemplateJson,
            BrandPrimaryColor = vm.BrandPrimaryColor,
            BrandSecondaryColor = vm.BrandSecondaryColor,
            FontFamily = vm.FontFamily,
            LogoBytes = vm.LogoBytes,
            DefaultPaymentTermId = vm.DefaultPaymentTermId,
            DefaultVatTypeId = vm.DefaultVatTypeId,
            AkteGrondVatTypeId = vm.AkteGrondVatTypeId,
            AkteGrondPaymentTermId = vm.AkteGrondPaymentTermId,
            AkteKostenVatTypeId = vm.AkteKostenVatTypeId,
            AkteKostenPaymentTermId = vm.AkteKostenPaymentTermId,
            AkteWerkenPaymentTermId = vm.AkteWerkenPaymentTermId,
            IsActive = vm.IsActive,
            IsExternalCoordinationDefault = vm.IsExternalCoordinationDefault,
            EInvoiceEnabled = vm.EInvoiceEnabled,
            PeppolParticipantId = vm.PeppolParticipantId,
            UblAttachPdf = vm.UblAttachPdf,
            VatReturnFrequency = vm.VatReturnFrequency,
            EmailSubjectTemplate = vm.EmailSubjectTemplate,
            EmailBodyTemplate = vm.EmailBodyTemplate,
            EmailPaidBodyTemplate = vm.EmailPaidBodyTemplate,
            InvoiceSendEmail = vm.InvoiceSendEmail,
            InvoiceFooterHtml = vm.InvoiceFooterHtml,
            DefaultLanguage = vm.DefaultLanguage,
            DefaultCurrency = vm.DefaultCurrency,
            InvoiceNumberPattern = vm.InvoiceNumberPattern,
            FooterLegalText = vm.FooterLegalText,
            PeppolEnabled = vm.PeppolEnabled,
            EpcQrEnabled = vm.EpcQrEnabled,
            EpcBeneficiaryName = vm.EpcBeneficiaryName,
            EpcIban = vm.EpcIban,
            EpcBic = vm.EpcBic,
            EpcRemittanceType = vm.EpcRemittanceType,
            EpcRemittanceTemplate = vm.EpcRemittanceTemplate,
            CompanyLegalFormId = vm.CompanyLegalFormId,
            OctopusUsername = vm.OctopusUsername,
            OctopusPassword = vm.OctopusPassword,
            OctopusAuthenticateToken = vm.OctopusAuthenticateToken,
            OctopusAuthenticateTokenValidUntil = vm.OctopusAuthenticateTokenValidUntil,
            OctopusDossierToken = vm.OctopusDossierToken,
            OctopusDossierTokenValidUntil = vm.OctopusDossierTokenValidUntil,
            OctopusDossierNumber = vm.OctopusDossierNumber,
            OctopusCustomFieldsJson = vm.OctopusCustomFieldsJson,
            OctopusCustomFieldMappingsJson = BuildCustomFieldMappingJson(vm.CustomFieldMappings),
            OctopusDownloadLinkCustomFieldKeyId = vm.OctopusDownloadLinkCustomFieldKeyId,
            OctopusPurchaseJournalKeyPrefix = vm.OctopusPurchaseJournalKeyPrefix,
        };
        await _issuers.UpdateAsync(bo, ct);

        var vatTypes = vm.VatTypes ?? new List<VatTypeVM>();
        if (vatTypes.Count > 0)
        {
            await _issuers.SyncVatTypesAsync(
                vm.Id,
                vatTypes.Select(v => new VatTypeBO
                {
                    Id = v.Id,
                    IssuerCompanyId = vm.Id,
                    Code = v.Code,
                    Description = v.Description,
                    Type = v.Type,
                    BasePercentage = v.BasePercentage,
                    DefaultSellBookingAccountNr = v.DefaultSellBookingAccountNr,
                    InvoiceMention = v.InvoiceMention
                }),
                ct);
        }
        var paymentTerms = vm.PaymentTerms ?? new List<PaymentTermVM>();
        await _issuers.SyncPaymentTermsAsync(
            vm.Id,
            paymentTerms.Select(t => new PaymentTermBO
            {
                Id = t.Id,
                Name = t.Name ?? string.Empty,
                Days = t.Days,
                Description = t.Description,
                TermType = t.TermType,
                DisplayMode = t.DisplayMode,
                DisplayText = t.DisplayText,
                IsDeleted = t.IsDeleted,
                IssuerCompanyId = vm.Id
            }),
            ct);

        // Standaard uurtarieven per gebruiker opslaan
        await _issuers.SyncUserRatesAsync(
            vm.Id,
            (vm.UserRates ?? new List<IssuerUserRateVM>()).Select(r => new IssuerCompanyUserRateBO
            {
                IssuerCompanyId = vm.Id,
                UserId = r.UserId,
                HourlyRate = r.HourlyRate
            }),
            ct);

        // Km-tarief opslaan
        await _issuers.UpdateRatePerKmAsync(vm.Id, vm.RatePerKm, ct);

        AddMessage("success", "Mijn bedrijf " +vm.Name + " opgeslagen.", "Geslaagd!");
        return RedirectToAction(nameof(IssuerCompanies));
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/Octopus/authenticate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssuerCompanyOctopusAuthenticate(int issuerId, OctopusAuthRequest request, CancellationToken ct)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            TempData["OctopusMessage"] = "Gebruikersnaam en wachtwoord zijn verplicht.";
            TempData["OctopusMessageType"] = "danger";
            return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = issuerId, tab = "boekhouding" });
        }

        var bo = await _issuers.GetAsync(issuerId, ct);
        if (bo == null)
            return NotFound();

        try
        {
            var authResult = await _octopusClient.AuthenticateAsync(request.Username!, request.Password!, ct);

            bo.OctopusUsername = request.Username;
            bo.OctopusPassword = request.Password;
            bo.OctopusAuthenticateToken = authResult;
            bo.OctopusAuthenticateTokenValidUntil = DateTime.UtcNow.AddMinutes(9);
            await _issuers.UpdateAsync(bo, ct);

            TempData["OctopusMessage"] = "Authenticatietoken opgehaald en opgeslagen.";
            TempData["OctopusMessageType"] = "success";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Octopus authenticatie mislukt voor issuer {IssuerId}", issuerId);
            TempData["OctopusMessage"] = $"Token aanvragen mislukt: {ex.Message}";
            TempData["OctopusMessageType"] = "danger";
        }

        return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = issuerId, tab = "boekhouding" });
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/Octopus/dossiers")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssuerCompanyOctopusDossiers(int issuerId, CancellationToken ct)
    {
        var bo = await _issuers.GetAsync(issuerId, ct);
        if (bo == null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(bo.OctopusUsername) || string.IsNullOrWhiteSpace(bo.OctopusPassword))
        {
            TempData["OctopusMessage"] = "Octopus login ontbreekt. Vul gebruikersnaam en wachtwoord in en authenticatie opnieuw.";
            TempData["OctopusMessageType"] = "warning";
            return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = issuerId, tab = "boekhouding" });
        }

        try
        {
            var dossiers = await _octopusTokens.GetDossiersWithRetryAsync(issuerId, ct);
            TempData["OctopusDossiers"] = JsonConvert.SerializeObject(dossiers);
            TempData["OctopusMessage"] = $"Dossierlijst geladen ({dossiers.Count}).";
            TempData["OctopusMessageType"] = "success";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Octopus dossiers laden mislukt voor issuer {IssuerId}", issuerId);
            TempData["OctopusMessage"] = $"Dossiers laden mislukt: {ex.Message}";
            TempData["OctopusMessageType"] = "danger";
        }

        return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = issuerId, tab = "boekhouding" });
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/Octopus/dossier")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssuerCompanyOctopusConnect(int issuerId, OctopusDossierRequest request, CancellationToken ct)
    {
        var bo = await _issuers.GetAsync(issuerId, ct);
        if (bo == null)
            return NotFound();
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.DossierNumber))
            {
                TempData["OctopusMessage"] = "Kies een dossier.";
                TempData["OctopusMessageType"] = "warning";
            }
            else
            {
                bo.OctopusDossierNumber = request.DossierNumber;
                await _issuers.UpdateAsync(bo, ct);

                TempData["OctopusMessage"] = "Dossiernummer opgeslagen.";
                TempData["OctopusMessageType"] = "success";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Octopus dossier koppelen mislukt voor issuer {IssuerId}", issuerId);
            TempData["OctopusMessage"] = $"Dossier koppelen mislukt: {ex.Message}";
            TempData["OctopusMessageType"] = "danger";
        }

        return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = issuerId, tab = "boekhouding" });
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/Octopus/bookyears")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssuerCompanyOctopusBookyears(int issuerId, CancellationToken ct)
        => await SyncOctopusDossierAsync(issuerId, ct);

    [HttpPost("IssuerCompanies/{issuerId:int}/Octopus/sync")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssuerCompanyOctopusSync(int issuerId, CancellationToken ct)
        => await SyncOctopusDossierAsync(issuerId, ct);

    [HttpPost("IssuerCompanies/{issuerId:int}/Octopus/relations")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssuerCompanyOctopusRelations(int issuerId, CancellationToken ct)
    {
        try
        {
            var result = await _octopusRelations.SyncRelationsAsync(issuerId, ct);
            if (result.Suggestions.Any())
            {
                TempData["OctopusRelationSuggestions"] = SystemTextJsonSerializer.Serialize(result.Suggestions);
                TempData["OctopusMessage"] = $"Relaties gesynchroniseerd. {result.Suggestions.Count} mogelijke matches vragen bevestiging.";
                TempData["OctopusMessageType"] = "warning";
                return RedirectToAction(nameof(IssuerCompanyRelationSuggestions), new { issuerId });
            }
            else
            {
                TempData["OctopusMessage"] = $"Relaties gesynchroniseerd. Nieuw: {result.SuppliersCreated} leveranciers, {result.ClientsCreated} klanten. Gekoppeld: {result.SuppliersLinked} leveranciers, {result.ClientsLinked} klanten. Klantenflag geüpdatet: {result.CustomerFlagsUpdated}.";
                TempData["OctopusMessageType"] = "success";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Octopus relaties synchroniseren mislukt voor issuer {IssuerId}", issuerId);
            TempData["OctopusMessage"] = $"Relaties ophalen mislukt: {ex.Message}";
            TempData["OctopusMessageType"] = "danger";
        }

        return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = issuerId, tab = "boekhouding" });
    }

    [HttpGet("IssuerCompanies/{issuerId:int}/Octopus/relations/suggestions")]
    public async Task<IActionResult> IssuerCompanyRelationSuggestions(int issuerId, CancellationToken ct)
    {
        var issuer = await _issuers.GetAsync(issuerId, ct);
        if (issuer == null)
        {
            return NotFound();
        }

        var suggestions = ReadOctopusSuggestions();
        if (suggestions == null || suggestions.Count == 0)
        {
            TempData["OctopusMessage"] = "Geen koppelsuggesties gevonden.";
            TempData["OctopusMessageType"] = "info";
            return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = issuerId, tab = "boekhouding" });
        }

        TempData.Keep("OctopusRelationSuggestions");

        var vm = new OctopusRelationSuggestionsVM
        {
            IssuerId = issuerId,
            IssuerName = issuer.Name,
            Suggestions = suggestions
        };

        ViewBag.OctopusMessage = TempData["OctopusMessage"];
        ViewBag.OctopusMessageType = TempData["OctopusMessageType"];

        SetPageHeader("bx bx-cog", "Octopus-relaties koppelen");
        return View("OctopusRelationSuggestions", vm);
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/Octopus/relations/link")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssuerCompanyConfirmRelationLink(int issuerId, OctopusRelationLinkRequest request, CancellationToken ct)
    {
        if (request == null)
        {
            return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = issuerId, tab = "boekhouding" });
        }

        request.IssuerId = request.IssuerId == 0 ? issuerId : request.IssuerId;

        try
        {
            await _octopusRelations.LinkExistingAsync(request.IssuerId, request.IsSupplier, request.CandidateId, request.OctopusRelationId, ct);
            var successMessage = "Relatie gekoppeld.";

            if (IsAjaxRequest())
            {
                return Json(new { success = true, message = successMessage });
            }

            TempData["OctopusMessage"] = successMessage;
            TempData["OctopusMessageType"] = "success";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Octopus relatie handmatig koppelen mislukt voor issuer {IssuerId}", request.IssuerId);
            var errorMessage = $"Relatie koppelen mislukt: {ex.Message}";

            if (IsAjaxRequest())
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = errorMessage });
            }

            TempData["OctopusMessage"] = errorMessage;
            TempData["OctopusMessageType"] = "danger";
        }

        return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = request.IssuerId, tab = "boekhouding" });
    }

    private async Task<IActionResult> SyncOctopusDossierAsync(int issuerId, CancellationToken ct)
    {
        try
        {
            var issuer = await _issuers.GetAsync(issuerId, ct);
            if (issuer == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(issuer.OctopusDossierNumber))
            {
                TempData["OctopusMessage"] = "Koppel eerst een dossier.";
                TempData["OctopusMessageType"] = "warning";
                return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = issuerId, tab = "boekhouding" });
            }

            var syncResult = await _octopusTokens.SyncDossierAsync(issuerId, issuer.OctopusDossierNumber, ct);

            // Na de sync: voor elk niet-afgesloten boekjaar zonder sequentie automatisch een sequentie aanmaken.
            var bookyears = await _octopusBookyears.ListByIssuerAsync(issuerId, ct);
            var openBookyears = bookyears.Where(b => !b.Closed).ToList();

            var activeSeries = await _series.ListByIssuerAsync(issuerId, ct);
            var activeSeriesList = activeSeries.Where(s => s.IsActive).ToList();

            // Bouw een map journalId → journalKey over alle bekende boekjaren voor dagboek-continuïteit.
            var journalKeyById = bookyears
                .SelectMany(b => b.Journals)
                .Where(j => j.Id > 0 && !string.IsNullOrWhiteSpace(j.JournalKey))
                .GroupBy(j => j.Id)
                .ToDictionary(g => g.Key, g => g.First().JournalKey);

            // Bepaal per serie welke boekjaren al gedekt zijn en wat het laatste gebruikte dagboek was.
            var autoCreated = new List<string>();
            var needsManual = new List<string>();

            foreach (var series in activeSeriesList)
            {
                var sequences = await _series.ListSequencesAsync(series.Id, ct);

                var coveredBookyearIds = sequences
                    .Where(s => s.BookyearId.HasValue)
                    .Select(s => s.BookyearId!.Value)
                    .ToHashSet();

                // Zoek het JournalKey van de meest recente sequentie voor dagboek-continuïteit.
                string? preferredJournalKey = sequences
                    .Where(s => s.JournalId.HasValue && journalKeyById.ContainsKey(s.JournalId.Value))
                    .OrderByDescending(s => s.Id)
                    .Select(s => journalKeyById[s.JournalId!.Value])
                    .FirstOrDefault();

                foreach (var bookyear in openBookyears.Where(b => !coveredBookyearIds.Contains(b.Id)))
                {
                    // Kies het dagboek: voorkeur voor hetzelfde JournalKey als vorige sequentie.
                    var journal = (!string.IsNullOrWhiteSpace(preferredJournalKey)
                        ? bookyear.Journals.FirstOrDefault(j => j.JournalKey == preferredJournalKey && !j.Closed)
                        : null)
                        ?? bookyear.Journals.FirstOrDefault(j => !j.Closed);

                    if (journal == null)
                    {
                        needsManual.Add(bookyear.BookyearDescription);
                        continue;
                    }

                    // startAt = 0: CurrentNumber = 0, zodat nextNumber = max(0, highestSentNr, lastBookedNr) + 1 = 1 voor een nieuw boekjaar.
                    // fiscalYear = EndDate.Year: meerjarig boekjaar (bv. okt 2024 – sep 2025) → eindejaar is bepalend.
                    var fiscalYearForSeq = bookyear.EndDate.Year;
                    await _series.CreateSequenceAsync(
                        series.Id,
                        fiscalYearForSeq,
                        startAt: 0,
                        bookyearId: bookyear.Id,
                        journalId: journal.Id,
                        ct: ct);

                    autoCreated.Add($"{bookyear.BookyearDescription} – {series.Code} (dagboek: {journal.Name ?? journal.JournalKey})");
                }
            }

            var baseMessage = $"Dossier gesynchroniseerd: {syncResult.BookyearCount} boekjaren, {syncResult.VatCodeCount} verkoop-btw-codes en {syncResult.CustomFieldCount} customvelden.";

            if (autoCreated.Count > 0)
            {
                var createdList = string.Join(", ", autoCreated);
                baseMessage += $" Nummerreeks automatisch aangemaakt voor: {createdList}. Controleer de instellingen en pas het startnummer aan indien nodig.";
            }

            if (needsManual.Count > 0)
            {
                var manualList = string.Join(", ", needsManual.Distinct());
                TempData["OctopusMessage"] = $"{baseMessage} Let op: voor de volgende boekjaren kon geen dagboek gevonden worden, maak de sequentie handmatig aan: {manualList}.";
                TempData["OctopusMessageType"] = "warning";
            }
            else
            {
                TempData["OctopusMessage"] = baseMessage;
                TempData["OctopusMessageType"] = autoCreated.Count > 0 ? "info" : "success";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Octopus dossier synchronisatie mislukt voor issuer {IssuerId}", issuerId);
            TempData["OctopusMessage"] = $"Dossier synchroniseren mislukt: {ex.Message}";
            TempData["OctopusMessageType"] = "danger";
        }

        return RedirectToAction(nameof(IssuerCompaniesEdit), new { id = issuerId, tab = "boekhouding" });
    }

    private IReadOnlyList<OctopusRelationSuggestion> ReadOctopusSuggestions()
    {
        if (TempData.TryGetValue("OctopusRelationSuggestions", out var raw) && raw is string json && !string.IsNullOrWhiteSpace(json))
        {
            return SystemTextJsonSerializer.Deserialize<List<OctopusRelationSuggestion>>(json) ?? new List<OctopusRelationSuggestion>();
        }

        return new List<OctopusRelationSuggestion>();
    }

    private bool IsAjaxRequest()
    {
        if (Request?.Headers == null)
        {
            return false;
        }

        if (Request.Headers.TryGetValue("X-Requested-With", out var requestedWith) &&
            requestedWith.Any(v => string.Equals(v, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        if (Request.Headers.TryGetValue("Accept", out var accepts) &&
            accepts.Any(v => v != null && v.Contains("application/json", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        return false;
    }

    // POST /Admin/IssuerCompanies/Disable/5
    [HttpPost("IssuerCompanies/Disable/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssuerCompaniesDisable(int id)
    {
        await _issuers.DisableAsync(id);
        return RedirectToAction(nameof(IssuerCompanies));
    }

    // BANKREKENINGEN BEHEREN
    [HttpGet("IssuerCompanies/{issuerId:int}/BankAccounts/Create")]
    public IActionResult BankAccountCreate(int issuerId)
    {
        SetPageHeader("bx bx-cog", "Nieuwe bankrekening");
        return View(new IssuerBankAccountVM { IssuerCompanyId = issuerId, IsDefault = false });
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/BankAccounts/Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BankAccountCreate(int issuerId, IssuerBankAccountVM vm)
    {
        if (!ModelState.IsValid)
        {
            SetPageHeader("bx bx-cog", "Nieuwe bankrekening");
            return View(vm);
        }
        var bo = new IssuerBankAccountBO
        {
            IssuerCompanyId = issuerId,
            Iban = vm.Iban,
            Bic = vm.Bic,
            DisplayName = vm.DisplayName,
            IsDefault = vm.IsDefault && !(vm.ValidTo.HasValue && vm.ValidTo.Value <= DateOnly.FromDateTime(DateTime.Today)),
            ValidFrom = vm.ValidFrom,
            ValidTo = vm.ValidTo
        };
        await _bank.CreateAsync(bo);
        AddMessage("success", "Bankrekening toegevoegd.", "Geslaagd!");
        return RedirectToAction("IssuerCompaniesEdit", new { id = issuerId, tab = "bank" });
    }

    [HttpGet("IssuerCompanies/{issuerId:int}/BankAccounts/Edit/{id:int}")]
    public async Task<IActionResult> BankAccountEdit(int issuerId, int id)
    {
        var bo = await _bank.GetAsync(id);
        if (bo == null || bo.IssuerCompanyId != issuerId) return NotFound();
        var vm = new IssuerBankAccountVM
        {
            Id = bo.Id,
            IssuerCompanyId = bo.IssuerCompanyId,
            Iban = bo.Iban,
            Bic = bo.Bic,
            DisplayName = bo.DisplayName,
            IsDefault = bo.IsDefault,
            ValidFrom = bo.ValidFrom,
            ValidTo = bo.ValidTo
        };
        SetPageHeader("bx bx-cog", "Bankrekening bewerken");
        return View(vm);
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/BankAccounts/Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BankAccountEdit(int issuerId, int id, IssuerBankAccountVM vm)
    {
        if (id != vm.Id || issuerId != vm.IssuerCompanyId) return BadRequest();
        if (!ModelState.IsValid)
        {
            SetPageHeader("bx bx-cog", "Bankrekening bewerken");
            return View(vm);
        }

        var bo = new IssuerBankAccountBO
        {
            Id = vm.Id,
            IssuerCompanyId = vm.IssuerCompanyId,
            Iban = vm.Iban,
            Bic = vm.Bic,
            DisplayName = vm.DisplayName,
            IsDefault = vm.IsDefault && !(vm.ValidTo.HasValue && vm.ValidTo.Value <= DateOnly.FromDateTime(DateTime.Today)),
            ValidFrom = vm.ValidFrom,
            ValidTo = vm.ValidTo
        };
        await _bank.UpdateAsync(bo);
        AddMessage("success", "Bankrekening opgeslagen.", "Geslaagd!");
        return RedirectToAction("IssuerCompaniesEdit", new { id = issuerId, tab = "bank" });
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/BankAccounts/Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BankAccountDelete(int issuerId, int id)
    {
        try
        {
            await _bank.DeleteAsync(id);
            AddMessage("success", "Bankrekening verwijderd.", "Geslaagd!");
        }
        catch (DbUpdateException)
        {
            // Gekoppeld aan een project of factuur: niet verwijderbaar (zie 24c: "kan niet verwijderd worden").
            AddMessage("danger", "Deze bankrekening is nog in gebruik (bv. op een project of factuur) en kan niet verwijderd worden.", "Niet verwijderd");
        }
        return RedirectToAction("IssuerCompaniesEdit", new { id = issuerId, tab = "bank" });
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/BankAccounts/SetDefault/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BankAccountSetDefault(int issuerId, int id)
    {
        await _bank.SetDefaultAsync(id);
        return RedirectToAction("IssuerCompaniesEdit", new { id = issuerId, tab = "bank" });
    }

    // FACTUURREEKSEN BEHEREN

    [HttpGet("IssuerCompanies/{issuerId:int}/Series/Create")]
    public IActionResult SeriesCreate(int issuerId)
    {
        SetPageHeader("bx bx-cog", "Nieuwe nummerreeks");
        return View(new InvoiceSeriesVM { IssuerCompanyId = issuerId });
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/Series/Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SeriesCreate(int issuerId, InvoiceSeriesVM vm)
    {
        if (!ModelState.IsValid)
        {
            SetPageHeader("bx bx-cog", "Nieuwe nummerreeks");
            return View(vm);
        }
        await _series.CreateAsync(new InvoiceSeriesBO { IssuerCompanyId = issuerId, Code = vm.Code, Description = vm.Description, IsCreditNote = vm.IsCreditNote, IsActive = true });
        AddMessage("success", "Nummerreeks toegevoegd.", "Geslaagd!");
        return RedirectToAction("IssuerCompaniesEdit", new { id = issuerId, tab = "facturatie" });
    }

    // GET: /Instellingen/IssuerCompanies/{issuerId}/Series/Edit/{id}
    [HttpGet("IssuerCompanies/{issuerId:int}/Series/Edit/{id:int}")]
    public async Task<IActionResult> SeriesEdit(int issuerId, int id)
    {
        var bo = await _series.GetAsync(id);
        if (bo == null || bo.IssuerCompanyId != issuerId) return NotFound();

        var vm = new InvoiceSeriesVM
        {
            Id = bo.Id,
            IssuerCompanyId = bo.IssuerCompanyId,
            Code = bo.Code,
            Description = bo.Description,
            IsCreditNote = bo.IsCreditNote,
            IsActive = bo.IsActive
        };
        SetPageHeader("bx bx-cog", "Nummerreeks bewerken");
        return View(vm); // Views/Instellingen/Facturatie/SeriesEdit.cshtml
    }

    // POST: /Instellingen/IssuerCompanies/{issuerId}/Series/Edit/{id}
    [HttpPost("IssuerCompanies/{issuerId:int}/Series/Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SeriesEdit(int issuerId, int id, InvoiceSeriesVM vm)
    {
        if (id != vm.Id || issuerId != vm.IssuerCompanyId) return BadRequest();

        if (!ModelState.IsValid)
        {
            SetPageHeader("bx bx-cog", "Nummerreeks bewerken");
            return View(vm);
        }

        // Het soort reeks (factuur of creditnota) ligt vast zodra er facturen aan hangen.
        var currentSeries = await _series.GetAsync(id);
        if (currentSeries != null && currentSeries.IsCreditNote != vm.IsCreditNote)
        {
            var seriesDb = HttpContext.RequestServices.GetRequiredService<DALCore.Models.cpmRunningContext>();
            if (await seriesDb.Invoices.AsNoTracking().AnyAsync(i => i.SeriesId == id))
            {
                AddMessage("danger", "Het soort reeks (factuur of creditnota) kan niet meer gewijzigd worden: er hangen al facturen aan. Maak een nieuwe reeks aan.", "Niet opgeslagen");
                return RedirectToAction("IssuerCompaniesEdit", new { id = issuerId, tab = "facturatie" });
            }
        }

        try
        {
            var bo = new InvoiceSeriesBO
            {
                Id = vm.Id,
                IssuerCompanyId = vm.IssuerCompanyId,
                Code = vm.Code?.Trim(),
                Description = vm.Description,
                IsCreditNote = vm.IsCreditNote,
                IsActive = vm.IsActive
            };

            await _series.UpdateAsync(bo);
            AddMessage("success", "Nummerreeks opgeslagen.", "Geslaagd!");
            return RedirectToAction("IssuerCompaniesEdit", new { id = issuerId, tab = "facturatie" });
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            // Unieke code per issuer geschonden
            ModelState.AddModelError(nameof(vm.Code), "Deze code bestaat al voor dit bedrijf.");
            SetPageHeader("bx bx-cog", "Nummerreeks bewerken");
            return View(vm);
        }
    }


    [HttpPost("IssuerCompanies/{issuerId:int}/Series/Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SeriesDelete(int issuerId, int id)
    {
        try
        {
            await _series.DeleteAsync(id);
            TempData["Flash"] = "Nummerreeks is verwijderd.";
        }
        catch (DbUpdateException)
        {
            // FK-conflict → zet inactief i.p.v. crash
            await _series.DisableAsync(id);
            TempData["Flash"] = "Nummerreeks kon niet verwijderd worden (in gebruik). Ze is gedeactiveerd.";
        }

        return RedirectToAction("IssuerCompaniesEdit", new { id = issuerId, tab = "facturatie" });
    }


    [HttpGet("IssuerCompanies/{issuerId:int}/Series/{seriesId:int}/Sequences")]
    //[HttpGet("Series/{seriesId:int}/Sequences")]
    public async Task<IActionResult> Sequences(int seriesId, int issuerId)
    {
        var items = await _series.ListSequencesAsync(seriesId);
        var bookyears = await _octopusBookyears.ListByIssuerAsync(issuerId);
        var vm = new InvoiceSequencesPageVM
        {
            IssuerId = issuerId,
            SeriesId = seriesId,
            Items = items.Select(x => new InvoiceSequenceVM
            {
                Id = x.Id,
                SeriesId = x.SeriesId,
                BookyearId = x.BookyearId,
                JournalId = x.JournalId,
                FiscalYear = x.FiscalYear,
                CurrentNumber = x.CurrentNumber,
                BookyearDescription = x.BookyearDescription,
                JournalName = x.JournalName
            }).ToList()
        };
        ViewBag.OctopusBookyears = bookyears;
        SetPageHeader("bx bx-cog", "Sequenties");
        return View(vm);
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/Series/{seriesId:int}/Sequences/Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SequenceCreate(int seriesId, int issuerId, int fiscalYear, int startAt = 0, int? bookyearId = null, int? journalId = null)
    {
        if (bookyearId.HasValue)
        {
            var bookyear = await _octopusBookyears.GetAsync(bookyearId.Value, CancellationToken.None);
            if (bookyear != null)
            {
                // Meerjarig boekjaar (bv. okt 2024 – sep 2025): gebruik eindejaar als fiscaal jaar,
                // conform de Belgische boekhoudconventie waarbij het afsluitjaar bepalend is.
                fiscalYear = bookyear.EndDate.Year;
            }
        }

        await _series.CreateSequenceAsync(seriesId, fiscalYear, startAt, bookyearId, journalId);
        return RedirectToAction("Sequences", new { seriesId, issuerId });
    }
    [HttpPost("IssuerCompanies/{issuerId:int}/Series/{seriesId:int}/Sequences/Update/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SequenceUpdate(int id, int currentNumber, int seriesId, int issuerId, int? bookyearId = null, int? journalId = null)
    {
        await _series.UpdateSequenceAsync(id, currentNumber, bookyearId, journalId);
        return RedirectToAction("Sequences", new { seriesId, issuerId });
    }

    [HttpPost("IssuerCompanies/{issuerId:int}/Series/{seriesId:int}/Sequences/Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SequenceDelete(int seriesId, int issuerId, int id)
    {
        try
        {
            await _series.DeleteSequenceAsync(id);
            TempData["Flash"] = "Sequentie verwijderd.";
        }
        catch (InvalidOperationException)
        {
            TempData["Flash"] = "Sequentie kan niet verwijderd worden: er bestaan facturen die deze sequentie gebruiken.";
        }
        catch (DbUpdateException)
        {
            TempData["Flash"] = "Sequentie kon niet verwijderd worden door database-relaties.";
        }

        return RedirectToAction("Sequences", new { seriesId, issuerId });
    }

    private async Task PopulateInvoiceLayoutViewDataAsync(CancellationToken ct = default)
    {
        await _invoiceTemplates.EnsureDefaultsAsync(ct);
        var templates = await _invoiceTemplates.ListAsync(ct);
        var defaults = templates.ToDictionary(t => t.Key, t => t.TemplateJson);

        ViewBag.InvoiceLayoutDefaultsJson = SystemTextJsonSerializer.Serialize(defaults, LayoutSerializerOptions);
        ViewBag.InvoiceLayoutSchemaJson = LayoutSchemaJson;
    }

    private async Task<IReadOnlyList<InvoiceLayoutTemplateOptionVM>> GetInvoiceTemplateOptionsAsync(CancellationToken ct = default)
    {
        await _invoiceTemplates.EnsureDefaultsAsync(ct);
        var templates = await _invoiceTemplates.ListAsync(ct);
        return templates
            .Select(t => new InvoiceLayoutTemplateOptionVM
            {
                Key = t.Key,
                Name = t.Name,
                TemplateJson = t.TemplateJson,
                IsSystem = t.IsSystem
            })
            .ToList();
    }

    private static void ApplyInvoiceTemplateDefaults(IssuerCompanyVM vm, IReadOnlyList<InvoiceLayoutTemplateOptionVM> templates)
    {
        if (vm == null || templates == null || templates.Count == 0)
            return;

        if (string.IsNullOrWhiteSpace(vm.TemplateKey))
            vm.TemplateKey = templates[0].Key;

        var selected = templates.FirstOrDefault(t => t.Key == vm.TemplateKey) ?? templates[0];
        if (string.IsNullOrWhiteSpace(vm.TemplateJson))
            vm.TemplateJson = selected.TemplateJson;
    }

    private void ValidateTemplateJson(string? templateJson)
    {
        ValidateTemplateJson(templateJson, nameof(IssuerCompanyVM.TemplateJson));
    }

    private void ValidateTemplateJson(string? templateJson, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(templateJson))
            return;

        try
        {
            var token = JToken.Parse(templateJson);
            var schema = LayoutSchemaProvider.GetSchema();

            IList<ValidationError> errors;
            if (!token.IsValid(schema, out errors))
            {
                var message = string.Join("; ", errors.Select(e => e.Message));
                ModelState.AddModelError(fieldName, $"Layout JSON ongeldig: {message}");
            }
        }
        catch (JsonReaderException ex)
        {
            ModelState.AddModelError(fieldName, $"Layout JSON is niet geldig: {ex.Message}");
        }
    }

    //HELPERS
    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        // SQL Server: 2601 (duplicate key), 2627 (unique index/constraint)
        if (ex.InnerException is SqlException sqlEx)
            return sqlEx.Number == 2601 || sqlEx.Number == 2627;

        // Fallback: string check (laat staan voor zekerheid)
        var msg = ex.InnerException?.Message ?? ex.Message;
        return msg.Contains("UNIQUE", System.StringComparison.OrdinalIgnoreCase)
            || msg.Contains("duplicate", System.StringComparison.OrdinalIgnoreCase);
    }

    private void SetActivityResponseMessage(Response response, string fallbackSuccessMessage)
    {
        if (response.Success)
        {
            TempData["Message"] = response.Messages?.FirstOrDefault()?.Message ?? fallbackSuccessMessage;
            return;
        }

        var errorMessage = response.Messages?.FirstOrDefault(m => m.Type == MessageType.Error)?.Message;
        TempData["Error"] = string.IsNullOrWhiteSpace(errorMessage) ? "Er ging iets mis bij het bewaren." : errorMessage;
    }

    private static List<OctopusCustomFieldMappingBO> DeserializeCustomFieldMappings(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<OctopusCustomFieldMappingBO>();
        }

        return System.Text.Json.JsonSerializer.Deserialize<List<OctopusCustomFieldMappingBO>>(json)
               ?? new List<OctopusCustomFieldMappingBO>();
    }

    private static List<OctopusCustomFieldMappingVM> BuildCustomFieldMappings(IEnumerable<OctopusCustomFieldBO> fields, IEnumerable<OctopusCustomFieldMappingBO> mappings)
    {
        var mappingByKey = mappings?
            .GroupBy(m => m.CustomFieldKeyId)
            .ToDictionary(g => g.Key, g => g.First().InvoiceField) ?? new Dictionary<int, string?>();

        var list = new List<OctopusCustomFieldMappingVM>();

        foreach (var field in fields ?? Array.Empty<OctopusCustomFieldBO>())
        {
            list.Add(new OctopusCustomFieldMappingVM
            {
                CustomFieldKeyId = field.CustomFieldKeyId,
                TemplateCode = field.TemplateCode,
                DescriptionNl = field.DescriptionNl,
                DescriptionFr = field.DescriptionFr,
                DescriptionEn = field.DescriptionEn,
                DescriptionDe = field.DescriptionDe,
                InvoiceField = mappingByKey.TryGetValue(field.CustomFieldKeyId, out var invoiceField)
                    ? invoiceField
                    : null
            });
        }

        return list;
    }

    private static string BuildCustomFieldMappingJson(IEnumerable<OctopusCustomFieldMappingVM>? mappings)
    {
        var data = (mappings ?? Array.Empty<OctopusCustomFieldMappingVM>())
            .Where(m => m != null && m.CustomFieldKeyId > 0 && !string.IsNullOrWhiteSpace(m.InvoiceField))
            .Select(m => new OctopusCustomFieldMappingBO
            {
                CustomFieldKeyId = m.CustomFieldKeyId,
                InvoiceField = m.InvoiceField!
            })
            .ToList();

        return System.Text.Json.JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        });
    }

    private static IReadOnlyList<KeyValuePair<string, string>> GetInvoiceFieldOptions()
    {
        return new List<KeyValuePair<string, string>>
        {
            new("PublicId", "Factuurnummer"),
            new("StructuredCommOgm", "Gestructureerde mededeling"),
            new("ClientName", "Klantnaam"),
            new("VatNumber", "BTW-nummer"),
            new("VatRegime", "BTW regime"),
            new("CurrencyCode", "Valuta"),
            new("BankAccount", "Bankrekening"),
            new("HeaderDescription", "Koptekst"),
            new("Text", "Omschrijving"),
            new("ExtraInfo", "Extra info"),
            new("QrEpcPayload", "EPC QR payload"),
            new("InvoiceMode", "Factuurmodus"),
            new("Date", "Factuurdatum"),
            new("ExpirationDate", "Vervaldatum")
        };
    }
}
