using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;

namespace ServiceCore.IncomingInvoices
{
    /// <summary>Een btw-code uit het Octopus-dossier.</summary>
    public sealed record BtwCodeOptie(string Code, string Omschrijving, decimal Percentage, int Type);

    /// <summary>Eén voorgestelde boekingsregel: een groep factuurregels met dezelfde btw-categorie en hetzelfde percentage.</summary>
    public sealed record BoekingsRegelVoorstel(
        string Omschrijving, decimal Netto, decimal Btw, decimal? Percentage, string Categorie,
        string? Rekening, string? RekeningReden, string? BtwCode, string? BtwReden);

    /// <summary>Wat CPM onthoudt over een leverancier: de laatste bevestigde rekening en de btw-code per btw-categorie.</summary>
    public sealed class LeverancierBoekingsGeheugen
    {
        public string? Rekening { get; set; }
        /// <summary>Sleutel is <see cref="PeppolBoekingsVoorstel.Sleutel"/>, waarde de btw-code.</summary>
        public Dictionary<string, string> Btw { get; set; } = new();

        public string ToJson() => JsonSerializer.Serialize(this);

        public static LeverancierBoekingsGeheugen? FromJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try { return JsonSerializer.Deserialize<LeverancierBoekingsGeheugen>(json); }
            catch (JsonException) { return null; }
        }
    }

    /// <summary>
    /// Stelt voor hoe een Peppol-factuur geboekt wordt. Per leverancier geldt, in volgorde:
    /// 1. wat bij een vorige boeking van die leverancier bevestigd werd (rekening en btw-code per categorie);
    /// 2. de omschrijving van de regel of de naam van de leverancier (zelfde patronen als de rest van CPM);
    /// 3. een vaste terugvalrekening.
    /// De btw-code volgt uit de btw-categorie van de factuur: verlegging van heffing (AE) krijgt de code voor medecontractant,
    /// de rest de aankoopcode met hetzelfde percentage.
    /// </summary>
    public static class PeppolBoekingsVoorstel
    {
        public const string TerugvalRekening = "604000";

        public static string Sleutel(string? categorie, decimal? percentage)
            => $"{categorie ?? "S"}{(percentage ?? 0m).ToString("0.##", CultureInfo.InvariantCulture)}";

        public static IReadOnlyList<BoekingsRegelVoorstel> Maak(UblFactuur f, IReadOnlyList<BtwCodeOptie> btwCodes, LeverancierBoekingsGeheugen? geheugen, BoekingsGeschiedenis? historiek = null, string? dossierNaam = null)
        {
            var groepen = new List<(string Cat, decimal? Pct, decimal Netto, List<string> Omschr)>();
            foreach (var r in f.Regels)
            {
                var cat = r.BtwCategorie ?? "S";
                var i = groepen.FindIndex(g => g.Cat == cat && g.Pct == r.BtwPercentage);
                if (i < 0) { groepen.Add((cat, r.BtwPercentage, 0m, new List<string>())); i = groepen.Count - 1; }
                var g = groepen[i];
                g.Omschr.Add(r.Omschrijving);
                groepen[i] = (g.Cat, g.Pct, g.Netto + r.Netto, g.Omschr);
            }
            if (groepen.Count == 0)
            {
                // Geen regels: één groep uit het btw-overzicht, of uit de totalen.
                var deel = f.BtwOverzicht.FirstOrDefault();
                groepen.Add((deel?.Categorie ?? "S", deel?.Percentage, f.Netto, new List<string> { "Factuur " + f.Nummer }));
            }

            var resultaat = new List<BoekingsRegelVoorstel>();
            foreach (var g in groepen)
            {
                var pct = g.Cat == "AE" ? 0m : (g.Pct ?? 0m);
                var btw = Math.Round(g.Netto * pct / 100m, 2, MidpointRounding.AwayFromZero);
                var omschrijving = string.Join(", ", g.Omschr.Where(o => !string.IsNullOrWhiteSpace(o)).Distinct());
                if (omschrijving.Length > 120) omschrijving = omschrijving[..117] + "...";

                var (rekening, rekeningReden) = KiesRekening(f, omschrijving, geheugen, historiek, dossierNaam);
                var (code, btwReden) = KiesBtwCode(g.Cat, g.Pct, btwCodes, geheugen, historiek, dossierNaam);
                resultaat.Add(new BoekingsRegelVoorstel(omschrijving, g.Netto, btw, g.Pct, g.Cat, rekening, rekeningReden, code, btwReden));
            }

            // Afrondingsverschil met de btw van de leverancier: op de grootste regel bijtellen, zodat de boeking klopt met de factuur.
            var verschil = f.Btw - resultaat.Sum(r => r.Btw);
            if (verschil != 0m && Math.Abs(verschil) <= 0.05m && resultaat.Count > 0)
            {
                var idx = resultaat.IndexOf(resultaat.OrderByDescending(r => r.Netto).First());
                resultaat[idx] = resultaat[idx] with { Btw = resultaat[idx].Btw + verschil };
            }
            return resultaat;
        }

        private static (string? Rekening, string Reden) KiesRekening(UblFactuur f, string omschrijving, LeverancierBoekingsGeheugen? geheugen, BoekingsGeschiedenis? historiek, string? dossierNaam)
        {
            if (!string.IsNullOrWhiteSpace(geheugen?.Rekening))
                return (geheugen!.Rekening, "Zoals vorige keer bij deze leverancier");
            if (!string.IsNullOrWhiteSpace(historiek?.Rekening))
                return (historiek!.Rekening, $"Zoals {historiek.RekeningAantal}× eerder geboekt bij deze leverancier{VanDossier(dossierNaam)}");
            var m = AccountingSuggestionService.MatchByDescription($"{omschrijving} {f.LeverancierNaam}", hasProject: true);
            if (m != null) return (m.AccountingCode, $"Herkend aan de omschrijving ({m.Description})");
            return (TerugvalRekening, "Standaardrekening, nog niet eerder geboekt voor deze leverancier");
        }

        private static readonly string[] Medecontractant = { "medecontractant", "cocontractant", "co-contractant", "co-contract", "verlegd", "verlegging", "reverse" };
        private static readonly string[] Aankoopwoorden = { "aankoop", "inkoop", "diensten", "goederen", "kosten" };
        private static readonly string[] Verkoopwoorden = { "verkoop", "vente", "sales", "uitgaand" };

        private static string VanDossier(string? dossierNaam) => string.IsNullOrWhiteSpace(dossierNaam) ? "" : $" in het dossier van {dossierNaam}";

        /// <summary>
        /// Het percentage van een btw-code. Medecontractantcodes hebben in Octopus vaak basispercentage 0; het echte percentage staat dan
        /// in de omschrijving ("21%") of in de laatste cijfers van de code (DMC21).
        /// </summary>
        public static decimal EffectiefPercentage(BtwCodeOptie c)
        {
            if (c.Percentage > 0m) return c.Percentage;
            var m = System.Text.RegularExpressions.Regex.Match(c.Omschrijving ?? "", @"(\d{1,2}(?:[.,]\d+)?)\s*%");
            if (m.Success && decimal.TryParse(m.Groups[1].Value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var d)) return d;
            var k = System.Text.RegularExpressions.Regex.Match(c.Code ?? "", @"(\d{1,2})$");
            return k.Success ? decimal.Parse(k.Groups[1].Value, CultureInfo.InvariantCulture) : 0m;
        }

        private static bool IsMedecontractant(BtwCodeOptie c) => Medecontractant.Any(w => c.Omschrijving.Contains(w, StringComparison.OrdinalIgnoreCase));

        public static (string? Code, string Reden) KiesBtwCode(string categorie, decimal? percentage, IReadOnlyList<BtwCodeOptie> codes, LeverancierBoekingsGeheugen? geheugen,
            BoekingsGeschiedenis? historiek = null, string? dossierNaam = null)
        {
            if (geheugen != null && geheugen.Btw.TryGetValue(Sleutel(categorie, percentage), out var onthouden) && codes.Any(c => c.Code == onthouden))
                return (onthouden, "Zoals vorige keer bij deze leverancier");

            // Wat dit dossier eerder voor deze leverancier gebruikte, als de code ook in dit dossier bestaat en bij de soort btw past.
            if (historiek is { BtwCodes.Count: > 0 })
            {
                var pctGewenst = categorie == "AE" ? (decimal?)null : (percentage ?? 0m);
                var treffer = historiek.BtwCodes
                    .Select(h => codes.FirstOrDefault(c => string.Equals(c.Code, h, StringComparison.OrdinalIgnoreCase)))
                    .FirstOrDefault(c => c != null
                        && (categorie == "AE" ? IsMedecontractant(c) : (!IsMedecontractant(c) && c.Percentage == pctGewenst)));
                if (treffer != null)
                    return (treffer.Code, $"Zoals eerder geboekt bij deze leverancier{VanDossier(dossierNaam)}");
            }

            var kandidaten = codes.Where(c => !Verkoopwoorden.Any(w => c.Omschrijving.Contains(w, StringComparison.OrdinalIgnoreCase))).ToList();
            if (categorie == "AE")
            {
                // Verlegging in de bouw: de koper rekent zelf 21 % aan. Dus de medecontractantcode van 21 %, bij voorkeur voor diensten (werken).
                var ae = kandidaten
                    .Where(c => Medecontractant.Any(w => c.Omschrijving.Contains(w, StringComparison.OrdinalIgnoreCase)))
                    .OrderByDescending(c => EffectiefPercentage(c) == 21m)
                    .ThenByDescending(c => c.Omschrijving.Contains("diensten", StringComparison.OrdinalIgnoreCase))
                    .ThenBy(c => c.Code, StringComparer.Ordinal)
                    .FirstOrDefault();
                return ae != null
                    ? (ae.Code, EffectiefPercentage(ae) == 21m
                        ? "Verlegging van heffing: medecontractant 21 %"
                        : $"Verlegging van heffing: medecontractant (let op: code van {EffectiefPercentage(ae):0.##} %, geen code van 21 % gevonden)")
                    : (null, "Verlegging van heffing: geen code voor medecontractant gevonden, kies er zelf een");
            }

            var pct = percentage ?? 0m;
            var zelfdePct = kandidaten
                .Where(c => c.Percentage == pct && !Medecontractant.Any(w => c.Omschrijving.Contains(w, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(c => Aankoopwoorden.Any(w => c.Omschrijving.Contains(w, StringComparison.OrdinalIgnoreCase)))
                .ThenBy(c => c.Code, StringComparer.Ordinal)
                .ToList();
            return zelfdePct.Count > 0
                ? (zelfdePct[0].Code, $"Aankoopcode voor {pct:0.##} % btw")
                : (null, $"Geen btw-code van {pct:0.##} % gevonden, kies er zelf een");
        }
    }
}
