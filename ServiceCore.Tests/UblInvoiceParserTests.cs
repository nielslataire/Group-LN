using System;
using System.Linq;
using System.Text;
using ServiceCore.IncomingInvoices;
using Xunit;

/// <summary>Peppol BIS Billing 3.0 (UBL 2.1): één factuur met ingebedde PDF, één creditnota en een foutief bestand.</summary>
public class UblInvoiceParserTests
{
    private static readonly string Pdf = Convert.ToBase64String(Encoding.ASCII.GetBytes("%PDF-1.4 test"));

    private static string Factuur() => $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<Invoice xmlns=""urn:oasis:names:specification:ubl:schema:xsd:Invoice-2""
         xmlns:cac=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2""
         xmlns:cbc=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"">
  <cbc:ID>F-2026-0042</cbc:ID>
  <cbc:IssueDate>2026-12-01</cbc:IssueDate>
  <cbc:DueDate>2026-12-31</cbc:DueDate>
  <cbc:InvoiceTypeCode>380</cbc:InvoiceTypeCode>
  <cbc:DocumentCurrencyCode>EUR</cbc:DocumentCurrencyCode>
  <cac:OrderReference><cbc:ID>PO-17</cbc:ID></cac:OrderReference>
  <cac:AdditionalDocumentReference>
    <cbc:ID>F-2026-0042.pdf</cbc:ID>
    <cac:Attachment><cbc:EmbeddedDocumentBinaryObject mimeCode=""application/pdf"" filename=""F-2026-0042.pdf"">{Pdf}</cbc:EmbeddedDocumentBinaryObject></cac:Attachment>
  </cac:AdditionalDocumentReference>
  <cac:AccountingSupplierParty><cac:Party>
    <cbc:EndpointID schemeID=""0208"">0123456789</cbc:EndpointID>
    <cac:PartyName><cbc:Name>Elektro Peeters</cbc:Name></cac:PartyName>
    <cac:PartyTaxScheme><cbc:CompanyID>BE 0123.456.789</cbc:CompanyID></cac:PartyTaxScheme>
    <cac:PartyLegalEntity><cbc:RegistrationName>Elektro Peeters BV</cbc:RegistrationName></cac:PartyLegalEntity>
  </cac:Party></cac:AccountingSupplierParty>
  <cac:AccountingCustomerParty><cac:Party>
    <cac:PartyLegalEntity><cbc:RegistrationName>Group LN</cbc:RegistrationName><cbc:CompanyID>0999999999</cbc:CompanyID></cac:PartyLegalEntity>
  </cac:Party></cac:AccountingCustomerParty>
  <cac:PaymentMeans><cbc:PaymentMeansCode>30</cbc:PaymentMeansCode><cbc:PaymentID>+++123/4567/89012+++</cbc:PaymentID>
    <cac:PayeeFinancialAccount><cbc:ID>BE68 5390 0754 7034</cbc:ID></cac:PayeeFinancialAccount></cac:PaymentMeans>
  <cac:TaxTotal><cbc:TaxAmount currencyID=""EUR"">210.00</cbc:TaxAmount></cac:TaxTotal>
  <cac:LegalMonetaryTotal><cbc:LineExtensionAmount currencyID=""EUR"">1000.00</cbc:LineExtensionAmount><cbc:TaxExclusiveAmount currencyID=""EUR"">1000.00</cbc:TaxExclusiveAmount><cbc:PayableAmount currencyID=""EUR"">1210.00</cbc:PayableAmount></cac:LegalMonetaryTotal>
  <cac:InvoiceLine><cbc:ID>1</cbc:ID><cbc:InvoicedQuantity unitCode=""C62"">10</cbc:InvoicedQuantity><cbc:LineExtensionAmount currencyID=""EUR"">600.00</cbc:LineExtensionAmount>
    <cac:Item><cbc:Name>Stopcontacten plaatsen</cbc:Name><cac:ClassifiedTaxCategory><cbc:ID>S</cbc:ID><cbc:Percent>21</cbc:Percent></cac:ClassifiedTaxCategory></cac:Item></cac:InvoiceLine>
  <cac:InvoiceLine><cbc:ID>2</cbc:ID><cbc:InvoicedQuantity unitCode=""C62"">1</cbc:InvoicedQuantity><cbc:LineExtensionAmount currencyID=""EUR"">400.00</cbc:LineExtensionAmount>
    <cac:Item><cbc:Name>Verdeelkast</cbc:Name><cac:ClassifiedTaxCategory><cbc:ID>S</cbc:ID><cbc:Percent>21</cbc:Percent></cac:ClassifiedTaxCategory></cac:Item></cac:InvoiceLine>
</Invoice>";

