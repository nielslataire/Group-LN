using System.Globalization;
using System.Text;
using System.Xml;
using FacadeCore;

namespace ServiceCore.Planning;

/// <summary>
/// Zet één planning om naar MS Project-XML (MSPDI), het formaat dat MS Project rechtstreeks opent (Bestand › Openen, daarna eventueel
/// opslaan als .mpp). Een .mpp zelf schrijven kan niet: dat formaat is gesloten, ook de bibliotheek die we voor het inlezen gebruiken schrijft het niet.
/// Mee gaan: fases (samenvattingstaken) en taken met duur, voorgangers (type en wachttijd), voortgang, beperkingen, deadlines, notities,
/// de uitvoerder (als resource), de basislijn en een kalender met de weekends, feestdagen, het bouwverlof en (als ze meetellen) de verletdagen,
/// zodat MS Project dezelfde datums uitrekent. Zuivere functie op <see cref="PlanningStaat"/>.
/// </summary>
public static class PlanningMsProject
{
    private const string Ns = "http://schemas.microsoft.com/project";
    private const int MinutenPerDag = 480;

    private static DateTime? Datum(string? iso)
        => DateTime.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d.Date : null;

    private static string Dt(DateTime d) => d.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
    private static string Begin(DateTime d) => Dt(d.Date.AddHours(8));
    private static string Eind(DateTime d) => Dt(d.Date.AddHours(17));

    /// <summary>Werkdagen als MSPDI-duur: 1 werkdag = 8 uur.</summary>
    private static string Duur(int dagen) => "PT" + Math.Max(0, dagen) * 8 + "H0M0S";

    /// <summary>CPM-beperking (PlanBeperking) naar het ConstraintType van MS Project.</summary>
    private static int Beperking(byte b) => (PlanBeperking)b switch
    {
        PlanBeperking.MoetBeginnenOp => 2,
        PlanBeperking.NietEerderBeginnenDan => 4,
        PlanBeperking.NietLaterBeginnenDan => 5,
        PlanBeperking.NietEerderEindigenDan => 6,
        PlanBeperking.NietLaterEindigenDan => 7,
        PlanBeperking.MoetEindigenOp => 3,
        _ => 0,
    };

    /// <summary>MSPDI: 0 = FF, 1 = FS, 2 = SF, 3 = SS.</summary>
    private static int LinkType(string t) => t switch { "FF" => 0, "SF" => 2, "SS" => 3, _ => 1 };

