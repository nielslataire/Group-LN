using System.Text.Json;
using DALCore.Models;
using FacadeCore;

namespace ServiceCore.Planning;

/// <summary>Bewerkingen op meerdere aangevinkte rijen tegelijk (ontwerp 59a punt 15). Eén opdracht, dus ook één keer ongedaan maken.</summary>
public partial class PlanningService
{
    private async Task<string?> Selectie(Data d, PlanningCommando c, HashSet<string> bewerkt)
    {
        if (c.Items == null || c.Items.Count == 0) return "Vink eerst een of meer rijen aan.";
        var bomen = BouwBomen(d);
        var alle = AllePlat(bomen).ToList();
        var gekozen = alle.Where(k => c.Items.Any(i => i.Id == k.Id && (i.Soort == "fase") == k.IsFase)).ToList();
        if (gekozen.Count == 0) return "De aangevinkte rijen bestaan niet meer.";
        // Wat in een aangevinkte fase zit, gaat met die fase mee en telt niet apart.
        bool OnderGekozen(Knoop k) { for (var o = k.Ouder; o != null; o = o.Ouder) if (gekozen.Contains(o)) return true; return false; }
        var top = gekozen.Where(k => !OnderGekozen(k)).ToList();
        var taken = top.SelectMany(k => k.IsFase ? Taken(k) : new[] { k }).Select(k => k.Taak!).Distinct().ToList();
        var velden = c.Velden ?? new Dictionary<string, JsonElement>();

        switch (c.Actie)
        {
            case "voltooid":
            case "voortgang":
            case "schema":
            {
                var vast = 100;
                if (c.Actie == "voortgang" && (!velden.TryGetValue("voortgang", out var vg) || !TryInt(vg, out var p) || p is not int pct || pct < 0 || pct > 100 || (vast = pct) < 0)) return "De voortgang moet tussen 0 en 100 liggen.";
                var vandaag = DateOnly.FromDateTime(DateTime.Today);
                var dr = c.Actie == "schema" ? Rekenen(d) : null;
                var aantal = 0;
                foreach (var t in taken)
                {
                    int doel = vast;
                    if (dr != null)
                    {
                        if (t.IsAfgerond || !dr.Resultaat.Taken.TryGetValue(t.Id, out var r)) continue;
                        doel = VoortgangVolgensSchema(r.Start, r.Einde, vandaag);
                    }
                    if (c.Actie == "voltooid" && t.IsAfgerond) continue;
                    if (t.VoortgangPct == doel && t.IsAfgerond == (doel == 100)) continue;
                    var fout = ZetTaakVelden(d, t, new Dictionary<string, JsonElement> { ["voortgang"] = JsonSerializer.SerializeToElement(doel) }, false);
                    if (fout != null) return fout;
                    bewerkt.Add("t" + t.Id);
                    aantal++;
                }
                return aantal == 0 ? "Er viel niets te wijzigen aan de aangevinkte taken." : null;
            }
            case "uitvoerder":
            {
                if (!velden.TryGetValue("uitvoerder", out var uv) || !TryInt(uv, out var uid)) return "Ongeldige uitvoerder.";
                var id = uid is > 0 ? uid : null;
                // Een aangevinkte fase krijgt de uitvoerder zelf: haar taken zonder eigen uitvoerder nemen hem over.
                foreach (var k in top)
                {
                    if (k.IsFase) k.Sectie!.UitvoerderCompanyId = id; else k.Taak!.UitvoerderCompanyId = id;
                    bewerkt.Add(k.Sleutel);
                }
                return null;
            }
            case "verschuif":
            {
                if (!velden.TryGetValue("dagen", out var dv) || !TryInt(dv, out var n) || n is not int k || Math.Abs(k) > 2000) return "Geef aan hoeveel werkdagen de rijen verschuiven.";
                if (k == 0) return null;
                var dr = Rekenen(d);
                var teSchuiven = taken.Where(t => !t.IsAfgerond && dr.Resultaat.Taken.ContainsKey(t.Id)).ToList();
                if (teSchuiven.Count == 0) return "De aangevinkte taken zijn afgerond en schuiven niet.";
                Verschuif(d, dr, teSchuiven, k);
                foreach (var t in teSchuiven) bewerkt.Add("t" + t.Id);
                return null;
            }
            case "omhoog":
            case "omlaag":
            case "inspringen":
            case "uitspringen":
            {
                // Onderaan beginnen bij uitspringen, zodat de rijen na hun fase in dezelfde volgorde staan.
                if (c.Actie is "omhoog" or "omlaag") { Schuifplaats(bomen, top, c.Actie == "omhoog"); foreach (var k in top) bewerkt.Add(k.Sleutel); return null; }
                var volgorde = c.Actie == "uitspringen" ? Enumerable.Reverse(top).ToList() : top;
                foreach (var k in volgorde)
                {
                    var fout = await Verplaats(d, new PlanningCommando { Id = k.Id, Soort = k.IsFase ? "fase" : "taak", Actie = c.Actie }, bewerkt);
                    if (fout != null) return fout;
                }
                return null;
            }
            case "nieuweFase":
                return await NieuweFase(d, bomen, top, velden, bewerkt);
            default:
                return "Onbekende actie.";
        }
    }