    [Fact]
    public void Factuur_WordtVolledigGelezen()
    {
        var f = UblInvoiceParser.Parse(Factuur());
        Assert.Equal("Invoice", f.DocumentType);
        Assert.Equal("F-2026-0042", f.Nummer);
        Assert.Equal(new DateOnly(2026, 12, 1), f.Factuurdatum);
        Assert.Equal(new DateOnly(2026, 12, 31), f.Vervaldatum);
        Assert.Equal("Elektro Peeters BV", f.LeverancierNaam);
        Assert.Equal("BE0123456789", f.LeverancierBtw);
        Assert.Equal("BE68539007547034", f.LeverancierIban);
        Assert.Equal("BE0999999999", f.KlantBtw);
        Assert.Equal("PO-17", f.BestelReferentie);
        Assert.Equal("+++123/4567/89012+++", f.BetalingsMededeling);
        Assert.Equal(1000m, f.Netto);
        Assert.Equal(210m, f.Btw);
        Assert.Equal(1210m, f.Totaal);
        Assert.Equal(2, f.Regels.Count);
        Assert.Equal(("Stopcontacten plaatsen", 10m, 600m, 21m), (f.Regels[0].Omschrijving, f.Regels[0].Aantal, f.Regels[0].Netto, f.Regels[0].BtwPercentage));
        Assert.Equal(1000m, f.Regels.Sum(r => r.Netto));
    }

    [Fact]
    public void IngebeddePdf_WordtUitgepakt()
    {
        var f = UblInvoiceParser.Parse(Encoding.UTF8.GetBytes(Factuur()));
        Assert.NotNull(f.Pdf);
        Assert.Equal("F-2026-0042.pdf", f.Pdf!.FileName);
        Assert.StartsWith("%PDF", Encoding.ASCII.GetString(f.Pdf.Content));
    }

    [Fact]
    public void Creditnota_WordtHerkend()
    {
        var xml = @"<CreditNote xmlns=""urn:oasis:names:specification:ubl:schema:xsd:CreditNote-2"" xmlns:cac=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" xmlns:cbc=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"">
  <cbc:ID>CN-1</cbc:ID><cbc:IssueDate>2026-12-02</cbc:IssueDate>
  <cac:LegalMonetaryTotal><cbc:TaxExclusiveAmount>100.00</cbc:TaxExclusiveAmount><cbc:PayableAmount>121.00</cbc:PayableAmount></cac:LegalMonetaryTotal>
  <cac:CreditNoteLine><cbc:CreditedQuantity>1</cbc:CreditedQuantity><cbc:LineExtensionAmount>100.00</cbc:LineExtensionAmount><cac:Item><cbc:Name>Terugname</cbc:Name></cac:Item></cac:CreditNoteLine>
</CreditNote>";
        var f = UblInvoiceParser.Parse(xml);
        Assert.Equal("CreditNote", f.DocumentType);
        Assert.Equal(121m, f.Totaal);
        Assert.Single(f.Regels);
        Assert.Null(f.Pdf);
    }

    [Fact]
    public void GeenUbl_GeeftDuidelijkeFout()
    {
        Assert.Throws<FormatException>(() => UblInvoiceParser.Parse("<Order xmlns=\"x\"/>"));
        Assert.Throws<ArgumentException>(() => UblInvoiceParser.Parse(Array.Empty<byte>()));
    }

    [Theory]
    [InlineData("BE 0123.456.789", "BE0123456789")]
    [InlineData("0123456789", "BE0123456789")]
    [InlineData("123456789", "BE0123456789")]
    [InlineData("NL123456789B01", "NL123456789B01")]
    [InlineData(" ", null)]
    public void Btw_WordtGenormaliseerd(string invoer, string? verwacht)
        => Assert.Equal(verwacht, UblInvoiceParser.NormaliseerBtw(invoer));

