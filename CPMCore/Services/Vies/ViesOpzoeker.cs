using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace CPMCore.Services.Vies;

/// <summary>Uitkomst van één opzoeking in VIES: <c>ok</c> (geldig btw-nummer), <c>onbekend</c> (VIES kent het nummer niet als geldig btw-nummer)
/// of <c>fout</c> (VIES of de lidstaat gaf geen antwoord; dan weten we niets).</summary>
public sealed record ViesUitkomst(string Id, string Status, string? Naam, string? Adres);

/// <summary>
/// Zoekt btw-nummers op in VIES, het gratis btw-controlesysteem van de Europese Commissie (geen sleutel nodig):
/// <c>GET https://ec.europa.eu/taxation_customs/vies/rest-api/ms/{land}/vat/{nummer}</c>. Bij een geldig nummer geven de meeste lidstaten
/// ook de geregistreerde naam en het adres terug (België wel). Een onderneming zonder btw-nummer staat niet in VIES, ook al bestaat ze.
/// Uitkomsten blijven een dag in het geheugen; een storing ("fout") wordt niet bewaard.
/// </summary>
public class ViesOpzoeker
{
    private const string Basis = "https://ec.europa.eu/taxation_customs/vies/rest-api/ms/";
    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ViesOpzoeker> _logger;

    public ViesOpzoeker(HttpClient http, IMemoryCache cache, ILogger<ViesOpzoeker> logger) { _http = http; _cache = cache; _logger = logger; }

    /// <summary>"0123456789" (Belgisch ondernemingsnummer, zoals RetainmentCheckService.NormalizeIdentifier) of "NL810060255B01".</summary>
    public async Task<ViesUitkomst> Zoek(string id, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(id)) return new ViesUitkomst(id ?? "", "onbekend", null, null);
        id = id.Trim().ToUpperInvariant();
        if (_cache.TryGetValue("vies:" + id, out ViesUitkomst? bewaard) && bewaard != null) return bewaard;

        string land, nummer;
        if (id.Length == 10 && id.All(char.IsDigit)) { land = "BE"; nummer = id; }
        else if (id.Length > 2 && char.IsLetter(id[0]) && char.IsLetter(id[1])) { land = id[..2] == "GR" ? "EL" : id[..2]; nummer = id[2..]; }
        else return new ViesUitkomst(id, "onbekend", null, null);

        try
        {
            using var antwoord = await _http.GetAsync(Basis + Uri.EscapeDataString(land) + "/vat/" + Uri.EscapeDataString(nummer), ct);
            var tekst = await antwoord.Content.ReadAsStringAsync(ct);
            if (!antwoord.IsSuccessStatusCode)
            {
                // Een land dat VIES niet kent (bv. buiten de EU) geeft een fout: dat is geen bewijs dat het nummer niet bestaat.
                _logger.LogInformation("VIES gaf {Status} voor {Land}", (int)antwoord.StatusCode, land);
                return new ViesUitkomst(id, "fout", null, null);
            }
            using var doc = JsonDocument.Parse(tekst);
            var r = doc.RootElement;
            var geldig = r.TryGetProperty("isValid", out var v) && v.ValueKind == JsonValueKind.True;
            var fout = r.TryGetProperty("userError", out var u) && u.ValueKind == JsonValueKind.String ? u.GetString() : null;
            ViesUitkomst uitkomst;
            if (geldig) uitkomst = new ViesUitkomst(id, "ok", Tekst(r, "name"), Tekst(r, "address"));
            else if (fout == null || fout == "VALID" || fout == "INVALID" || fout == "INVALID_INPUT") uitkomst = new ViesUitkomst(id, "onbekend", null, null);
            else return new ViesUitkomst(id, "fout", null, null);   // MS_UNAVAILABLE, TIMEOUT, … : niets bewaren
            _cache.Set("vies:" + id, uitkomst, TimeSpan.FromDays(1));
            return uitkomst;
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            _logger.LogInformation(ex, "VIES niet bereikbaar voor {Land}", land);
            return new ViesUitkomst(id, "fout", null, null);
        }
    }

    /// <summary>Zoekt een lijst op, één voor één (VIES weigert te veel gelijktijdige vragen).</summary>
    public async Task<List<ViesUitkomst>> ZoekAlle(IEnumerable<string> ids, CancellationToken ct = default, TimeSpan? maxDuur = null)
    {
        var lijst = ids.Where(i => !string.IsNullOrWhiteSpace(i)).Select(i => i.Trim().ToUpperInvariant()).Distinct().ToList();
        var uit = new ViesUitkomst[lijst.Count];
        var klok = System.Diagnostics.Stopwatch.StartNew();
        var max = maxDuur ?? TimeSpan.FromSeconds(7);
        // Na elkaar: België antwoordt al snel "MS_MAX_CONCURRENT_REQ" bij gelijktijdige vragen. Zo'n storing krijgt één nieuwe poging.
        // Na de maximale duur geven we de rest op ("fout"): VIES mag de controle nooit ophouden.
        for (var i = 0; i < lijst.Count; i++)
        {
            if (klok.Elapsed > max && !_cache.TryGetValue("vies:" + lijst[i], out ViesUitkomst? _)) { uit[i] = new ViesUitkomst(lijst[i], "fout", null, null); continue; }
            uit[i] = await Zoek(lijst[i], ct);
            if (uit[i].Status == "fout" && klok.Elapsed + TimeSpan.FromSeconds(2) < max) { await Task.Delay(1200, ct); uit[i] = await Zoek(lijst[i], ct); }
        }
        return uit.ToList();
    }

    /// <summary>VIES geeft "---" als een land de naam of het adres niet vrijgeeft.</summary>
    private static string? Tekst(JsonElement r, string veld)
    {
        if (!r.TryGetProperty(veld, out var v) || v.ValueKind != JsonValueKind.String) return null;
        var s = v.GetString()?.Replace("\n", ", ").Trim();
        return string.IsNullOrWhiteSpace(s) || s == "---" ? null : s;
    }
}
