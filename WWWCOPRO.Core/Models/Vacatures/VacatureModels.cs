#nullable disable
using System.ComponentModel.DataAnnotations;

namespace WWWCOPRO.Models.Vacatures;

public class SollicitatieModel
{
    public int VacatureId { get; set; }
    public string VacatureSlug { get; set; }
    public string VacatureTitel { get; set; }

    [Required(ErrorMessage = "Gelieve uw voornaam in te vullen")]
    [Display(Name = "Voornaam")]
    public string Voornaam { get; set; }

    [Required(ErrorMessage = "Gelieve uw achternaam in te vullen")]
    [Display(Name = "Achternaam")]
    public string Achternaam { get; set; }

    [Required(ErrorMessage = "Gelieve uw e-mailadres in te vullen")]
    [Display(Name = "E-mailadres")]
    [EmailAddress(ErrorMessage = "Het ingevulde e-mailadres is niet in het correcte formaat")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Gelieve uw telefoonnummer in te vullen")]
    [Display(Name = "Telefoonnummer")]
    [Phone(ErrorMessage = "Uw telefoonnummer is niet in het correcte formaat")]
    public string Telefoon { get; set; }

    [Display(Name = "Motivatie")]
    public string Motivatie { get; set; }

    [Display(Name = "Privacy-akkoord")]
    public bool PrivacyAkkoord { get; set; }

    public string FullName => string.Join(" ", new[] { Voornaam, Achternaam }.Where(s => !string.IsNullOrWhiteSpace(s)));
}

public class VacatureModel
{
    public int ID { get; set; }
    public string Titel { get; set; }
    public string Slug { get; set; }
    public string Categorie { get; set; }
    public string Locatie { get; set; }
    public string Dienstverband { get; set; }
    public string Opleiding { get; set; }
    public string Start { get; set; }
    public string KorteBeschrijving { get; set; }
    public string Beschrijving { get; set; }
    public string VideoBestand { get; set; }
    public string VideoPosterBestand { get; set; }
    public int SortOrder { get; set; }
    public DateTime AangemaaktOp { get; set; }
    public List<string> Takenpakket { get; set; } = new();
    public List<string> MustHaves { get; set; } = new();
    public List<string> MooiMeegenomen { get; set; } = new();
    public List<string> Voordelen { get; set; } = new();
    public List<VacatureSollicitatieStapModel> SollicitatieStappen { get; set; } = new();
    public List<VacatureModel> AndereVacatures { get; set; } = new();
}

public class VacatureSollicitatieStapModel
{
    public string Titel { get; set; }
    public string Tekst { get; set; }
}
