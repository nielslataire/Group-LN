using System.Net;
using System.Text.Json.Nodes;
using CPMCore.Services.ProjectSjabloon;
using CPMCore.Services.PuntenSpraak;
using CPMCore.Services.QuoteExtraction;
using FacadeCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

/// <summary>De aanroep van de AI bij een projectsjabloon, met een nagebootste server.</summary>
public class ProjectSjabloonAiServiceTests
{
    private sealed class Server : HttpMessageHandler, IHttpClientFactory
    {
        public string Antwoord = "";
        public JsonNode? Vraag;
        public HttpClient CreateClient(string name) => new(this, disposeHandler: false);
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Vraag = JsonNode.Parse(await request.Content!.ReadAsStringAsync(ct));
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(Antwoord) };
        }
    }

    private static ProjectSjabloonAiService Service(Server server, string model = "claude-sonnet-5-5")
        => new(Options.Create(new PuntenSpraakOptions { AnthropicApiKey = "test", AnthropicModel = model }), Options.Create(new QuoteExtractionOptions()), server,
            NullLogger<ProjectSjabloonAiService>.Instance);

    private static string Bericht(string stop, string tekst) => new JsonObject
    {
        ["stop_reason"] = stop,
        ["content"] = new JsonArray(new JsonObject { ["type"] = "thinking", ["thinking"] = "" }, new JsonObject { ["type"] = "text", ["text"] = tekst }),
    }.ToJsonString();

    [Fact]
    public async Task De_aanvraag_dwingt_geen_tool_af_maar_een_vast_formaat()
    {
        var server = new Server { Antwoord = Bericht("end_turn", """{"sjabloonId":null,"verdiepingen":3,"eenPlanningVoorAlles":true,"toelichting":"Een residentie."}""") };
        var v = await Service(server).Voorstel("Residentie met drie bouwlagen.");
        Assert.True(v.Ok, v.Fout);
        Assert.Equal(3, v.Antwoorden.Verdiepingen);
        Assert.Null(server.Vraag!["tool_choice"]);
        Assert.Null(server.Vraag["tools"]);
        Assert.Equal("json_schema", server.Vraag["output_config"]!["format"]!["type"]!.GetValue<string>());
        Assert.False(server.Vraag["output_config"]!["format"]!["schema"]!["additionalProperties"]!.GetValue<bool>());
        Assert.Equal("low", server.Vraag["output_config"]!["effort"]!.GetValue<string>());
    }

    [Fact]
    public async Task Een_ander_model_krijgt_geen_instellingen_die_enkel_Sonnet_kent()
    {
        var server = new Server { Antwoord = Bericht("end_turn", """{"verdiepingen":1}""") };
        await Service(server, "claude-haiku-4-5").Voorstel("Bungalow.");
        Assert.Null(server.Vraag!["output_config"]!["effort"]);
        Assert.Null(server.Vraag["fallbacks"]);
    }

    [Theory]
    [InlineData("max_tokens", "{\"verdiepingen\":2")]
    [InlineData("refusal", "")]
    [InlineData("end_turn", "geen json")]
    public async Task Een_afgebroken_of_onleesbaar_antwoord_geeft_een_duidelijke_melding(string stop, string tekst)
    {
        var v = await Service(new Server { Antwoord = Bericht(stop, tekst) }).Voorstel("Een woning.");
        Assert.False(v.Ok);
        Assert.Contains("geen bruikbaar antwoord", v.Fout);
    }
}
