using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WWWCOPRO.Services;

public class ReCaptchaValidationResult
{
    [JsonPropertyName("success")] public bool Success { get; set; }
    [JsonPropertyName("hostname")] public string? HostName { get; set; }
    [JsonPropertyName("challenge_ts")] public string? TimeStamp { get; set; }
    [JsonPropertyName("score")] public double Score { get; set; }
    [JsonPropertyName("action")] public string? Action { get; set; }
    [JsonPropertyName("error-codes")] public List<string> ErrorCodes { get; set; } = new();
}

/// <summary>Controle van een reCAPTCHA v3-token bij Google (zelfde regels als de oude site: actie en minimumscore).</summary>
public class ReCaptchaValidator
{
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _http;

    public ReCaptchaValidator(IConfiguration config, IHttpClientFactory http)
    {
        _config = config;
        _http = http;
    }

    public async Task<ReCaptchaValidationResult> ValidateV3Async(string? captchaResponse, string expectedAction, double minimumScore)
    {
        var fail = new ReCaptchaValidationResult();
        if (string.IsNullOrWhiteSpace(captchaResponse)) { fail.ErrorCodes.Add("missing-input-response"); return fail; }
        var secret = _config["ReCaptchaV3SecretKey"];
        if (string.IsNullOrWhiteSpace(secret)) { fail.ErrorCodes.Add("missing-secret-key"); return fail; }

        try
        {
            var client = _http.CreateClient();
            using var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("secret", secret),
                new KeyValuePair<string, string>("response", captchaResponse)
            });
            using var response = await client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ReCaptchaValidationResult>(json);
            if (result == null) { fail.ErrorCodes.Add("invalid-response"); return fail; }
            result.ErrorCodes ??= new List<string>();
            if (!result.Success) return result;
            if (!string.IsNullOrWhiteSpace(expectedAction) && !string.Equals(result.Action, expectedAction, StringComparison.OrdinalIgnoreCase))
            {
                result.Success = false; result.ErrorCodes.Add("invalid-action"); return result;
            }
            if (result.Score < minimumScore)
            {
                result.Success = false;
                result.ErrorCodes.Add(string.Format(CultureInfo.InvariantCulture, "score-below-threshold ({0:0.00})", result.Score));
                return result;
            }
            return result;
        }
        catch (Exception ex)
        {
            fail.ErrorCodes.Add(string.Format(CultureInfo.InvariantCulture, "recaptcha-request-failed ({0})", ex.Message));
            return fail;
        }
    }
}
