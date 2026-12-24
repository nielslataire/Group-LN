#nullable disable
using System;

namespace DALCore.Models;

/// <summary>
/// Eén boekingsregel van een aankoopboeking uit Octopus (migratie 193). De synchronisatie bewaart ze per facturatiebedrijf (= per dossier,
/// dus per rekeningstelsel), zodat CPM kan leren welke rekening en btw-code een leverancier daar gewoonlijk krijgt.
/// </summary>
public partial class OctopusBoekingsRegel
{
    public int Id { get; set; }
    public int IssuerCompanyId { get; set; }
    /// <summary>Id van de boeking in Octopus (boekjaar_dagboek_nummer).</summary>
    public string OctopusExternalId { get; set; }
    public int LineNr { get; set; }
    public int? SupplierRelationKey { get; set; }
    /// <summary>De leverancier in CPM, indien gekend.</summary>
    public int? CompanyId { get; set; }
    public DateOnly DocumentDate { get; set; }
    public int AccountKey { get; set; }
    public string VatCodeKey { get; set; }
    public decimal BaseAmount { get; set; }
    public decimal VatAmount { get; set; }
    public string Comment { get; set; }
    public DateTime UpdatedAt { get; set; }
}
