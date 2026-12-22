#nullable disable
namespace WWWCOPRO.Models.Blog;

public class BlogArtikelModel
{
    public int ID { get; set; }
    public string Titel { get; set; }
    public string Slug { get; set; }
    public string PreviewTekst { get; set; }
    public string DetailTitel { get; set; }
    public string DetailTitelTekst { get; set; }
    public string FotoBestand { get; set; }
    public DateTime Datum { get; set; }
    public bool IsGepubliceerd { get; set; }
    public int LeestijdMinuten { get; set; }
    public string MetaTitel { get; set; }
    public string MetaOmschrijving { get; set; }
    public string MetaKeywords { get; set; }
    public string GeoRegio { get; set; }
    public string GeoPlaatsnaam { get; set; }
    public string GeoPositie { get; set; }
    public string Link1Type { get; set; }
    public int? Link1Id { get; set; }
    public string Link2Type { get; set; }
    public int? Link2Id { get; set; }
    public string Link3Type { get; set; }
    public int? Link3Id { get; set; }
    public List<BlogArtikelBlokModel> Blokken { get; set; } = new();
    public List<BlogArtikelFaqModel> FaqItems { get; set; } = new();
    public List<OntdekMeerItemModel> OntdekMeer { get; set; } = new();
}

public class OntdekMeerItemModel
{
    public string ItemType { get; set; }
    public string Titel { get; set; }
    public string Slug { get; set; }
    public string FotoUrl { get; set; }
    public bool IsVideo { get; set; }
    public string VideoUrl { get; set; }
    public DateTime? Datum { get; set; }
    public string PreviewTekst { get; set; }
    public string Street { get; set; }
    public string Gemeente { get; set; }
    public int? MinSlaapkamers { get; set; }
    public int? MaxSlaapkamers { get; set; }
    public string AantalEenheden { get; set; }
    public decimal? VanafPrijs { get; set; }
    public bool IsCasco { get; set; }
}

public class BlogArtikelFaqModel
{
    public int ID { get; set; }
    public int SortOrder { get; set; }
    public string Vraag { get; set; }
    public string Antwoord { get; set; }
}

public class BlogArtikelBlokModel
{
    public int ID { get; set; }
    public int SortOrder { get; set; }
    public string BlokType { get; set; } = "tekst";
    public string Titel { get; set; }
    public string RijkeTekst { get; set; }
    public string FotoBestand { get; set; }
    public string KnopTekst { get; set; }
    public string KnopUrl { get; set; }
}
