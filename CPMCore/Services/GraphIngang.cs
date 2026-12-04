using System.Collections.Concurrent;
using System.Globalization;
using Azure.Identity;
using FacadeCore;
using Microsoft.Graph;

namespace CPMCore.Services;

/// <summary>Een afspraak uit de Outlook-agenda (lokale tijd).</summary>
public sealed class AgendaAfspraak
{
    /// <summary>Graph-id van de afspraak (van dit voorkomen, bij een reeks).</summary>
    public string Id { get; set; } = "";
    /// <summary>Alleen de organisator kan de tijd van een vergadering wijzigen; een afspraak zonder deelnemers is altijd van jou.</summary>
    public bool IsOrganisator { get; set; } = true;
    public bool HeeftDeelnemers { get; set; }
    public string Titel { get; set; } = "";
    public DateTime Start { get; set; }
    public DateTime Einde { get; set; }
    public bool HeleDag { get; set; }
    public string? Plaats { get; set; }
    public bool Online { get; set; }
    public string? Link { get; set; }
    /// <summary>free, tentative, busy, oof of workingElsewhere.</summary>
    public string ToonAls { get; set; } = "busy";
    /// <summary>Gemarkeerd als privé in Outlook.</summary>
    public bool Prive { get; set; }
    /// <summary>De gebruiker heeft de uitnodiging afgewezen. Een geannuleerde afspraak komt er niet eens in.</summary>
    public bool Afgewezen { get; set; }
    /// <summary>E-mailadressen van de deelnemers en de organisator (voor het voorstel van een project). Niet bewaard.</summary>
    public List<string> Deelnemers { get; set; } = new();
    /// <summary>Ingevuld door OutlookAfspraakService: het Graph-id van de afspraak waar dit item bij hoort, voor een afspraak en haar blok Reistijd (hetzelfde id, het id van de afspraak). Null zonder koppeling.</summary>
    public string? KoppelId { get; set; }
    /// <summary>Ingevuld door OutlookAfspraakService: dit item is het blok Reistijd van een afspraak.</summary>
    public bool IsReistijd { get; set; }
    // Hierna: ingevuld door OutlookAfspraakService, nooit door Graph. Het gekoppelde project en het voorstel van CPM.
    public int? ProjectId { get; set; }
    public string? ProjectNaam { get; set; }
    public int? VoorstelProjectId { get; set; }
    public string? VoorstelProjectNaam { get; set; }
}

public sealed class AgendaResultaat
{
    public bool Gekoppeld { get; set; }
    public string? Fout { get; set; }
    public List<AgendaAfspraak> Afspraken { get; set; } = new();
}

/// <summary>Wat er nodig is om een afspraak in Outlook aan te maken. <see cref="Bezet"/> zet de afspraak expliciet op "bezet" (bv. een blok reistijd). <see cref="Online"/> voegt een Teams-vergadering toe; <see cref="HerinneringMinuten"/> null = geen herinnering.</summary>
public sealed record NieuweAfspraak(string Titel, DateTime Start, DateTime Einde, string? Plaats, bool Online, IReadOnlyList<string> Uitnodigen, int? HerinneringMinuten, string? Notitie, bool Bezet = false);

/// <summary>Uitkomst van <see cref="IGraphIngang.ControleerToegangAsync"/>.</summary>
public enum GraphToegang { Ok, GeenToegang, GeenMailbox, Fout }

/// <summary>
/// De ene ingang van CPM naar Microsoft Graph voor mail en agenda. De agenda-service van Mijn taken, het versturen van offertemail en de latere mailsync
/// delen deze afhankelijkheid; tests gebruiken een fake. Een gebruiker wordt aangeduid met <see cref="GebruikerSleutel"/>.
/// </summary>
public interface IGraphIngang
{
    bool IsConfigured { get; }

    /// <param name="gebruiker">Entra-object-id of e-mailadres (UPN) van de mailbox.</param>
    Task<AgendaResultaat> GetAgendaAsync(string? gebruiker, DateTime van, DateTime tot, CancellationToken ct = default);

