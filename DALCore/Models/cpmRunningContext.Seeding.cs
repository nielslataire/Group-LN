using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALCore.Models
{
    public partial class cpmRunningContext
    {
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InvoiceStatusLookup>().HasData(
                new InvoiceStatusLookup { Id = 1, Name = "Draft" },
                new InvoiceStatusLookup { Id = 2, Name = "Issued" },
                new InvoiceStatusLookup { Id = 3, Name = "Sent" },
                new InvoiceStatusLookup { Id = 4, Name = "PartiallyPaid" },
                new InvoiceStatusLookup { Id = 5, Name = "Paid" },
                new InvoiceStatusLookup { Id = 6, Name = "Overdue" },
                new InvoiceStatusLookup { Id = 7, Name = "Cancelled" },
                new InvoiceStatusLookup { Id = 8, Name = "Booked" },
                new InvoiceStatusLookup { Id = 9, Name = "Generating" }
            );

            modelBuilder.Entity<PaymentTerms>().HasData(
               new PaymentTerms { Id = 1, Name = "14 dagen", Days = 14, Description = "Standaard betaaltermijn 14 dagen", TermType = 0, DisplayMode = 0 },
                new PaymentTerms { Id = 2, Name = "30 dagen", Days = 14, Description = "Betaaltermijn 30 dagen", TermType = 0, DisplayMode = 0 },
                new PaymentTerms { Id = 3, Name = "30 dagen einde maand", Days = 30, Description = "30 dagen na einde maand factuurdatum", TermType = 1, DisplayMode = 0 },
                new PaymentTerms { Id = 4, Name = "Contant", Days = 0, Description = "Onmiddellijk bij factuurdatum", TermType = 0, DisplayMode = 0 }
);
            ConfigureKostprijsMaterialenEntities(modelBuilder);
            ConfigureHomeHeroProjectEntities(modelBuilder);
            ConfigureProjectWebsiteEntities(modelBuilder);
            ConfigureProjectBcoWebsiteEntities(modelBuilder);
            ConfigureTrajectEntities(modelBuilder);
            ConfigureDossierEntities(modelBuilder);
            ConfigureWerfverslagEntities(modelBuilder);
            ConfigureBorgEntities(modelBuilder);
            ConfigurePeppolEntities(modelBuilder);
            ConfigureVerkoopEntities(modelBuilder);
            ConfigureRecurringInvoiceEntities(modelBuilder);
            ConfigureRetainmentEntities(modelBuilder);
            ConfigurePuntRondgangEntities(modelBuilder);
            ConfigureCrmContactEntities(modelBuilder);
            ConfigureDocumentenEntities(modelBuilder);
            ConfigureTaakEntities(modelBuilder);
            ConfigureSchijfSjabloonEntities(modelBuilder);
            ConfigureBouwstaatEntities(modelBuilder);
            ConfigureProjectSjabloonEntities(modelBuilder);
            ConfigureMeldingSnoozeEntities(modelBuilder);
            ConfigurePlanningDeadlineEntities(modelBuilder);
            ConfigureCookieConsentEventEntities(modelBuilder);
            ConfigureSigningEntities(modelBuilder);
            ConfigureKlanten23Entities(modelBuilder);
            ConfigureGoogleLoginEntities(modelBuilder);
            ConfigureOutlookSyncEntities(modelBuilder);

            modelBuilder.Entity<BlogArtikel>(entity =>
            {
                entity.ToTable("BlogArtikel");
                entity.HasKey(e => e.Id);
                entity.HasMany(e => e.Blokken)
                      .WithOne(b => b.Artikel)
                      .HasForeignKey(b => b.ArtikelId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<BlogArtikelBlok>(entity =>
            {
                entity.ToTable("BlogArtikelBlok");
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<Vacature>(entity =>
            {
                entity.ToTable("Vacature");
                entity.HasKey(e => e.Id);
                entity.HasMany(e => e.TaakItems)
                      .WithOne(t => t.Vacature)
                      .HasForeignKey(t => t.VacatureId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.VereisteItems)
                      .WithOne(v => v.Vacature)
                      .HasForeignKey(v => v.VacatureId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.VoordeelItems)
                      .WithOne(v => v.Vacature)
                      .HasForeignKey(v => v.VacatureId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.SollicitatieStapItems)
                      .WithOne(s => s.Vacature)
                      .HasForeignKey(s => s.VacatureId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<VacatureTaak>(entity =>
            {
                entity.ToTable("VacatureTaak");
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<VacatureVereiste>(entity =>
            {
                entity.ToTable("VacatureVereiste");
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<VacatureVoordeel>(entity =>
            {
                entity.ToTable("VacatureVoordeel");
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<VacatureSollicitatieStap>(entity =>
            {
                entity.ToTable("VacatureSollicitatieStap");
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<VacatureSollicitatie>(entity =>
            {
                entity.ToTable("VacatureSollicitatie");
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Vacature)
                      .WithMany()
                      .HasForeignKey(e => e.VacatureId)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });
        }
    }
}
