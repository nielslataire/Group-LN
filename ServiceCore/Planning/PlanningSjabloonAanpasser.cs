using DALCore.Models;
using FacadeCore;

namespace ServiceCore.Planning;

/// <summary>
/// Past de wijzigingen van een voorstel toe op een kopie van een planningssjabloon. Zuivere logica: het sjabloon in de database blijft ongewijzigd.
/// Een wijziging die niet kan (onbekende taak, kring) wordt overgeslagen en gemeld.
/// </summary>
public static class PlanningSjabloonAanpasser
{
    /// <summary>Zelfde id's als het origineel: de uitrol gebruikt ze als sleutel (estafette).</summary>
    public static PlanningSjabloon Kopie(PlanningSjabloon bron) => new()
    {
        Id = bron.Id, Naam = bron.Naam, Beschrijving = bron.Beschrijving, IsActief = bron.IsActief,
        Blokken = bron.Blokken.Select(b => new PlanningSjabloonBlok
        {
            Id = b.Id, Code = b.Code, Naam = b.Naam, Volgorde = b.Volgorde, Herhaling = b.Herhaling, VolgtVorigeVerdieping = b.VolgtVorigeVerdieping,
            VoorwaardeVariabele = b.VoorwaardeVariabele, VoorwaardeWaarde = b.VoorwaardeWaarde,
            Taken = b.Taken.Select(t => new PlanningSjabloonTaak
            {
                Id = t.Id, Code = t.Code, Naam = t.Naam, Beschrijving = t.Beschrijving, Duur = t.Duur, DuurPerEenheid = t.DuurPerEenheid, NormM2PerDag = t.NormM2PerDag,
                NormBasis = t.NormBasis, Volgorde = t.Volgorde, Estafette = t.Estafette, EstafetteWacht = t.EstafetteWacht, Voorwaarde = t.Voorwaarde,
                BouwstaatId = t.BouwstaatId, ActivityId = t.ActivityId,
                Voorgangers = t.Voorgangers.Select(v => new PlanningSjabloonVoorganger { VoorgangerCode = v.VoorgangerCode, Type = v.Type, WachtDagen = v.WachtDagen }).ToList(),
            }).ToList(),
        }).ToList(),
    };

    private static bool Gelijk(string? a, string? b) => string.Equals((a ?? "").Trim(), (b ?? "").Trim(), StringComparison.OrdinalIgnoreCase);

    private static string Zonder(string code)
    {
        var i = code.LastIndexOf(':');
        return (i < 0 ? code : code[(i + 1)..]).Trim();
    }

    private static bool HeeftKring(PlanningSjabloon s, SjabloonVariabelen v) => PlanningSjabloonProef.Rekenen(s, 1, v).Meldingen.Any(m => m.Titel == "Kring");

    private static List<PlanningSjabloonVoorganger> Voorgangers(IEnumerable<PlanningVoorgangerKeuze> keuzes, HashSet<string> codes, string eigen)
        => keuzes.Where(k => codes.Contains(Zonder(k.Code ?? "")) && !Gelijk(Zonder(k.Code ?? ""), eigen))
            .Select(k => new PlanningSjabloonVoorganger
            {
                VoorgangerCode = k.Code!.Trim(),
                Type = (byte)(Enum.TryParse<PlanLinkType>(k.Type, true, out var t) ? t : PlanLinkType.FS),
                WachtDagen = Math.Clamp(k.Wacht, -365, 365),
            }).ToList();

