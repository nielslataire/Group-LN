using System;
using System.Collections.Generic;

namespace FacadeCore
{
    // BCO-specifieke website-inhoud van een project (bouwenconstructie.be). Tabellen ProjectBcoWebsite en ProjectBcoVerloop.
    public class ProjectBcoWebsiteDto
    {
        public int ProjectId { get; set; }
        // nieuwbouw | meergezins | verkaveling | verbouwing
        public string BcoType { get; set; }
        public string Omvang { get; set; }
        public string KorteZin { get; set; }
        public string SeoTitle { get; set; }
        public string SeoDescription { get; set; }
        // werf: 1 Grondwerk .. 6 Oplevering
        public int? Fase { get; set; }
        public DateOnly? StartWerken { get; set; }
        public string Opdracht { get; set; }
        public string VerhaalTitel { get; set; }
        public string VerhaalTekst { get; set; }
        public string BcoTekst { get; set; }
        public string VerkoopLink { get; set; }
        public int? HomeVolgorde { get; set; }
        // bestandsnaam van de projectfoto die groot getoond wordt op startpagina, Over BCO en Contact (leeg = automatisch)
        public string UitgelichteFoto { get; set; }
        public List<ProjectBcoVerloopDto> Verloop { get; set; } = new List<ProjectBcoVerloopDto>();
        // beschikbare foto's van het project (bestandsnamen) om in het verloop te kiezen
        public List<string> Fotos { get; set; } = new List<string>();
    }

    public class ProjectBcoVerloopDto
    {
        public int Fase { get; set; }
        public string Periode { get; set; }
        public string Tekst { get; set; }
        public string Foto1 { get; set; }
        public string Foto2 { get; set; }
    }
}
