using Microsoft.Extensions.Caching.Memory;
using System.Globalization;
using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ServiceCore.IncomingInvoices;

namespace CPMCore.Services.Octopus
{
    /// <summary>
    /// Instellingen van het Octopus-testdossier voor het boeken van Peppol-facturen (sectie "PeppolTest").
    /// Het wachtwoord hoort in de gebruikersgeheimen, niet in appsettings.json.
    /// </summary>
    public class PeppolTestOptions
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        /// <summary>Leeg = het enige dossier van deze login. Het dossier mag nooit het dossier van een echt facturatiebedrijf zijn.</summary>
        public string DossierNumber { get; set; } = string.Empty;
        /// <summary>Leeg = het eerste open aankoopdagboek (prefix uit Octopus:PurchaseJournalKeyPrefix).</summary>
        public string JournalKey { get; set; } = string.Empty;
    }

    public record PeppolTestJournaal(string Key, string Naam, int? LaatsteNr);

    public class PeppolTestVoorbereiding
    {
        public int InvoiceId { get; set; }
        public string Dossier { get; set; } = "";
        public UblFactuur Ubl { get; set; } = new();
        public List<BtwCodeOptie> BtwCodes { get; set; } = new();
        public List<PeppolTestJournaal> Journalen { get; set; } = new();
        public string? GekozenJournaal { get; set; }
        public int BookyearId { get; set; }
        public string BookyearOmschrijving { get; set; } = "";
        public int Periode { get; set; }
        public int VolgendNr { get; set; }
        public bool LeverancierBestaatInOctopus { get; set; }
        public bool HeeftGeheugen { get; set; }
        public List<BoekingsRegelVoorstel> Regels { get; set; } = new();
        public List<string> Opmerkingen { get; set; } = new();
    }

    public class PeppolTestBoekRegel
    {
        public string? Omschrijving { get; set; }
        public decimal Netto { get; set; }
        public decimal Btw { get; set; }
        public string? Categorie { get; set; }
        public decimal? Percentage { get; set; }
        public string? Rekening { get; set; }
        public string? BtwCode { get; set; }
    }

    public class PeppolTestBoekRequest
    {
        public int InvoiceId { get; set; }
        public string? JournalKey { get; set; }
        public bool BevestigTestdossier { get; set; }
        public List<PeppolTestBoekRegel> Regels { get; set; } = new();
        public string? User { get; set; }
    }

    public interface IPeppolTestBoekingService
    {
        /// <summary>True als login en wachtwoord van het testdossier ingesteld zijn.</summary>
        bool IsConfigured { get; }
        Task<PeppolTestVoorbereiding> VoorbereidenAsync(int invoiceId, CancellationToken ct = default);
        /// <summary>Boekt de factuur met PDF in het testdossier. Geeft een samenvatting terug (dossier, dagboek, nummer).</summary>
        Task<string> BoekAsync(PeppolTestBoekRequest request, CancellationToken ct = default);
        /// <summary>Vergeet enkel in CPM dat de factuur geboekt is, zodat ze opnieuw geboekt kan worden. In Octopus verandert niets.</summary>
        Task VergeetBoekingAsync(int invoiceId, CancellationToken ct = default);
        /// <summary>Wist wat CPM onthouden heeft over de leverancier van deze factuur.</summary>
        Task WisGeheugenAsync(int invoiceId, CancellationToken ct = default);
    }

    /// <summary>
    /// Boekt ingelezen Peppol-facturen met de PDF erbij in een apart Octopus-testdossier. Beveiligingen:
    /// enkel het ingestelde testdossier, nooit het dossier van een facturatiebedrijf; altijd met bevestiging;
    /// een factuur wordt maar één keer geboekt.
    /// </summary>
    public class PeppolTestBoekingService : IPeppolTestBoekingService
    {
        public const string RegelType = "PeppolBoeking";
        public const string StatusTest = "TEST";

        private readonly IOctopusApiClient _client;
        private readonly cpmRunningContext _db;
        private readonly PeppolTestOptions _opt;
        private readonly OctopusOptions _octopus;
        private readonly ILogger<PeppolTestBoekingService> _logger;

        public PeppolTestBoekingService(IOctopusApiClient client, cpmRunningContext db, IOptions<PeppolTestOptions> opt, IOptions<OctopusOptions> octopus, ILogger<PeppolTestBoekingService> logger, Microsoft.Extensions.Caching.Memory.IMemoryCache cache)
        {
            _client = client; _db = db; _opt = opt.Value; _octopus = octopus.Value; _logger = logger; _cache = cache;
        }

        private readonly Microsoft.Extensions.Caching.Memory.IMemoryCache _cache;

        public bool IsConfigured => !string.IsNullOrWhiteSpace(_opt.Username) && !string.IsNullOrWhiteSpace(_opt.Password);

        private sealed record Verbinding(string Auth, string Token, string Dossier);

        /// <summary>Meldt aan en controleert dat het dossier het testdossier is.</summary>
        private async Task<Verbinding> VerbindAsync(CancellationToken ct)
        {
            if (!IsConfigured) throw new InvalidOperationException("Het Octopus-testdossier is niet ingesteld (PeppolTest:Username en PeppolTest:Password).");
            var auth = await _client.AuthenticateAsync(_opt.Username, _opt.Password, ct);
            var dossiers = await _client.GetDossiersAsync(auth, ct);
            var nummers = dossiers.Select(d => d.Number).Where(n => !string.IsNullOrEmpty(n)).Select(n => n!).ToList();

            string dossier;
            if (!string.IsNullOrWhiteSpace(_opt.DossierNumber))
            {
                dossier = _opt.DossierNumber.Trim();
                if (!nummers.Contains(dossier))
                    throw new InvalidOperationException($"Dossier {dossier} staat niet bij deze login. Beschikbaar: {string.Join(", ", nummers)}.");
            }
            else if (nummers.Count == 1) dossier = nummers[0];
            else throw new InvalidOperationException($"Deze login heeft {nummers.Count} dossiers ({string.Join(", ", nummers)}). Stel PeppolTest:DossierNumber in.");

            // Harde grens: nooit boeken in het dossier van een echt facturatiebedrijf.
            if (await _db.IssuerCompany.AnyAsync(i => i.OctopusDossierNumber == dossier, ct))
                throw new InvalidOperationException($"Dossier {dossier} is het dossier van een facturatiebedrijf. Boeken is enkel toegestaan in een apart testdossier.");

            var token = (await _client.GetDossierTokenAsync(auth, dossier, ct)).Token;
            return new Verbinding(auth, token, dossier);
        }

        private async Task<(IncommingInvoices Inv, UblFactuur Ubl, byte[]? Pdf, string? PdfNaam)> LaadAsync(int id, CancellationToken ct)
        {
            var inv = await _db.IncommingInvoices.FirstOrDefaultAsync(i => i.Id == id, ct)
                ?? throw new InvalidOperationException("Document niet gevonden.");
            var atts = await _db.IncomingInvoiceAttachments.Where(a => a.IncomingInvoiceId == id).ToListAsync(ct);
            var ublAtt = atts.FirstOrDefault(a => a.AttachmentType == "UBL" && a.Content != null)
                ?? throw new InvalidOperationException("Dit document heeft geen UBL-bestand. Enkel ingelezen Peppol-facturen kunnen zo geboekt worden.");
            var ubl = UblInvoiceParser.Parse(ublAtt.Content);
            var pdf = atts.FirstOrDefault(a => a.AttachmentType == "PDF" && a.Content != null);
            return (inv, ubl, pdf?.Content, pdf?.FileName);
        }

        private async Task<(LeverancierBoekingsGeheugen? Geheugen, InvoiceSupplierRule? Regel)> GeheugenAsync(IncommingInvoices inv, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(inv.SupplierVatNumber)) return (null, null);
            var regel = await _db.InvoiceSupplierRule.FirstOrDefaultAsync(r => r.RuleType == RegelType
                && r.SupplierVatNumber == inv.SupplierVatNumber && r.IssuerCompanyId == inv.IssuerCompanyId, ct);
            return (LeverancierBoekingsGeheugen.FromJson(regel?.Notes), regel);
        }

        private static string GeenBoekjaar(DateOnly datum, System.Collections.Generic.IEnumerable<OctopusBookyearItem> jaren)
        {
            var lijst = jaren?.Select(j => $"{j.StartDate:dd/MM/yyyy}–{j.EndDate:dd/MM/yyyy}" + (j.Closed ? " (afgesloten)" : "")).ToList() ?? new();
            return $"Geen open boekjaar in het testdossier voor {datum:dd/MM/yyyy}. "
                + (lijst.Count == 0 ? "Het testdossier heeft nog geen boekjaren. " : "Gevonden boekjaren: " + string.Join(", ", lijst) + ". ")
                + "Maak in Octopus een boekjaar aan dat deze datum omvat (CPM maakt zelf geen boekjaren aan).";
        }

        public async Task<PeppolTestVoorbereiding> VoorbereidenAsync(int invoiceId, CancellationToken ct = default)
        {
            var (inv, ubl, _, _) = await LaadAsync(invoiceId, ct);
            var v = await VerbindAsync(ct);
            var datum = ubl.Factuurdatum ?? inv.Date;

            var jaren = await _client.GetBookyearsAsync(v.Auth, v.Token, v.Dossier, ct);
            var jaar = jaren.FirstOrDefault(j => !j.Closed && DateOnly.FromDateTime(j.StartDate) <= datum && datum <= DateOnly.FromDateTime(j.EndDate))
                ?? throw new InvalidOperationException(GeenBoekjaar(datum, jaren));
            var periode = jaar.Periods.FirstOrDefault(p => DateOnly.FromDateTime(p.StartDate) <= datum && datum <= DateOnly.FromDateTime(p.EndDate))
                ?? throw new InvalidOperationException($"Geen boekhoudperiode voor {datum:dd/MM/yyyy} in het testdossier.");

            var prefix = _octopus.PurchaseJournalKeyPrefix ?? "";
            var journalen = (await _client.GetJournalsAsync(v.Auth, v.Token, jaar.BookyearKey!.Id, v.Dossier, ct))
                .Where(j => !j.Closed && !string.IsNullOrWhiteSpace(j.JournalKey) && (prefix == "" || j.JournalKey!.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
                .Select(j => new PeppolTestJournaal(j.JournalKey!, j.Name ?? j.JournalKey!, j.LastBookedDocumentNr))
                .ToList();
            if (journalen.Count == 0) throw new InvalidOperationException($"Geen open aankoopdagboek (begint met '{prefix}') in het testdossier.");
            var gekozen = journalen.FirstOrDefault(j => j.Key == _opt.JournalKey) ?? journalen[0];

            // Octopus laat voor btw-codes maar 2 oproepen per dag toe: de lijst van het dossier bewaren we 24 uur in het geheugen.
            var ruweCodes = await _cache.GetOrCreateAsync($"peppoltest-btwcodes-{v.Dossier}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24);
                return await _client.GetVatCodesAsync(v.Auth, v.Token, v.Dossier, ct);
            }) ?? Array.Empty<OctopusVatCodeItem>();
            var codes = ruweCodes
                .Where(c => !string.IsNullOrWhiteSpace(c.Code))
                .Select(c => new BtwCodeOptie(c.Code!, c.Description ?? c.Code!, c.AfgeleidPercentage() ?? 0m, c.Type))
                .OrderBy(c => c.Code, StringComparer.Ordinal).ToList();

            var relatie = string.IsNullOrWhiteSpace(inv.SupplierVatNumber) ? null
                : await _client.FindRelationAsync(v.Token, v.Dossier, new OctopusRelationLookup { VatNumber = FormatBtw(inv.SupplierVatNumber) }, ct);
            var (geheugen, _) = await GeheugenAsync(inv, ct);
            // Leren per dossier: wat deze leverancier in het dossier van het facturatiebedrijf van de factuur gewoonlijk krijgt.
            var historiek = inv.IssuerCompanyId.HasValue
                ? await BoekingsGeschiedenisLezer.LeesAsync(_db, inv.IssuerCompanyId.Value, inv.CompanyId, ct)
                : BoekingsGeschiedenis.Leeg;
            var dossierNaam = inv.IssuerCompanyId.HasValue
                ? await _db.IssuerCompany.AsNoTracking().Where(c => c.Id == inv.IssuerCompanyId.Value).Select(c => c.Name).FirstOrDefaultAsync(ct)
                : null;

            var vm = new PeppolTestVoorbereiding
            {
                InvoiceId = invoiceId, Dossier = v.Dossier, Ubl = ubl, BtwCodes = codes, Journalen = journalen,
                GekozenJournaal = gekozen.Key, BookyearId = jaar.BookyearKey!.Id, BookyearOmschrijving = jaar.BookyearDescription ?? "",
                Periode = periode.BookyearPeriod, VolgendNr = (gekozen.LaatsteNr ?? 0) + 1,
                LeverancierBestaatInOctopus = ZelfdeBtw(relatie, FormatBtw(inv.SupplierVatNumber)), HeeftGeheugen = geheugen != null,
                Regels = PeppolBoekingsVoorstel.Maak(ubl, codes, geheugen, historiek, dossierNaam).ToList()
            };
            if (ubl.IsCreditnota) vm.Opmerkingen.Add("Creditnota: de bedragen worden negatief geboekt.");
            if (!ZelfdeBtw(relatie, FormatBtw(inv.SupplierVatNumber))) vm.Opmerkingen.Add("De leverancier bestaat nog niet in het testdossier en wordt bij het boeken aangemaakt.");
            // Technische hulp: welke velden Octopus bij een btw-code meegeeft (voor het afleiden van het percentage).
            var extraVelden = ruweCodes.Where(c => c.Extra != null).SelectMany(c => c.Extra!.Keys).Distinct().OrderBy(k => k).ToList();
            vm.Opmerkingen.Add(extraVelden.Count == 0
                ? "Technisch: Octopus geeft bij de btw-codes enkel code, omschrijving, type en basispercentage mee; het percentage van medecontractantcodes wordt dan uit de naam afgeleid."
                : "Technisch: Octopus geeft bij de btw-codes ook deze velden mee: " + string.Join(", ", extraVelden) + ".");
            if (historiek.AantalRegels == 0)
                vm.Opmerkingen.Add("Van deze leverancier zijn er in CPM nog geen boekingen uit het dossier van het facturatiebedrijf. Draai de Octopus-synchronisatie (met een vroege 'vanaf datum') om de rekening en btw-code te laten voorstellen.");
            vm.Opmerkingen.AddRange(ubl.Waarschuwingen);
            return vm;
        }

        public async Task<string> BoekAsync(PeppolTestBoekRequest r, CancellationToken ct = default)
        {
            if (!r.BevestigTestdossier) throw new InvalidOperationException("Bevestig eerst dat je in het testdossier wil boeken.");
            var (inv, ubl, pdf, pdfNaam) = await LaadAsync(r.InvoiceId, ct);
            if (inv.OctopusBookedAt != null)
                throw new InvalidOperationException($"Deze factuur is al geboekt (dagboek {inv.OctopusJournalKey}, nr {inv.OctopusDocumentSequenceNr}). Vergeet de boeking eerst als je ze opnieuw wil boeken.");
            if (r.Regels.Count == 0) throw new InvalidOperationException("Er zijn geen boekingsregels.");

            var teken = ubl.IsCreditnota ? -1m : 1m;
            var lijnen = new List<OctopusBuySellBookingLineServiceData>();
            foreach (var l in r.Regels)
            {
                if (!int.TryParse(l.Rekening?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var rekening) || rekening <= 0)
                    throw new InvalidOperationException($"Geef een rekeningnummer in voor '{l.Omschrijving}'.");
                if (string.IsNullOrWhiteSpace(l.BtwCode))
                    throw new InvalidOperationException($"Kies een btw-code voor '{l.Omschrijving}'.");
                lijnen.Add(new OctopusBuySellBookingLineServiceData
                {
                    // Octopus: bij een creditnota is enkel het totaal negatief; de bedragen op de regels blijven positief.
                    AccountKey = rekening, BaseAmount = l.Netto, VatCodeKey = l.BtwCode, VatAmount = l.Btw,
                    Comment = Kort(l.Omschrijving, 100), VatRecupPercentage = 100m
                });
            }
            var som = lijnen.Sum(x => x.BaseAmount + x.VatAmount);
            if (Math.Abs(som - ubl.Totaal) > 0.01m)
                throw new InvalidOperationException($"De boekingsregels tellen op tot {som:0.00}, maar het factuurtotaal is {ubl.Totaal:0.00}. Pas de bedragen aan.");

            var v = await VerbindAsync(ct);
            var datum = ubl.Factuurdatum ?? inv.Date;
            var jaren2 = await _client.GetBookyearsAsync(v.Auth, v.Token, v.Dossier, ct);
            var jaar = jaren2
                .FirstOrDefault(j => !j.Closed && DateOnly.FromDateTime(j.StartDate) <= datum && datum <= DateOnly.FromDateTime(j.EndDate))
                ?? throw new InvalidOperationException(GeenBoekjaar(datum, jaren2));
            var periode = jaar.Periods.FirstOrDefault(p => DateOnly.FromDateTime(p.StartDate) <= datum && datum <= DateOnly.FromDateTime(p.EndDate))
                ?? throw new InvalidOperationException($"Geen boekhoudperiode voor {datum:dd/MM/yyyy}.");
            var journaal = (await _client.GetJournalsAsync(v.Auth, v.Token, jaar.BookyearKey!.Id, v.Dossier, ct))
                .FirstOrDefault(j => j.JournalKey == r.JournalKey && !j.Closed)
                ?? throw new InvalidOperationException($"Dagboek '{r.JournalKey}' is niet beschikbaar in het testdossier.");
            var nr = (journaal.LastBookedDocumentNr ?? 0) + 1;

            var (relatieId, relatieExtern, relatieInfo) = await ZorgVoorLeverancierAsync(v, inv, ubl, lijnen.Select(x => x.AccountKey).FirstOrDefault(), ct);

            var payload = new OctopusBuySellBookingAndAttachmentRequest
            {
                BuySellBookingServiceData = new OctopusBuySellBookingServiceData
                {
                    BookyearKey = new OctopusBookyearKeyRef { Id = jaar.BookyearKey.Id },
                    JournalKey = journaal.JournalKey, DocumentSequenceNr = nr,
                    // Zoals bij de verkoopfacturen: zowel de sleutel als het externe relatienummer meegeven, anders blijft de relatie op de boeking leeg.
                    RelationIdentificationServiceData = new OctopusRelationIdentificationServiceData { RelationKey = new OctopusRelationKeyRef { Id = relatieId }, ExternalRelationId = relatieExtern },
                    BookyearPeriodeNr = periode.BookyearPeriod, DocumentDate = datum, ExpiryDate = ubl.Vervaldatum ?? datum,
                    Comment = Kort($"{ubl.Nummer} {ubl.BetalingsMededeling} {ubl.LeverancierNaam}".Replace("  ", " ").Trim(), 100), OrderReference = Kort(ubl.BestelReferentie, 50), Reference = Kort(ubl.Nummer, 50),
                    Amount = teken * ubl.Totaal, CurrencyCode = ubl.Valuta, ExchangeRate = 1m, BookingLines = lijnen, PaymentMethod = 0
                }
            };
            if (pdf != null)
                payload.Attachments.Add(new OctopusAttachmentItem { FileName = pdfNaam ?? (ubl.Nummer + ".pdf"), FileData = Convert.ToBase64String(pdf) });

            // Eerst vastleggen dat we een poging doen: zo kan een mislukte of onduidelijke poging nooit ongemerkt dubbel geboekt worden.
            inv.OctopusBookingStatus = "TEST-BEZIG";
            inv.OctopusBookyearId = jaar.BookyearKey.Id; inv.OctopusJournalKey = journaal.JournalKey; inv.OctopusDocumentSequenceNr = nr;
            await _db.SaveChangesAsync(ct);
            try
            {
                if (!await _client.CreateBuySellBookingAsync(v.Token, v.Dossier, payload, ct))
                    throw new InvalidOperationException("Octopus gaf geen bevestiging terug.");
            }
            catch
            {
                inv.OctopusBookingStatus = "TEST-MISLUKT";
                await _db.SaveChangesAsync(CancellationToken.None);
                throw;
            }

            inv.OctopusBookedAt = DateTime.UtcNow; inv.OctopusBookedBy = r.User; inv.OctopusBookingStatus = StatusTest;
            inv.OctopusSupplierRelationKey = relatieId;
            inv.Notes = (inv.Notes == null ? "" : inv.Notes + "\n") + $"Testboeking in Octopus-dossier {v.Dossier}, dagboek {journaal.JournalKey}, nr {nr}.";
            await BewaarGeheugenAsync(inv, ubl, r, ct);
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Peppol-factuur {Id} geboekt in testdossier {Dossier}, dagboek {Journal}, nr {Nr} door {User}.", inv.Id, v.Dossier, journaal.JournalKey, nr, r.User);
            return $"Geboekt in testdossier {v.Dossier}, dagboek {journaal.JournalKey}, nummer {nr}. Relatie: {relatieInfo}.";
        }

        private static string Cijfers(string? s) => new string((s ?? "").Where(char.IsDigit).ToArray());

        /// <summary>Alleen een relatie die echt dezelfde btw heeft telt: een zoekopdracht die niets filtert, mag nooit een willekeurige relatie opleveren.</summary>
        private static bool ZelfdeBtw(OctopusRelation? r, string? btw)
            => r != null && Cijfers(btw).Length >= 9 && Cijfers(r.VatNr).EndsWith(Cijfers(btw)[^9..], StringComparison.Ordinal);

        private static string Beschrijf(OctopusRelation r, int id)
            => $"{(string.IsNullOrWhiteSpace(r.Name) ? "?" : r.Name)} (sleutel {id}, btw {r.VatNr ?? "—"}, actief: {(r.Active ? "ja" : "nee")}, leverancier: {(r.Supplier ? "ja" : "nee")}, klant: {(r.Client ? "ja" : "nee")}, leveranciersrekening: {(r.DefaultBookingAccountSupplier is > 0 ? r.DefaultBookingAccountSupplier.ToString() : "niet ingesteld")}, extern nr {r.RelationIdentificationServiceData?.ExternalRelationId?.ToString() ?? "—"})";

        /// <summary>Zoekt de leverancier in het testdossier op btw-nummer; bestaat ze niet, dan wordt ze aangemaakt en opnieuw opgezocht. De boeking krijgt pas een relatie die Octopus bevestigd heeft.</summary>
        private async Task<(int Id, int Extern, string Info)> ZorgVoorLeverancierAsync(Verbinding v, IncommingInvoices inv, UblFactuur ubl, int rekening, CancellationToken ct)
        {
            var btw = FormatBtw(inv.SupplierVatNumber);
            if (btw == null) throw new InvalidOperationException("Deze factuur heeft geen btw-nummer van de leverancier; een relatie in het testdossier is dan niet te bepalen.");

            async Task<OctopusRelation?> ZoekAsync()
            {
                var gevonden = await _client.FindRelationAsync(v.Token, v.Dossier, new OctopusRelationLookup { VatNumber = btw }, ct);
                return ZelfdeBtw(gevonden, btw) && gevonden!.RelationIdentificationServiceData?.RelationKey?.Id > 0 ? gevonden : null;
            }

            var rel = await ZoekAsync();
            if (rel != null)
            {
                var gid = rel.RelationIdentificationServiceData!.RelationKey!.Id!.Value;
                return (gid, rel.RelationIdentificationServiceData.ExternalRelationId ?? 0, Beschrijf(rel, gid) + ", bestond al");
            }

            var cijfers = Cijfers(inv.SupplierVatNumber);
            var extern_ = OctopusExternalRelationIds.CompanyOffset + (int)(long.TryParse(cijfers, out var n) ? n % 900_000_000L : 0L);
            var land = (inv.SupplierVatNumber ?? "BE").Length >= 2 && char.IsLetter(inv.SupplierVatNumber![0]) ? inv.SupplierVatNumber[..2] : "BE";
            await _client.UpsertRelationAsync(v.Token, v.Dossier, new OctopusRelationRequest
            {
                RelationIdentificationServiceData = new OctopusRelationIdentificationData { ExternalRelationId = extern_ },
                Name = ZonderVennootschapsvorm(inv.SupplierName), Firstname = ZonderVennootschapsvorm(inv.SupplierName), Supplier = true, Client = false, Active = true,
                VatNr = btw, Country = string.IsNullOrWhiteSpace(ubl.LeverancierLand) ? land : ubl.LeverancierLand!.Trim().ToUpperInvariant(), CurrencyCode = ubl.Valuta ?? "EUR",
                IbanAccountNr = ubl.LeverancierIban, BicCode = ubl.LeverancierBic,
                StreetAndNr = ubl.LeverancierStraat, PostalCode = ubl.LeverancierPostcode, City = ubl.LeverancierPlaats,
                Email = ubl.LeverancierEmail, Telephone = ubl.LeverancierTelefoon,
                CorporationType = VennootschapsvormUitNaam(inv.SupplierName),
                VatType = land == "BE" ? 1 : 4, DefaultBookingAccountClient = 0,
                // De rekening die je bij het boeken bevestigde, wordt de standaardrekening van de leverancier (Octopus: "Automatische boeking als leverancier").
                DefaultBookingAccountSupplier = rekening > 0 ? rekening : 0, SupplierPaymentMethod = 0
            }, ct);

            // Pas boeken als Octopus de nieuwe relatie ook teruggeeft.
            rel = await ZoekAsync();
            if (rel == null)
                throw new InvalidOperationException($"De leverancier werd naar het testdossier gestuurd (btw {btw}, extern nr {extern_}), maar Octopus geeft ze bij het opzoeken niet terug. Er is niet geboekt. Controleer in Octopus onder Relaties of ze bestaat.");
            var id = rel.RelationIdentificationServiceData!.RelationKey!.Id!.Value;
            return (id, rel.RelationIdentificationServiceData.ExternalRelationId ?? extern_, Beschrijf(rel, id) + ", nieuw aangemaakt");
        }

        /// <summary>Leest de vennootschapsvorm uit het laatste woord van de naam (Bv, NV, Bvba, VZW, ...); onbekend = niets meesturen.</summary>
        internal static int? VennootschapsvormUitNaam(string? naam)
        {
            var laatste = (naam ?? "").Trim().TrimEnd('.', ',').Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault()?.Replace(".", "").ToUpperInvariant();
            return laatste switch
            {
                "BV" => 9, "BVBA" => 2, "NV" => 1, "CVBA" => 3, "CVOA" => 4, "VOF" => 7, "VZW" => 8,
                "GMBH" => 11, "LTD" => 16, "SRL" => 21, "INC" => 19, _ => null
            };
        }

        /// <summary>Naam zonder de vennootschapsvorm achteraan (die gaat apart naar Octopus); bij een onbekende vorm blijft de naam ongewijzigd.</summary>
        internal static string ZonderVennootschapsvorm(string? naam)
        {
            var n = (naam ?? "").Trim();
            if (VennootschapsvormUitNaam(n) == null) return n;
            var i = n.TrimEnd('.', ',').LastIndexOf(' ');
            return i > 0 ? n[..i].TrimEnd(',', ' ') : n;
        }

        /// <summary>Onthoudt de bevestigde rekening en btw-codes zodat de volgende factuur van deze leverancier ze meteen voorgesteld krijgt.</summary>
        private async Task BewaarGeheugenAsync(IncommingInvoices inv, UblFactuur ubl, PeppolTestBoekRequest r, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(inv.SupplierVatNumber)) return;
            var (geheugen, regel) = await GeheugenAsync(inv, ct);
            geheugen ??= new LeverancierBoekingsGeheugen();
            geheugen.Rekening = r.Regels.Select(x => x.Rekening).FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? geheugen.Rekening;
            foreach (var l in r.Regels.Where(x => !string.IsNullOrWhiteSpace(x.BtwCode)))
                geheugen.Btw[PeppolBoekingsVoorstel.Sleutel(l.Categorie, l.Percentage)] = l.BtwCode!;
            if (regel == null)
            {
                _db.InvoiceSupplierRule.Add(new InvoiceSupplierRule
                {
                    IssuerCompanyId = inv.IssuerCompanyId, SupplierVatNumber = inv.SupplierVatNumber, RuleType = RegelType,
                    // Bewust géén DefaultAccountingCode: de gewone boekingsvoorstellen mogen deze regel niet als algemene regel zien.
                    Notes = geheugen.ToJson(), CreatedAt = DateTime.UtcNow, CreatedBy = r.User, IsActive = true
                });
            }
            else regel.Notes = geheugen.ToJson();
        }

        public async Task VergeetBoekingAsync(int invoiceId, CancellationToken ct = default)
        {
            var inv = await _db.IncommingInvoices.FirstOrDefaultAsync(i => i.Id == invoiceId, ct) ?? throw new InvalidOperationException("Document niet gevonden.");
            if (inv.OctopusBookingStatus == null || !inv.OctopusBookingStatus.StartsWith("TEST", StringComparison.Ordinal))
                throw new InvalidOperationException("Dit document heeft geen testboeking.");
            inv.Notes = (inv.Notes == null ? "" : inv.Notes + "\n") + $"Testboeking (dagboek {inv.OctopusJournalKey}, nr {inv.OctopusDocumentSequenceNr}) vergeten in CPM; in Octopus staat ze nog.";
            inv.OctopusBookedAt = null; inv.OctopusBookedBy = null; inv.OctopusBookingStatus = null;
            inv.OctopusBookyearId = null; inv.OctopusJournalKey = null; inv.OctopusDocumentSequenceNr = null;
            await _db.SaveChangesAsync(ct);
        }

        public async Task WisGeheugenAsync(int invoiceId, CancellationToken ct = default)
        {
            var inv = await _db.IncommingInvoices.AsNoTracking().FirstOrDefaultAsync(i => i.Id == invoiceId, ct) ?? throw new InvalidOperationException("Document niet gevonden.");
            var regels = await _db.InvoiceSupplierRule.Where(r => r.RuleType == RegelType && r.SupplierVatNumber == inv.SupplierVatNumber && r.IssuerCompanyId == inv.IssuerCompanyId).ToListAsync(ct);
            _db.InvoiceSupplierRule.RemoveRange(regels);
            await _db.SaveChangesAsync(ct);
        }

        private static string? Kort(string? s, int max) => s == null ? null : (s.Length <= max ? s : s[..max]);

        /// <summary>BE0657812725 wordt BE0657.812.725, zoals de rest van CPM het naar Octopus stuurt.</summary>
        private static string? FormatBtw(string? btw)
        {
            if (string.IsNullOrWhiteSpace(btw)) return null;
            var cijfers = new string(btw.Where(char.IsDigit).ToArray());
            if (cijfers.Length >= 10)
            {
                var d = cijfers[^10..];
                var land = char.IsLetter(btw.Trim()[0]) && btw.Trim().Length >= 2 ? btw.Trim()[..2].ToUpperInvariant() : "BE";
                return $"{land}{d[..4]}.{d.Substring(4, 3)}.{d.Substring(7, 3)}";
            }
            return btw.Trim();
        }
    }
}
