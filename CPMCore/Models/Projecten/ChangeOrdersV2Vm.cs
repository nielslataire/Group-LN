using ServiceCore.Helpers;

namespace CPMCore.Models.Projecten;

/// <summary>gl-v2 view-model voor Projecten/ChangeOrdersV2 (design-handoff 20b, "Offertes &
/// wijzigingen — één lijst, één verloop: offerte → opgemaakt → verzonden → ondertekend → gefactureerd
/// → betaald"). De hub-pagina: offertes en WO's zijn dezelfde ChangeOrder-rijen (zie
/// ChangeOrderDetailV2Vm/ChangeOrderStatusHelper), hier enkel gegroepeerd per fase.</summary>
public class ChangeOrdersV2Vm
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = "";
    public bool CanWrite { get; set; }
    public bool SigningEnabled { get; set; }

    public List<ChangeOrderFunnelStepV2> Funnel { get; set; } = new();
    public List<ChangeOrderRowV2> Quotes { get; set; } = new();
    public List<ChangeOrderRowV2> Orders { get; set; } = new();

    /// <summary>Keuzes van de filter "Eenheid · klant": één per klantaccount dat in de lijst voorkomt.</summary>
    public List<ChangeOrderFilterOptionV2> UnitOptions { get; set; } = new();
    /// <summary>Keuzes van de filter "Aannemer": elke leverancier die in een offerte of wijzigingsopdracht voorkomt.</summary>
    public List<ChangeOrderFilterOptionV2> SupplierOptions { get; set; } = new();

    public int QuoteCount => Quotes.Count;
    /// <summary>Alle mogelijke statussen van een offerte (sleutel, label) voor de filter "Status offertes", in de volgorde van het verloop.</summary>
    public static readonly (string Key, string Label)[] QuoteStatuses =
    {
        ("concept", "Concept"), ("verzonden", "Verzonden"), ("verlopen", "Verlopen"), ("omgezet", "Omgezet"), ("gearchiveerd", "Gearchiveerd"),
    };
    /// <summary>Standaard zichtbaar: alle statussen behalve de omgezette offertes (die staan al als wijzigingsopdracht in de lijst) en de gearchiveerde.</summary>
    public static readonly string[] DefaultQuoteStatuses = { "concept", "verzonden", "verlopen" };
    public int QuoteStatusCount(string key) => Quotes.Count(q => q.QuoteStatusKey == key);
    public int OrderCount => Orders.Count;
    public int AllCount => QuoteCount + OrderCount;
    /// <summary>Tellers op de tabbladen: zonder de gearchiveerde.</summary>
    public int ActiveQuoteCount => Quotes.Count(r => !r.IsArchived);
    public int ActiveOrderCount => Orders.Count(r => !r.IsArchived);

    public decimal SignedExtraTotal => Orders.Where(o => o.Status >= ChangeOrderStatus.Ondertekend && o.Amount > 0).Sum(o => o.Amount);
    public decimal SignedReductionTotal => Orders.Where(o => o.Status >= ChangeOrderStatus.Ondertekend && o.Amount < 0).Sum(o => o.Amount);
    public decimal SignedNetTotal => SignedExtraTotal + SignedReductionTotal;
}

public class ChangeOrderFunnelStepV2
{
    public string Label { get; set; } = "";
    public int Count { get; set; }
    public bool IsHighlighted { get; set; }
}

public record ChangeOrderFilterOptionV2(string Id, string Text);

public class ChangeOrderRowV2
{
    public int Id { get; set; }
    public int ClientAccountId { get; set; }
    /// <summary>Alle leveranciers van de regels (per groep, migratie 140), met de oude documentkolom als terugval.</summary>
    public List<int> SupplierIds { get; set; } = new();
    /// <summary>Namen bij <see cref="SupplierIds"/>, voor het zoekveld.</summary>
    public List<string> SupplierNames { get; set; } = new();
    public bool IsQuote { get; set; }
    public string Number { get; set; } = "";
    public string ClientName { get; set; } = "";
    public string? UnitName { get; set; }
    public string Description { get; set; } = "";
    /// <summary>Onderwerp (zoals op het detailscherm); dit is de titel in de lijst, met de omschrijving als terugval.</summary>
    public string? Subject { get; set; }
    public string Title => !string.IsNullOrWhiteSpace(Subject) ? Subject! : Description;
    public string ProjectName { get; set; } = "";
    public string? SubText { get; set; }
    public bool SubTextIsWarning { get; set; }
    public string? SupplierName { get; set; }
    public string? SourceReference { get; set; } // "vanuit OF-008"
    public decimal Amount { get; set; }
    public ChangeOrderStatus Status { get; set; }
    public string StatusLabel => ChangeOrderStatusHelper.DisplayName(Status);
    /// <summary>Statuspil zoals in design-handoff 29a/28 ("Offerte · ingelezen", "Wacht op handtekening",
    /// "Goedgekeurd", …) + de .gl-v2-badge-toon (is-neutral/is-attention/is-positive/is-blocked/is-solid).</summary>
    public string PillLabel { get; set; } = "";
    public string PillTone { get; set; } = "is-neutral";
    /// <summary>Korte volgende-stap-hint rechts van de status ("nog om te zetten", "1 van 2 getekend").</summary>
    public string? Hint { get; set; }
    /// <summary>Telt mee onder het filter "Status: open" (nog werk aan): niet voor afgesloten WO's en niet
    /// voor een offerte die al omgezet is.</summary>
    public bool IsOpen { get; set; }
    /// <summary>Enkel voor een offerte: concept | verzonden | verlopen | omgezet | gearchiveerd (filter "Status offertes").</summary>
    public string? QuoteStatusKey { get; set; }
    /// <summary>Offerte: de WO die eruit gemaakt is (dan is ze "Omgezet").</summary>
    public int? ConvertedToId { get; set; }
    public string? ConvertedToNumber { get; set; }
    /// <summary>De compacte "Verloop"-strip (Stappenplan, variant Balk) — gebouwd door
    /// ChangeOrderStepsBuilder.BuildRow.</summary>
    public CPMCore.Models.GlV2.GlV2StepsVm Steps { get; set; } = new();
    public bool IsRejectedOrCancelled => Status == ChangeOrderStatus.Geweigerd || Status == ChangeOrderStatus.Geannuleerd;
    public bool CanRemind { get; set; }
    public bool IsArchived { get; set; }
    /// <summary>Verlopen (offerte voorbij haar geldigheid, of ondertekenlink van een WO vervallen) en nog niet gearchiveerd.</summary>
    public bool CanArchive { get; set; }
    public int? SigningCaseId { get; set; }
    public DateOnly ExpirationDate { get; set; }
}
