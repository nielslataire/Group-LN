namespace WWWCOPRO.Models.Team;

/// <summary>
/// Eén persoon op /team. <see cref="Sleutel"/> is ook de bestandsnaam van de video en de still:
/// Content/video/team/{sleutel}.mp4 en Content/video/team/{sleutel}.jpg.
/// </summary>
public record TeamLid(string Sleutel, string Voornaam, string Achternaam, string Functie, string Omschrijving, string Email, string? Telefoon, string Foto)
{
    public string Naam => Voornaam + " " + Achternaam;

    /// <summary>"+32 (0)495 29 81 53" wordt "+32495298153".</summary>
    public string? TelefoonLink => Telefoon?.Replace("(0)", "").Replace(" ", "");

    /// <summary>De still uit de video, of de gewone foto zolang er geen still is.</summary>
    public string StillUrl { get; init; } = Foto;

    /// <summary>Null zolang er geen video is: de kaart toont dan enkel de still.</summary>
    public string? VideoUrl { get; init; }
}

public record TeamGroep(string Titel, IReadOnlyList<TeamLid> Leden);

public static class TeamLijst
{
    private const string FotoMap = "~/Content/img/team/";

    public static readonly IReadOnlyList<TeamGroep> Groepen = new[]
    {
        new TeamGroep("Bestuur", new[]
        {
            new TeamLid("ignace", "Ignace", "Lataire", "Bestuurder", "Richtte Group LN op in 1999, na jaren als werfleider en projectleider.", "ignace.lataire@groupln.be", "+32 (0)495 29 81 53", FotoMap + "ignace.jpg"),
            new TeamLid("nele", "Nele", "Lataire", "Bestuurder", "Leidt Group LN samen met Niels, met ervaring bij een totaalaannemer.", "nele.lataire@groupln.be", "+32 (0)495 29 81 56", FotoMap + "nele.jpg"),
            new TeamLid("niels", "Niels", "Lataire", "Bestuurder", "Leidt Group LN samen met Nele en zet het familiebedrijf voort.", "niels.lataire@groupln.be", "+32 (0)495 29 81 52", FotoMap + "niels.jpg"),
        }),
        new TeamGroep("Projecten en administratie", new[]
        {
            new TeamLid("nico", "Nico", "Decuyper", "Project Manager", "Uw aanspreekpunt voor de opvolging van lopende projecten.", "nico.decuyper@groupln.be", "+32 (0)496 25 23 38", FotoMap + "nico.jpg"),
            new TeamLid("stefanie", "Stefanie", "De Smul", "Projectvoorbereider", "Uw aanspreekpunt voor projecten in voorbereiding.", "stefanie@groupln.be", null, FotoMap + "stefanie.jpeg"),
            new TeamLid("sheila", "Sheila", "Toussaint", "Administratie en boekhouding", "Uw aanspreekpunt voor facturen en administratie.", "sheila@groupln.be", "+32 (0)9 223 03 27", FotoMap + "sheila.jpg"),
        }),
    };
}
