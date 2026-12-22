using System.ComponentModel.DataAnnotations;
using BOCore;

namespace WWWCOPRO;

public class ReferencesModel
{
    public List<ProjectBO> Projects { get; set; } = new();
}

public class ReferenceDetailModel
{
    public ProjectBO? Data { get; set; }
    [Display(Name = "Projectontwikkelaar")]
    public CompanyBO? Developer { get; set; }
    [Display(Name = "Bouwheer")]
    public CompanyBO? Builder { get; set; }
    [Display(Name = "Architect")]
    public CompanyBO? Architect { get; set; }
}
