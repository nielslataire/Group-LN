using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using FacadeCore;

namespace ServiceCore.Planning;

/// <summary>
/// De zuivere kant van "pas de planning aan aan deze beschrijving": wat de AI te zien krijgt, het vaste antwoordformaat en de controle van zijn antwoord.
/// De AI zegt welke taken wegvallen, hoeveel van het werk een taak omvat en wat anders van volgorde moet; de duren rekent het programma uit.
/// </summary>
public static class PlanningAanpassingAiVerwerker
{
    public const string Systeemprompt =
        "Je bent een ervaren werfplanner in Vlaanderen. Je past een bestaand planningssjabloon aan aan één concreet gebouw, op basis van de beschrijving. " +
        "Het programma rekent de duren zelf uit oppervlaktes en normen; jij zegt enkel wat de beschrijving daaraan verandert.\n" +
        "Regels:\n" +
        "- Gebruik voor bestaande taken uitsluitend de codes uit de lijst.\n" +
        "- taken: enkel de taken die je wijzigt. weglaten = true als de taak voor dit gebouw niet nodig is. omvang = het deel van het normale werk in procent (100 = alles), bv. schilderwerk enkel in de gemene delen = 15. " +
        "duur = enkel voor een taak zonder norm waarvan de duur echt anders is (werkdagen per keer dat ze voorkomt), anders null. Wijzig niets waarvoor de beschrijving geen reden geeft.\n" +
        "- Bij een funderingsplaat IS de taak voor de vloerplaat (van het gelijkvloers) die funderingsplaat: laat haar staan en stel er geen aparte taak voor voor.\n" +
        "- Vaste bouwregels die al in het sjabloon zitten en die je niet wijzigt: de leidingen starten direct na het dak, tegelijk met de levertermijn van de ramen; de ramen komen 8 weken na de opmeting en het pleisterwerk volgt na de ramen; afwerking elektriciteit en verwarmingstoestellen kunnen na de chape, vóór de tegels en het parket; gevelpleister, houten en aluminium bekleding komen na de ramen, binnen wacht niets daarop, en de omgevingswerken starten pas als ze klaar zijn; " +
        "de opmeting volgt na het gevelmetselwerk; dorpels zijn er enkel op het gelijkvloers; na de chape zijn er 30 werkdagen droogtijd en opstoken vóór de vloerafwerking; kelderwanden harden 7 werkdagen uit; na de vloerisolatie wacht de vloerverwarming 2 werkdagen; de omgevingswerken (met de buitenriolering) starten na de chape, terwijl de afwerking loopt.\n" +
        "- De gekozen bouwlagen, kelder, dak en gevelafwerkingen bepalen welke taken in de lijst staan, en die keuzes gelden. Laat geen taak weg en stel niets nieuws voor omdat de beschrijving daarvan lijkt af te wijken (ander daktype, andere gevelafwerking, wel of geen kelder): zet dat in vragen.\n" +
        "- Buitenaanleg, buitenparkings, verhardingen en groen zitten in de omgevingswerken; dakpannen in de dakbedekking; ramen en buitendeuren in het buitenschrijnwerk. Daarvoor komt er geen nieuwe taak.\n" +
        "- volgorde: enkel taken waarvan de voorgangers moeten wijzigen omdat de bouwtechniek of de beschrijving het vraagt; geef de volledige nieuwe lijst (codes van taken of blokken), type FS, SS of FF en wachttijd in werkdagen. " +
        "Een weggelaten taak hoef je niet uit voorgangers te halen: het programma laat wie erop wachtte voortaan wachten op wat eraan voorafging; zet zulke taken niet in volgorde. " +
        "VORIGE:CODE betekent die taak op de vorige bouwlaag en EERSTE:CODE op het gelijkvloers: neem die voorvoegsels exact over. Zet nooit een taak in volgorde als er niets verandert. Geen kringen.\n" +
        "- nieuw: werk dat in de beschrijving staat en in geen enkele taak past. Geef naam, blokcode, geschatte duur, voorgangers en in voor de codes van taken die erop moeten wachten. Stel niets voor dat al in een taak zit.\n" +
        "- reden: één korte zin, met je rekensom of aanname.\n" +
        "- aannames: wat je niet uit de tekst haalde. vragen: hoogstens drie, enkel over iets dat de planning sterk zou veranderen.\n" +
        "Antwoord in het Nederlands.";

    private static JsonObject Obj(params (string Naam, JsonNode Schema)[] velden)
    {
        var props = new JsonObject(); var vereist = new JsonArray();
        foreach (var (naam, schema) in velden) { props[naam] = schema; vereist.Add(naam); }
        return new JsonObject { ["type"] = "object", ["additionalProperties"] = false, ["properties"] = props, ["required"] = vereist };
    }

