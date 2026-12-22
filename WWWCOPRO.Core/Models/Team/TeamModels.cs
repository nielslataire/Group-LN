namespace WWWCOPRO.Models.Team;

/// <summary>
/// Eén persoon op /team. <see cref="Sleutel"/> is ook de bestandsnaam van de video en de still:
/// Content/video/team/{sleutel}.mp4 en Content/video/team/{sleutel}.jpg.
/// </summary>
public record TeamLid(string Sleutel, string Voornaam, string Achternaam, string Functie, string Tekst, string Email, string Foto)
{
    public string Naam => Voornaam + " " + Achternaam;

    /// <summary>De still uit de video, of de gewone foto zolang er geen still is.</summary>
    public string StillUrl { get; init; } = Foto;

    /// <summary>Null zolang er geen video is: het raam licht dan op zonder beeld af te spelen.</summary>
    public string? VideoUrl { get; init; }
}

public static class TeamLijst
{
    private const string FotoMap = "~/Content/img/team/";

    /// <summary>Volgorde van de ramen: per verdieping van links naar rechts, drie per verdieping.</summary>
    public static readonly IReadOnlyList<TeamLid> Leden = new[]
    {
        new TeamLid("ignace", "Ignace", "Lataire", "Bestuurder", "Begon in 1999 met Group LN en kent de werf als zijn broekzak. Pater familias, ook voor wie geen Lataire heet.", "ignace.lataire@groupln.be", FotoMap + "ignace.jpg"),
        new TeamLid("nele", "Nele", "Lataire", "Bestuurder", "Leerde de stiel eerst elders en kwam toen thuis. Leidt de zaak vandaag samen met Niels.", "nele.lataire@groupln.be", FotoMap + "nele.jpg"),
        new TeamLid("niels", "Niels", "Lataire", "Bestuurder", "Schoof als laatste Lataire mee aan tafel. Bouwt samen met Nele verder aan wat Ignace begon.", "niels.lataire@groupln.be", FotoMap + "niels.jpg"),
        new TeamLid("nico", "Nico", "Decuyper", "Project Manager", "Geen Lataire, wel familie. Houdt uw project op koers tot de sleutel in uw hand ligt.", "nico.decuyper@groupln.be", FotoMap + "nico.jpg"),
        new TeamLid("stefanie", "Stefanie", "De Smul", "Projectvoorbereider", "Is al volop met uw thuis bezig nog voor er één steen ligt.", "stefanie@groupln.be", FotoMap + "stefanie.jpeg"),
        new TeamLid("sheila", "Sheila", "Toussaint", "Administratie en boekhouding", "Laat alles kloppen tot na de komma. Weet van elke factuur waar ze woont.", "sheila@groupln.be", FotoMap + "sheila.jpg"),
    };
}