    [Fact]
    public void EchteFactuur_DakwerkenDemeyer_VerleggingVanHeffing()
    {
        const string xml = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Invoice xmlns=""urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"" xmlns:cac=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" xmlns:cbc=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"">
<cbc:ID>UF.a.2026.298</cbc:ID><cbc:IssueDate>2026-12-17</cbc:IssueDate><cbc:DueDate>2026-12-31</cbc:DueDate><cbc:DocumentCurrencyCode>EUR</cbc:DocumentCurrencyCode>
<cac:OrderReference><cbc:ID>Zwevegemstraat - Otegem</cbc:ID></cac:OrderReference>
<cac:AdditionalDocumentReference><cbc:ID>UF.a.2026.298</cbc:ID><cac:Attachment><cbc:EmbeddedDocumentBinaryObject mimeCode=""application/pdf"" filename=""UF.a.2026.298.pdf"">JVBERi0xLjQgdGVzdA==</cbc:EmbeddedDocumentBinaryObject></cac:Attachment></cac:AdditionalDocumentReference>
<cac:AccountingSupplierParty><cac:Party><cbc:EndpointID schemeID=""0208"">0657812725</cbc:EndpointID><cac:PartyName><cbc:Name>Dakwerken Demeyer Bv</cbc:Name></cac:PartyName><cac:PartyTaxScheme><cbc:CompanyID>BE0657812725</cbc:CompanyID></cac:PartyTaxScheme><cac:PartyLegalEntity><cbc:RegistrationName>Dakwerken Demeyer Bv</cbc:RegistrationName><cbc:CompanyID>0657812725</cbc:CompanyID></cac:PartyLegalEntity></cac:Party></cac:AccountingSupplierParty>
<cac:AccountingCustomerParty><cac:Party><cac:PartyTaxScheme><cbc:CompanyID>BE0464670778</cbc:CompanyID></cac:PartyTaxScheme><cac:PartyLegalEntity><cbc:RegistrationName>BCO BV</cbc:RegistrationName><cbc:CompanyID>BE-0464.670.778</cbc:CompanyID></cac:PartyLegalEntity></cac:Party></cac:AccountingCustomerParty>
<cac:PaymentMeans><cbc:PaymentID>+++582/6000/29872+++</cbc:PaymentID><cac:PayeeFinancialAccount><cbc:ID>BE78363162615486</cbc:ID></cac:PayeeFinancialAccount></cac:PaymentMeans>
<cac:TaxTotal><cbc:TaxAmount currencyID=""EUR"">0.00</cbc:TaxAmount></cac:TaxTotal>
<cac:LegalMonetaryTotal><cbc:LineExtensionAmount>460.50</cbc:LineExtensionAmount><cbc:TaxExclusiveAmount>460.50</cbc:TaxExclusiveAmount><cbc:TaxInclusiveAmount>460.50</cbc:TaxInclusiveAmount><cbc:PayableAmount>460.50</cbc:PayableAmount></cac:LegalMonetaryTotal>
<cac:InvoiceLine><cbc:ID>1</cbc:ID><cbc:InvoicedQuantity unitCode=""ZZ"">1</cbc:InvoicedQuantity><cbc:LineExtensionAmount>170.00</cbc:LineExtensionAmount><cac:Item><cbc:Description>Voorbereiding en verplaatsing - zone 3</cbc:Description><cbc:Name>x</cbc:Name><cac:ClassifiedTaxCategory><cbc:ID>AE</cbc:ID><cbc:Percent>0</cbc:Percent></cac:ClassifiedTaxCategory></cac:Item></cac:InvoiceLine>
<cac:InvoiceLine><cbc:ID>2</cbc:ID><cbc:InvoicedQuantity unitCode=""ZZ"">2</cbc:InvoicedQuantity><cbc:LineExtensionAmount>262.00</cbc:LineExtensionAmount><cac:Item><cbc:Description>Werkuren in regie</cbc:Description><cbc:Name>x</cbc:Name><cac:ClassifiedTaxCategory><cbc:ID>AE</cbc:ID><cbc:Percent>0</cbc:Percent></cac:ClassifiedTaxCategory></cac:Item></cac:InvoiceLine>
<cac:InvoiceLine><cbc:ID>3</cbc:ID><cbc:InvoicedQuantity unitCode=""ZZ"">3</cbc:InvoicedQuantity><cbc:LineExtensionAmount>28.50</cbc:LineExtensionAmount><cac:Item><cbc:Description>Rhynobound</cbc:Description><cbc:Name>x</cbc:Name><cac:ClassifiedTaxCategory><cbc:ID>AE</cbc:ID><cbc:Percent>0</cbc:Percent></cac:ClassifiedTaxCategory></cac:Item></cac:InvoiceLine>
</Invoice>";
        var f = UblInvoiceParser.Parse(xml);
        Assert.Equal("UF.a.2026.298", f.Nummer);
        Assert.Equal(new DateOnly(2026, 12, 17), f.Factuurdatum);
        Assert.Equal(new DateOnly(2026, 12, 31), f.Vervaldatum);
        Assert.Equal("BE0657812725", f.LeverancierBtw);
        Assert.Equal("BE0464670778", f.KlantBtw);
        Assert.Equal("BE78363162615486", f.LeverancierIban);
        Assert.Equal("+++582/6000/29872+++", f.BetalingsMededeling);
        Assert.Equal("Zwevegemstraat - Otegem", f.BestelReferentie);
        Assert.Equal(460.50m, f.Totaal);
        Assert.Equal(0m, f.Btw);
        Assert.Equal(3, f.Regels.Count);
        Assert.Equal("Voorbereiding en verplaatsing - zone 3", f.Regels[0].Omschrijving);
        Assert.All(f.Regels, r => Assert.Equal("AE", r.BtwCategorie));
        Assert.Equal(460.50m, f.Regels.Sum(r => r.Netto));
        Assert.Equal("UF.a.2026.298.pdf", f.Pdf!.FileName);
    }