    private static JsonObject T(string type) => new() { ["type"] = type };
    private static JsonObject Lijst(JsonNode items) => new() { ["type"] = "array", ["items"] = items };

    public static JsonObject Schema()
    {
        JsonObject Voorgangers() => Lijst(Obj(("code", T("string")), ("type", new JsonObject { ["type"] = "string", ["enum"] = new JsonArray("FS", "SS", "FF") }), ("wacht", T("integer"))));
        return Obj(
            ("taken", Lijst(Obj(("code", T("string")), ("weglaten", T("boolean")), ("omvang", T("integer")),
                ("duur", new JsonObject { ["anyOf"] = new JsonArray(T("integer"), T("null")) }), ("reden", T("string"))))),
            ("volgorde", Lijst(Obj(("code", T("string")), ("voorgangers", Voorgangers()), ("reden", T("string"))))),
            ("nieuw", Lijst(Obj(("naam", T("string")), ("blok", T("string")), ("duur", T("integer")), ("voorgangers", Voorgangers()), ("voor", Lijst(T("string"))), ("reden", T("string"))))),
            ("aannames", Lijst(T("string"))), ("vragen", Lijst(T("string"))));
    }

    private static string M2(double x) => x.ToString("0", CultureInfo.InvariantCulture);

    public static string BouwBericht(string beschrijving, PlanningAanpassingContext c)
    {
        var a = c.Antwoorden;
        var sb = new StringBuilder();
        sb.AppendLine("Beschrijving van het gebouw:").AppendLine((beschrijving ?? "").Trim()).AppendLine();
        sb.AppendLine($"Gekozen: {a.Verdiepingen} bouwlagen, {(a.Kelder ? "met" : "zonder")} kelder, dak {(string.IsNullOrEmpty(a.Dak) ? "onbekend" : a.Dak)}, gevel {(a.Gevelafwerkingen.Count == 0 ? "geen" : string.Join(" en ", a.Gevelafwerkingen))}.");
        sb.AppendLine("Bruto vloeroppervlakte per bouwlaag in m2 (gelijkvloers eerst): " + (c.Oppervlaktes.Count == 0 ? "onbekend" : string.Join(", ", c.Oppervlaktes.Select(M2))) + ".");
        if (c.Eenheden.Count > 0) sb.AppendLine($"{c.Eenheden.Count} eenheden, oppervlaktes in m2: {string.Join(", ", c.Eenheden.Select(M2))}. Verder {c.AantalBijgebouwen} bergingen, garages of parkeerplaatsen.");
        if (c.MaxWerkdagen is int max) sb.AppendLine($"Maximum uitvoeringstermijn: {max} werkdagen.");
        sb.AppendLine().AppendLine("Blokken: " + string.Join(", ", c.Blokken.Select(b => b.Key + " = " + b.Value)) + ".");
        sb.AppendLine().AppendLine("Taken van dit gebouw (code | fase | naam | duur in werkdagen | norm | voorgangers):");
        foreach (var t in c.Taken) sb.AppendLine($"{t.Code} | {t.Fase} | {t.Naam} | {t.Duur} | {(t.HeeftNorm ? "met norm" : "zonder norm")} | {t.Voorgangers}");
        return sb.ToString();
    }

    private static string Tekst(JsonNode? n, int max)
    {
        if (n is not JsonValue v || !v.TryGetValue<string>(out var s)) return "";
        s = Regex.Replace(s ?? "", @"\s+", " ").Trim();
        return s.Length > max ? s[..max] : s;
    }

    private static int? Getal(JsonNode? n) => n is JsonValue v && v.TryGetValue<int>(out var i) ? i : null;
    private static bool Ja(JsonNode? n) => n is JsonValue v && v.TryGetValue<bool>(out var b) && b;
    private static IEnumerable<JsonNode> Rijen(JsonNode? n) => n is JsonArray a ? a.Where(x => x is JsonObject).Select(x => x!) : Enumerable.Empty<JsonNode>();

