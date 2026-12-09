#nullable disable
using System;

namespace DALCore.Models;

/// <summary>
/// Een vorige stand van de bouwplanning van een project (migratie 183): de momentopname van vóór een reeks wijzigingen,
/// om er later naar terug te keren. Zie PlanningService (BewaarVersieAsync, versieTerugzetten).
/// </summary>
public partial class PlanningVersie
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    /// <summary>Het moment van de stand (UTC): net vóór de eerste wijziging van de reeks.</summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>Wie daarna wijzigde.</summary>
    public string UserId { get; set; }

    /// <summary>Het commando dat daarna volgde (taakToevoegen, importeren, ...).</summary>
    public string Aanleiding { get; set; }

    public int AantalTaken { get; set; }

    public DateOnly? Einde { get; set; }

    /// <summary>JSON zoals PlanningService.Momentopname.</summary>
    public string Momentopname { get; set; }

    /// <summary>Laatste wijziging van de reeks (UTC).</summary>
    public DateTime LaatstGewijzigd { get; set; }
}