    public static byte[] Maak(PlanningStaat staat, string projectNaam)
    {
        var planning = staat.Planningen.FirstOrDefault(p => p.Id == staat.ActiefPlanningId);
        var titel = projectNaam + " · " + (planning?.Naam ?? "Planning");
        var rijen = staat.Rijen;

        // UID's: in de volgorde van de planning (MS Project nummert de rijen ook zo).
        var uid = new Dictionary<string, int>();
        for (var i = 0; i < rijen.Count; i++) uid[rijen[i].Sleutel] = i + 1;
        var taakUid = rijen.Where(r => r.Soort == "taak").ToDictionary(r => r.Id, r => uid[r.Sleutel]);

        var starts = rijen.Select(r => Datum(r.Start)).Where(d => d != null).Select(d => d!.Value).ToList();
        var projectStart = Datum(staat.Kop.Start) ?? (starts.Count > 0 ? starts.Min() : DateTime.Today);

        // Uitvoerders als resources
        var resources = rijen.Where(r => r.Soort == "taak" && r.UitvoerderEffectiefId is int && !string.IsNullOrWhiteSpace(r.UitvoerderNaam))
            .GroupBy(r => r.UitvoerderEffectiefId!.Value).Select((g, i) => (Id: g.Key, Uid: i + 1, Naam: g.First().UitvoerderNaam!.Trim())).ToList();
        var resourceUid = resources.ToDictionary(r => r.Id, r => r.Uid);

        var instellingen = new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) };
        using var ms = new MemoryStream();
        using (var w = XmlWriter.Create(ms, instellingen))
        {
            w.WriteStartDocument(true);
            w.WriteStartElement("Project", Ns);
            El(w, "SaveVersion", "14");
            El(w, "Name", titel + ".xml");
            El(w, "Title", titel);
            El(w, "ScheduleFromStart", "1");
            El(w, "StartDate", Begin(projectStart));
            El(w, "CalendarUID", "1");
            El(w, "DefaultStartTime", "08:00:00");
            El(w, "DefaultFinishTime", "17:00:00");
            El(w, "MinutesPerDay", MinutenPerDag.ToString(CultureInfo.InvariantCulture));
            El(w, "MinutesPerWeek", (MinutenPerDag * 5).ToString(CultureInfo.InvariantCulture));
            El(w, "DaysPerMonth", "20");
            El(w, "DurationFormat", "7");      // dagen
            El(w, "WorkFormat", "2");          // uren
            El(w, "NewTasksAreManual", "0");
            El(w, "WeekStartDay", "1");        // maandag

            Kalender(w, staat);

            w.WriteStartElement("Tasks");
            for (var i = 0; i < rijen.Count; i++)
            {
                var r = rijen[i];
                var fase = r.Soort == "fase";
                var start = Datum(r.Start);
                var einde = Datum(r.Einde);
                var mijlpaal = !fase && (r.IsMijlpaal || r.Duur == 0);
                w.WriteStartElement("Task");
                El(w, "UID", uid[r.Sleutel].ToString(CultureInfo.InvariantCulture));
                El(w, "ID", (i + 1).ToString(CultureInfo.InvariantCulture));
                El(w, "Name", r.Naam);
                El(w, "Type", "1");            // vaste duur: een uitvoerder toewijzen verandert de duur niet
                El(w, "IsNull", "0");
                El(w, "WBS", r.Wbs);
                El(w, "OutlineNumber", r.Wbs);
                El(w, "OutlineLevel", (Math.Max(0, r.Niveau) + 1).ToString(CultureInfo.InvariantCulture));
                if (start is DateTime s) El(w, "Start", Begin(s));
                if (einde is DateTime e) El(w, "Finish", mijlpaal && start is DateTime s2 ? Begin(s2) : Eind(e));
                if (!fase || start != null) El(w, "Duration", Duur(mijlpaal ? 0 : r.Duur));
                El(w, "DurationFormat", "7");
                El(w, "Milestone", mijlpaal ? "1" : "0");
                El(w, "Summary", fase ? "1" : "0");
                El(w, "Manual", "0");
                El(w, "Critical", r.Kritiek ? "1" : "0");
                El(w, "PercentComplete", Math.Clamp(r.Voortgang, 0, 100).ToString(CultureInfo.InvariantCulture));
                if (!fase)
                {
                    var type = Beperking(r.Beperking);
                    var bd = Datum(r.BeperkingDatum);
                    var eigenLinks = r.VoorgangerLinks.Where(l => taakUid.ContainsKey(l.TaakId)).ToList();
                    if (type != 0 && bd is DateTime b)
                    {
                        El(w, "ConstraintType", type.ToString(CultureInfo.InvariantCulture));
                        El(w, "ConstraintDate", type is 3 or 6 or 7 ? Eind(b) : Begin(b));
                    }
                    else if (eigenLinks.Count < r.VoorgangerLinks.Count || eigenLinks.Count == 0)
                    {
                        // Geen voorganger in deze planning (of eentje in een andere planning): "niet eerder beginnen dan" houdt de taak op haar plaats.
                        if (start is DateTime vast && vast > projectStart)
                        {
                            El(w, "ConstraintType", "4");
                            El(w, "ConstraintDate", Begin(vast));
                        }
                        else El(w, "ConstraintType", "0");
                    }
                    else El(w, "ConstraintType", "0");
                    if (Datum(r.Deadline) is DateTime dl) El(w, "Deadline", Eind(dl));
                    if (Datum(r.WerkelijkStart) is DateTime ws) El(w, "ActualStart", Begin(ws));
                    if (Datum(r.WerkelijkEinde) is DateTime we && r.Afgerond) El(w, "ActualFinish", Eind(we));
                    if (!string.IsNullOrWhiteSpace(r.Notitie)) El(w, "Notes", r.Notitie!);
                    foreach (var l in eigenLinks)
                    {
                        w.WriteStartElement("PredecessorLink");
                        El(w, "PredecessorUID", taakUid[l.TaakId].ToString(CultureInfo.InvariantCulture));
                        El(w, "Type", LinkType(l.Type).ToString(CultureInfo.InvariantCulture));
                        El(w, "CrossProject", "0");
                        El(w, "LinkLag", (l.Wacht * MinutenPerDag * 10).ToString(CultureInfo.InvariantCulture));   // tienden van minuten
                        El(w, "LagFormat", "7");
                        w.WriteEndElement();
                    }
                }
                if (Datum(r.BasisStart) is DateTime bs && Datum(r.BasisEinde) is DateTime be)
                {
                    w.WriteStartElement("Baseline");
                    El(w, "Number", "0");
                    El(w, "Start", Begin(bs));
                    El(w, "Finish", Eind(be));
                    w.WriteEndElement();
                }
                w.WriteEndElement();
            }
            w.WriteEndElement(); // Tasks

            w.WriteStartElement("Resources");
            foreach (var res in resources)
            {
                w.WriteStartElement("Resource");
                El(w, "UID", res.Uid.ToString(CultureInfo.InvariantCulture));
                El(w, "ID", res.Uid.ToString(CultureInfo.InvariantCulture));
                El(w, "Name", res.Naam);
                El(w, "Type", "1");   // werk
                El(w, "IsNull", "0");
                El(w, "MaxUnits", "1.00");
                El(w, "CalendarUID", "1");
                w.WriteEndElement();
            }
            w.WriteEndElement();

            w.WriteStartElement("Assignments");
            var aUid = 1;
            foreach (var r in rijen.Where(r => r.Soort == "taak" && r.UitvoerderEffectiefId is int id && resourceUid.ContainsKey(id)))
            {
                w.WriteStartElement("Assignment");
                El(w, "UID", (aUid++).ToString(CultureInfo.InvariantCulture));
                El(w, "TaskUID", uid[r.Sleutel].ToString(CultureInfo.InvariantCulture));
                El(w, "ResourceUID", resourceUid[r.UitvoerderEffectiefId!.Value].ToString(CultureInfo.InvariantCulture));
                El(w, "Units", "1");
                w.WriteEndElement();
            }
            w.WriteEndElement();

            w.WriteEndElement(); // Project
        }
        return ms.ToArray();
    }

    /// <summary>
    /// Eén basiskalender: maandag tot vrijdag 8-12 en 13-17, met als uitzonderingen de feestdagen, het bouwverlof en (als ze meetellen) de verletdagen,
    /// samengevoegd tot aaneengesloten periodes. Beide schrijfwijzen (WeekDay met DayType 0 en Exceptions) zoals MS Project ze zelf bewaart.
    /// </summary>
    private static void Kalender(XmlWriter w, PlanningStaat staat)
    {
        var dagen = staat.NietWerkdagen
            .Where(n => n.Soort != "verlet" || staat.Kop.VerletMeetellen)
            .Select(n => (Datum: Datum(n.Datum), n.Soort)).Where(n => n.Datum != null)
            .Select(n => (Datum: n.Datum!.Value, n.Soort)).DistinctBy(n => n.Datum).OrderBy(n => n.Datum).ToList();
        var periodes = new List<(DateTime Van, DateTime Tot, string Naam)>();
        foreach (var (d, soort) in dagen)
        {
            var naam = soort switch { "feestdag" => "Feestdag", "verlet" => "Verlet", _ => "Bouwverlof" };
            if (periodes.Count > 0)
            {
                var laatst = periodes[^1];
                // aansluitend, of enkel een weekend ertussen
                var tussen = Enumerable.Range(1, Math.Max(0, (d - laatst.Tot).Days - 1)).Select(i => laatst.Tot.AddDays(i));
                if (laatst.Naam == naam && (d - laatst.Tot).Days >= 1 && tussen.All(t => t.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday))
                {
                    periodes[^1] = (laatst.Van, d, naam);
                    continue;
                }
            }
            periodes.Add((d, d, naam));
        }

        w.WriteStartElement("Calendars");
        w.WriteStartElement("Calendar");
        El(w, "UID", "1");
        El(w, "Name", "Bouwkalender");
        El(w, "IsBaseCalendar", "1");
        El(w, "BaseCalendarUID", "-1");
        w.WriteStartElement("WeekDays");
        for (var dag = 1; dag <= 7; dag++)   // 1 = zondag
        {
            w.WriteStartElement("WeekDay");
            El(w, "DayType", dag.ToString(CultureInfo.InvariantCulture));
            var werkdag = dag is >= 2 and <= 6;
            El(w, "DayWorking", werkdag ? "1" : "0");
            if (werkdag) Werktijden(w);
            w.WriteEndElement();
        }
        foreach (var p in periodes)
        {
            w.WriteStartElement("WeekDay");
            El(w, "DayType", "0");
            El(w, "DayWorking", "0");
            w.WriteStartElement("TimePeriod");
            El(w, "FromDate", Dt(p.Van));
            El(w, "ToDate", Dt(p.Tot.AddHours(23).AddMinutes(59)));
            w.WriteEndElement();
            w.WriteEndElement();
        }
        w.WriteEndElement(); // WeekDays
        w.WriteStartElement("Exceptions");
        foreach (var p in periodes)
        {
            w.WriteStartElement("Exception");
            El(w, "EnteredByOccurrences", "0");
            w.WriteStartElement("TimePeriod");
            El(w, "FromDate", Dt(p.Van));
            El(w, "ToDate", Dt(p.Tot.AddHours(23).AddMinutes(59)));
            w.WriteEndElement();
            El(w, "Occurrences", "1");
            El(w, "Name", p.Naam);
            El(w, "Type", "1");
            El(w, "DayWorking", "0");
            w.WriteEndElement();
        }
        w.WriteEndElement(); // Exceptions
        w.WriteEndElement(); // Calendar
        w.WriteEndElement(); // Calendars
    }

    private static void Werktijden(XmlWriter w)
    {
        w.WriteStartElement("WorkingTimes");
        foreach (var (van, tot) in new[] { ("08:00:00", "12:00:00"), ("13:00:00", "17:00:00") })
        {
            w.WriteStartElement("WorkingTime");
            El(w, "FromTime", van);
            El(w, "ToTime", tot);
            w.WriteEndElement();
        }
        w.WriteEndElement();
    }

    private static void El(XmlWriter w, string naam, string waarde) => w.WriteElementString(naam, Ns, waarde);
}