    private static string Sleutel(string voorgangers)
        => string.Join(",", voorgangers.ToUpperInvariant().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).OrderBy(x => x, StringComparer.Ordinal));

    /// <summary>Enkel wijzigingen aan taken die echt in de lijst staan komen door; de rest wordt weggelaten.</summary>
    public static PlanningAanpassingVoorstel Verwerk(JsonNode input, PlanningAanpassingContext c)
    {
        var taken = c.Taken.GroupBy(t => t.Code, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        string NaamVan(string code)
        {
            var kaal = code.Contains(':') ? code[(code.LastIndexOf(':') + 1)..] : code;
            var naam = taken.TryGetValue(kaal, out var t) ? t.Naam : c.Blokken.TryGetValue(kaal, out var b) ? b : kaal;
            return code.StartsWith("vorige:", StringComparison.OrdinalIgnoreCase) ? naam + " (vorige bouwlaag)" : code.StartsWith("eerste:", StringComparison.OrdinalIgnoreCase) ? naam + " (gelijkvloers)" : naam;
        }
        List<PlanningVoorgangerKeuze> Voorgangers(JsonNode? n) => Rijen(n).Select(x => new PlanningVoorgangerKeuze
        {
            Code = Tekst(x["code"], 80), Type = Tekst(x["type"], 2) is "SS" or "FF" ? Tekst(x["type"], 2) : "FS", Wacht = Math.Clamp(Getal(x["wacht"]) ?? 0, -365, 365),
        }).Where(x => x.Code.Length > 0).Take(20).ToList();

        var res = new PlanningAanpassingVoorstel { Ok = true };
        foreach (var x in Rijen(input["taken"]))
        {
            if (!taken.TryGetValue(Tekst(x["code"], 80), out var t) || res.Aanpassingen.Taken.Any(r => r.Code == t.Code)) continue;
            var r = new PlanningTaakAanpassing
            {
                Code = t.Code, Naam = t.Naam, Weglaten = Ja(x["weglaten"]), Omvang = Math.Clamp(Getal(x["omvang"]) ?? 100, 1, 500),
                Duur = t.HeeftNorm ? null : Getal(x["duur"]) is int d ? Math.Clamp(d, 0, 3650) : null, Reden = Tekst(x["reden"], 400),
            };
            // Een regel die niets verandert hoeft niet nagekeken te worden.
            if (r.Weglaten || r.Omvang != 100 || (r.Duur != null && r.Duur.ToString() != t.Duur)) res.Aanpassingen.Taken.Add(r);
        }
        foreach (var x in Rijen(input["volgorde"]))
        {
            if (!taken.TryGetValue(Tekst(x["code"], 80), out var t)) continue;
            // Verliest een taak een voorganger doordat die wegvalt, dan sluit het programma de keten zelf: een eigen volgorde van de AI zou die dubbel (en vaak fout) oplossen.
            var weg = res.Aanpassingen.Taken.Where(r => r.Weglaten).Select(r => r.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (t.Voorgangers.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Any(p => weg.Contains(p.Split(' ')[0]))) continue;
            var voorg = Voorgangers(x["voorgangers"]);
            if (Sleutel(string.Join(", ", voorg.Select(p => p.Code + (p.Type == "FS" ? "" : " " + p.Type) + (p.Wacht == 0 ? "" : " +" + p.Wacht)))) == Sleutel(t.Voorgangers)) continue;
            res.Aanpassingen.Volgorde.Add(new PlanningVolgordeAanpassing
            {
                // Een verkeerde volgorde verkort of verlengt de planning ongemerkt: de gebruiker kiest ze zelf.
                Code = t.Code, Naam = t.Naam, Voorgangers = voorg, Reden = Tekst(x["reden"], 400), Aan = false,
                Na = voorg.Count == 0 ? "geen voorganger" : string.Join(", ", voorg.Select(v => NaamVan(v.Code) + (v.Type == "FS" ? "" : " " + v.Type) + (v.Wacht == 0 ? "" : $" +{v.Wacht} d"))),
            });
        }
        foreach (var x in Rijen(input["nieuw"]).Take(10))
        {
            var naam = Tekst(x["naam"], 200);
            if (naam.Length == 0) continue;
            var blok = Tekst(x["blok"], 80);
            res.Aanpassingen.Nieuw.Add(new PlanningNieuweTaak
            {
                Naam = naam, Blok = blok, BlokNaam = c.Blokken.TryGetValue(blok, out var bn) ? bn : "", Duur = Math.Clamp(Getal(x["duur"]) ?? 1, 0, 3650),
                Voorgangers = Voorgangers(x["voorgangers"]), Reden = Tekst(x["reden"], 400),
                Voor = x["voor"] is JsonArray va ? va.Select(v => Tekst(v, 80)).Where(v => taken.ContainsKey(v)).ToList() : new List<string>(),
            });
        }
        res.Aannames = input["aannames"] is JsonArray aa ? aa.Select(v => Tekst(v, 300)).Where(v => v.Length > 0).Take(12).ToList() : new List<string>();
        res.Vragen = input["vragen"] is JsonArray vr ? vr.Select(v => Tekst(v, 300)).Where(v => v.Length > 0).Take(3).ToList() : new List<string>();
        return res;
    }
}
