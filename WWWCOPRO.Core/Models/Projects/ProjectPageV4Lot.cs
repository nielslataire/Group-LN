#nullable disable
namespace WWWCOPRO;

public class V4Lot
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    /// <summary>Bebouwing uit CPMCore (Projecten/EditUnit): "Open bebouwing" / "Halfopen bebouwing" / "Gesloten bebouwing"; leeg = niet ingevuld.</summary>
    public string BuildingLabel { get; set; }
    public int LivingArea { get; set; }
    public int LandArea { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public string GardenOrientation { get; set; }
    public string EnergyLevel { get; set; }
    /// <summary>"Beschikbaar" | "Optie" | "Verkocht"</summary>
    public string Status { get; set; }
    public string Description { get; set; }
    public string RenderUrl { get; set; }
    /// <summary>Heeft een grondplan: de download loopt via hetzelfde formulier/modal als op de gewone projectpagina (Projects/SendPlan).</summary>
    public bool HasPlan { get; set; }
    /// <summary>Perceelcontour in % van de luchtfoto: "x,y x,y x,y"</summary>
    public string Polygon { get; set; }
    public double LabelX { get; set; }
    public double LabelY { get; set; }
    /// <summary>Zoomfactor bij selectie; 0 = standaard (2,1)</summary>
    public double Zoom { get; set; }
    public List<V4Finish> Finishes { get; set; } = new();

    public bool IsAvailable => Status == "Beschikbaar";

    /// <summary>Prijs bekend en zichtbaar (anders "op aanvraag").</summary>
    public bool HasPrice => Finishes.Count > 0;

    public bool IsSold => Status == "Verkocht";

    public string TypeLabel
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(BuildingLabel)) return BuildingLabel;
            // Voorbeelddata gebruikt Type = "Halfopen"/"Gesloten"/"Open"; echte eenheden zonder bebouwing tonen enkel hun type ("Woning").
            if (new[] { "Open", "Halfopen", "Gesloten" }.Contains(Type)) return Type + " bebouwing";
            return Type;
        }
    }

    /// <summary>Eerste afwerking = hoofdprijs (volledig afgewerkt) zoals in het design.</summary>
    public decimal? FromPrice => Finishes.Count == 0 ? null : Finishes[0].Price;
}
