#nullable disable
using Microsoft.EntityFrameworkCore;

namespace DALCore.Models;

/// <summary>Deadlinewaarschuwingen van de planning (migratie 177). DbSet + mapping, aangeroepen vanuit <c>OnModelCreatingPartial</c>.</summary>
public partial class cpmRunningContext
{
    public virtual DbSet<PlanningDeadlineStatus> PlanningDeadlineStatus { get; set; }

    private void ConfigurePlanningDeadlineEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlanningDeadlineStatus>(entity =>
        {
            entity.ToTable("PlanningDeadlineStatus");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.ProjectId, e.Sleutel }, "UX_PlanningDeadlineStatus_Project_Sleutel").IsUnique();
            entity.Property(e => e.Sleutel).IsRequired().HasMaxLength(40);
            entity.Property(e => e.Naam).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Plannings).HasMaxLength(1000);
        });
    }
}