    /// <summary>Controleert of de app bij de mailbox van deze gebruiker mag (bv. 403 als de gebruiker buiten de toegestane Exchange-groep valt). Gooit nooit; leest geen inhoud.</summary>
    Task<GraphToegang> ControleerToegangAsync(string? gebruiker, CancellationToken ct = default);

    /// <summary>Haalt de nieuwe en verwijderde mails op uit Postvak IN (met submappen) en Verzonden items, met Graph-delta. Concepten, verwijderde items, ongewenste
    /// mail en archief komen er niet in. Zonder deltatoken voor een map begint ze bij <paramref name="vanafUtc"/>. Gooit nooit.</summary>
    Task<GraphMailResultaat> HaalMailAsync(string? gebruiker, string? deltaTokensJson, DateTime vanafUtc, CancellationToken ct = default);

    /// <summary>Wijzigt titel en tijd van een afspraak. Geeft een foutmelding terug, of null bij succes.</summary>
    Task<string?> BijwerkenAfspraakAsync(string? gebruiker, string eventId, string? titel, DateTime start, DateTime einde, CancellationToken ct = default);

    /// <summary>Verwijdert een afspraak uit de Outlook-agenda. Is de gebruiker de organisator van een vergadering met deelnemers, dan stuurt Outlook hen een annulering. Een afspraak die er al niet meer is, telt als gelukt. Geeft een foutmelding terug, of null bij succes.</summary>
    Task<string?> VerwijderAfspraakAsync(string? gebruiker, string eventId, CancellationToken ct = default);

    /// <summary>Maakt een afspraak in de Outlook-agenda aan. Zonder <see cref="NieuweAfspraak.Uitnodigen"/> komen er geen deelnemers op de afspraak en gaat er dus geen uitnodiging uit;
    /// met e-mailadressen stuurt Outlook de uitnodigingen. Geeft het event-id terug, of een foutmelding.</summary>
    Task<(string? EventId, string? Fout)> MaakAfspraakAsync(string? gebruiker, NieuweAfspraak afspraak, CancellationToken ct = default);

    /// <summary>True als Graph de mail aanvaardde; false (de aanroeper valt terug op SMTP) bij geen configuratie of een fout.</summary>
    Task<bool> TrySendMailAsync(string fromMailbox, string to, string subject, string html, IEnumerable<EmailAttachment>? attachments, CancellationToken ct = default);

    /// <summary>Hoe Graph een gebruiker vindt: de Entra-object-id, anders het e-mailadres. Null als geen van beide bekend is.</summary>
    static string? GebruikerSleutel(string? entraObjectId, string? email) =>
        !string.IsNullOrWhiteSpace(entraObjectId) ? entraObjectId : (string.IsNullOrWhiteSpace(email) ? null : email);
}

/// <summary>
/// Leest de Office 365-agenda van een gebruiker via Microsoft Graph (<c>/users/{id}/calendarView</c>), met dezelfde Entra-app als het inloggen
/// en de mail (<c>AzureAd:TenantId/ClientId/ClientSecret</c>). Vereist de Graph-toepassingsmachtiging <c>Calendars.Read</c> (lezen) en <c>Calendars.ReadWrite</c> (afspraken wijzigen, <see cref="BijwerkenAfspraakAsync"/>) met beheerderstoestemming.
/// Wees je ervan bewust: als toepassingsmachtiging leest ze in principe ELKE mailbox van de tenant; beperk de app in Exchange Online met een
/// New-ApplicationAccessPolicy tot een groep (zelfde beleid als voor Mail.Send). Tijden komen terug in de tijdzone van de server-Windowsinstelling
/// "Romance Standard Time" (Brussel). Resultaten worden 5 minuten onthouden per mailbox en periode, zodat Vandaag en Week de agenda niet bij elke klik opnieuw ophalen.
/// </summary>
public sealed class GraphIngang : IGraphIngang
{
    private const string Tijdzone = "Romance Standard Time";
    private static readonly TimeSpan Bewaartijd = TimeSpan.FromMinutes(5);
    private readonly GraphServiceClient? _client;
    private readonly ILogger<GraphIngang> _logger;
    private readonly ConcurrentDictionary<string, (DateTime Tot, AgendaResultaat Resultaat)> _cache = new();

