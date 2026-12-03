using System.Text;
using System.Text.Json.Nodes;
using CPMCore.Services.PuntenSpraak;
using FacadeCore;
using Microsoft.Extensions.Options;
using ServiceCore.Planning;

namespace CPMCore.Services.ProjectSjabloon
{
    /// <summary>
    /// Kiest uit een vrije beschrijving van een gebouw het projectsjabloon dat past en haalt de antwoorden eruit die dat sjabloon nodig heeft
    /// (bouwlagen, kelder, dak, terrassen of luifels, één planning of per woning), met de aannames en vragen erbij.
    /// De AI doet enkel een voorstel: wat hij kan zien (<see cref="ProjectSjabloonAiContext"/>) is anoniem, en zijn antwoord wordt door
    /// <see cref="ProjectSjabloonAiVerwerker"/> gecontroleerd (enkel sjablonen uit de lijst, grenzen, bekende waarden). De projectleider bevestigt voor er iets gebeurt.
    /// Hergebruikt de Anthropic-sleutel en het model van "Punten inspreken" (sectie PuntenSpraak), die op haar beurt op de sleutel van "Offerte inlezen" terugvalt.
    /// </summary>
    public class ProjectSjabloonAiService : IProjectSjabloonAiService
    {
        private const string MessagesUrl = "https://api.anthropic.com/v1/messages";

        private readonly PuntenSpraakOptions _o;
        private readonly IHttpClientFactory _http;
        private readonly ILogger<ProjectSjabloonAiService> _log;

        public ProjectSjabloonAiService(IOptions<PuntenSpraakOptions> options, IOptions<QuoteExtraction.QuoteExtractionOptions> quote, IHttpClientFactory http, ILogger<ProjectSjabloonAiService> log)
        {
            _o = options.Value;
            if (string.IsNullOrWhiteSpace(_o.AnthropicApiKey)) _o.AnthropicApiKey = quote.Value.AnthropicApiKey;
            _http = http; _log = log;
        }

        public async Task<PlanningAanpassingVoorstel> Aanpassen(string beschrijving, PlanningAanpassingContext context, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(beschrijving)) return new PlanningAanpassingVoorstel { Fout = "Beschrijf eerst het gebouw." };
            if (beschrijving.Length > 2000) beschrijving = beschrijving[..2000];
            var (input, fout) = await Vraag(PlanningAanpassingAiVerwerker.Systeemprompt, PlanningAanpassingAiVerwerker.Schema(),
                PlanningAanpassingAiVerwerker.BouwBericht(beschrijving, context), "medium", 32000, 280, ct);
            if (input == null) return new PlanningAanpassingVoorstel { Fout = fout };
            var res = PlanningAanpassingAiVerwerker.Verwerk(input, context);
            _log.LogInformation("Planning AI: {Taken} taken, {Volgorde} volgordes, {Nieuw} nieuwe taken, model {Model}.",
                res.Aanpassingen.Taken.Count, res.Aanpassingen.Volgorde.Count, res.Aanpassingen.Nieuw.Count, _o.AnthropicModel);
            return res;
        }

        public async Task<ProjectSjabloonAiVoorstel> Voorstel(string beschrijving, ProjectSjabloonAiContext? context = null, CancellationToken ct = default)
        {
            var res = new ProjectSjabloonAiVoorstel();
            if (string.IsNullOrWhiteSpace(beschrijving)) { res.Fout = "Beschrijf eerst het gebouw."; return res; }
            if (beschrijving.Length > 2000) beschrijving = beschrijving[..2000];
            var (input, fout) = await Vraag(ProjectSjabloonAiVerwerker.Systeemprompt, JsonNode.Parse(ProjectSjabloonAiVerwerker.Schema)!,
                ProjectSjabloonAiVerwerker.BouwBericht(beschrijving, context), "low", 8000, 90, ct);
            if (input == null) { res.Fout = fout; return res; }

            res = ProjectSjabloonAiVerwerker.Verwerk(input, context);
            _log.LogInformation("Projectsjabloon AI: sjabloon {Sjabloon}, {Verd} bouwlagen, kelder {Kelder}, dak {Dak}, {Terrassen} terrassen, model {Model}.",
                res.SjabloonId, res.Antwoorden.Verdiepingen, res.Antwoorden.Kelder, res.Antwoorden.Dak, res.Antwoorden.Terrassen.Count, _o.AnthropicModel);
            return res;
        }

