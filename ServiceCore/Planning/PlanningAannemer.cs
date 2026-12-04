using System.Globalization;
using System.Net;
using System.Text.Json;
using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;

namespace ServiceCore.Planning;

/// <summary>Een adres waarnaar de planning van een aannemer kan vertrekken.</summary>
public sealed record AannemerOntvanger(string Email, string Naam, bool Standaard);

/// <summary>
/// De planning van één aannemer om te versturen (ontwerp 59e punt 6): enkel zijn taken, de fases waarin ze zitten en eventueel de taken van
/// anderen waarop hij wacht. Namen van andere partijen, kritiek pad, basisplanning en deadline gaan niet mee.
/// </summary>
public static class PlanningAannemer
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static (PlanningStaat Staat, int EigenTaken) Filter(PlanningStaat alles, int bedrijfId, bool metVoorgaande, bool vanafVandaag, DateOnly vandaag)
    {
        var vandaagIso = vandaag.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var eigen = alles.Rijen.Where(r => r.Soort == "taak" && r.UitvoerderEffectiefId == bedrijfId && (!vanafVandaag || string.CompareOrdinal(r.Einde, vandaagIso) >= 0))
            .Select(r => r.Id).ToHashSet();
        var vooraf = metVoorgaande
            ? alles.Rijen.Where(r => r.Soort == "taak" && eigen.Contains(r.Id)).SelectMany(r => r.VoorgangerLinks).Select(l => l.TaakId).Where(id => !eigen.Contains(id)).ToHashSet()
            : new HashSet<int>();

        // De rijen staan in boomvolgorde: de fases boven een taak zijn de laatste op elk lager niveau.
        var boven = new List<PlanningRij>();
        var houden = new HashSet<PlanningRij>();
        foreach (var r in alles.Rijen)
        {
            while (boven.Count > 0 && boven[^1].Niveau >= r.Niveau) boven.RemoveAt(boven.Count - 1);
            if (r.Soort == "fase") { boven.Add(r); continue; }
            if (!eigen.Contains(r.Id) && !vooraf.Contains(r.Id)) continue;
            houden.Add(r);
            foreach (var f in boven) houden.Add(f);
        }

        var staat = JsonSerializer.Deserialize<PlanningStaat>(JsonSerializer.Serialize(alles, Json), Json)!;
        var gekozen = alles.Rijen.Select((r, i) => (r, i)).Where(x => houden.Contains(x.r)).Select(x => staat.Rijen[x.i]).ToList();
        foreach (var r in gekozen)
        {
            r.UitvoerderNaam = null; r.Kritiek = false; r.Schijven.Clear(); r.BasisStart = null; r.BasisEinde = null; r.Afwijking = null; r.Notitie = null;
            if (r.Soort == "taak" && vooraf.Contains(r.Id))
            {
                r.Naam = "Vooraf: " + r.Naam;
                r.Voortgang = 0;
                r.VoorgangerLinks.Clear();
            }
        }
        // Een fase loopt enkel over wat er van haar overblijft.
        for (var i = 0; i < gekozen.Count; i++)
        {
            var f = gekozen[i];
            if (f.Soort != "fase") continue;
            var onder = gekozen.Skip(i + 1).TakeWhile(r => r.Niveau > f.Niveau).Where(r => r.Soort == "taak" && r.Start != null).ToList();
            if (onder.Count == 0) continue;
            f.Start = onder.Min(r => r.Start);
            f.Einde = onder.Max(r => r.Einde ?? r.Start);
            f.Duur = Werkdagen(alles, f.Start!, f.Einde!);
            f.Voortgang = (int)Math.Round(onder.Average(r => r.Voortgang));
        }
        staat.Rijen = gekozen;
        staat.Kop.Deadline = null;
        staat.Deadlines.Clear();
        return (staat, eigen.Count);
    }

    private static int Werkdagen(PlanningStaat s, string van, string tot)
    {
        if (!DateOnly.TryParse(van, CultureInfo.InvariantCulture, out var a) || !DateOnly.TryParse(tot, CultureInfo.InvariantCulture, out var b)) return 0;
        var vrij = s.NietWerkdagen.Select(x => x.Datum).ToHashSet();
        var n = 0;
        for (var d = a; d <= b; d = d.AddDays(1))
            if (d.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !vrij.Contains(d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))) n++;
        return n;
    }

    /// <summary>De adressen van de aannemer: eerst de contactpersoon van het contract in dit project (standaard), dan het bedrijf en de andere contacten.</summary>
    public static async Task<List<AannemerOntvanger>> Ontvangers(cpmRunningContext db, int projectId, int bedrijfId)
    {
        var uit = new List<AannemerOntvanger>();
        void Voeg(string? email, string naam)
        {
            var e = email?.Trim();
            if (string.IsNullOrEmpty(e) || !e.Contains('@') || uit.Any(x => x.Email.Equals(e, StringComparison.OrdinalIgnoreCase))) return;
            uit.Add(new AannemerOntvanger(e, naam.Trim(), uit.Count == 0));
        }
        var werf = await db.Contract.AsNoTracking().Where(c => c.ProjectId == projectId && c.CompanyId == bedrijfId && c.SiteManagerContactId != null)
            .Select(c => new { c.SiteManagerContact!.Email, c.SiteManagerContact.ContactVoornaam, c.SiteManagerContact.ContactNaam }).ToListAsync();
        foreach (var w in werf) Voeg(w.Email, $"{w.ContactVoornaam} {w.ContactNaam} (werfleider van het contract)");
        var bedrijf = await db.CompanyInfo.AsNoTracking().Where(c => c.CompanyId == bedrijfId).Select(c => new { c.Email, c.BedrijfsNaam }).FirstOrDefaultAsync();
        Voeg(bedrijf?.Email, $"{bedrijf?.BedrijfsNaam} (algemeen)");
        var contacten = await db.CompanyContacts.AsNoTracking().Where(c => c.CompanyId == bedrijfId).Select(c => new { c.Email, c.ContactVoornaam, c.ContactNaam }).ToListAsync();
        foreach (var c in contacten) Voeg(c.Email, $"{c.ContactVoornaam} {c.ContactNaam}");
        return uit;
    }

    /// <summary>Splitst "a@x.be; b@y.be" en geeft de eerste fout terug, of null als alles bruikbaar is.</summary>
    public static (List<string> Adressen, string? Fout) LeesAdressen(string? tekst)
    {
        var lijst = (tekst ?? "").Split(new[] { ';', ',', ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (lijst.Count == 0) return (lijst, "Vul minstens één e-mailadres in.");
        if (lijst.Count > 8) return (lijst, "Verstuur naar hoogstens 8 adressen tegelijk.");
        foreach (var a in lijst)
            if (!System.Net.Mail.MailAddress.TryCreate(a, out var m) || m.Address != a || !m.Host.Contains('.')) return (lijst, $"“{a}” is geen geldig e-mailadres.");
        return (lijst, null);
    }

    public static string MailHtml(string bericht)
        => "<div style=\"font-family:Segoe UI,Arial,sans-serif;font-size:14px;line-height:1.5\">" +
           string.Join("", bericht.Replace("\r\n", "\n").Split("\n\n").Select(a => "<p>" + WebUtility.HtmlEncode(a.Trim()).Replace("\n", "<br>") + "</p>")) + "</div>";
}
