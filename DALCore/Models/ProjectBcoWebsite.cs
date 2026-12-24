#nullable disable
namespace DALCore.Models;

// BCO-specifieke website-inhoud per project voor bouwenconstructie.be (migratie 191).
public partial class ProjectBcoWebsite
{
    public int ProjectId { get; set; }
    public string BcoType { get; set; }
    public string Omvang { get; set; }
    public string KorteZin { get; set; }
    public string SeoTitle { get; set; }
    public string SeoDescription { get; set; }
    public byte? Fase { get; set; }
    public DateTime? StartWerken { get; set; }
    public string Opdracht { get; set; }
    public string VerhaalTitel { get; set; }
    public string VerhaalTekst { get; set; }
    public string BcoTekst { get; set; }
    public string VerkoopLink { get; set; }
    public int? HomeVolgorde { get; set; }
    public string UitgelichteFoto { get; set; }
    public DateTime UpdatedOn { get; set; }

    public virtual Project Project { get; set; }
}

public partial class ProjectBcoVerloop
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public byte Fase { get; set; }
    public string Periode { get; set; }
    public string Tekst { get; set; }
    public string Foto1 { get; set; }
    public string Foto2 { get; set; }

    public virtual Project Project { get; set; }
}