    /// <summary>Geeft de aangepaste kopie en wat niet kon.</summary>
    public static (PlanningSjabloon Sjabloon, List<string> Geweigerd) Pas(PlanningSjabloon bron, PlanningAanpassingen? a, SjabloonVariabelen v)
    {
        var s = Kopie(bron);
        var geweigerd = new List<string>();
        if (a == null) return (s, geweigerd);
        PlanningSjabloonTaak? Zoek(string code) => s.Blokken.SelectMany(b => b.Taken).FirstOrDefault(t => Gelijk(t.Code, code));
        HashSet<string> Codes() => s.Blokken.Select(b => b.Code ?? "").Concat(s.Blokken.SelectMany(b => b.Taken).Select(t => t.Code ?? "")).Where(c => c.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // 1. Weglaten: wie op de taak wachtte, wacht voortaan op wat eraan voorafging.
        foreach (var w in a.Taken.Where(x => x.Aan && x.Weglaten))
        {
            var taak = Zoek(w.Code);
            if (taak == null) { geweigerd.Add($"{w.Naam}: deze taak staat niet in het sjabloon."); continue; }
            var eerder = taak.Voorgangers.Where(x => !x.VoorgangerCode.Contains(':')).ToList();
            foreach (var blok in s.Blokken) blok.Taken.Remove(taak);
            foreach (var t in s.Blokken.SelectMany(b => b.Taken))
            {
                var wachtte = t.Voorgangers.Where(x => Gelijk(Zonder(x.VoorgangerCode), taak.Code)).ToList();
                if (wachtte.Count == 0) continue;
                foreach (var x in wachtte) t.Voorgangers.Remove(x);
                if (wachtte.All(x => x.VoorgangerCode.Contains(':'))) continue;
                foreach (var e in eerder.Where(e => !Gelijk(e.VoorgangerCode, t.Code) && t.Voorgangers.All(x => !Gelijk(x.VoorgangerCode, e.VoorgangerCode))))
                    t.Voorgangers.Add(new PlanningSjabloonVoorganger { VoorgangerCode = e.VoorgangerCode, Type = e.Type, WachtDagen = e.WachtDagen });
            }
        }

        // 2. Omvang en eigen duur.
        foreach (var w in a.Taken.Where(x => x.Aan && !x.Weglaten))
        {
            var taak = Zoek(w.Code);
            if (taak == null) { geweigerd.Add($"{w.Naam}: deze taak staat niet in het sjabloon."); continue; }
            var metNorm = taak.NormM2PerDag is > 0m && v.Oppervlaktes is { Count: > 0 };
            if (!metNorm && w.Duur is int duur)
            {
                taak.Duur = Math.Clamp(duur, 0, 3650); taak.DuurPerEenheid = null; taak.NormM2PerDag = null;
                continue;
            }
            var f = Math.Clamp(w.Omvang, 1, 500) / 100m;
            if (f == 1m) continue;
            taak.Duur = (int)Math.Ceiling(taak.Duur * f);
            if (taak.DuurPerEenheid is decimal dpe) taak.DuurPerEenheid = dpe * f;
            if (taak.NormM2PerDag is decimal norm) taak.NormM2PerDag = norm / f;
        }

        // 3. Nieuwe taken.
        var nummer = 0;
        foreach (var n in a.Nieuw.Where(x => x.Aan))
        {
            var blok = s.Blokken.FirstOrDefault(b => Gelijk(b.Code, n.Blok)) ?? s.Blokken.OrderBy(b => b.Volgorde).LastOrDefault();
            if (blok == null || string.IsNullOrWhiteSpace(n.Naam)) continue;
            nummer++;
            var code = "EXTRA_" + nummer;
            var nieuw = new PlanningSjabloonTaak
            {
                Id = -nummer, Code = code, Naam = n.Naam.Trim().Length > 200 ? n.Naam.Trim()[..200] : n.Naam.Trim(), Duur = Math.Clamp(n.Duur, 0, 3650),
                Volgorde = (blok.Taken.Count == 0 ? 0 : blok.Taken.Max(t => t.Volgorde)) + 10,
                // Eén keer, ook in een blok dat per bouwlaag herhaald wordt.
                Voorwaarde = blok.Herhaling == PlanningSjabloonUitrol.PerBouwlaagEenFase ? "laag:eenmalig" : null,
                Voorgangers = Voorgangers(n.Voorgangers, Codes(), code),
            };
            blok.Taken.Add(nieuw);
            var wachters = n.Voor.Select(Zoek).Where(t => t != null && t != nieuw).Select(t => t!).ToList();
            foreach (var t in wachters) t.Voorgangers.Add(new PlanningSjabloonVoorganger { VoorgangerCode = code });
            if (wachters.Count > 0 && HeeftKring(s, v))
            {
                foreach (var t in wachters) foreach (var x in t.Voorgangers.Where(x => x.VoorgangerCode == code).ToList()) t.Voorgangers.Remove(x);
                geweigerd.Add($"{nieuw.Naam}: de taken erna konden er niet op wachten zonder dat taken op elkaar gaan wachten.");
            }
        }

        // 4. Volgorde, een voor een: een wijziging die een kring geeft, gaat niet door.
        foreach (var o in a.Volgorde.Where(x => x.Aan))
        {
            var taak = Zoek(o.Code);
            if (taak == null) { geweigerd.Add($"{o.Naam}: deze taak staat niet in het sjabloon."); continue; }
            var oud = taak.Voorgangers;
            // Een nieuwe taak die voor deze taak moet, blijft haar voorganger.
            var extra = oud.Where(x => x.VoorgangerCode.StartsWith("EXTRA_", StringComparison.Ordinal)).ToList();
            taak.Voorgangers = Voorgangers(o.Voorgangers, Codes(), taak.Code!).Concat(extra).ToList();
            if (HeeftKring(s, v))
            {
                taak.Voorgangers = oud;
                geweigerd.Add($"Volgorde van {taak.Naam}: dan zouden taken op elkaar wachten.");
            }
        }
        return (s, geweigerd);
    }
}