    // ── Varianten: één echt bestand is niet de norm ─────────────────────────

    private const string Ns = "xmlns=\"urn:oasis:names:specification:ubl:schema:xsd:Invoice-2\" xmlns:cac=\"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2\" xmlns:cbc=\"urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2\"";

    [Fact]
    public void PeppolEnvelop_FactuurWordtGevonden()
    {
        var xml = $"<sh:StandardBusinessDocument xmlns:sh=\"http://www.unece.org/cefact/namespaces/StandardBusinessDocumentHeader\"><sh:StandardBusinessDocumentHeader/>"
                + $"<Invoice {Ns}><cbc:ID>E-1</cbc:ID><cbc:IssueDate>2026-12-01</cbc:IssueDate></Invoice></sh:StandardBusinessDocument>";
        var f = UblInvoiceParser.Parse(xml);
        Assert.Equal("E-1", f.Nummer);
    }

    [Fact]
    public void TweeBtwTotalen_ValutaVanHetDocumentWint_EnTotaalIsInclusiefBtw()
    {
        var xml = $@"<Invoice {Ns}><cbc:ID>V-1</cbc:ID><cbc:IssueDate>2026-12-01+01:00</cbc:IssueDate><cbc:DocumentCurrencyCode>EUR</cbc:DocumentCurrencyCode><cbc:TaxCurrencyCode>SEK</cbc:TaxCurrencyCode>
  <cac:TaxTotal><cbc:TaxAmount currencyID=""SEK"">2300.00</cbc:TaxAmount></cac:TaxTotal>
  <cac:TaxTotal><cbc:TaxAmount currencyID=""EUR"">210.00</cbc:TaxAmount>
    <cac:TaxSubtotal><cbc:TaxableAmount currencyID=""EUR"">1000.00</cbc:TaxableAmount><cbc:TaxAmount currencyID=""EUR"">210.00</cbc:TaxAmount><cac:TaxCategory><cbc:ID>S</cbc:ID><cbc:Percent>21</cbc:Percent></cac:TaxCategory></cac:TaxSubtotal></cac:TaxTotal>
  <cac:LegalMonetaryTotal><cbc:LineExtensionAmount currencyID=""EUR"">1000.00</cbc:LineExtensionAmount><cbc:TaxExclusiveAmount currencyID=""EUR"">1000.00</cbc:TaxExclusiveAmount><cbc:TaxInclusiveAmount currencyID=""EUR"">1210.00</cbc:TaxInclusiveAmount><cbc:PrepaidAmount currencyID=""EUR"">500.00</cbc:PrepaidAmount><cbc:PayableAmount currencyID=""EUR"">710.00</cbc:PayableAmount></cac:LegalMonetaryTotal>
</Invoice>";
        var f = UblInvoiceParser.Parse(xml);
        Assert.Equal(new DateOnly(2026, 12, 1), f.Factuurdatum);
        Assert.Equal(210m, f.Btw);
        Assert.Equal(1210m, f.Totaal);
        Assert.Equal(710m, f.TeBetalen);
        Assert.Single(f.BtwOverzicht);
        Assert.False(f.Verlegging);
    }