    public GraphIngang(IConfiguration configuration, ILogger<GraphIngang> logger)
    {
        _logger = logger;
        var tenantId = configuration["AzureAd:TenantId"];
        var clientId = configuration["AzureAd:ClientId"];
        var clientSecret = configuration["AzureAd:ClientSecret"];
        if (string.IsNullOrWhiteSpace(tenantId) || string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
        {
            _logger.LogWarning("Graph niet beschikbaar: AzureAd:TenantId/ClientId/ClientSecret ontbreken.");
            return;
        }
        _client = new GraphServiceClient(new ClientSecretCredential(tenantId, clientId, clientSecret), new[] { "https://graph.microsoft.com/.default" });
    }

    public bool IsConfigured => _client != null;

    /// <param name="gebruiker">Entra-object-id of e-mailadres (UPN) van de mailbox.</param>
    public async Task<AgendaResultaat> GetAgendaAsync(string? gebruiker, DateTime van, DateTime tot, CancellationToken ct = default)
    {
        if (_client == null) return new AgendaResultaat { Gekoppeld = false, Fout = "De Outlook-agenda is niet gekoppeld: de Entra-instellingen ontbreken." };
        if (string.IsNullOrWhiteSpace(gebruiker)) return new AgendaResultaat { Gekoppeld = false, Fout = "Er is geen e-mailadres of Entra-account bij je gebruiker bekend." };

        var sleutel = $"{gebruiker}|{van:yyyyMMddHH}|{tot:yyyyMMddHH}";
        if (_cache.TryGetValue(sleutel, out var bewaard) && bewaard.Tot > DateTime.UtcNow) return bewaard.Resultaat;

        var resultaat = new AgendaResultaat { Gekoppeld = true };
        try
        {
            var opties = new List<QueryOption>
            {
                new("startDateTime", van.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture)),
                new("endDateTime", tot.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture))
            };
            var pagina = await _client.Users[gebruiker].CalendarView.Request(opties)
                .Header("Prefer", $"outlook.timezone=\"{Tijdzone}\"")
                .Select("id,subject,start,end,isAllDay,isCancelled,location,showAs,sensitivity,responseStatus,isOnlineMeeting,webLink,isOrganizer,organizer,attendees")
                .Top(100).OrderBy("start/dateTime").GetAsync(ct);

            while (pagina != null)
            {
                foreach (var e in pagina)
                {
                    if (e.IsCancelled == true || e.Start?.DateTime == null || e.End?.DateTime == null) continue;
                    resultaat.Afspraken.Add(new AgendaAfspraak
                    {
                        Id = e.Id ?? "", IsOrganisator = e.IsOrganizer != false, HeeftDeelnemers = e.Attendees?.Any() == true,
                        Deelnemers = (e.Attendees ?? Enumerable.Empty<Attendee>()).Select(x => x.EmailAddress?.Address).Append(e.Organizer?.EmailAddress?.Address)
                            .Where(x => !string.IsNullOrWhiteSpace(x)).Cast<string>().ToList(),
                        Titel = string.IsNullOrWhiteSpace(e.Subject) ? "(zonder titel)" : e.Subject!,
                        Start = DateTime.Parse(e.Start.DateTime, CultureInfo.InvariantCulture),
                        Einde = DateTime.Parse(e.End.DateTime, CultureInfo.InvariantCulture),
                        HeleDag = e.IsAllDay == true,
                        Plaats = string.IsNullOrWhiteSpace(e.Location?.DisplayName) ? null : e.Location!.DisplayName,
                        Online = e.IsOnlineMeeting == true,
                        Link = e.WebLink,
                        ToonAls = e.ShowAs?.ToString()?.ToLowerInvariant() ?? "busy",
                        Prive = e.Sensitivity == Sensitivity.Private,
                        Afgewezen = e.ResponseStatus?.Response == ResponseType.Declined
                    });
                }
                pagina = pagina.NextPageRequest != null ? await pagina.NextPageRequest.GetAsync(ct) : null;
            }
        }
        catch (ServiceException ex)
        {
            _logger.LogWarning(ex, "Outlook-agenda ophalen via Graph mislukt voor {Gebruiker} (status {Status}).", gebruiker, (int)ex.StatusCode);
            resultaat.Fout = ex.StatusCode switch
            {
                System.Net.HttpStatusCode.Forbidden or System.Net.HttpStatusCode.Unauthorized =>
                    "De app mag je agenda niet lezen. Een beheerder moet de Graph-machtiging Calendars.Read (toepassing) toekennen en goedkeuren.",
                System.Net.HttpStatusCode.NotFound => "Voor je account is geen Outlook-mailbox gevonden.",
                _ => "De Outlook-agenda kon niet geladen worden. Probeer het later opnieuw."
            };
            resultaat.Afspraken.Clear();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Outlook-agenda ophalen mislukt voor {Gebruiker}.", gebruiker);
            resultaat.Fout = "De Outlook-agenda kon niet geladen worden. Probeer het later opnieuw.";
            resultaat.Afspraken.Clear();
        }

