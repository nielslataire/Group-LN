using BOCore;

namespace WWWCOPRO;

/// <summary>Model van het projectenoverzicht (Projects/Index).</summary>
public class ProjectModel
{
    public List<ProjectBO> Projects { get; set; } = new();
    public List<ProjectStatusBO>? Statuses { get; set; }
    public List<ProjectSalesDataBO> SalesData { get; set; } = new();
    public List<ProjectSalesSettingsBO> SalesSettings { get; set; } = new();

    /// <summary>Promobadges per project-id (enkel actieve; de periode wordt bij het tonen gecontroleerd), zie ProjectPromoReader.</summary>
    public Dictionary<int, ProjectPromo> Promos { get; set; } = new();

    /// <summary>Badge die vandaag zichtbaar is voor dit project, anders null.</summary>
    public ProjectPromo? PromoFor(int projectId)
        => Promos != null && Promos.TryGetValue(projectId, out var p) && p.IsVisibleOn(DateTime.Today) ? p : null;
}