    [Fact]
    public void Verlegging_LegeBtwDeelWordtGenegeerd()
    {
        var xml = $@"<Invoice {Ns}><cbc:ID>R-1</cbc:ID>
  <cac:TaxTotal><cbc:TaxAmount currencyID=""EUR"">0.00</cbc:TaxAmount>
    <cac:TaxSubtotal><cbc:TaxableAmount currencyID=""EUR"">100.00</cbc:TaxableAmount><cbc:TaxAmount currencyID=""EUR"">0.00</cbc:TaxAmount><cac:TaxCategory><cbc:ID>AE</cbc:ID><cbc:Percent>0</cbc:Percent><cbc:TaxExemptionReason>Verlegging</cbc:TaxExemptionReason></cac:TaxCategory></cac:TaxSubtotal>
    <cac:TaxSubtotal><cbc:TaxableAmount currencyID=""EUR"">0.00</cbc:TaxableAmount><cbc:TaxAmount currencyID=""EUR"">0.00</cbc:TaxAmount><cac:TaxCategory><cbc:ID>E</cbc:ID><cbc:Percent>0</cbc:Percent></cac:TaxCategory></cac:TaxSubtotal></cac:TaxTotal>
  <cac:LegalMonetaryTotal><cbc:TaxExclusiveAmount currencyID=""EUR"">100.00</cbc:TaxExclusiveAmount><cbc:PayableAmount currencyID=""EUR"">100.00</cbc:PayableAmount></cac:LegalMonetaryTotal>
</Invoice>";
        var f = UblInvoiceParser.Parse(xml);
        Assert.True(f.Verlegging);
        var deel = Assert.Single(f.BtwOverzicht);
        Assert.Equal("AE", deel.Categorie);
        Assert.Equal(100m, deel.Grondslag);
    }

    [Fact]
    public void BtwNummer_KiestDeVatSchemaEnNegeertAndere()
    {
        var xml = $@"<Invoice {Ns}><cbc:ID>B-1</cbc:ID><cac:AccountingSupplierParty><cac:Party>
    <cac:PartyTaxScheme><cbc:CompanyID>GEEN-BTW-NR</cbc:CompanyID><cac:TaxScheme><cbc:ID>GST</cbc:ID></cac:TaxScheme></cac:PartyTaxScheme>
    <cac:PartyTaxScheme><cbc:CompanyID>BE0123456789</cbc:CompanyID><cac:TaxScheme><cbc:ID>VAT</cbc:ID></cac:TaxScheme></cac:PartyTaxScheme>
  </cac:Party></cac:AccountingSupplierParty></Invoice>";
        Assert.Equal("BE0123456789", UblInvoiceParser.Parse(xml).LeverancierBtw);
    }

    [Fact]
    public void BtwNummer_ValtTerugOpPartyIdentification()
    {
        var xml = $@"<Invoice {Ns}><cbc:ID>B-2</cbc:ID><cac:AccountingSupplierParty><cac:Party>
    <cac:PartyIdentification><cbc:ID schemeID=""0208"">0123456789</cbc:ID></cac:PartyIdentification>
  </cac:Party></cac:AccountingSupplierParty></Invoice>";
        Assert.Equal("BE0123456789", UblInvoiceParser.Parse(xml).LeverancierBtw);
    }

    [Fact]
    public void Creditnota_ViaTypeCode381_EnVerwijzing()
    {
        var xml = $@"<Invoice {Ns}><cbc:ID>C-9</cbc:ID><cbc:InvoiceTypeCode>381</cbc:InvoiceTypeCode>
  <cac:BillingReference><cac:InvoiceDocumentReference><cbc:ID>F-2026-0042</cbc:ID></cac:InvoiceDocumentReference></cac:BillingReference></Invoice>";
        var f = UblInvoiceParser.Parse(xml);
        Assert.True(f.IsCreditnota);
        Assert.Equal("F-2026-0042", f.VerwijstNaarFactuur);
    }

