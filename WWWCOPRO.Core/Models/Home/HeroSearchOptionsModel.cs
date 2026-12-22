namespace WWWCOPRO;

public class HeroSearchOptionsModel
{
    public List<string> Regios { get; set; } = new();
    public List<HeroPriceBracket> PriceBrackets { get; set; } = new();
    public List<HeroUnitCategory> UnitCategories { get; set; } = new();
    public bool ShowTypeField { get; set; }
}

public class HeroPriceBracket
{
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public string? Label { get; set; }
}

public class HeroUnitCategory
{
    public string? Key { get; set; }
    public string? Label { get; set; }
}
