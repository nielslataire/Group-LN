using System.Text.Json;

namespace WWWCOPRO.Services;

/// <summary>
/// Haalt een bestand (plan, document, brochure) op uit de opslag: eerst een getekende URL via de Storage-API (met de lees-
/// sleutel), bij een fout de "legacy" URL onder ImageWebURL — zoals de oude ProjectsController.DownloadAssetBytes.
/// </summary>
public class StorageDownloader
{
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _http;

    public StorageDownloader(IConfiguration config, IHttpClientFactory http)
    {
        _config = config;
        _http = http;
    }

    public async Task<byte[]> DownloadAsync(string folder, string fileName)
    {
        var client = _http.CreateClient();
        var assetUrl = await ResolveAssetDownloadUrl(client, folder, fileName);
        try
        {
            return await client.GetByteArrayAsync(assetUrl);
        }
        catch (HttpRequestException)
        {
            var legacy = BuildLegacyAssetUrl(folder, fileName);
            if (!string.Equals(assetUrl, legacy, StringComparison.OrdinalIgnoreCase)) return await client.GetByteArrayAsync(legacy);
            throw;
        }
    }

    private async Task<string> ResolveAssetDownloadUrl(HttpClient client, string folder, string fileName)
    {
        var storageBaseUrl = _config["StorageApiBaseUrl"];
        if (!string.IsNullOrWhiteSpace(storageBaseUrl))
        {
            var normalizedBase = NormalizeStorageApiBaseUrl(storageBaseUrl);
            var signEndpoint = normalizedBase + "/api/assets/" + folder + "/" + Uri.EscapeDataString(fileName) + "/sign";
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Post, signEndpoint) { Content = new StringContent("", System.Text.Encoding.UTF8, "application/x-www-form-urlencoded") };
                var apiKey = ResolveStorageReadApiKey();
                if (!string.IsNullOrWhiteSpace(apiKey)) req.Headers.Add("X-Api-Key", apiKey);
                using var resp = await client.SendAsync(req);
                resp.EnsureSuccessStatusCode();
                using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
                string? signedPath = null;
                if (doc.RootElement.TryGetProperty("url", out var u) && u.ValueKind == JsonValueKind.String) signedPath = u.GetString();
                if (string.IsNullOrWhiteSpace(signedPath) && doc.RootElement.TryGetProperty("downloadUrl", out var d) && d.ValueKind == JsonValueKind.String) signedPath = d.GetString();
                if (!string.IsNullOrWhiteSpace(signedPath))
                    return signedPath.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? signedPath : normalizedBase + "/" + signedPath.TrimStart('/');
            }
            catch
            {
                // terugval naar de legacy-URL
            }
        }
        return BuildLegacyAssetUrl(folder, fileName);
    }

    private static string NormalizeStorageApiBaseUrl(string raw)
    {
        var baseUrl = raw.Trim().TrimEnd('/');
        if (baseUrl.EndsWith("/uploads", StringComparison.OrdinalIgnoreCase)) baseUrl = baseUrl.Substring(0, baseUrl.Length - "/uploads".Length);
        return baseUrl;
    }

    private string? ResolveStorageReadApiKey()
    {
        var readKey = _config["StorageReadApiKey"];
        return !string.IsNullOrWhiteSpace(readKey) ? readKey : _config["StorageApiKey"];
    }

    private string BuildLegacyAssetUrl(string folder, string fileName)
    {
        var imageBase = _config["ImageWebURL"];
        if (string.IsNullOrWhiteSpace(imageBase))
        {
            imageBase = _config["StorageApiBaseUrl"];
            if (string.IsNullOrWhiteSpace(imageBase)) throw new InvalidOperationException("StorageApiBaseUrl of ImageWebURL ontbreekt in de configuratie.");
        }
        return imageBase.TrimEnd('/') + "/" + folder.Trim('/') + "/" + Uri.EscapeDataString(fileName);
    }
}
