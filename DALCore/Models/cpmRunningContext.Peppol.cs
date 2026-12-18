#nullable disable
using Microsoft.EntityFrameworkCore;

namespace DALCore.Models;

/// <summary>Betaalgegevens op een binnenkomende factuur (Peppol-upload, migratie 190) — fluent config, aangeroepen vanuit <c>OnModelCreatingPartial</c> (Seeding).</summary>
public partial class cpmRunningContext
{
    private void ConfigurePeppolEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IncommingInvoices>(entity =>
        {
            entity.Property(e => e.PaymentReference).HasMaxLength(100);
            entity.Property(e => e.SupplierIban).HasMaxLength(40);
            entity.Property(e => e.SupplierReference).HasMaxLength(300);
        });
    }
}
