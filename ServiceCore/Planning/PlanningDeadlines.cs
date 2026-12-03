using FacadeCore;

namespace ServiceCore.Planning;

/// <summary>Een planning met haar berekende einde en de eenheden die eraan hangen.</summary>
public sealed record DeadlinePlanning(int Id, string Naam, bool IsHoofd, DateOnly Einde, IReadOnlyCollection<int> UnitIds);

/// <summary>Een koper met een eigen aanvangsdatum of uitvoeringstermijn, met zijn eigen deadline en eenheden.</summary>
public sealed record DeadlineKlant(int Id, string Naam, DateOnly Deadline, IReadOnlyCollection<int> UnitIds);

/// <summary>
/// De regels voor de deadlinewaarschuwingen (E5), zonder database. Het project: het einde van alle plannings samen tegenover de voorziene oplevering.
/// Een koper met een eigen termijn: het einde van de planning(en) van zijn eenheden tegenover zijn deadline; hangt geen van zijn eenheden aan een eigen planning,
/// dan telt het einde van het hele project. Te laat = het einde valt na de deadline; krap = nog <see cref="KrapTotEnMet"/> werkdagen marge of minder.
/// </summary>
public static class PlanningDeadlines
{
    /// <summary>Tot en met zoveel werkdagen marge geldt een planning als krap.</summary>
    public const int KrapTotEnMet = 9;

    public const string ProjectSleutel = "project";

    public static List<PlanningDeadline> Bereken(WerkKalender kal, bool metVerlet, DateOnly? projectDeadline,
        IReadOnlyList<DeadlinePlanning> plannings, IReadOnlyList<DeadlineKlant> klanten)
    {
        var uit = new List<PlanningDeadline>();
        if (plannings.Count == 0) return uit;
        var projectEinde = plannings.Max(p => p.Einde);

        if (projectDeadline is DateOnly pd && Beoordeel(kal, metVerlet, projectEinde, pd) is { } oordeel)
        {
            var teLaat = plannings.Count > 1 ? plannings.Where(p => !p.IsHoofd && p.Einde > pd).Select(p => p.Naam).ToList() : new List<string>();
            uit.Add(new PlanningDeadline
            {
                Sleutel = ProjectSleutel, Naam = "Oplevering van het project", Einde = projectEinde, Deadline = pd,
                Marge = oordeel.Marge, Ernst = oordeel.Ernst, Plannings = teLaat.Count > 0 ? string.Join(", ", teLaat) : null,
            });
        }

        foreach (var k in klanten)
        {
            var eigen = plannings.Where(p => !p.IsHoofd && p.UnitIds.Any(k.UnitIds.Contains)).ToList();
            var einde = eigen.Count > 0 ? eigen.Max(p => p.Einde) : projectEinde;
            if (Beoordeel(kal, metVerlet, einde, k.Deadline) is not { } o) continue;
            uit.Add(new PlanningDeadline
            {
                Sleutel = "klant:" + k.Id, ClientAccountId = k.Id, Naam = k.Naam, Einde = einde, Deadline = k.Deadline,
                Marge = o.Marge, Ernst = o.Ernst,
                BouwPlanningId = eigen.Count > 0 ? eigen.OrderByDescending(p => p.Einde).First().Id : null,
                Plannings = eigen.Count > 0 ? string.Join(", ", eigen.Select(p => p.Naam)) : null,
            });
        }

        return uit.OrderBy(x => x.Marge).ThenBy(x => x.Naam, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    /// <summary>Werkdagen marge tussen einde en deadline; negatief = te laat. Een einde na de deadline is altijd minstens 1 dag te laat, ook als er tussen beide geen werkdag ligt.</summary>
    public static int Marge(WerkKalender kal, bool metVerlet, DateOnly einde, DateOnly deadline)
        => einde > deadline ? -Math.Max(1, kal.Tel(deadline, einde, metVerlet)) : kal.Tel(einde, deadline, metVerlet);

    /// <summary>Marge in werkdagen (negatief = te laat) en de ernst; null als er meer marge is dan de grens.</summary>
    private static (int Marge, PlanningDeadlineErnst Ernst)? Beoordeel(WerkKalender kal, bool metVerlet, DateOnly einde, DateOnly deadline)
    {
        var marge = Marge(kal, metVerlet, einde, deadline);
        if (marge < 0) return (marge, PlanningDeadlineErnst.TeLaat);
        return marge <= KrapTotEnMet ? (marge, PlanningDeadlineErnst.Krap) : null;
    }
}