    [Fact]
    public void BetaalgegevensStaanInEenLaterePaymentMeans_EnPdfZonderMimeCode()
    {
        var xml = $@"<Invoice {Ns}><cbc:ID>P-1</cbc:ID>
  <cac:PaymentMeans><cbc:PaymentMeansCode>30</cbc:PaymentMeansCode></cac:PaymentMeans>
  <cac:PaymentMeans><cbc:PaymentMeansCode>58</cbc:PaymentMeansCode><cbc:PaymentID>+++1/2/3+++</cbc:PaymentID><cac:PayeeFinancialAccount><cbc:ID>BE68 5390 0754 7034</cbc:ID></cac:PayeeFinancialAccount><cbc:PaymentDueDate>2027-01-15</cbc:PaymentDueDate></cac:PaymentMeans>
  <cac:AdditionalDocumentReference><cbc:ID>x</cbc:ID><cac:Attachment><cbc:EmbeddedDocumentBinaryObject>{Pdf}</cbc:EmbeddedDocumentBinaryObject></cac:Attachment></cac:AdditionalDocumentReference>
  <cac:AdditionalDocumentReference><cbc:ID>kapot</cbc:ID><cac:Attachment><cbc:EmbeddedDocumentBinaryObject mimeCode=""application/pdf"">!!niet-base64!!</cbc:EmbeddedDocumentBinaryObject></cac:Attachment></cac:AdditionalDocumentReference>
</Invoice>";
        var f = UblInvoiceParser.Parse(xml);
        Assert.Equal("BE68539007547034", f.LeverancierIban);
        Assert.Equal("+++1/2/3+++", f.BetalingsMededeling);
        Assert.Equal(new DateOnly(2027, 1, 15), f.Vervaldatum);
        Assert.NotNull(f.Pdf);
        Assert.Contains(f.Waarschuwingen, w => w.Contains("base64"));
    }

    [Fact]
    public void OntbrekendeGegevens_GevenWaarschuwingenMaarGeenFout()
    {
        var f = UblInvoiceParser.Parse($"<Invoice {Ns}/>");
        Assert.Null(f.Nummer);
        Assert.Contains(f.Waarschuwingen, w => w.Contains("factuurnummer"));
        Assert.Contains(f.Waarschuwingen, w => w.Contains("leverancier"));
        Assert.Contains(f.Waarschuwingen, w => w.Contains("regels"));
    }

    [Fact]
    public void TotalenDieNietKloppen_GevenWaarschuwing()
    {
        var xml = $@"<Invoice {Ns}><cbc:ID>T-1</cbc:ID><cac:TaxTotal><cbc:TaxAmount currencyID=""EUR"">21.00</cbc:TaxAmount></cac:TaxTotal>
  <cac:LegalMonetaryTotal><cbc:TaxExclusiveAmount currencyID=""EUR"">100.00</cbc:TaxExclusiveAmount><cbc:TaxInclusiveAmount currencyID=""EUR"">150.00</cbc:TaxInclusiveAmount></cac:LegalMonetaryTotal></Invoice>";
        Assert.Contains(UblInvoiceParser.Parse(xml).Waarschuwingen, w => w.Contains("niet gelijk"));
    }

    [Fact]
    public void LeestAdresContactEnBicVanDeLeverancier()
    {
        var xml = @"<Invoice xmlns=""urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"" xmlns:cac=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" xmlns:cbc=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"">
<cbc:ID>X1</cbc:ID><cbc:IssueDate>2026-12-17</cbc:IssueDate>
<cac:AccountingSupplierParty><cac:Party><cac:PartyName><cbc:Name>Dakwerken Demeyer Bv</cbc:Name></cac:PartyName>
<cac:PostalAddress><cbc:StreetName>Egemsesteenweg 85</cbc:StreetName><cbc:CityName>Tielt</cbc:CityName><cbc:PostalZone>8700</cbc:PostalZone><cac:Country><cbc:IdentificationCode>BE</cbc:IdentificationCode></cac:Country></cac:PostalAddress>
<cac:PartyTaxScheme><cbc:CompanyID>BE0657812725</cbc:CompanyID></cac:PartyTaxScheme>
<cac:Contact><cbc:Telephone>0473/503428</cbc:Telephone><cbc:ElectronicMail>info@dakwerkendemeyer.be</cbc:ElectronicMail></cac:Contact></cac:Party></cac:AccountingSupplierParty>
<cac:PaymentMeans><cac:PayeeFinancialAccount><cbc:ID>BE78363162615486</cbc:ID><cac:FinancialInstitutionBranch><cbc:ID>BBRUBEBB</cbc:ID></cac:FinancialInstitutionBranch></cac:PayeeFinancialAccount></cac:PaymentMeans>
</Invoice>";
        var f = UblInvoiceParser.Parse(xml);
        Assert.Equal("Egemsesteenweg 85", f.LeverancierStraat);
        Assert.Equal("8700", f.LeverancierPostcode);
        Assert.Equal("Tielt", f.LeverancierPlaats);
        Assert.Equal("BE", f.LeverancierLand);
        Assert.Equal("info@dakwerkendemeyer.be", f.LeverancierEmail);
        Assert.Equal("0473/503428", f.LeverancierTelefoon);
        Assert.Equal("BBRUBEBB", f.LeverancierBic);
    }
}
