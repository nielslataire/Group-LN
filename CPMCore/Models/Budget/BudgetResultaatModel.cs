using System.Collections.Generic;
using BOCore.Budget;
using DALCore.Models;

namespace CPMCore.Models.Budget
{
    public class BudgetResultaatModel
    {
        public int    BudgetVersieId  { get; set; }
        public int    ProjectId       { get; set; }
        public string ProjectName     { get; set; }
        public string BudgetNaam      { get; set; }
        public int    Versienummer    { get; set; }
        public string VersieLabel     { get; set; }
        public string VersieStatus    { get; set; }
        public int    BudgetMasterId  { get; set; }

        public BudgetResultaatBO Resultaat { get; set; }

        /// <summary>Recht van opstal: alle scenario's (A, B, tussenscenario, C) naast elkaar. Leeg zonder opstal.</summary>
        public System.Collections.Generic.List<BudgetResultaatBO> Scenarios { get; set; } = new();
        /// <summary>Resultaat per scenariocode (A/B/T/C), in bedrag en % van de totale verkoop.</summary>
        public System.Collections.Generic.Dictionary<string, ServiceCore.Budget.OpstalScenario.ScenarioWinst> ScenarioWinsten { get; set; } = new();

        public decimal TotaalBouwAlternatief { get; set; }
        public decimal TotaalBouwNacalc      { get; set; }
        public decimal GewogenFactor         { get; set; }

        public List<BudgetVersie> AndereVersies { get; set; } = new();

        /// <summary>Verkoopvoorstel: minimale verkoopwaarde (kostprijs + marge), grond/bouw gesplitst.</summary>
        public BudgetVerkoopVoorstelBO Voorstel { get; set; }

        /// <summary>Verkoopwaarde - verkoopkosten - kostprijs (kaart "Verkoop t.o.v. kostprijs").</summary>
        public ServiceCore.Budget.VerkoopResultaat VerkoopResultaat { get; set; }
    }
}
