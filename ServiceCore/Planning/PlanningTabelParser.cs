using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using FacadeCore;

namespace ServiceCore.Planning;

/// <summary>
/// Leest een planning uit Excel (.xlsx) of CSV (D5) en geeft hetzelfde voorbeeld terug als de import uit MS Project: de kolommen worden herkend aan hun kop
/// (WBS, Taak of Naam, Duur, Start, Einde, Voorgangers, Niveau, Soort, Uitvoerder, Notitie), dus het bestand van de Excel-export kan ook weer ingelezen worden.
/// Voorgangers zijn WBS-nummers gescheiden door ; of , met eventueel een type en wachttijd: "1.1", "1.2SS+2", "3.1FS-1".
/// </summary>
public static class PlanningTabelParser
{
    private static readonly Regex Voorg = new(@"^(?<wbs>\d+(?:\.\d+)*)(?<type>FS|SS|FF|SF)?(?<lag>[+-]\d+)?d?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex WbsRx = new(@"^\d+(\.\d+)*$", RegexOptions.Compiled);

    private sealed class Bron
    {
        public string Wbs = "", Naam = "", Soort = "", Start = "", Einde = "", Voorgangers = "", Uitvoerder = "", Notitie = "";
        public int Niveau = 1, Duur; public bool IsFase; public bool? Mijlpaal; public int Uid;
    }

    public static PlanningImportBestand Lees(Stream stream, string bestandsnaam)
    {
        var uit = new PlanningImportBestand { Bestandsnaam = bestandsnaam };
        List<string[]> rijen;
        try
        {
            rijen = bestandsnaam.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ? LeesExcel(stream) : LeesCsv(stream);
        }
        catch (Exception) { uit.Fout = "Het bestand kon niet gelezen worden. Controleer of het een Excel-bestand (.xlsx) of een CSV-bestand is."; return uit; }

        // De kopregel: de eerste regel (binnen de eerste 15) met een kolom Taak of Naam
        var kop = -1;
        for (var i = 0; i < Math.Min(15, rijen.Count) && kop < 0; i++)
            if (rijen[i].Any(c => Kolom(c) == "naam")) kop = i;
        if (kop < 0) { uit.Fout = "Er is geen kolom \"Taak\" of \"Naam\" gevonden. Zet bovenaan een kopregel met minstens die kolom."; return uit; }
        var kolommen = new Dictionary<string, int>();
        for (var c = 0; c < rijen[kop].Length; c++) { var k = Kolom(rijen[kop][c]); if (k != "" && !kolommen.ContainsKey(k)) kolommen[k] = c; }
        string Cel(string[] r, string k) => kolommen.TryGetValue(k, out var i) && i < r.Length ? r[i] ?? "" : "";

        var bronnen = new List<Bron>();
        for (var i = kop + 1; i < rijen.Count; i++)
        {
            var r = rijen[i];
            var ruw = Cel(r, "naam");
            if (string.IsNullOrWhiteSpace(ruw)) continue;
            var b = new Bron { Naam = ruw.Trim(), Wbs = Cel(r, "wbs").Trim(), Soort = Cel(r, "soort").Trim().ToLowerInvariant(), Start = Cel(r, "start").Trim(), Einde = Cel(r, "einde").Trim(),
                Voorgangers = Cel(r, "voorgangers").Trim(), Uitvoerder = Cel(r, "uitvoerder").Trim(), Notitie = Cel(r, "notitie").Trim() };
            var inspringen = ruw.Length - ruw.TrimStart().Length;
            if (WbsRx.IsMatch(b.Wbs)) b.Niveau = b.Wbs.Count(ch => ch == '.') + 1;
            else if (int.TryParse(Cel(r, "niveau").Trim(), out var nv) && nv >= 1) b.Niveau = Math.Min(nv, 10);
            else if (inspringen > 0) b.Niveau = Math.Min(10, inspringen / 3 + 1);
            var duurTekst = Cel(r, "duur").Trim();
            b.Duur = Duur(duurTekst);
            b.Mijlpaal = b.Soort == "mijlpaal" ? true : (b.Soort == "taak" ? false : null);
            bronnen.Add(b);
            if (bronnen.Count > MsProjectXmlParser.MaxRijen) { uit.Fout = $"Dit bestand heeft meer dan {MsProjectXmlParser.MaxRijen} regels. Splits het eerst op."; return uit; }
        }
        if (bronnen.Count == 0) { uit.Fout = "Er staan geen taken in dit bestand."; return uit; }

        for (var i = 0; i < bronnen.Count; i++)
        {
            bronnen[i].Uid = i + 1;
            bronnen[i].IsFase = bronnen[i].Soort == "fase" || (bronnen[i].Soort == "" && i + 1 < bronnen.Count && bronnen[i + 1].Niveau > bronnen[i].Niveau);
        }
        // WBS aanvullen waar die ontbreekt (volgens de indeling), zodat voorgangers erna kunnen verwijzen
        var teller = new int[12];
        foreach (var b in bronnen)
        {
            teller[b.Niveau]++;
            for (var n = b.Niveau + 1; n < teller.Length; n++) teller[n] = 0;
            if (!WbsRx.IsMatch(b.Wbs)) b.Wbs = string.Join(".", Enumerable.Range(1, b.Niveau).Select(n => Math.Max(1, teller[n])));
        }
        var perWbs = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < bronnen.Count; i++) perWbs[bronnen[i].Wbs] = i;

        List<Bron> Bladeren(int index)
        {
            var res = new List<Bron>();
            for (var j = index + 1; j < bronnen.Count && bronnen[j].Niveau > bronnen[index].Niveau; j++) if (!bronnen[j].IsFase) res.Add(bronnen[j]);
            return res;
        }

        var perBlad = new Dictionary<int, List<(int Van, byte Type, int Wacht)>>();
        var rijenUit = new List<PlanningImportRij>();
        var afhankelijkheden = new HashSet<(int, int)>();
        for (var i = 0; i < bronnen.Count; i++)
        {
            var b = bronnen[i];
            var meldingen = new List<string>();
            var rij = new PlanningImportRij
            {
                Uid = b.Uid, Wbs = b.Wbs, Naam = b.Naam.Length > 300 ? b.Naam[..300] : b.Naam, Niveau = b.Niveau,
                Soort = b.IsFase ? "fase" : ((b.Mijlpaal ?? b.Duur == 0) ? "mijlpaal" : "taak"),
                Duur = b.IsFase ? 0 : b.Duur, Start = Iso(b.Start), Einde = Iso(b.Einde), Notitie = string.IsNullOrWhiteSpace(b.Notitie) ? null : (b.Notitie.Length > 2000 ? b.Notitie[..2000] : b.Notitie),
            };
            if (!b.IsFase && !string.IsNullOrWhiteSpace(b.Uitvoerder))
                rij.Resources = b.Uitvoerder.Split(new[] { ';', '/' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct(StringComparer.CurrentCultureIgnoreCase).ToList();
            var bladeren = b.IsFase ? Bladeren(i) : new List<Bron> { b };
            var doel = bladeren.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(b.Voorgangers))
                foreach (var token in b.Voorgangers.Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    var m = Voorg.Match(token);
                    if (!m.Success) { meldingen.Add($"Voorganger “{token}” is niet te lezen en is weggelaten (gebruik een WBS-nummer, bv. 1.2 of 1.2SS+2)."); continue; }
                    if (!perWbs.TryGetValue(m.Groups["wbs"].Value, out var vi)) { meldingen.Add($"Voorganger {m.Groups["wbs"].Value} bestaat niet en is weggelaten."); continue; }
                    var type = m.Groups["type"].Success ? (byte)Array.IndexOf(new[] { "FS", "SS", "FF", "SF" }, m.Groups["type"].Value.ToUpperInvariant()) : (byte)0;
                    var wacht = m.Groups["lag"].Success ? int.Parse(m.Groups["lag"].Value, CultureInfo.InvariantCulture) : 0;
                    var voor = bronnen[vi];
                    var voorBladeren = voor.IsFase ? Bladeren(vi) : new List<Bron> { voor };
                    if (doel == null) continue;
                    foreach (var vb in voorBladeren)
                    {
                        if (vb.Uid == doel.Uid) { meldingen.Add("Een taak kan niet op zichzelf wachten: weggelaten."); continue; }
                        if (Bereikbaar(perBlad, vb.Uid, doel.Uid)) { meldingen.Add($"De voorganger {vb.Wbs} zou een kring maken en is weggelaten."); continue; }
                        if (!afhankelijkheden.Add((vb.Uid, doel.Uid))) continue;
                        if (!perBlad.TryGetValue(doel.Uid, out var lijst)) perBlad[doel.Uid] = lijst = new();
                        lijst.Add((vb.Uid, type, wacht));
                    }
                }
            if (b.IsFase && !string.IsNullOrWhiteSpace(b.Voorgangers)) meldingen.Add("Voorganger van een fase geldt voor haar eerste taak.");
            if (meldingen.Count > 0) { rij.Status = "waarschuwing"; rij.Melding = string.Join(" ", meldingen.Distinct()); }
            rijenUit.Add(rij);
        }
        foreach (var rij in rijenUit)
            if (perBlad.TryGetValue(rij.Uid, out var links))
                rij.Voorgangers = links.Select(l => new PlanningImportVoorganger { Uid = l.Van, Type = new[] { "FS", "SS", "FF", "SF" }[l.Type], Wacht = l.Wacht }).ToList();

        uit.Rijen = rijenUit;
        uit.Resources = rijenUit.SelectMany(r => r.Resources).GroupBy(n => n, StringComparer.CurrentCultureIgnoreCase)
            .Select(g => new PlanningImportResource { Naam = g.First(), AantalTaken = g.Count() }).OrderBy(x => x.Naam, StringComparer.CurrentCultureIgnoreCase).ToList();
        uit.AantalFases = rijenUit.Count(r => r.Soort == "fase");
        uit.AantalMijlpalen = rijenUit.Count(r => r.Soort == "mijlpaal");
        uit.AantalTaken = rijenUit.Count(r => r.Soort == "taak");
        uit.AantalAfhankelijkheden = afhankelijkheden.Count;
        uit.AantalAandachtspunten = rijenUit.Count(r => r.Status == "waarschuwing");
        if (uit.AantalTaken + uit.AantalMijlpalen == 0) { uit.Fout = "Er staan wel fases maar geen taken in dit bestand."; return uit; }
        uit.Meldingen.Add("Ingelezen uit een tabel: de duur is in werkdagen, de start- en einddatum zijn enkel ter info (CPM rekent ze zelf uit).");
        uit.Ok = true;
        return uit;
    }

    private static bool Bereikbaar(Dictionary<int, List<(int Van, byte Type, int Wacht)>> voorgangers, int van, int doel)
    {
        var gezien = new HashSet<int>(); var stapel = new Stack<int>(); stapel.Push(van);
        while (stapel.Count > 0)
        {
            var x = stapel.Pop();
            if (x == doel) return true;
            if (!gezien.Add(x)) continue;
            if (voorgangers.TryGetValue(x, out var l)) foreach (var (v, _, _) in l) stapel.Push(v);
        }
        return false;
    }

    /// <summary>De naam van de kolom, herleid tot onze vaste namen (of leeg als ze niet herkend wordt).</summary>
    private static string Kolom(string? kop)
    {
        var k = (kop ?? "").Trim().ToLowerInvariant().Replace(" ", "").Replace("(werkdagen)", "").Replace("%", "");
        return k switch
        {
            "wbs" or "nr" or "nummer" => "wbs",
            "taak" or "naam" or "taaknaam" or "omschrijving" or "task" or "name" or "taskname" => "naam",
            "duur" or "duurwerkdagen" or "werkdagen" or "duration" or "dagen" => "duur",
            "start" or "begin" or "startdatum" => "start",
            "einde" or "eind" or "einddatum" or "end" or "finish" => "einde",
            "voorgangers" or "voorganger" or "predecessors" or "predecessor" => "voorgangers",
            "niveau" or "level" => "niveau",
            "soort" or "type" => "soort",
            "uitvoerder" or "aannemer" or "resource" or "resources" => "uitvoerder",
            "notitie" or "opmerking" or "opmerkingen" or "notes" => "notitie",
            _ => "",
        };
    }

    private static int Duur(string tekst)
    {
        var t = Regex.Match(tekst.Replace(',', '.'), @"^\s*(\d+(?:\.\d+)?)");
        if (!t.Success) return 0;
        var d = double.Parse(t.Groups[1].Value, CultureInfo.InvariantCulture);
        return (int)Math.Min(3650, Math.Ceiling(d));
    }

    private static string? Iso(string tekst)
    {
        if (string.IsNullOrWhiteSpace(tekst)) return null;
        string[] formaten = { "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy", "dd/MM/yy", "yyyy-MM-ddTHH:mm:ss", "dd/MM/yyyy HH:mm:ss" };
        return DateTime.TryParseExact(tekst.Trim(), formaten, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null;
    }

    private static List<string[]> LeesExcel(Stream stream)
    {
        using var wb = new XLWorkbook(stream);
        var ws = wb.Worksheets.First();
        var gebruikt = ws.RangeUsed();
        var uit = new List<string[]>();
        if (gebruikt == null) return uit;
        var kolommen = gebruikt.LastColumn().ColumnNumber();
        for (var r = gebruikt.FirstRow().RowNumber(); r <= gebruikt.LastRow().RowNumber(); r++)
        {
            var rij = new string[kolommen];
            for (var c = 1; c <= kolommen; c++)
            {
                var cel = ws.Cell(r, c);
                rij[c - 1] = cel.DataType == XLDataType.DateTime ? cel.GetDateTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                    : cel.DataType == XLDataType.Number ? cel.GetDouble().ToString(CultureInfo.InvariantCulture) : cel.GetString();
            }
            uit.Add(rij);
        }
        return uit;
    }

    private static List<string[]> LeesCsv(Stream stream)
    {
        using var lezer = new StreamReader(stream, Encoding.UTF8, true);
        var tekst = lezer.ReadToEnd();
        var eerste = tekst.Split('\n').FirstOrDefault(l => l.Trim().Length > 0) ?? "";
        var scheiding = new[] { ';', '\t', ',' }.OrderByDescending(s => eerste.Count(c => c == s)).First();
        var uit = new List<string[]>();
        var rij = new List<string>(); var cel = new StringBuilder(); var tussen = false;
        void EindeCel() { rij.Add(cel.ToString()); cel.Clear(); }
        void EindeRij() { EindeCel(); if (rij.Any(c => c.Length > 0)) uit.Add(rij.ToArray()); rij = new List<string>(); }
        for (var i = 0; i < tekst.Length; i++)
        {
            var ch = tekst[i];
            if (tussen) { if (ch == '"') { if (i + 1 < tekst.Length && tekst[i + 1] == '"') { cel.Append('"'); i++; } else tussen = false; } else cel.Append(ch); }
            else if (ch == '"') tussen = true;
            else if (ch == scheiding) EindeCel();
            else if (ch == '\n') EindeRij();
            else if (ch != '\r') cel.Append(ch);
        }
        if (cel.Length > 0 || rij.Count > 0) EindeRij();
        return uit;
    }
}
