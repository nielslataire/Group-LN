#nullable disable
using System.ComponentModel.DataAnnotations;

namespace WWWCOPRO;

public class MailModel
{
    [Required(ErrorMessage = "Gelieve uw voornaam in te vullen")]
    [Display(Name = "Voornaam")]
    public string Voornaam { get; set; }

    [Required(ErrorMessage = "Gelieve uw achternaam in te vullen")]
    [Display(Name = "Achternaam")]
    public string Achternaam { get; set; }

    [Required(ErrorMessage = "Gelieve uw email adres in te vullen")]
    [Display(Name = "E-mailadres")]
    [EmailAddress(ErrorMessage = "Het ingevulde email adres is niet in het correcte formaat")]
    public string EmailTo { get; set; }

    [Display(Name = "Telefoonnummer")]
    [Phone(ErrorMessage = "Uw telefoonnummer is niet in het correcte formaat")]
    public string Phone { get; set; }

    [Required(ErrorMessage = "Gelieve een onderwerp te kiezen")]
    [Display(Name = "Onderwerp")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Gelieve uw bericht in te vullen")]
    [Display(Name = "Uw bericht")]
    public string Message { get; set; }

    [Display(Name = "Privacy-akkoord")]
    public bool PrivacyAkkoord { get; set; }

    /// <summary>Volledige naam, samengesteld uit Voornaam + Achternaam — gebruikt voor e-mails en opslag.</summary>
    public string FullName => string.Join(" ", new[] { Voornaam, Achternaam }.Where(s => !string.IsNullOrWhiteSpace(s)));
}