    /// <summary>Aandeel van de geplande periode dat al voorbij is (kalenderdagen), afgerond naar 5 % en hoogstens 95 zolang het einde niet voorbij is.</summary>
    private static int VoortgangVolgensSchema(DateOnly start, DateOnly einde, DateOnly vandaag)
    {
        if (vandaag <= start) return 0;
        if (vandaag > einde) return 100;
        var totaal = einde.DayNumber - start.DayNumber + 1;
        var gedaan = vandaag.DayNumber - start.DayNumber;
        return Math.Clamp((int)Math.Round(gedaan / (double)totaal * 20, MidpointRounding.AwayFromZero) * 5, 0, 95);
    }

    /// <summary>Aangevinkte rijen schuiven als blok een plaats op binnen hun fase; staat het blok al bovenaan of onderaan, dan blijft het staan.</summary>
    private static void Schuifplaats(Dictionary<int, List<Knoop>> bomen, List<Knoop> top, bool omhoog)
    {
        var lijsten = top.Select(k => k.Ouder?.Kinderen ?? bomen.Values.First(b => b.Contains(k))).Distinct().ToList();
        foreach (var lijst in lijsten)
        {
            if (omhoog)
            {
                for (var i = 1; i < lijst.Count; i++)
                    if (top.Contains(lijst[i]) && !top.Contains(lijst[i - 1])) (lijst[i - 1], lijst[i]) = (lijst[i], lijst[i - 1]);
            }
            else
            {
                for (var i = lijst.Count - 2; i >= 0; i--)
                    if (top.Contains(lijst[i]) && !top.Contains(lijst[i + 1])) (lijst[i + 1], lijst[i]) = (lijst[i], lijst[i + 1]);
            }
            ZetVolgorde(lijst);
        }
    }

    /// <summary>Zet de aangevinkte rijen samen in een nieuwe fase, op de plaats van de eerste. Voorgangers blijven aan de taken hangen.</summary>
    private async Task<string?> NieuweFase(Data d, Dictionary<int, List<Knoop>> bomen, List<Knoop> top, Dictionary<string, JsonElement> velden, HashSet<string> bewerkt)
    {
        var planningen = top.Select(k => bomen.First(b => Plat(b.Value).Contains(k)).Key).Distinct().ToList();
        if (planningen.Count > 1) return "Kies rijen uit dezelfde planning.";
        var planningId = planningen[0];
        var eerste = top[0];
        var ouder = eerste.Ouder?.Sectie;
        var broers = eerste.Ouder?.Kinderen ?? bomen[planningId];
        var na = broers.Take(broers.IndexOf(eerste)).LastOrDefault(k => !top.Contains(k));

        var fase = new PlanningSectie { ProjectId = d.Project.ProjectId, Naam = "", ParentSectieId = ouder?.Id, Volgorde = int.MaxValue / 2, IsActief = true, BouwPlanningId = planningId };
        var fout = ZetFaseVelden(fase, velden.TryGetValue("naam", out var naam) ? new Dictionary<string, JsonElement> { ["naam"] = naam } : new Dictionary<string, JsonElement> { ["naam"] = JsonSerializer.SerializeToElement("") });
        if (fout != null) return fout;
        _db.PlanningSectie.Add(fase);
        await _db.SaveChangesAsync();
        d.Secties.Add(fase);

        for (var i = 0; i < top.Count; i++)
        {
            var k = top[i];
            if (k.IsFase) { k.Sectie!.ParentSectieId = fase.Id; k.Sectie.Volgorde = (i + 1) * 10; }
            else { k.Taak!.PlanningSectieId = fase.Id; k.Taak.Volgorde = (i + 1) * 10; }
            bewerkt.Add(k.Sleutel);
        }
        await _db.SaveChangesAsync();
        // Zonder rij erboven komt de fase vooraan.
        if (na != null) Plaats(d, ouder, planningId, true, fase.Id, na.Id, na.IsFase ? "fase" : "taak");
        else
        {
            var lijst = Broers(d, ouder, planningId);
            var item = lijst.FirstOrDefault(k => k.IsFase && k.Id == fase.Id);
            if (item != null) { lijst.Remove(item); lijst.Insert(0, item); ZetVolgorde(lijst); }
        }
        bewerkt.Add("f" + fase.Id);
        return null;
    }
}
