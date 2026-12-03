namespace FacadeCore;

public enum PlanningDeadlineErnst
{
    /// <summary>Nog 10 werkdagen marge of minder.</summary>
    Krap = 1,
    /// <summary>Het berekende einde valt na de deadline.</summary>
    TeLaat = 2,
}

/// <summary>Eén deadlinewaarschuwing van een project: de oplevering van het project of die van een koper met een eigen termijn.</summary>
public sealed class PlanningDeadline
{
    /// <summary>"project" of "klant:{id}": uniek binnen een project.</summary>
    public string Sleutel { get; set; } = "";
    public int ProjectId { get; set; }
    public int? ClientAccountId { get; set; }
    /// <summary>De planning van de koper die het laatst eindigt; leeg bij het project of zonder eigen planning.</summary>
    public int? BouwPlanningId { get; set; }
    public string Naam { get; set; } = "";
    /// <summary>Namen van de betrokken plannings (project: de plannings die na de deadline eindigen).</summary>
    public string? Plannings { get; set; }
    public DateOnly Einde { get; set; }
    public DateOnly Deadline { get; set; }
    /// <summary>Werkdagen marge; negatief = te laat.</summary>
    public int Marge { get; set; }
    public PlanningDeadlineErnst Ernst { get; set; }

    /// <summary>Eén zin voor dashboard, projectdetail en mail, zonder projectnaam.</summary>
    public string Tekst
    {
        get
        {
            var nl = System.Globalization.CultureInfo.GetCultureInfo("nl-BE");
            var wie = ClientAccountId == null ? "Oplevering" : "Oplevering van " + Naam;
            var dagen = Math.Abs(Marge) == 1 ? "1 werkdag" : Math.Abs(Marge) + " werkdagen";
            var staat = Ernst == PlanningDeadlineErnst.TeLaat ? dagen + " te laat" : "nog " + dagen + " marge";
            var welke = string.IsNullOrWhiteSpace(Plannings) ? "" : " · " + Plannings;
            return $"{wie}: {staat} (einde {Einde.ToString("dd/MM/yyyy", nl)}, deadline {Deadline.ToString("dd/MM/yyyy", nl)}){welke}";
        }
    }
}

/// <summary>Bewaakt de opleverdeadlines van de planningen: berekent, bewaart de stand voor het dashboard en mailt de projectleider.</summary>
public interface IPlanningDeadlineService
{
    /// <summary>De projecten die bewaakt moeten worden (met een actieve planning), plus die waarvan nog een stand bewaard is.</summary>
    Task<List<int>> TeBewakenProjecten();

    /// <summary>Berekent de waarschuwingen van een project opnieuw en bewaart ze.</summary>
    Task<List<PlanningDeadline>> Ververs(int projectId);

    /// <summary>Mailt de projectleider over deadlines die nieuw te laat zijn of verder uitliepen. Geeft het aantal gemelde deadlines.</summary>
    Task<int> Mail(int projectId);

    /// <summary>De bewaarde waarschuwingen van deze projecten.</summary>
    Task<List<PlanningDeadline>> Bewaard(IReadOnlyCollection<int> projectIds);
}

/// <summary>Wat het dashboard van de projectleider per project uit de planning toont (werfkaart, meldingen, KPI Achterstallig).</summary>
public sealed class PlanningDashboardProject
{
    public int ProjectId { get; set; }
    public bool HeeftPlanning { get; set; }
    /// <summary>De aanvangsdatum van de bouwwerken, anders de eerste dag van de planning.</summary>
    public DateOnly? Start { get; set; }
    /// <summary>Het einde van alle plannings samen.</summary>
    public DateOnly? Einde { get; set; }
    /// <summary>Aanvangsdatum plus uitvoeringstermijn; leeg zolang een van beide ontbreekt.</summary>
    public DateOnly? Deadline { get; set; }
    /// <summary>Werkdagen marge tot de deadline; negatief = te laat. Leeg zonder deadline.</summary>
    public int? Marge { get; set; }
    /// <summary>Waar de uitvoering vandaag volgens de planning zou moeten staan (0-100); leeg zonder aanvangsdatum of vóór de start.</summary>
    public int? GeplandPct { get; set; }
    /// <summary>Aantal taken voorbij hun einddatum die niet afgevinkt zijn.</summary>
    public int Achterstallig { get; set; }
    /// <summary>De krappe en overschreden deadlines (project en kopers), zoals in de meldingen.</summary>
    public List<PlanningDeadline> Deadlines { get; set; } = new();
}
