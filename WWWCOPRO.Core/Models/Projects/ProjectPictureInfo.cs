using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace WWWCOPRO;

/// <summary>
/// Afmetingen + "heeft varianten"-vlag van de foto's van een project (tabel ProjectPictures, door CPMCore beheerd),
/// voor de responsieve beelden op de publieke projectpagina (srcset + width/height).
/// </summary>
public class ProjectPictureInfo
{
    public string Name { get; set; } = "";
    public string? Caption { get; set; }
    /// <summary>Alt-tekst per foto (ProjectPictures.AltText, CPMCore); leeg = geen eigen alt-tekst.</summary>
    public string? AltText { get; set; }
    /// <summary>Mag de foto publiek getoond worden (ProjectPictures.IsPublic)?</summary>
    public bool IsPublic { get; set; }
    /// <summary>Zit de foto in de sectie "Galerij" (en is die sectie publiek)?</summary>
    public bool InGallery { get; set; }
    public int SortOrder { get; set; }
    public int Type { get; set; }
    public DateTime Uploaded { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public bool HasVariants { get; set; }
}

/// <summary>
/// Eén query per project, 5 minuten gecachet. Ontbreekt de kolom HasVariants (migratie 087 nog niet gedraaid), dan lezen
/// we enkel de afmetingen en gebruikt de pagina de oude "pictures"-map; bij een databasefout valt alles terug op de
/// oude weergave.
/// </summary>
public class ProjectPictureInfoReader
{
    private const int CacheMinutes = 5;
    private readonly string _connectionString;
    private readonly IMemoryCache _cache;

    public ProjectPictureInfoReader(IConfiguration configuration, IMemoryCache cache)
    {
        _connectionString = configuration.GetConnectionString("testdbSql")
            ?? throw new InvalidOperationException("ConnectionStrings:testdbSql ontbreekt.");
        _cache = cache;
    }

    public Dictionary<string, ProjectPictureInfo> Load(int projectId)
    {
        var key = "pdv4-pics-" + projectId;
        if (_cache.TryGetValue(key, out Dictionary<string, ProjectPictureInfo>? cached) && cached != null) return cached;

        Dictionary<string, ProjectPictureInfo> result;
        try { result = Query(projectId, true, true); }
        catch
        {
            try { result = Query(projectId, true, false); }
            catch
            {
                try { result = Query(projectId, false, false); }
                catch { result = new Dictionary<string, ProjectPictureInfo>(StringComparer.OrdinalIgnoreCase); }
            }
        }
        _cache.Set(key, result, TimeSpan.FromMinutes(CacheMinutes));
        return result;
    }

    private Dictionary<string, ProjectPictureInfo> Query(int projectId, bool withVariants, bool withAlt)
    {
        var d = new Dictionary<string, ProjectPictureInfo>(StringComparer.OrdinalIgnoreCase);
        // Publiek-vlag en sectie komen uit ProjectPictures / ProjectMediaSection (CPMCore: Foto's & video's). "Galerij" is de
        // sectie waarvan de foto's links op de pagina komen; de foto's in een niet-publieke sectie worden nooit getoond.
        var sql = "SELECT p.Name, p.Caption, p.WidthPx, p.HeightPx, p.IsPublic, p.SortOrder, p.Type, p.Datetimeuploaded, " +
            "CASE WHEN s.Name IN ('Galerij', 'Gallerij') AND s.IsPublic = 1 THEN 1 ELSE 0 END AS InGallery" +
            (withVariants ? ", p.HasVariants" : "") + (withAlt ? ", p.AltText" : "") +
            " FROM dbo.ProjectPictures p LEFT JOIN dbo.ProjectMediaSection s ON s.Id = p.SectionId" +
            " WHERE p.ProjectId = @id AND p.MediaType = 0";
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", projectId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            if (reader.IsDBNull(0)) continue;
            d[reader.GetString(0)] = new ProjectPictureInfo
            {
                Name = reader.GetString(0),
                Caption = reader.IsDBNull(1) ? null : reader.GetString(1),
                Width = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                Height = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                IsPublic = !reader.IsDBNull(4) && reader.GetBoolean(4),
                SortOrder = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                Type = reader.IsDBNull(6) ? 0 : reader.GetInt32(6),
                Uploaded = reader.IsDBNull(7) ? DateTime.MinValue : reader.GetDateTime(7),
                InGallery = reader.GetInt32(8) == 1,
                HasVariants = withVariants && !reader.IsDBNull(9) && reader.GetBoolean(9),
                AltText = withAlt && !reader.IsDBNull(10) ? reader.GetString(10).Trim() : null
            };
        }
        return d;
    }
}
