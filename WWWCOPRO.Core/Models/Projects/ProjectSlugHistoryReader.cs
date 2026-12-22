using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace WWWCOPRO;

/// <summary>
/// Zoekt bij een oude projectslug de huidige slug op (tabel dbo.ProjectSlugHistory, migratie 148; CPMCore bewaart er de
/// vorige slug in zodra Projecten/Edit hem wijzigt). Enkel aangeroepen wanneer een slug niet (meer) bestaat, dus vlak
/// voor een 404. Ontbreekt de tabel of mislukt de query, dan is het antwoord null: de pagina geeft dan een 404.
/// Kort gecachet zodat een bot die oude of foute links afloopt de database niet belast.
/// </summary>
public class ProjectSlugHistoryReader
{
    private static readonly object Missing = new();
    private readonly string _connectionString;
    private readonly IMemoryCache _cache;

    public ProjectSlugHistoryReader(IConfiguration configuration, IMemoryCache cache)
    {
        _connectionString = configuration.GetConnectionString("testdbSql") ?? throw new InvalidOperationException("ConnectionStrings:testdbSql ontbreekt.");
        _cache = cache;
    }

    /// <summary>De huidige slug van het project dat ooit deze slug had, of null.</summary>
    public string? CurrentSlugFor(string? oldSlug)
    {
        if (string.IsNullOrWhiteSpace(oldSlug)) return null;
        var key = "ProjectSlugHistory:" + oldSlug.ToLowerInvariant();
        if (_cache.TryGetValue(key, out object? cached) && cached != null) return ReferenceEquals(cached, Missing) ? null : (string)cached;

        string? result = null;
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT TOP 1 p.Slug FROM dbo.ProjectSlugHistory h JOIN dbo.Project p ON p.ProjectId = h.ProjectId WHERE h.Slug = @slug AND p.Slug IS NOT NULL AND p.Slug <> ''", conn);
            cmd.Parameters.AddWithValue("@slug", oldSlug.ToLowerInvariant());
            var o = cmd.ExecuteScalar();
            if (o != null && o != DBNull.Value) result = (string)o;
        }
        catch
        {
            return null; // tabel ontbreekt of database niet bereikbaar: niet cachen, gewoon geen doorverwijzing
        }
        _cache.Set(key, result ?? Missing, TimeSpan.FromMinutes(10));
        return result;
    }
}
