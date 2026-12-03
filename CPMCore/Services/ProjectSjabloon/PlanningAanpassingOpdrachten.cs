using System.Collections.Concurrent;
using FacadeCore;

namespace CPMCore.Services.ProjectSjabloon
{
    /// <summary>
    /// Het AI-voorstel voor de planning duurt een tot enkele minuten, langer dan een webaanvraag mag duren. De aanvraag start hier een opdracht en de pagina
    /// vraagt om de paar seconden of ze klaar is. Enkel in het geheugen: na een herstart van de app vraag je het voorstel opnieuw.
    /// </summary>
    public class PlanningAanpassingOpdrachten
    {
        private sealed record Opdracht(int ProjectId, string Gebruiker, Task<PlanningAanpassingVoorstel> Taak, DateTime Gestart);

        private readonly ConcurrentDictionary<Guid, Opdracht> _lopend = new();
        private readonly IServiceScopeFactory _scopes;

        public PlanningAanpassingOpdrachten(IServiceScopeFactory scopes) => _scopes = scopes;

        /// <summary>Start de opdracht; null als deze gebruiker er al een heeft lopen.</summary>
        public Guid? Start(int projectId, string gebruiker, string beschrijving, PlanningAanpassingContext context)
        {
            foreach (var oud in _lopend.Where(x => x.Value.Gestart < DateTime.UtcNow.AddHours(-1)).Select(x => x.Key).ToList()) _lopend.TryRemove(oud, out _);
            if (_lopend.Values.Any(o => o.Gebruiker == gebruiker && !o.Taak.IsCompleted)) return null;

            var taak = Task.Run(async () =>
            {
                using var scope = _scopes.CreateScope();
                return await scope.ServiceProvider.GetRequiredService<IProjectSjabloonAiService>().Aanpassen(beschrijving, context);
            });
            var id = Guid.NewGuid();
            _lopend[id] = new Opdracht(projectId, gebruiker, taak, DateTime.UtcNow);
            return id;
        }

        /// <summary>Klaar = false zolang de AI bezig is. Een onbekende opdracht (herstart, ander project) geeft een melding.</summary>
        public (bool Klaar, PlanningAanpassingVoorstel? Voorstel) Stand(Guid id, int projectId, string gebruiker)
        {
            if (!_lopend.TryGetValue(id, out var o) || o.ProjectId != projectId || o.Gebruiker != gebruiker)
                return (true, new PlanningAanpassingVoorstel { Fout = "Het voorstel is niet meer beschikbaar. Vraag het opnieuw." });
            if (!o.Taak.IsCompleted) return (false, null);
            _lopend.TryRemove(id, out _);
            return (true, o.Taak.IsCompletedSuccessfully ? o.Taak.Result : new PlanningAanpassingVoorstel { Fout = "De AI kon geen voorstel maken. Probeer het opnieuw." });
        }
    }
}
