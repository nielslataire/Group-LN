using System;
using System.Collections.Generic;
using System.Globalization;
using DALCore.Models;

namespace ServiceCore.Budget
{
    /// <summary>
    /// Scenario's bij het verwerven van grond via recht van opstal (zie opstal_budget_parameters). Het scenario bepaalt welk aandeel van de grond
    /// na x maanden nog niet verkocht is en dus alsnog aangekocht moet worden.
    /// A = klassieke aankoop (referentie), B = alles tijdig verkocht, T = tussenscenario, C = niets tijdig verkocht.
    /// </summary>
    public static class OpstalScenario
    {
        public const string Klassiek = "A";
        public const string Tijdig   = "B";
        public const string Tussen   = "T";
        public const string Niets    = "C";

        public const decimal TussenStandaard = 0.5m;

        public static readonly string[] Alle = { Klassiek, Tijdig, Tussen, Niets };

        public static bool IsOpstal(BudgetParams p) => p != null && p.VerwervingswijzeGrond == 1;

        /// <summary>Het scenario dat de rest van de app gebruikt: B bij opstal, anders A.</summary>
        public static string Actief(BudgetParams p) => IsOpstal(p) ? Tijdig : Klassiek;

        /// <summary>Geldige code; onbekend of zonder opstal wordt A.</summary>
        public static string Normaliseer(string code, BudgetParams p)
        {
            if (!IsOpstal(p)) return Klassiek;
            code = (code ?? "").Trim().ToUpperInvariant();
            return Array.IndexOf(Alle, code) >= 0 ? code : Tijdig;
        }

        /// <summary>Scenario's die bij dit budget bestaan: enkel A zonder opstal, anders alle vier.</summary>
        public static IReadOnlyList<string> Beschikbaar(BudgetParams p) => IsOpstal(p) ? Alle : new[] { Klassiek };

        public static decimal AandeelTussen(BudgetParams p)
        {
            var v = p?.OpstalAandeelTussen ?? TussenStandaard;
            return Math.Min(1m, Math.Max(0m, v));
        }

        /// <summary>Aandeel (0..1) van de grond dat in dit scenario na x maanden nog aangekocht moet worden.</summary>
        public static decimal NietVerkocht(string code, BudgetParams p) => code switch
        {
            Tijdig => 0m,
            Tussen => AandeelTussen(p),
            Niets  => 1m,
            _      => 0m
        };

        /// <summary>Resultaat van één scenario, in bedrag en als percentage van de totale verkoop van het project (grond inbegrepen).</summary>
        public sealed record ScenarioWinst(decimal TotaalVerkoop, decimal RechtstreeksAanEigenaar, decimal ViaProject, decimal Verkoopkosten, decimal Kostprijs)
        {
            public decimal Resultaat => ViaProject - Verkoopkosten - Kostprijs;
            public decimal Percentage => TotaalVerkoop > 0m ? Resultaat / TotaalVerkoop : 0m;
        }

        /// <summary>
        /// De verkoop zoals het project ze in dit scenario ziet. A en C (en elk budget zonder opstal) verkopen zoals de klassieke aankoop; bij B en het tussenscenario is het
        /// tijdig verkochte deel van de grond de opstalprijs, rechtstreeks betaald aan de grondeigenaar (de rest van de prijs is bouwwaarde). De makelaar rekent altijd op de volledige verkoop.
        /// </summary>
        public static VerkoopResultaat Verkoop(VerkoopResultaat volledig, BudgetParams p, string code)
            => !IsOpstal(p) || code == Klassiek ? volledig : volledig.VoorOpstal(p.OpstalAankoopprijsGrond ?? 0m, NietVerkocht(code, p));

        /// <summary>Resultaat van een scenario: de totale verkoop is in elk scenario gelijk; het niet-verkochte deel koopt het project zelf (zit in de kostprijs) en verkoopt het zoals scenario A.</summary>
        public static ScenarioWinst Winst(BudgetParams p, string code, decimal kostprijs, VerkoopResultaat volledig)
        {
            var v = Verkoop(volledig, p, code);
            return new ScenarioWinst(volledig.Verkoopwaarde, volledig.Verkoopwaarde - v.Verkoopwaarde, v.Verkoopwaarde, v.Verkoopkosten, kostprijs);
        }

        public static string Naam(string code, BudgetParams p)
        {
            var inv = CultureInfo.GetCultureInfo("nl-BE");
            return code switch
            {
                Tijdig => "Opstal: alles tijdig verkocht",
                Tussen => $"Opstal: {(AandeelTussen(p) * 100m).ToString("0.##", inv)} % niet tijdig verkocht",
                Niets  => "Opstal: niets tijdig verkocht",
                _      => "Klassieke aankoop"
            };
        }

        /// <summary>Kort label voor kolomkoppen en keuzelijsten.</summary>
        public static string KortLabel(string code, BudgetParams p)
        {
            var inv = CultureInfo.GetCultureInfo("nl-BE");
            return code switch
            {
                Tijdig => "B · Alles tijdig verkocht",
                Tussen => $"{(AandeelTussen(p) * 100m).ToString("0.##", inv)} % niet verkocht",
                Niets  => "C · Niets tijdig verkocht",
                _      => "A · Klassieke aankoop"
            };
        }

        /// <summary>
        /// De aankopen (akten) voor het aandeel u dat na x maanden nog gekocht moet worden aan de vaste opstalprijs.
        /// Bestaan er ingevulde akten voor de klassieke aankoop, dan verdelen we de opstalprijs in dezelfde verhoudingen; anders is het één akte.
        /// </summary>
        public static List<GrondAankoop> OpstalAankopen(BudgetParams p, decimal u)
        {
            var prijs = (p?.OpstalAankoopprijsGrond ?? 0m) * u;
            var lijst = new List<GrondAankoop>();
            if (prijs <= 0m) return lijst;
            var klassiek = NotarisTarief.Aankopen(p.GrondAankopenJson, p.AankoopprijsGrond ?? 0m);
            var som = 0m;
            foreach (var a in klassiek) som += a.P;
            if (klassiek.Count > 1 && som > 0m)
                foreach (var a in klassiek) lijst.Add(new GrondAankoop { O = a.O, D = a.D, P = Math.Round(prijs * a.P / som, 2) });
            else
                lijst.Add(new GrondAankoop { O = "Aankoop na opstal", P = Math.Round(prijs, 2) });
            return lijst;
        }
    }
}
