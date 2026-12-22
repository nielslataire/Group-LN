#nullable disable
using System.ComponentModel.DataAnnotations;
using BOCore;

namespace WWWCOPRO;

public class ProjectDetailModel
{
    public ProjectBO Data { get; set; }
    public ProjectSalesDataBO SalesData { get; set; }
    public ProjectSalesSettingsBO SalesSetttings { get; set; }
}

public class ProjectSendPlanModel
{
    public int UnitId { get; set; }
    [EmailAddress(ErrorMessage = "Emailadres is niet geldig")][Display(Name = "Emailadres")][Required(ErrorMessage = "Uw emailadres is verplicht")]
    public string Email { get; set; }
    [Display(Name = "Telefoonnummer")][Required(ErrorMessage = "Uw telefoonnummer is verplicht")]
    public string Phone { get; set; }
    [Display(Name = "Voornaam")]
    public string Firstname { get; set; }
    [Display(Name = "Familienaam")]
    public string Name { get; set; }
}

public class ProjectSendDocModel
{
    public int DocId { get; set; }
    [EmailAddress(ErrorMessage = "Emailadres is niet geldig")][Display(Name = "Emailadres")][Required(ErrorMessage = "Uw emailadres is verplicht")]
    public string Email { get; set; }
    [Display(Name = "Telefoonnummer")][Required(ErrorMessage = "Uw telefoonnummer is verplicht")]
    public string Phone { get; set; }
    [Display(Name = "Voornaam")]
    public string Firstname { get; set; }
    [Display(Name = "Familienaam")]
    public string Name { get; set; }
}

public class ProjectSendBrochureModel
{
    public int DocId { get; set; }
    [EmailAddress(ErrorMessage = "Emailadres is niet geldig")][Display(Name = "Emailadres")][Required(ErrorMessage = "Uw emailadres is verplicht")]
    public string Email { get; set; }
    [Display(Name = "Telefoonnummer")][Required(ErrorMessage = "Uw telefoonnummer is verplicht")]
    public string Phone { get; set; }
    [Display(Name = "Voornaam")][Required(ErrorMessage = "Uw voornaam is verplicht")]
    public string Firstname { get; set; }
    [Display(Name = "Familienaam")][Required(ErrorMessage = "Uw familienaam is verplicht")]
    public string Name { get; set; }
}

public class ProjectInschrijvingFormModel
{
    public string ProjectSlug { get; set; }
    [Display(Name = "Voornaam")][Required(ErrorMessage = "Uw voornaam is verplicht")]
    public string Firstname { get; set; }
    [Display(Name = "Naam")][Required(ErrorMessage = "Uw naam is verplicht")]
    public string Name { get; set; }
    [EmailAddress(ErrorMessage = "Emailadres is niet geldig")][Display(Name = "E-mailadres")][Required(ErrorMessage = "Uw emailadres is verplicht")]
    public string Email { get; set; }
    [Display(Name = "Telefoonnummer")][Required(ErrorMessage = "Uw telefoonnummer is verplicht")]
    public string Phone { get; set; }
    [Display(Name = "Interesse in")]
    public string Interest { get; set; }
    [Display(Name = "Opmerkingen")]
    public string Remarks { get; set; }
}

public class ProjectSendMailModel
{
    public int ProjectId { get; set; }
    [EmailAddress(ErrorMessage = "Emailadres is niet geldig")][Display(Name = "Emailadres")][Required(ErrorMessage = "Uw emailadres is verplicht")]
    public string Email { get; set; }
    [Display(Name = "Telefoonnummer")][Required(ErrorMessage = "Uw telefoonnummer is verplicht")]
    public string Phone { get; set; }
    [Display(Name = "Voornaam")]
    public string Firstname { get; set; }
    [Display(Name = "Naam")]
    public string Name { get; set; }
    [Display(Name = "Uw vraag")]
    public string Question { get; set; }
}