        /// <summary>Eén vraag aan de AI met een vast antwoordformaat (structured outputs). Geeft het antwoord of een melding in gewone taal.</summary>
        private async Task<(JsonObject? Antwoord, string? Fout)> Vraag(string systeem, JsonNode schema, string bericht, string effort, int maxTokens, int seconden, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(_o.AnthropicApiKey)) return (null, "De AI is nog niet ingesteld (de Anthropic-sleutel ontbreekt). Vul de antwoorden zelf in.");
            // Een vast JSON-formaat: Sonnet 5.5 weigert een afgedwongen tool-aanroep met een 400.
            var uitvoer = new JsonObject { ["format"] = new JsonObject { ["type"] = "json_schema", ["schema"] = schema } };
            var request = new JsonObject
            {
                ["model"] = _o.AnthropicModel,
                // Het nadenken van het model telt mee in max_tokens, dus ruim boven de lengte van het antwoord.
                ["max_tokens"] = maxTokens,
                ["system"] = systeem,
                ["output_config"] = uitvoer,
                ["messages"] = new JsonArray(new JsonObject { ["role"] = "user", ["content"] = bericht }),
            };
            var sonnet55 = _o.AnthropicModel == "claude-sonnet-5-5";
            if (sonnet55)
            {
                uitvoer["effort"] = effort;
                request["fallbacks"] = "default";   // weigert het model op een veiligheidsregel, dan beantwoordt een ander model dezelfde vraag
            }
            try
            {
                using var client = _http.CreateClient(PuntenSpraakService.HttpClientName);
                client.Timeout = TimeSpan.FromSeconds(seconden);
                using var req = new HttpRequestMessage(HttpMethod.Post, MessagesUrl) { Content = new StringContent(request.ToJsonString(), Encoding.UTF8, "application/json") };
                req.Headers.Add("x-api-key", _o.AnthropicApiKey);
                req.Headers.Add("anthropic-version", "2023-06-01");
                if (sonnet55) req.Headers.Add("anthropic-beta", "server-side-fallback-2026-07-01");
                using var http = await client.SendAsync(req, ct);
                var body = await http.Content.ReadAsStringAsync(ct);
                if (!http.IsSuccessStatusCode)
                {
                    _log.LogWarning("Projectsjabloon AI: HTTP {Status}: {Body}", (int)http.StatusCode, body.Length > 300 ? body[..300] : body);
                    return (null, http.StatusCode == System.Net.HttpStatusCode.TooManyRequests
                        ? "De AI is nu niet beschikbaar (te veel aanvragen of het tegoed is op). Vul de antwoorden zelf in."
                        : "De AI antwoordde niet zoals verwacht. Vul de antwoorden zelf in.");
                }
                var antwoord = JsonNode.Parse(body);
                var stop = antwoord?["stop_reason"]?.GetValue<string>();
                var input = stop is "refusal" or "max_tokens" ? null : Json(antwoord?["content"] as JsonArray);
                if (input != null) return (input, null);
                _log.LogWarning("Projectsjabloon AI: geen bruikbaar antwoord (stop_reason {Stop}).", stop);
                return (null, "De AI gaf geen bruikbaar antwoord. Vul de antwoorden zelf in.");
            }
            catch (TaskCanceledException) { return (null, "De AI deed er te lang over. Probeer het opnieuw of vul de antwoorden zelf in."); }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Projectsjabloon AI mislukt");
                return (null, "De AI kon niet bereikt worden. Vul de antwoorden zelf in.");
            }
        }

        /// <summary>Het JSON-object uit de tekstblokken van het antwoord (nadenkblokken tellen niet mee); null als er geen leesbaar object in staat.</summary>
        private static JsonObject? Json(JsonArray? content)
        {
            var tekst = string.Concat((content ?? new JsonArray()).Where(c => c?["type"]?.GetValue<string>() == "text").Select(c => c!["text"]?.GetValue<string>()));
            var van = tekst.IndexOf('{'); var tot = tekst.LastIndexOf('}');
            if (van < 0 || tot <= van) return null;
            try { return JsonNode.Parse(tekst[van..(tot + 1)]) as JsonObject; }
            catch (System.Text.Json.JsonException) { return null; }
        }
    }
}
