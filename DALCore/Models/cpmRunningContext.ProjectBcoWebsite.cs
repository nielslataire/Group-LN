using Microsoft.EntityFrameworkCore;

namespace DALCore.Models;

public partial class cpmRunningContext
{
    public virtual DbSet<ProjectBcoWebsite> ProjectBcoWebsite { get; set; }
    public virtual DbSet<ProjectBcoVerloop> ProjectBcoVerloop { get; set; }

    private void ConfigureProjectBcoWebsiteEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProjectBcoWebsite>(entity =>
        {
            entity.ToTable("ProjectBcoWebsite");
            entity.HasKey(e => e.ProjectId);
            entity.Property(e => e.BcoType).HasMaxLength(20);
            entity.Property(e => e.Omvang).HasMaxLength(100);
            entity.Property(e => e.KorteZin).HasMaxLength(200);
            entity.Property(e => e.SeoTitle).HasMaxLength(120);
            entity.Property(e => e.SeoDescription).HasMaxLength(300);
            entity.Property(e => e.StartWerken).HasColumnType("date");
            entity.Property(e => e.VerkoopLink).HasMaxLength(300);
            entity.Property(e => e.UitgelichteFoto).HasMaxLength(260);
            entity.Property(e => e.VerhaalTitel).HasMaxLength(200);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.Project).WithMany().HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_ProjectBcoWebsite_Project");
        });

        modelBuilder.Entity<ProjectBcoVerloop>(entity =>
        {
            entity.ToTable("ProjectBcoVerloop");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Periode).HasMaxLength(100);
            entity.Property(e => e.Foto1).HasMaxLength(260);
            entity.Property(e => e.Foto2).HasMaxLength(260);
            entity.HasOne(d => d.Project).WithMany().HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_ProjectBcoVerloop_Project");
        });
    }
}
