#nullable disable
namespace DALCore.Models;

// Migratie 189_BudgetParamsOpstal.sql
public partial class BudgetParams
{
    /// <summary>Hoe de grond verworven wordt: 0 = aankoop (standaard), 1 = recht van opstal (migratie 189).</summary>
    public int VerwervingswijzeGrond { get; set; }

    /// <summary>Opstal: vaste prijs waaraan de grond na OpstalMaandenTotAankoop gekocht wordt (verschilt van de gewone AankoopprijsGrond).</summary>
    public decimal? OpstalAankoopprijsGrond { get; set; }

    /// <summary>Opstal: aantal maanden (x) tot de aankoop van het niet-verkochte deel.</summary>
    public int? OpstalMaandenTotAankoop { get; set; }

    /// <summary>Opstal: jaarlijkse canon aan de grondeigenaar (leeg of 0 = geen canon, geen indexatie).</summary>
    public decimal? OpstalCanonPerJaar { get; set; }

    /// <summary>Opstal: eenmalige vergoeding aan de grondeigenaar bij het vestigen (leeg of 0 = geen).</summary>
    public decimal? OpstalVergoedingEenmalig { get; set; }

    /// <summary>Opstal: registratierecht op canon (over x maanden) plus eenmalige vergoeding, als fractie. Leeg = 0 (door de notaris te bevestigen).</summary>
    public decimal? OpstalRegistratierechtPerc { get; set; }

    /// <summary>Opstal: aktekosten van het opstalrecht, excl. btw, in totaal.</summary>
    public decimal? OpstalAktekosten { get; set; }

    /// <summary>Opstal: aandeel (fractie) dat na x maanden nog niet verkocht is in het tussenscenario. Leeg = 50 %.</summary>
    public decimal? OpstalAandeelTussen { get; set; }

    /// <summary>Opstal: maanden dat het aangekochte deel nog gefinancierd wordt tot het verkocht is. Leeg = StraightloanGrondMaanden.</summary>
    public int? OpstalMaandenNaAankoop { get; set; }
}