        // Fouten maar kort onthouden, zodat een herstelde machtiging snel opgemerkt wordt.
        _cache[sleutel] = (DateTime.UtcNow + (resultaat.Fout == null ? Bewaartijd : TimeSpan.FromMinutes(1)), resultaat);
        return resultaat;
    }

    private const string MailVelden = "id,internetMessageId,conversationId,subject,from,toRecipients,ccRecipients,receivedDateTime,bodyPreview,webLink,inferenceClassification,isDraft";

    public async Task<GraphMailResultaat> HaalMailAsync(string? gebruiker, string? deltaTokensJson, DateTime vanafUtc, CancellationToken ct = default)
    {
        var resultaat = new GraphMailResultaat();
        if (_client == null || string.IsNullOrWhiteSpace(gebruiker))
        {
            resultaat.Toegang = GraphToegang.Fout;
            resultaat.Fout = _client == null ? "De Entra-instellingen ontbreken." : "Geen Entra-account of e-mailadres bekend.";
            return resultaat;
        }

        var oud = new Dictionary<string, string>();
        try { if (!string.IsNullOrWhiteSpace(deltaTokensJson)) oud = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(deltaTokensJson) ?? new(); }
        catch (System.Text.Json.JsonException) { oud = new(); }   // een beschadigd token = opnieuw beginnen; dedup op internet-message-id vangt dubbels op

        var nieuw = new Dictionary<string, string>();
        try
        {
            var mappen = new List<(string Map, string Richting)> { ("inbox", "in"), ("sentitems", "uit") };
            await VoegSubmappenToeAsync(gebruiker, "inbox", mappen, 0, ct);

            foreach (var (map, richting) in mappen)
            {
                oud.TryGetValue(map, out var token);
                try
                {
                    await LeesMapAsync(gebruiker, map, richting, token, vanafUtc, resultaat, nieuw, ct);
                }
                catch (ServiceException ex) when (token != null && (ex.StatusCode == System.Net.HttpStatusCode.Gone || ex.StatusCode == System.Net.HttpStatusCode.BadRequest))
                {
                    // Verlopen of ongeldig deltatoken: deze map opnieuw vanaf het koppelmoment lezen.
                    _logger.LogInformation("Deltatoken van map {Map} voor {Gebruiker} is ongeldig; opnieuw beginnen.", map, gebruiker);
                    await LeesMapAsync(gebruiker, map, richting, null, vanafUtc, resultaat, nieuw, ct);
                }
            }
            resultaat.NieuweTokensJson = System.Text.Json.JsonSerializer.Serialize(nieuw);
        }
        catch (ServiceException ex)
        {
            _logger.LogWarning(ex, "Mail ophalen via Graph mislukt voor {Gebruiker} (status {Status}).", gebruiker, (int)ex.StatusCode);
            resultaat.Toegang = ex.StatusCode switch
            {
                System.Net.HttpStatusCode.Forbidden or System.Net.HttpStatusCode.Unauthorized => GraphToegang.GeenToegang,
                System.Net.HttpStatusCode.NotFound => GraphToegang.GeenMailbox,
                _ => GraphToegang.Fout
            };
            resultaat.Fout = $"Graph gaf status {(int)ex.StatusCode}.";
            resultaat.Nieuw.Clear(); resultaat.VerwijderdeIds.Clear(); resultaat.NieuweTokensJson = null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Mail ophalen via Graph mislukt voor {Gebruiker}.", gebruiker);
            resultaat.Toegang = GraphToegang.Fout;
            resultaat.Fout = ex.GetType().Name;
            resultaat.Nieuw.Clear(); resultaat.VerwijderdeIds.Clear(); resultaat.NieuweTokensJson = null;
        }
        return resultaat;
    }

    private async Task VoegSubmappenToeAsync(string gebruiker, string map, List<(string Map, string Richting)> mappen, int diepte, CancellationToken ct)
    {
        if (diepte >= 5) return;
        var pagina = await _client!.Users[gebruiker].MailFolders[map].ChildFolders.Request().Top(100).GetAsync(ct);
        while (pagina != null)
        {
            foreach (var kind in pagina)
            {
                if (string.IsNullOrEmpty(kind.Id)) continue;
                mappen.Add((kind.Id, "in"));
                if ((kind.ChildFolderCount ?? 0) > 0) await VoegSubmappenToeAsync(gebruiker, kind.Id, mappen, diepte + 1, ct);
            }
            pagina = pagina.NextPageRequest != null ? await pagina.NextPageRequest.GetAsync(ct) : null;
        }
    }

    private async Task LeesMapAsync(string gebruiker, string map, string richting, string? token, DateTime vanafUtc, GraphMailResultaat resultaat, Dictionary<string, string> nieuweTokens, CancellationToken ct)
    {
        IMessageDeltaCollectionPage pagina;
        if (token == null)
        {
            pagina = await _client!.Users[gebruiker].MailFolders[map].Messages.Delta().Request()
                .Header("Prefer", "odata.maxpagesize=50, IdType=\"ImmutableId\"")   // vaste id's: een verplaatste mail krijgt geen nieuw id
                .Filter($"receivedDateTime ge {vanafUtc.ToUniversalTime():yyyy-MM-dd'T'HH:mm:ss'Z'}")
                .Select(MailVelden).GetAsync(ct);
        }
        else
        {
            pagina = await new MessageDeltaRequestBuilder(token, _client!).Request().Header("Prefer", "odata.maxpagesize=50, IdType=\"ImmutableId\"").GetAsync(ct);
        }

        while (true)
        {
            foreach (var m in pagina)
            {
                if (string.IsNullOrEmpty(m.Id)) continue;
                if (m.AdditionalData != null && m.AdditionalData.ContainsKey("@removed")) { resultaat.VerwijderdeIds.Add(m.Id); continue; }
                resultaat.Nieuw.Add(new GraphMail
                {
                    Id = m.Id, InternetMessageId = m.InternetMessageId, ConversationId = m.ConversationId, Onderwerp = m.Subject,
                    VanAdres = m.From?.EmailAddress?.Address, VanNaam = m.From?.EmailAddress?.Name,
                    Ontvangers = (m.ToRecipients ?? Enumerable.Empty<Recipient>()).Concat(m.CcRecipients ?? Enumerable.Empty<Recipient>())
                        .Select(r => r.EmailAddress?.Address).Where(a => !string.IsNullOrWhiteSpace(a)).Cast<string>().ToList(),
                    OntvangenOpUtc = m.ReceivedDateTime?.UtcDateTime ?? DateTime.UtcNow, Voorvertoning = m.BodyPreview, WebLink = m.WebLink,
                    Richting = richting, IsOverige = m.InferenceClassification == InferenceClassificationType.Other, IsConcept = m.IsDraft == true
                });
            }
            if (pagina.NextPageRequest == null) break;
            pagina = await pagina.NextPageRequest.GetAsync(ct);
        }
        if (pagina.AdditionalData != null && pagina.AdditionalData.TryGetValue("@odata.deltaLink", out var link) && link != null)
            nieuweTokens[map] = link.ToString()!;
    }

    public async Task<GraphToegang> ControleerToegangAsync(string? gebruiker, CancellationToken ct = default)
    {
        if (_client == null || string.IsNullOrWhiteSpace(gebruiker)) return GraphToegang.Fout;
        try
        {
            await _client.Users[gebruiker].Calendar.Request().Select("id").GetAsync(ct);
            return GraphToegang.Ok;
        }
        catch (ServiceException ex)
        {
            _logger.LogWarning(ex, "Toegang tot de mailbox van {Gebruiker} controleren mislukt (status {Status}).", gebruiker, (int)ex.StatusCode);
            return ex.StatusCode switch
            {
                System.Net.HttpStatusCode.Forbidden or System.Net.HttpStatusCode.Unauthorized => GraphToegang.GeenToegang,
                System.Net.HttpStatusCode.NotFound => GraphToegang.GeenMailbox,
                _ => GraphToegang.Fout
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Toegang tot de mailbox van {Gebruiker} controleren mislukt.", gebruiker);
            return GraphToegang.Fout;
        }
    }

    /// <summary>Wijzigt titel en tijd van een afspraak in de Outlook-agenda (PATCH op <c>/users/{id}/events/{eventId}</c>). Vereist
    /// <c>Calendars.ReadWrite</c> (toepassing). Bij een vergadering met deelnemers stuurt Outlook zelf een update uit. Geeft een foutmelding terug, of null bij succes.</summary>
    public async Task<string?> BijwerkenAfspraakAsync(string? gebruiker, string eventId, string? titel, DateTime start, DateTime einde, CancellationToken ct = default)
    {
        if (_client == null || string.IsNullOrWhiteSpace(gebruiker)) return "De Outlook-agenda is niet gekoppeld.";
        if (string.IsNullOrWhiteSpace(eventId)) return "Afspraak niet gevonden.";
        if (einde <= start) return "Het einde moet na het begin liggen.";
        try
        {
            var wijziging = new Event
            {
                Start = new DateTimeTimeZone { DateTime = start.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture), TimeZone = Tijdzone },
                End = new DateTimeTimeZone { DateTime = einde.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture), TimeZone = Tijdzone }
            };
            if (!string.IsNullOrWhiteSpace(titel)) wijziging.Subject = titel.Trim();
            await _client.Users[gebruiker].Events[eventId].Request().UpdateAsync(wijziging, ct);
            foreach (var k in _cache.Keys.Where(k => k.StartsWith(gebruiker + "|", StringComparison.Ordinal)).ToList()) _cache.TryRemove(k, out _);
            return null;
        }
        catch (ServiceException ex)
        {
            _logger.LogWarning(ex, "Outlook-afspraak wijzigen mislukt voor {Gebruiker} (status {Status}).", gebruiker, (int)ex.StatusCode);
            return ex.StatusCode switch
            {
                System.Net.HttpStatusCode.Forbidden or System.Net.HttpStatusCode.Unauthorized =>
                    "Je mag deze afspraak niet wijzigen. Enkel de organisator past een vergadering aan, en de app heeft de Graph-machtiging Calendars.ReadWrite nodig.",
                System.Net.HttpStatusCode.NotFound => "Deze afspraak bestaat niet meer in Outlook. Laad de pagina opnieuw.",
                _ => "De afspraak kon niet gewijzigd worden. Probeer het later opnieuw."
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Outlook-afspraak wijzigen mislukt voor {Gebruiker}.", gebruiker);
            return "De afspraak kon niet gewijzigd worden. Probeer het later opnieuw.";
        }
    }

    /// <summary>Verwijdert een afspraak (DELETE <c>/users/{id}/events/{id}</c>). Vereist <c>Calendars.ReadWrite</c>. Bestaat ze niet meer (404), dan is het doel bereikt.</summary>
    public async Task<string?> VerwijderAfspraakAsync(string? gebruiker, string eventId, CancellationToken ct = default)
    {
        if (_client == null || string.IsNullOrWhiteSpace(gebruiker)) return "De Outlook-agenda is niet gekoppeld.";
        if (string.IsNullOrWhiteSpace(eventId)) return "Deze afspraak is onbekend.";
        try
        {
            await _client.Users[gebruiker].Events[eventId].Request().DeleteAsync(ct);
            foreach (var k in _cache.Keys.Where(k => k.StartsWith(gebruiker + "|", StringComparison.Ordinal)).ToList()) _cache.TryRemove(k, out _);
            return null;
        }
        catch (ServiceException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            foreach (var k in _cache.Keys.Where(k => k.StartsWith(gebruiker + "|", StringComparison.Ordinal)).ToList()) _cache.TryRemove(k, out _);
            return null;
        }
        catch (ServiceException ex)
        {
            _logger.LogWarning(ex, "Outlook-afspraak verwijderen mislukt voor {Gebruiker} (status {Status}).", gebruiker, (int)ex.StatusCode);
            return ex.StatusCode is System.Net.HttpStatusCode.Forbidden or System.Net.HttpStatusCode.Unauthorized
                ? "Je mag deze afspraak niet verwijderen. De app heeft de Graph-machtiging Calendars.ReadWrite nodig."
                : "De afspraak kon niet verwijderd worden. Probeer het later opnieuw.";
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Outlook-afspraak verwijderen mislukt voor {Gebruiker}.", gebruiker);
            return "De afspraak kon niet verwijderd worden. Probeer het later opnieuw.";
        }
    }

    /// <summary>Maakt een afspraak aan (POST <c>/users/{id}/events</c>). Vereist <c>Calendars.ReadWrite</c> (toepassing). Deelnemers worden alleen meegegeven als de aanroeper ze doorgeeft: Outlook stuurt dan de uitnodigingen.</summary>
    public async Task<(string? EventId, string? Fout)> MaakAfspraakAsync(string? gebruiker, NieuweAfspraak afspraak, CancellationToken ct = default)
    {
        if (_client == null || string.IsNullOrWhiteSpace(gebruiker)) return (null, "De Outlook-agenda is niet gekoppeld.");
        if (string.IsNullOrWhiteSpace(afspraak.Titel)) return (null, "Geef de afspraak een titel.");
        if (afspraak.Einde <= afspraak.Start) return (null, "Het einde moet na het begin liggen.");
        try
        {
            var nieuw = new Event
            {
                Subject = afspraak.Titel.Trim(),
                Start = new DateTimeTimeZone { DateTime = afspraak.Start.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture), TimeZone = Tijdzone },
                End = new DateTimeTimeZone { DateTime = afspraak.Einde.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture), TimeZone = Tijdzone },
                IsReminderOn = afspraak.HerinneringMinuten.HasValue,
                ShowAs = afspraak.Bezet ? FreeBusyStatus.Busy : null
            };
            if (afspraak.HerinneringMinuten.HasValue) nieuw.ReminderMinutesBeforeStart = afspraak.HerinneringMinuten.Value;
            if (!string.IsNullOrWhiteSpace(afspraak.Plaats)) nieuw.Location = new Location { DisplayName = afspraak.Plaats.Trim() };
            if (afspraak.Online) { nieuw.IsOnlineMeeting = true; nieuw.OnlineMeetingProvider = OnlineMeetingProviderType.TeamsForBusiness; }
            if (!string.IsNullOrWhiteSpace(afspraak.Notitie)) nieuw.Body = new ItemBody { ContentType = BodyType.Text, Content = afspraak.Notitie.Trim() };
            if (afspraak.Uitnodigen.Count > 0)
                nieuw.Attendees = afspraak.Uitnodigen.Select(a => new Attendee { Type = AttendeeType.Required, EmailAddress = new EmailAddress { Address = a } }).ToList();
            var gemaakt = await _client.Users[gebruiker].Events.Request().AddAsync(nieuw, ct);
            foreach (var k in _cache.Keys.Where(k => k.StartsWith(gebruiker + "|", StringComparison.Ordinal)).ToList()) _cache.TryRemove(k, out _);
            return (gemaakt.Id, null);
        }
        catch (ServiceException ex)
        {
            _logger.LogWarning(ex, "Outlook-afspraak aanmaken mislukt voor {Gebruiker} (status {Status}).", gebruiker, (int)ex.StatusCode);
            return (null, ex.StatusCode switch
            {
                System.Net.HttpStatusCode.Forbidden or System.Net.HttpStatusCode.Unauthorized =>
                    "De app mag geen afspraken in je agenda maken. Een beheerder moet de Graph-machtiging Calendars.ReadWrite (toepassing) toekennen en goedkeuren.",
                System.Net.HttpStatusCode.NotFound => "Voor je account is geen Outlook-mailbox gevonden.",
                _ => "De afspraak kon niet aangemaakt worden. Probeer het later opnieuw."
            });
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Outlook-afspraak aanmaken mislukt voor {Gebruiker}.", gebruiker);
            return (null, "De afspraak kon niet aangemaakt worden. Probeer het later opnieuw.");
        }
    }

    /// <summary>Verstuurt mail echt NAMENS een mailbox (<c>/users/{afzender}/sendMail</c>), zodat ze in "Verzonden items" van die gebruiker belandt. Vereist <c>Mail.Send</c> (toepassing)
    /// met hetzelfde Exchange-toegangsbeleid als de agenda. Eerste gebruik: de offertemail (ProjectenController.ChangeOrderQuoteSendV2).</summary>
    public async Task<bool> TrySendMailAsync(string fromMailbox, string to, string subject, string html, IEnumerable<EmailAttachment>? attachments, CancellationToken ct = default)
    {
        if (_client == null || string.IsNullOrWhiteSpace(fromMailbox)) return false;
        try
        {
            var message = new Message
            {
                Subject = subject,
                Body = new ItemBody { ContentType = BodyType.Html, Content = html },
                ToRecipients = new List<Recipient> { new() { EmailAddress = new EmailAddress { Address = to } } },
                Attachments = new MessageAttachmentsCollectionPage(),
            };
            var bijlagen = (attachments ?? Array.Empty<EmailAttachment>()).ToList();
            if (bijlagen.Sum(a => (long)a.Content.Length) > MaxDirecteBijlagen)
            {
                await VerstuurViaConceptAsync(fromMailbox, message, bijlagen, ct);
                return true;
            }
            foreach (var a in bijlagen)
                message.Attachments.Add(new FileAttachment { Name = a.FileName, ContentType = a.ContentType, ContentBytes = a.Content });
            await _client.Users[fromMailbox].SendMail(message, true).Request().PostAsync(ct);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Mail versturen via Graph namens {Mailbox} mislukt; terugval op SMTP.", fromMailbox);
            return false;
        }
    }

    /// <summary>Boven deze grootte weigert Graph een rechtstreekse <c>sendMail</c> (verzoek van hoogstens 4 MB, bijlagen groeien door base64).</summary>
    private const long MaxDirecteBijlagen = 2_800_000;
    /// <summary>Vanaf deze grootte moet een bijlage in stukken opgeladen worden.</summary>
    private const int MaxLosseBijlage = 2_800_000;

    /// <summary>Grote bijlagen: concept in de mailbox maken, bijlagen toevoegen, concept versturen. Vereist naast <c>Mail.Send</c> ook <c>Mail.ReadWrite</c> (toepassing).</summary>
    private async Task VerstuurViaConceptAsync(string fromMailbox, Message message, IReadOnlyList<EmailAttachment> bijlagen, CancellationToken ct)
    {
        message.Attachments = null;
        var concept = await _client!.Users[fromMailbox].Messages.Request().AddAsync(message, ct);
        try
        {
            var doel = _client.Users[fromMailbox].Messages[concept.Id];
            foreach (var a in bijlagen)
            {
                if (a.Content.Length <= MaxLosseBijlage)
                {
                    await doel.Attachments.Request().AddAsync(new FileAttachment { Name = a.FileName, ContentType = a.ContentType, ContentBytes = a.Content }, ct);
                    continue;
                }
                var sessie = await doel.Attachments
                    .CreateUploadSession(new AttachmentItem { AttachmentType = AttachmentType.File, Name = a.FileName, ContentType = a.ContentType, Size = a.Content.Length })
                    .Request().PostAsync(ct);
                using var inhoud = new MemoryStream(a.Content, writable: false);
                var upload = await new LargeFileUploadTask<FileAttachment>(sessie, inhoud, 320 * 1024 * 8).UploadAsync();
                if (!upload.UploadSucceeded)
                    throw new InvalidOperationException($"Bijlage \"{a.FileName}\" kon niet opgeladen worden.");
            }
            await doel.Send().Request().PostAsync(ct);
        }
        catch
        {
            try { await _client.Users[fromMailbox].Messages[concept.Id].Request().DeleteAsync(CancellationToken.None); }
            catch (Exception ex) { _logger.LogWarning(ex, "Concept in {Mailbox} kon niet opgeruimd worden.", fromMailbox); }
            throw;
        }
    }
}
