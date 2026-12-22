namespace WWWCOPRO;

public class HomeHeroFeaturedModel
{
    public string? Kicker { get; set; }
    public string? Titel { get; set; }
    public string? Tekst { get; set; }
    public string? ProjectTitel { get; set; }
    public string? ImageSrc { get; set; }
    public string? VideoSrc { get; set; }
    public bool IsVideo { get; set; }
    public string? DetailUrl { get; set; }
    /// <summary>Breedte-varianten van ImageSrc (zelfde V4Pic/V4Html.Img-mechanisme als Projects/Detail); null als de foto geen varianten heeft of het een video is.</summary>
    public V4Pic? Pic { get; set; }
}
