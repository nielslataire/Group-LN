using System.Text;
using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using ServiceCore.IncomingInvoices;
using Xunit;

/// <summary>UBL-factuur zelf inlezen: document met PDF en UBL als bijlage, en geen dubbele inlezing.</summary>
public class UblUploadTests
{
    private class TestDb : cpmRunningContext
    {
        private readonly string _name;
        public TestDb(string name) { _name = name; }
        protected override void OnConfiguring(DbContextOptionsBuilder b)
            => b.UseInMemoryDatabase(_name).ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
    }

    private static readonly string Pdf = Convert.ToBase64String(Encoding.ASCII.GetBytes("%PDF-1.4 test"));

    private static byte[] Xml() => Encoding.UTF8.GetBytes($@"<Invoice xmlns=""urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"" xmlns:cac=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" xmlns:cbc=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"">
  <cbc:ID>F-1</cbc:ID><cbc:IssueDate>2026-12-17</cbc:IssueDate><cac:OrderReference><cbc:ID>Zwevegemstraat - Otegem</cbc:ID></cac:OrderReference><cac:PaymentMeans><cbc:PaymentID>+++582/6000/29872+++</cbc:PaymentID><cac:PayeeFinancialAccount><cbc:ID>BE78 3631 6261 5486</cbc:ID></cac:PayeeFinancialAccount></cac:PaymentMeans><cbc:DocumentCurrencyCode>EUR</cbc:DocumentCurrencyCode>
  <cac:AdditionalDocumentReference><cbc:ID>F-1.pdf</cbc:ID><cac:Attachment><cbc:EmbeddedDocumentBinaryObject mimeCode=""application/pdf"" filename=""F-1.pdf"">{Pdf}</cbc:EmbeddedDocumentBinaryObject></cac:Attachment></cac:AdditionalDocumentReference>
  <cac:AccountingSupplierParty><cac:Party><cac:PartyLegalEntity><cbc:RegistrationName>Dakwerken BV</cbc:RegistrationName></cac:PartyLegalEntity><cac:PartyTaxScheme><cbc:CompanyID>BE0657812725</cbc:CompanyID><cac:TaxScheme><cbc:ID>VAT</cbc:ID></cac:TaxScheme></cac:PartyTaxScheme></cac:Party></cac:AccountingSupplierParty>
  <cac:AccountingCustomerParty><cac:Party><cac:PartyTaxScheme><cbc:CompanyID>BE0464670778</cbc:CompanyID></cac:PartyTaxScheme></cac:Party></cac:AccountingCustomerParty>
  <cac:TaxTotal><cbc:TaxAmount currencyID=""EUR"">0.00</cbc:TaxAmount></cac:TaxTotal>
  <cac:LegalMonetaryTotal><cbc:TaxExclusiveAmount currencyID=""EUR"">460.50</cbc:TaxExclusiveAmount><cbc:TaxInclusiveAmount currencyID=""EUR"">460.50</cbc:TaxInclusiveAmount><cbc:PayableAmount currencyID=""EUR"">460.50</cbc:PayableAmount></cac:LegalMonetaryTotal>
  <cac:InvoiceLine><cbc:ID>1</cbc:ID><cbc:InvoicedQuantity>1</cbc:InvoicedQuantity><cbc:LineExtensionAmount currencyID=""EUR"">460.50</cbc:LineExtensionAmount><cac:Item><cbc:Name>Dakwerk</cbc:Name><cac:ClassifiedTaxCategory><cbc:ID>AE</cbc:ID><cbc:Percent>0</cbc:Percent></cac:ClassifiedTaxCategory></cac:Item></cac:InvoiceLine>
</Invoice>");

    private static (IncomingInvoiceService Svc, TestDb Db) Maak()
    {
        var db = new TestDb(Guid.NewGuid().ToString());
        db.IssuerCompany.Add(new IssuerCompany { Id = 5, Name = "BCO", VatNumber = "BE 0464.670.778", IsActive = true });
        db.SaveChanges();
        return (new IncomingInvoiceService(db, NullLogger<IncomingInvoiceService>.Instance, null!, null!), db);
    }

    [Fact]
    public async Task Upload_MaaktDocumentMetPdfEnUblBijlage()
    {
        var (svc, db) = Maak();
        var vm = await svc.UploadUblAsync(new UploadUblRequest { IssuerCompanyId = 5, FileName = "F-1.xml", XmlContent = Xml(), UploadedBy = "test" });

        var inv = db.IncommingInvoices.Single();
        Assert.Equal(vm.Id, inv.Id);
        Assert.Equal("F-1", inv.ExternalId);
        Assert.Equal("BE0657812725", inv.SupplierVatNumber);
        Assert.Equal(460.50m, inv.Price);
        Assert.Equal(0m, inv.VatAmount);
        Assert.Equal("PeppolUbl", inv.Source);
        Assert.Equal("Dakwerk", Assert.Single(db.IncommingInvoiceDetail).Description);
        Assert.Equal("+++582/6000/29872+++", inv.PaymentReference);
        Assert.Equal("BE78363162615486", inv.SupplierIban);
        Assert.Equal("Zwevegemstraat - Otegem", inv.SupplierReference);
        Assert.Equal("+++582/6000/29872+++", vm.PaymentReference);
        Assert.Contains("Verlegging", inv.Notes);
        Assert.DoesNotContain("Let op", inv.Notes);   // klant-btw komt overeen met het facturatiebedrijf
        var types = db.IncomingInvoiceAttachments.Select(a => a.AttachmentType).OrderBy(x => x).ToList();
        Assert.Equal(new[] { "PDF", "UBL" }, types);
    }

    [Fact]
    public async Task Upload_TweedeKeerDezelfdeFactuur_WordtGeweigerdMetVerwijzing()
    {
        var (svc, db) = Maak();
        var req = new UploadUblRequest { IssuerCompanyId = 5, FileName = "F-1.xml", XmlContent = Xml() };
        await svc.UploadUblAsync(req);
        var ex = await Assert.ThrowsAsync<InvoiceUploadException>(() => svc.UploadUblAsync(req));
        Assert.Equal(db.IncommingInvoices.Single().Id, ex.BestaandeFactuurId);
    }

    [Fact]
    public async Task Upload_GeenUbl_GeeftBegrijpelijkeFout()
    {
        var (svc, _) = Maak();
        await Assert.ThrowsAsync<InvoiceUploadException>(() => svc.UploadUblAsync(new UploadUblRequest { IssuerCompanyId = 5, XmlContent = Encoding.UTF8.GetBytes("<Order/>") }));
        await Assert.ThrowsAsync<InvoiceUploadException>(() => svc.UploadUblAsync(new UploadUblRequest { IssuerCompanyId = 5, XmlContent = Encoding.UTF8.GetBytes("geen xml") }));
    }

    [Fact]
    public async Task Verwijderen_RuimtAllesOp_EnLaatOpnieuwInlezenToe()
    {
        var (svc, db) = Maak();
        var vm = await svc.UploadUblAsync(new UploadUblRequest { IssuerCompanyId = 5, FileName = "F-1.xml", XmlContent = Xml() });
        await svc.DeleteUblAsync(vm.Id);
        Assert.Empty(db.IncommingInvoices);
        Assert.Empty(db.IncomingInvoiceAttachments);
        await svc.UploadUblAsync(new UploadUblRequest { IssuerCompanyId = 5, FileName = "F-1.xml", XmlContent = Xml() });
        Assert.Single(db.IncommingInvoices);
    }

    [Fact]
    public async Task Verwijderen_WeigertDocumentenDieNietUitPeppolKomen()
    {
        var (svc, db) = Maak();
        db.IncommingInvoices.Add(new IncommingInvoices { Id = 99, Source = "Manual", DocumentType = "Invoice", CurrencyCode = "EUR", CostContextType = "Unknown" });
        db.SaveChanges();
        await Assert.ThrowsAsync<InvoiceUploadException>(() => svc.DeleteUblAsync(99));
    }

    [Fact]
    public async Task Upload_MetLossePdf_VervangtDeIngebeddePdf()
    {
        var (svc, db) = Maak();
        var los = Encoding.ASCII.GetBytes("%PDF-1.7 los bestand");
        await svc.UploadUblAsync(new UploadUblRequest { IssuerCompanyId = 5, FileName = "F-1.xml", XmlContent = Xml(), PdfFileName = "los.pdf", PdfContent = los });
        var pdfs = db.IncomingInvoiceAttachments.Where(a => a.AttachmentType == "PDF").ToList();
        var pdf = Assert.Single(pdfs);
        Assert.Equal("los.pdf", pdf.FileName);
        Assert.Equal(los, pdf.Content);
        Assert.Equal(2, db.IncomingInvoiceAttachments.Count());   // los pdf + xml
    }
}
