using System.Globalization;
using ClosedXML.Excel;
using FacadeCore;

namespace ServiceCore.Planning;

/// <summary>
/// Zet de rijen van één planning om naar een Excel-bestand (D4): één blad met de fases en taken (WBS, naam, duur, start, einde, voorgangers, uitvoerder,
/// voortgang, speling, kritiek) en bovenaan de kop van de planning. Zuivere functie op <see cref="PlanningStaat"/>, zodat ze los te testen is.
/// </summary>
public static class PlanningExcel
{
    private static readonly string[] Koppen = { "WBS", "Taak", "Duur (werkdagen)", "Start", "Einde", "Voorgangers", "Uitvoerder", "Voortgang %", "Speling", "Kritiek", "Notitie" };

    private static DateTime? Datum(string? iso)
        => DateTime.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d.Date : null;

    public static byte[] Maak(PlanningStaat staat, string projectNaam)
    {
        var planning = staat.Planningen.FirstOrDefault(p => p.Id == staat.ActiefPlanningId);
        var bladNaam = Blad(planning?.Naam ?? "Planning");
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(bladNaam);

        ws.Cell(1, 1).Value = $"{projectNaam} · {planning?.Naam ?? "Planning"}";
        ws.Cell(1, 1).Style.Font.Bold = true; ws.Cell(1, 1).Style.Font.FontSize = 14;
        var kop = staat.Kop;
        var info = new List<string>();
        if (Datum(kop.Start) is DateTime s) info.Add("Start " + s.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
        if (Datum(kop.Einde) is DateTime e) info.Add("Einde " + e.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
        info.Add(kop.DuurWerkdagen + " werkdagen");
        if (kop.Uitvoeringstermijn is int term && term > 0) info.Add("termijn " + term + " werkdagen");
        if (kop.Marge is int marge) info.Add("marge " + marge + " werkdagen");
        ws.Cell(2, 1).Value = string.Join(" · ", info);
        ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromHtml("#5B6B5E");

        const int kopRij = 4;
        for (var c = 0; c < Koppen.Length; c++)
        {
            var cel = ws.Cell(kopRij, c + 1);
            cel.Value = Koppen[c];
            cel.Style.Font.Bold = true; cel.Style.Font.FontColor = XLColor.White; cel.Style.Fill.BackgroundColor = XLColor.FromHtml("#2F4A37");
        }

        var rij = kopRij + 1;
        foreach (var r in staat.Rijen)
        {
            var isFase = r.Soort == "fase";
            ws.Cell(rij, 1).Value = r.Wbs;
            ws.Cell(rij, 2).Value = new string(' ', Math.Max(0, r.Niveau) * 3) + r.Naam;
            ws.Cell(rij, 3).Value = r.Duur;
            if (Datum(r.Start) is DateTime st) { ws.Cell(rij, 4).Value = st; ws.Cell(rij, 4).Style.DateFormat.Format = "dd/MM/yyyy"; }
            if (Datum(r.Einde) is DateTime ei) { ws.Cell(rij, 5).Value = ei; ws.Cell(rij, 5).Style.DateFormat.Format = "dd/MM/yyyy"; }
            ws.Cell(rij, 6).Value = r.Voorgangers ?? "";
            ws.Cell(rij, 7).Value = r.UitvoerderNaam ?? "";
            ws.Cell(rij, 8).Value = r.Voortgang;
            if (r.Speling is int sp) ws.Cell(rij, 9).Value = sp;
            ws.Cell(rij, 10).Value = r.Kritiek ? "ja" : "";
            ws.Cell(rij, 11).Value = r.Notitie ?? "";
            if (isFase)
            {
                var bereik = ws.Range(rij, 1, rij, Koppen.Length);
                bereik.Style.Font.Bold = true; bereik.Style.Fill.BackgroundColor = XLColor.FromHtml("#E8EFE6");
            }
            else if (r.Kritiek) ws.Cell(rij, 10).Style.Font.FontColor = XLColor.FromHtml("#B24545");
            rij++;
        }

        ws.Column(1).Width = 8; ws.Column(2).Width = 46; ws.Column(3).Width = 10; ws.Column(4).Width = 12; ws.Column(5).Width = 12;
        ws.Column(6).Width = 18; ws.Column(7).Width = 22; ws.Column(8).Width = 10; ws.Column(9).Width = 8; ws.Column(10).Width = 8; ws.Column(11).Width = 36;
        ws.SheetView.FreezeRows(kopRij);
        ws.PageSetup.PageOrientation = XLPageOrientation.Landscape;
        ws.PageSetup.PaperSize = XLPaperSize.A3Paper;
        ws.PageSetup.FitToPages(1, 0);
        ws.PageSetup.SetRowsToRepeatAtTop(kopRij, kopRij);

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    /// <summary>Een bladnaam in Excel: hoogstens 31 tekens en zonder \ / ? * [ ] :.</summary>
    private static string Blad(string naam)
    {
        var schoon = new string(naam.Where(c => @"\/?*[]:".IndexOf(c) < 0).ToArray()).Trim();
        if (schoon.Length == 0) schoon = "Planning";
        return schoon.Length > 31 ? schoon[..31] : schoon;
    }
}
