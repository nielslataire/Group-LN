using System.Net;
using System.Net.Mail;

namespace WWWCOPRO.Services;

/// <summary>
/// Centrale mailverzending voor alle formulieren: dezelfde Office365-relay als de oude site (SmtpUser/SmtpPassword uit
/// configuratie of omgevingsvariabelen), met één automatische herpoging bij een tijdelijke verbindings-/TLS-fout.
/// </summary>
public class SmtpMailService
{
    private readonly IConfiguration _config;

    public SmtpMailService(IConfiguration config) => _config = config;

    public void SendWithRetry(MailMessage msg, int maxAttempts = 2)
    {
        Exception? last = null;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using var smtp = new SmtpClient("smtp.office365.com", 587)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(_config["SmtpUser"], _config["SmtpPassword"])
                };
                smtp.Send(msg);
                return;
            }
            catch (Exception ex)
            {
                last = ex;
                if (attempt < maxAttempts) Thread.Sleep(800);
            }
        }
        throw last!;
    }
}
