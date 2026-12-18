namespace CPMCore.Models.Budget
{
    public class BudgetPdfOpmakenModel
    {
        public int BudgetVersieId { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = "";
        public bool Intern { get; set; }
        /// <summary>true = de Excel opmaken i.p.v. een PDF (zelfde pagina).</summary>
        public bool Excel { get; set; }
        public string BudgetNaam { get; set; } = "";
        public int Versienummer { get; set; }
        /// <summary>Recht van opstal: gekozen scenario (A, B, T of C) voor de bankversie; leeg = het actieve scenario.</summary>
        public string Scenario { get; set; }
        /// <summary>true = eerst het scenario laten kiezen (bankversie van een budget met recht van opstal), daarna pas de PDF maken.</summary>
        public bool ToonScenarioKeuze { get; set; }
        public System.Collections.Generic.List<(string Code, string Naam)> ScenarioOpties { get; set; } = new();
    }
}
