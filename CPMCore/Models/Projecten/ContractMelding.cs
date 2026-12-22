using System.Collections.Generic;
using System.Linq;
using BOCore;

namespace CPMCore.Models.Projecten
{
    /// <summary>Eén open punt bij een contract of leverancier ("Vraagt actie" op de contractpagina, het meldingsicoon in het leveranciersoverzicht).</summary>
    public sealed record ContractMelding(string Titel, string Detail, string Icon, bool Dringend);

    public static class ContractMeldingen
    {
        /// <summary>Verzekeringsattesten die ontbreken of verlopen zijn. De rij komt uit VerzekeringService, dus dezelfde regels als de dashboardmelding.
        /// BA "niet ontvangen" telt niet mee: dat attest is aanbevolen, niet verplicht.</summary>
        public static IEnumerable<ContractMelding> Attesten(VzAttestRij? rij)
        {
            if (rij == null) yield break;
            if (rij.TjOntbreekt)
                yield return new("Attest tienjarige aansprakelijkheid ontbreekt",
                    string.IsNullOrWhiteSpace(rij.TjSub) ? "vraag het op vóór de start van de werken" : rij.TjSub + " ontvangen",
                    "ph-umbrella", false);
            if (rij.BaStatus == "Verlopen")
                yield return new("BA-attest verlopen", rij.BaSub, "ph-umbrella", false);
        }

        /// <summary>De open punten van één contract voor het leveranciersoverzicht, dringend eerst. PID-attesten staan hier bewust niet in:
        /// die zijn minder belangrijk en verschijnen enkel als klein regeltje op de contractpagina.</summary>
        public static List<ContractMelding> Voor(ContractBO c, VzAttestRij? attest, bool canWrite)
        {
            var lijst = new List<ContractMelding>();
            if (!c.ContractSigned) lijst.Add(new("Contract niet getekend", "", "ph-file-text", true));
            if (c.GuaranteeDocumentMissing && canWrite) lijst.Add(new("Bankwaarborg ontbreekt", "", "ph-shield-warning", true));
            lijst.AddRange(Attesten(attest));
            return lijst.OrderByDescending(m => m.Dringend).ToList();
        }
    }
}
