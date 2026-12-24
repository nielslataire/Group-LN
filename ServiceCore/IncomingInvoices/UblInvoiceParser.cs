using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace ServiceCore.IncomingInvoices
{
    /// <summary>Een bijlage die in de UBL zit (meestal de PDF van de factuur, base64 ingebed).</summary>
    public sealed record UblBijlage(string FileName, string ContentType, byte[] Content);

    /// <summary>Eén onderdeel van het btw-overzicht: categorie (S, AE, E, Z...), percentage, grondslag en btw-bedrag.</summary>
    public sealed record UblBtwDeel(string? Categorie, decimal? Percentage, decimal Grondslag, decimal Bedrag, string? Reden);

    public sealed record UblRegel(string Omschrijving, decimal? Aantal, decimal Netto, decimal? BtwPercentage, string? BtwCategorie);

    /// <summary>Wat uit een Peppol-factuur of -creditnota (UBL, BIS Billing 3.0) gelezen wordt.</summary>
    public sealed class UblFactuur
    {
        /// <summary>"Invoice" of "CreditNote".</summary>
        public string DocumentType { get; set; } = "Invoice";
        public string? Nummer { get; set; }
        public DateOnly? Factuurdatum { get; set; }
        public DateOnly? Vervaldatum { get; set; }
        public string Valuta { get; set; } = "EUR";
        public string? LeverancierNaam { get; set; }
        public string? LeverancierBtw { get; set; }
        public string? LeverancierIban { get; set; }
        public string? LeverancierBic { get; set; }
        public string? LeverancierStraat { get; set; }
        public string? LeverancierPostcode { get; set; }
        public string? LeverancierPlaats { get; set; }
        /// <summary>Landcode van de leverancier (ISO, bv. BE).</summary>
        public string? LeverancierLand { get; set; }
        public string? LeverancierEmail { get; set; }
        public string? LeverancierTelefoon { get; set; }
        public string? KlantNaam { get; set; }
        public string? KlantBtw { get; set; }
        public string? BestelReferentie { get; set; }
        public string? BetalingsMededeling { get; set; }
        /// <summary>Bij een creditnota: het nummer van de factuur waarop ze slaat.</summary>
        public string? VerwijstNaarFactuur { get; set; }
        /// <summary>Creditnota (root CreditNote of type code 381). Bedragen blijven positief zoals in het bestand.</summary>
        public bool IsCreditnota { get; set; }
        /// <summary>Verlegging van heffing (btw-categorie AE): de leverancier rekent geen btw aan.</summary>
        public bool Verlegging { get; set; }
        /// <summary>Wat nog te betalen valt (kan lager zijn dan het totaal bij voorschotten).</summary>
        public decimal TeBetalen { get; set; }
        public string? Opmerking { get; set; }
        public decimal Netto { get; set; }
        public decimal Btw { get; set; }
        public decimal Totaal { get; set; }
        public List<UblRegel> Regels { get; } = new();
        public List<UblBijlage> Bijlagen { get; } = new();
        public List<UblBtwDeel> BtwOverzicht { get; } = new();
        /// <summary>Dingen die niet kloppen of ontbreken; het bestand wordt toch ingelezen.</summary>
        public List<string> Waarschuwingen { get; } = new();

        /// <summary>De PDF van de factuur, als ze ingebed zit.</summary>
        public UblBijlage? Pdf => Bijlagen.FirstOrDefault(b => b.ContentType.Contains("pdf", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Leest een UBL 2.1 factuur of creditnota (zoals Peppol BIS Billing 3.0 ze verstuurt). Werkt op lokale elementnamen, dus onafhankelijk van de prefixen.</summary>
    public static class UblInvoiceParser
    {
        public static UblFactuur Parse(byte[] xml)
        {
            if (xml == null || xml.Length == 0) throw new ArgumentException("Leeg bestand.", nameof(xml));
            using var ms = new MemoryStream(xml);
            return Parse(XDocument.Load(ms));
        }

        public static UblFactuur Parse(string xml) => Parse(XDocument.Parse(xml));

        public static UblFactuur Parse(XDocument doc)
        {
            var root = doc.Root ?? throw new FormatException("Geen XML-inhoud.");
            // Peppol-envelop (StandardBusinessDocument): de factuur zit er dan in.
            if (!IsDocument(root))
                root = root.Descendants().FirstOrDefault(IsDocument)
                       ?? throw new FormatException($"Geen UBL-factuur of -creditnota (root element '{doc.Root.Name.LocalName}').");
            var type = root.Name.LocalName;

            var f = new UblFactuur { DocumentType = type };
            f.Nummer = Text(root, "ID");
            f.Factuurdatum = Datum(Text(root, "IssueDate"));
            f.Valuta = Text(root, "DocumentCurrencyCode") ?? "EUR";
            var notes = root.Elements().Where(e => e.Name.LocalName == "Note").Select(e => e.Value.Trim()).Where(v => v.Length > 0).ToList();
            f.Opmerking = notes.Count > 0 ? string.Join(" | ", notes) : null;
            var typeCode = Text(root, type == "Invoice" ? "InvoiceTypeCode" : "CreditNoteTypeCode");
            f.IsCreditnota = type == "CreditNote" || typeCode == "381";

            var leverancier = Child(Child(root, "AccountingSupplierParty"), "Party");
            f.LeverancierNaam = Naam(leverancier);
            f.LeverancierBtw = Btw(leverancier);
            var adres = Child(leverancier, "PostalAddress");
            var straat = new[] { Text(adres, "StreetName"), Text(adres, "AdditionalStreetName") }.Where(x => x != null);
            f.LeverancierStraat = straat.Any() ? string.Join(" ", straat) : null;
            f.LeverancierPostcode = Text(adres, "PostalZone");
            f.LeverancierPlaats = Text(adres, "CityName");
            f.LeverancierLand = Text(Child(adres, "Country"), "IdentificationCode");
            var contact = Child(leverancier, "Contact");
            f.LeverancierEmail = Text(contact, "ElectronicMail");
            f.LeverancierTelefoon = Text(contact, "Telephone");
            var klant = Child(Child(root, "AccountingCustomerParty"), "Party");
            f.KlantNaam = Naam(klant);
            f.KlantBtw = Btw(klant);

            f.BestelReferentie = Text(Child(root, "OrderReference"), "ID");
            f.VerwijstNaarFactuur = Text(Child(Child(root, "BillingReference"), "InvoiceDocumentReference"), "ID");

            // Er kunnen meerdere betaalwijzen zijn: neem de eerste die iets bruikbaars heeft.
            var betalingen = root.Elements().Where(e => e.Name.LocalName == "PaymentMeans").ToList();
            f.LeverancierBic = betalingen.Select(b => Text(Child(Child(b, "PayeeFinancialAccount"), "FinancialInstitutionBranch"), "ID")).FirstOrDefault(v => v != null)?.Replace(" ", "");
            f.LeverancierIban = betalingen.Select(b => Text(Child(b, "PayeeFinancialAccount"), "ID")).FirstOrDefault(v => v != null)?.Replace(" ", "");
            f.BetalingsMededeling = betalingen.Select(b => Text(b, "PaymentID")).FirstOrDefault(v => v != null);
            f.Vervaldatum = Datum(Text(root, "DueDate")) ?? betalingen.Select(b => Datum(Text(b, "PaymentDueDate"))).FirstOrDefault(v => v != null);

            var regelNaam = type == "Invoice" ? "InvoiceLine" : "CreditNoteLine";
            foreach (var l in root.Elements().Where(e => e.Name.LocalName == regelNaam))
            {
                var item = Child(l, "Item");
                var btw = Child(item, "ClassifiedTaxCategory");
                f.Regels.Add(new UblRegel(
                    Omschrijving(item, l),
                    Bedrag(Text(l, type == "Invoice" ? "InvoicedQuantity" : "CreditedQuantity")),
                    Bedrag(Text(l, "LineExtensionAmount")) ?? 0m,
                    Bedrag(Text(btw, "Percent")),
                    Text(btw, "ID")));
            }

            // Btw-overzicht per categorie; lege onderdelen (grondslag en bedrag 0) laten we weg.
            var taxTotals = root.Elements().Where(e => e.Name.LocalName == "TaxTotal").ToList();
            var hoofdTax = taxTotals.FirstOrDefault(t => string.Equals((string?)Child(t, "TaxAmount")?.Attribute("currencyID"), f.Valuta, StringComparison.OrdinalIgnoreCase))
                           ?? taxTotals.FirstOrDefault();
            foreach (var sub in hoofdTax?.Elements().Where(e => e.Name.LocalName == "TaxSubtotal") ?? Enumerable.Empty<XElement>())
            {
                var cat = Child(sub, "TaxCategory");
                var grondslag = Bedrag(Text(sub, "TaxableAmount")) ?? 0m;
                var bedrag = Bedrag(Text(sub, "TaxAmount")) ?? 0m;
                if (grondslag == 0m && bedrag == 0m) continue;
                f.BtwOverzicht.Add(new UblBtwDeel(Text(cat, "ID"), Bedrag(Text(cat, "Percent")), grondslag, bedrag, Text(cat, "TaxExemptionReason")));
            }

            var totalen = Child(root, "LegalMonetaryTotal");
            var somRegels = f.Regels.Sum(r => r.Netto);
            f.Netto = Bedrag(Text(totalen, "TaxExclusiveAmount")) ?? Bedrag(Text(totalen, "LineExtensionAmount")) ?? somRegels;
            f.Btw = Bedrag(Text(hoofdTax, "TaxAmount")) ?? (f.BtwOverzicht.Count > 0 ? f.BtwOverzicht.Sum(b => b.Bedrag) : 0m);
            f.Totaal = Bedrag(Text(totalen, "TaxInclusiveAmount")) ?? Bedrag(Text(totalen, "PayableAmount")) ?? (f.Netto + f.Btw);
            f.TeBetalen = Bedrag(Text(totalen, "PayableAmount")) ?? f.Totaal;
            f.Verlegging = f.BtwOverzicht.Any(b => b.Categorie is "AE") || f.Regels.Any(r => r.BtwCategorie is "AE");

            foreach (var r in root.Elements().Where(e => e.Name.LocalName == "AdditionalDocumentReference"))
            {
                var bin = Child(Child(r, "Attachment"), "EmbeddedDocumentBinaryObject");
                if (bin == null || string.IsNullOrWhiteSpace(bin.Value)) continue;
                byte[] data;
                try { data = Convert.FromBase64String(bin.Value.Trim()); }
                catch (FormatException) { f.Waarschuwingen.Add("Een ingebedde bijlage kon niet gelezen worden (ongeldige base64)."); continue; }
                var mime = (string?)bin.Attribute("mimeCode");
                if (string.IsNullOrWhiteSpace(mime))
                    mime = data.Length > 4 && data[0] == '%' && data[1] == 'P' && data[2] == 'D' && data[3] == 'F' ? "application/pdf" : "application/octet-stream";
                var naam = (string?)bin.Attribute("filename") ?? Text(r, "ID") ?? "bijlage";
                f.Bijlagen.Add(new UblBijlage(naam, mime, data));
            }

            // Controles: we weigeren het bestand niet, maar de gebruiker moet het zien.
            if (f.Nummer == null) f.Waarschuwingen.Add("Geen factuurnummer gevonden.");
            if (f.Factuurdatum == null) f.Waarschuwingen.Add("Geen factuurdatum gevonden.");
            if (f.LeverancierBtw == null) f.Waarschuwingen.Add("Geen btw- of ondernemingsnummer van de leverancier gevonden.");
            if (f.Regels.Count == 0) f.Waarschuwingen.Add("Geen factuurregels gevonden.");
            else if (totalen != null && Math.Abs(somRegels - f.Netto) > 0.05m)
                f.Waarschuwingen.Add($"De regels tellen op tot {somRegels:0.00}, het totaal exclusief btw is {f.Netto:0.00} (toeslagen of kortingen op documentniveau?).");
            if (Math.Abs(f.Netto + f.Btw - f.Totaal) > 0.05m)
                f.Waarschuwingen.Add($"Netto {f.Netto:0.00} + btw {f.Btw:0.00} is niet gelijk aan het totaal {f.Totaal:0.00}.");
            return f;
        }

        private static bool IsDocument(XElement e) => e.Name.LocalName is "Invoice" or "CreditNote";

        private static string? Naam(XElement? party)
            => Text(Child(party, "PartyLegalEntity"), "RegistrationName") ?? Text(Child(party, "PartyName"), "Name");

        /// <summary>Btw- of ondernemingsnummer: eerst de PartyTaxScheme met schema VAT, dan het ondernemingsnummer, dan het Peppol-adres.</summary>
        private static string? Btw(XElement? party)
        {
            if (party == null) return null;
            var schemes = party.Elements().Where(e => e.Name.LocalName == "PartyTaxScheme").ToList();
            var vat = schemes.FirstOrDefault(s => string.Equals(Text(Child(s, "TaxScheme"), "ID"), "VAT", StringComparison.OrdinalIgnoreCase) && Text(s, "CompanyID") != null)
                      ?? schemes.FirstOrDefault(s => Text(s, "CompanyID") != null);
            var kandidaat = Text(vat, "CompanyID")
                            ?? Text(Child(party, "PartyLegalEntity"), "CompanyID")
                            ?? party.Elements().Where(e => e.Name.LocalName == "PartyIdentification")
                                .Select(e => Child(e, "ID")).Where(i => i != null && (string?)i.Attribute("schemeID") is "0208" or "9925")
                                .Select(i => i!.Value.Trim()).FirstOrDefault()
                            ?? Endpoint(party);
            return NormaliseerBtw(kandidaat);
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private static XElement? Child(XElement? parent, string localName)
            => parent?.Elements().FirstOrDefault(e => e.Name.LocalName == localName);

        private static string? Text(XElement? parent, string localName)
        {
            var v = Child(parent, localName)?.Value?.Trim();
            return string.IsNullOrEmpty(v) ? null : v;
        }

        /// <summary>Peppol-adres (EndpointID) met schema 9925 = BTW-nummer, 0208 = KBO-nummer.</summary>
        private static string? Endpoint(XElement? party)
        {
            var e = Child(party, "EndpointID");
            var v = e?.Value?.Trim();
            if (string.IsNullOrEmpty(v)) return null;
            var schema = (string?)e!.Attribute("schemeID");
            return schema is "9925" or "0208" ? v : null;
        }

        /// <summary>Name is verplicht in Peppol, maar sommige pakketten vullen er een dummy ("x") in en zetten de echte tekst in Description.</summary>
        private static string Omschrijving(XElement? item, XElement regel)
        {
            var naam = Text(item, "Name");
            var beschrijving = Text(item, "Description");
            if (naam != null && naam.Length > 2) return naam;
            return beschrijving ?? naam ?? Text(regel, "Note") ?? "";
        }

        private static DateOnly? Datum(string? s)
            => DateOnly.TryParseExact(s is { Length: > 10 } ? s[..10] : s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

        private static decimal? Bedrag(string? s)
            => decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? d : null;

        /// <summary>BE0123456789 zonder spaties of punten; zonder landcode blijft het zoals het is.</summary>
        public static string? NormaliseerBtw(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            var v = new string(s.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
            if (v.Length == 10 && v.All(char.IsDigit)) v = "BE" + v;      // KBO-nummer zonder landcode
            if (v.Length == 9 && v.All(char.IsDigit)) v = "BE0" + v;
            return v;
        }
    }
}
