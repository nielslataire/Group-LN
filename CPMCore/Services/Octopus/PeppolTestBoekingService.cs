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

        public PeppolTestBoekingService(IOctopusApiClient client, cpmRunningContext db, IOptions<PeppolTestOptions> opt, IOptions<OctopusOptions> octopus, ILogger<PeppolTestBoekingService> logger)
        {
            _client = client; _db = db; _opt = opt.Value; _octopus = octopus.Value; _logger = logger;
        }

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

        public async Task<PeppolTestVoorbereiding> VoorbereidenAsync(int invoiceId, CancellationToken ct = default)
        {
            var (inv, ubl, _, _) = await LaadAsync(invoiceId, ct);
            var v = await VerbindAsync(ct);
            var datum = ubl.Factuurdatum ?? inv.Date;

            var jaren = await _client.GetBookyearsAsync(v.Auth, v.Token, v.Dossier, ct);
            var jaar = jaren.FirstOrDefault(j => !j.Closed && DateOnly.FromDateTime(j.StartDate) <= datum && datum <= DateOnly.FromDateTime(j.EndDate))
                ?? throw new InvalidOperationException($"Geen open boekjaar in het testdossier voor {datum:dd/MM/yyyy}.");
            var periode = jaar.Periods.FirstOrDefault(p => DateOnly.FromDateTime(p.StartDate) <= datum && datum <= DateOnly.FromDateTime(p.EndDate))
                ?? throw new InvalidOperationException($"Geen boekhoudperiode voor {datum:dd/MM/yyyy} in het testdossier.");

            var prefix = _octopus.PurchaseJournalKeyPrefix ?? "";
            var journalen = (await _client.GetJournalsAsync(v.Auth, v.Token, jaar.BookyearKey!.Id, v.Dossier, ct))
                .Where(j => !j.Closed && !string.IsNullOrWhiteSpace(j.JournalKey) && (prefix == "" || j.JournalKey!.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
                .Select(j => new PeppolTestJournaal(j.JournalKey!, j.Name ?? j.JournalKey!, j.LastBookedDocumentNr))
                .ToList();
            if (journalen.Count == 0) throw new InvalidOperationException($"Geen open aankoopdagboek (begint met '{prefix}') in het testdossier.");
            var gekozen = journalen.FirstOrDefault(j => j.Key == _opt.JournalKey) ?? journalen[0];

            var codes = (await _client.GetVatCodesAsync(v.Auth, v.Token, v.Dossier, ct))
                .Where(c => !string.IsNullOrWhiteSpace(c.Code))
                .Select(c => new BtwCodeOptie(c.Code!, c.Description ?? c.Code!, c.BasePercentage, c.Type))
                .OrderBy(c => c.Code, StringComparer.Ordinal).ToList();

            var relatie = string.IsNullOrWhiteSpace(inv.SupplierVatNumber) ? null
                : await _client.FindRelationAsync(v.Token, v.Dossier, new OctopusRelationLookup { VatNumber = FormatBtw(inv.SupplierVatNumber) }, ct);
            var (geheugen, _) = await GeheugenAsync(inv, ct);

            var vm = new PeppolTestVoorbereiding
            {
                InvoiceId = invoiceId, Dossier = v.Dossier, Ubl = ubl, BtwCodes = codes, Journalen = journalen,
                GekozenJournaal = gekozen.Key, BookyearId = jaar.BookyearKey!.Id, BookyearOmschrijving = jaar.BookyearDescription ?? "",
                Periode = periode.BookyearPeriod, VolgendNr = (gekozen.LaatsteNr ?? 0) + 1,
                LeverancierBestaatInOctopus = relatie != null, HeeftGeheugen = geheugen != null,
                Regels = PeppolBoekingsVoorstel.Maak(ubl, codes, geheugen).ToList()
            };
            if (ubl.IsCreditnota) vm.Opmerkingen.Add("Creditnota: de bedragen worden negatief geboekt.");
            if (relatie == null) vm.Opmerkingen.Add("De leverancier bestaat nog niet in het testdossier en wordt bij het boeken aangemaakt.");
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
                    AccountKey = rekening, BaseAmount = teken * l.Netto, VatCodeKey = l.BtwCode, VatAmount = teken * l.Btw,
                    Comment = Kort(l.Omschrijving, 100), VatRecupPercentage = 100m
                });
            }
            var som = lijnen.Sum(x => x.BaseAmount + x.VatAmount);
            if (Math.Abs(som - teken * ubl.Totaal) > 0.01m)
                throw new InvalidOperationException($"De boekingsregels tellen op tot {som:0.00}, maar het factuurtotaal is {teken * ubl.Totaal:0.00}. Pas de bedragen aan.");

            var v = await VerbindAsync(ct);
            var datum = ubl.Factuurdatum ?? inv.Date;
            var jaar = (await _client.GetBookyearsAsync(v.Auth, v.Token, v.Dossier, ct))
                .FirstOrDefault(j => !j.Closed && DateOnly.FromDateTime(j.StartDate) <= datum && datum <= DateOnly.FromDateTime(j.EndDate))
                ?? throw new InvalidOperationException($"Geen open boekjaar in het testdossier voor {datum:dd/MM/yyyy}.");
            var periode = jaar.Periods.FirstOrDefault(p => DateOnly.FromDateTime(p.StartDate) <= datum && datum <= DateOnly.FromDateTime(p.EndDate))
                ?? throw new InvalidOperationException($"Geen boekhoudperiode voor {datum:dd/MM/yyyy}.");
            var journaal = (await _client.GetJournalsAsync(v.Auth, v.Token, jaar.BookyearKey!.Id, v.Dossier, ct))
                .FirstOrDefault(j => j.JournalKey == r.JournalKey && !j.Closed)
                ?? throw new InvalidOperationException($"Dagboek '{r.JournalKey}' is niet beschikbaar in het testdossier.");
            var nr = (journaal.LastBookedDocumentNr ?? 0) + 1;

            var relatieId = await ZorgVoorLeverancierAsync(v, inv, ubl, ct);

            var payload = new OctopusBuySellBookingAndAttachmentRequest
            {
                BuySellBookingServiceData = new OctopusBuySellBookingServiceData
                {
                    BookyearKey = new OctopusBookyearKeyRef { Id = jaar.BookyearKey.Id },
                    JournalKey = journaal.JournalKey, DocumentSequenceNr = nr,
                    RelationIdentificationServiceData = new OctopusRelationIdentificationServiceData { RelationKey = new OctopusRelationKeyRef { Id = relatieId } },
                    BookyearPeriodeNr = periode.BookyearPeriod, DocumentDate = datum, ExpiryDate = ubl.Vervaldatum ?? datum,
                    Comment = Kort($"{ubl.LeverancierNaam} {ubl.Nummer}", 100), OrderReference = Kort(ubl.BestelReferentie, 50), Reference = Kort(ubl.Nummer, 50),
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
            return $"Geboekt in testdossier {v.Dossier}, dagboek {journaal.JournalKey}, nummer {nr}.";
        }

        private async Task<int> ZorgVoorLeverancierAsync(Verbinding v, IncommingInvoices inv, UblFactuur ubl, CancellationToken ct)
        {
            var btw = FormatBtw(inv.SupplierVatNumber);
            OctopusRelation? rel = btw == null ? null : await _client.FindRelationAsync(v.Token, v.Dossier, new OctopusRelationLookup { VatNumber = btw }, ct);
            if (rel == null && !string.IsNullOrWhiteSpace(inv.SupplierName))
                rel = await _client.FindRelationAsync(v.Token, v.Dossier, new OctopusRelationLookup { Name = inv.SupplierName }, ct);
            var id = rel?.RelationIdentificationServiceData?.RelationKey?.Id;
            if (id > 0) return id.Value;

            var cijfers = new string((inv.SupplierVatNumber ?? "").Where(char.IsDigit).ToArray());
            var extern_ = OctopusExternalRelationIds.CompanyOffset + (int)(long.TryParse(cijfers, out var n) ? n % 900_000_000L : 0L);
            var land = (inv.SupplierVatNumber ?? "BE").Length >= 2 && char.IsLetter(inv.SupplierVatNumber![0]) ? inv.SupplierVatNumber[..2] : "BE";
            var aangemaakt = await _client.UpsertRelationAsync(v.Token, v.Dossier, new OctopusRelationRequest
            {
                RelationIdentificationServiceData = new OctopusRelationIdentificationData { ExternalRelationId = extern_ },
                Name = inv.SupplierName, Firstname = inv.SupplierName, Supplier = true, Client = false, Active = true,
                VatNr = btw, Country = land, CurrencyCode = "EUR", IbanAccountNr = ubl.LeverancierIban,
                VatType = land == "BE" ? 1 : 4, DefaultBookingAccountClient = 0, DefaultBookingAccountSupplier = 0, SupplierPaymentMethod = 0
            }, ct);
            id = aangemaakt?.RelationIdentificationServiceData?.RelationKey?.Id;
            if (!(id > 0) && btw != null)
                id = (await _client.FindRelationAsync(v.Token, v.Dossier, new OctopusRelationLookup { VatNumber = btw }, ct))?.RelationIdentificationServiceData?.RelationKey?.Id;
            return id > 0 ? id.Value : throw new InvalidOperationException("De leverancier kon niet in het testdossier aangemaakt worden.");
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
