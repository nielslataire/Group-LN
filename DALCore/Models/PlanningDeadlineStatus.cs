#nullable disable
using System;

namespace DALCore.Models;

/// <summary>
/// De laatst berekende deadlinewaarschuwing van een project of koper (migratie 177). Er staat enkel een rij zolang de deadline krap of overschreden is.
/// De velden <c>Gemaild*</c> onthouden wat de projectleider al per e-mail kreeg, zodat dezelfde overschrijding niet opnieuw gemeld wordt.
/// </summary>
public partial class PlanningDeadlineStatus
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    /// <summary>"project" of "klant:{id}".</summary>
    public string Sleutel { get; set; }

    public int? ClientAccountId { get; set; }

    public int? BouwPlanningId { get; set; }

    public string Naam { get; set; }

    public string Plannings { get; set; }

    public DateOnly Einde { get; set; }

    public DateOnly Deadline { get; set; }

    /// <summary>Werkdagen marge; negatief = te laat.</summary>
    public int Marge { get; set; }

    /// <summary>1 = krap, 2 = te laat.</summary>
    public byte Ernst { get; set; }

    public DateTime BerekendOp { get; set; }

    public int? GemaildMarge { get; set; }

    public DateOnly? GemaildDeadline { get; set; }

    public DateTime? GemaildOp { get; set; }
}
