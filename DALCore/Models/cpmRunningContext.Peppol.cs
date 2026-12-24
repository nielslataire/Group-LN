#nullable disable
using Microsoft.EntityFrameworkCore;

namespace DALCore.Models;

/// <summary>Betaalgegevens op een binnenkomende factuur (Peppol-upload, migratie 190) — fluent config, aangeroepen vanuit <c>OnModelCreatingPartial</c> (Seeding).</summary>
public partial class cpmRunningContext
{
    private void ConfigurePeppolEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OctopusBoekingsRegel>(entity =>
        {
            entity.ToTable("OctopusBoekingsRegel");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OctopusExternalId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.VatCodeKey).HasMaxLength(20);
            entity.Property(e => e.Comment).HasMaxLength(300);
            entity.Property(e => e.BaseAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.VatAmount).HasColumnType("decimal(18,2)");
            entity.HasIndex(e => new { e.IssuerCompanyId, e.OctopusExternalId, e.LineNr }, "UX_OctopusBoekingsRegel_Boeking").IsUnique();
            entity.HasIndex(e => new { e.IssuerCompanyId, e.CompanyId }, "IX_OctopusBoekingsRegel_Leverancier");
        });

        modelBuilder.Entity<IncommingInvoices>(entity =>
        {
            entity.Property(e => e.PaymentReference).HasMaxLength(100);
            entity.Property(e => e.SupplierIban).HasMaxLength(40);
            entity.Property(e => e.SupplierReference).HasMaxLength(300);
        });
    }
}
