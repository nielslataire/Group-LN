namespace FacadeCore;

/// <summary>
/// Mails over de werf aan mensen buiten de opvolging zelf (aannemers, aanwezigen, leveranciers, externe contacten)
/// vertrekken uit de mailbox van de werfleider van het project. Lukt dat niet, dan gaan ze alsnog via het algemene adres.
/// </summary>
public interface IWerfMail
{
    /// <summary>E-mailadres van de actieve werfleider van het project, of null.</summary>
    Task<string?> WerfleiderEmailAsync(int projectId, CancellationToken ct = default);

    /// <summary>
    /// Probeert enkel vanuit de mailbox van de werfleider te versturen. False (geen werfleider, of geweigerd) betekent dat er niets
    /// vertrokken is: de aanroeper verstuurt dan zelf via het algemene adres.
    /// </summary>
    Task<bool> TryVanWerfleiderAsync(int projectId, string to, string subject, string html,
        IEnumerable<EmailAttachment>? attachments = null, CancellationToken ct = default);

    /// <summary>Verstuurt vanuit de werfleider, anders via het algemene adres met antwoorden naar de werfleider.</summary>
    Task VerstuurAsync(int projectId, string to, string subject, string html,
        IEnumerable<EmailAttachment>? attachments = null, CancellationToken ct = default);
}
