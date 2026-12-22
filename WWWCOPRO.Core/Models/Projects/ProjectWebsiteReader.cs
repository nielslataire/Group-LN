#nullable disable
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace WWWCOPRO;

/// <summary>
/// Website-inhoud van een project (door CPMCore beheerd: ProjectWebsite* tabellen, migraties 083-...). Ontbreekt de tabel of de rij,
/// dan is het resultaat null en valt de pagina terug op de projectgegevens.
/// </summary>
public class ProjectWebsiteContent
{
    public string Location { get; set; }
    public string Title { get; set; }
    public string Subtitle { get; set; }
    public string IntroText { get; set; }
    public List<V4Fact> Kpis { get; set; } = new();
    public string AerialImageName { get; set; }
    public string HomesTitle { get; set; }
    public string HomesIntro { get; set; }
    public string BlocksJson { get; set; }
    public bool ShowBrochure { get; set; }
    public string StoryTitle { get; set; }
    public string StoryText { get; set; }
    public List<V4Figure> StoryItems { get; set; } = new();
    public string ArchEyebrow { get; set; }
    public string ArchTitle { get; set; }
    public string ArchText { get; set; }
    public List<V4Quote> Quotes { get; set; } = new();
    public List<V4Material> Details { get; set; } = new();
    public string ComfortTitle { get; set; }
    public string ComfortSubtitle { get; set; }
    public List<V4TitleText> ComfortItems { get; set; } = new();
    public string BuyTitle { get; set; }
    public string ContactTitle { get; set; }
    public string ContactText { get; set; }
    public List<V4TitleText> BuySteps { get; set; } = new();
    public List<V4TitleText> FaqItems { get; set; } = new();
    public string LocationTitle { get; set; }
    public string LocationText { get; set; }
    public string LocationMunicipality { get; set; }
    public double? LocationLat { get; set; }
    public double? LocationLng { get; set; }
    public List<V4TitleText> GuideItems { get; set; } = new();
    public List<V4Poi> Pois { get; set; } = new();
    public List<V4Travel> TravelTimes { get; set; } = new();
    public Dictionary<int, V4LotShape> Shapes { get; set; } = new();

    public bool HasAnyContent =>
        !string.IsNullOrWhiteSpace(Location) || !string.IsNullOrWhiteSpace(Title) || !string.IsNullOrWhiteSpace(Subtitle) ||
        !string.IsNullOrWhiteSpace(IntroText) || Kpis.Count > 0 || !string.IsNullOrWhiteSpace(AerialImageName) ||
        !string.IsNullOrWhiteSpace(HomesTitle) || !string.IsNullOrWhiteSpace(HomesIntro) || !string.IsNullOrWhiteSpace(BlocksJson) ||
        !string.IsNullOrWhiteSpace(StoryTitle) || !string.IsNullOrWhiteSpace(StoryText) || StoryItems.Count > 0 ||
        !string.IsNullOrWhiteSpace(ArchEyebrow) || !string.IsNullOrWhiteSpace(ArchTitle) || !string.IsNullOrWhiteSpace(ArchText) ||
        Quotes.Count > 0 || Details.Count > 0 || !string.IsNullOrWhiteSpace(ComfortTitle) || !string.IsNullOrWhiteSpace(ComfortSubtitle) ||
        ComfortItems.Count > 0 || !string.IsNullOrWhiteSpace(BuyTitle) || BuySteps.Count > 0 || FaqItems.Count > 0 ||
        !string.IsNullOrWhiteSpace(LocationTitle) || !string.IsNullOrWhiteSpace(LocationText) || LocationLat.HasValue ||
        GuideItems.Count > 0 || Pois.Count > 0 || TravelTimes.Count > 0;
}

public class V4LotShape
{
    public string Polygon { get; set; }
    public double LabelX { get; set; }
    public double LabelY { get; set; }
}

public class ProjectWebsiteReader
{
    private const int CacheMinutes = 5;
    private static readonly object Missing = new();
    private readonly string _connectionString;
    private readonly IMemoryCache _cache;

    public ProjectWebsiteReader(IConfiguration configuration, IMemoryCache cache)
    {
        _connectionString = configuration.GetConnectionString("testdbSql") ?? throw new InvalidOperationException("ConnectionStrings:testdbSql ontbreekt.");
        _cache = cache;
    }

    private static string S(SqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetString(i);
    private static string S0(SqlDataReader r, int i) => r.IsDBNull(i) ? "" : r.GetString(i);

    // level 0 = migratie 083 ... 7 = + contactblok (zelfde staffel als de oude site: valt terug als kolommen/tabellen ontbreken)
    private ProjectWebsiteContent Query(int projectId, int level)
    {
        var withMap = level >= 1;
        var sql =
            "SELECT Location, Title, Subtitle, IntroText" + (withMap ? ", AerialImageName" : "") + (level >= 2 ? ", HomesTitle, HomesIntro" : "") +
            (level >= 3 ? ", BlocksJson, ShowBrochure, StoryTitle, StoryText, ArchEyebrow, ArchTitle, ArchText" : "") +
            (level >= 4 ? ", ComfortTitle, ComfortSubtitle" : "") + (level >= 5 ? ", BuyTitle" : "") +
            (level >= 6 ? ", LocationTitle, LocationText, LocationMunicipality, LocationLat, LocationLng" : "") +
            (level >= 7 ? ", ContactTitle, ContactText" : "") + " FROM dbo.ProjectWebsite WHERE ProjectId = @id;" +
            "SELECT Title, [Text] FROM dbo.ProjectWebsiteKpi WHERE ProjectId = @id ORDER BY SortOrder, Id;" +
            (withMap ? "SELECT UnitId, Polygon, LabelX, LabelY FROM dbo.ProjectWebsiteLot WHERE ProjectId = @id;" : "") +
            (level >= 3 ? "SELECT ImageName, [Text] FROM dbo.ProjectWebsiteStoryItem WHERE ProjectId = @id ORDER BY SortOrder, Id;" +
                          "SELECT [Text], Person FROM dbo.ProjectWebsiteQuote WHERE ProjectId = @id ORDER BY SortOrder, Id;" +
                          "SELECT ImageName, Title, [Text] FROM dbo.ProjectWebsiteDetail WHERE ProjectId = @id ORDER BY SortOrder, Id;" : "") +
            (level >= 4 ? "SELECT Title, [Text] FROM dbo.ProjectWebsiteComfortItem WHERE ProjectId = @id ORDER BY SortOrder, Id;" : "") +
            (level >= 5 ? "SELECT Title, [Text] FROM dbo.ProjectWebsiteBuyStep WHERE ProjectId = @id ORDER BY SortOrder, Id;" +
                          "SELECT Question, Answer FROM dbo.ProjectWebsiteFaq WHERE ProjectId = @id ORDER BY SortOrder, Id;" : "") +
            (level >= 6 ? "SELECT Title, [Text] FROM dbo.ProjectWebsiteGuideItem WHERE ProjectId = @id ORDER BY SortOrder, Id;" +
                          "SELECT Category, Name, Lat, Lng, Distance, TimeText FROM dbo.ProjectWebsitePoi WHERE ProjectId = @id ORDER BY SortOrder, Id;" +
                          "SELECT Place, Duration FROM dbo.ProjectWebsiteTravel WHERE ProjectId = @id ORDER BY SortOrder, Id;" : "");

        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", projectId);
        using var r = cmd.ExecuteReader();
        var c = new ProjectWebsiteContent();
        if (r.Read())
        {
            c.Location = S(r, 0); c.Title = S(r, 1); c.Subtitle = S(r, 2); c.IntroText = S(r, 3);
            if (withMap) c.AerialImageName = S(r, 4);
            if (level >= 2) { c.HomesTitle = S(r, 5); c.HomesIntro = S(r, 6); }
            if (level >= 3)
            {
                c.BlocksJson = S(r, 7);
                c.ShowBrochure = !r.IsDBNull(8) && r.GetBoolean(8);
                c.StoryTitle = S(r, 9); c.StoryText = S(r, 10);
                c.ArchEyebrow = S(r, 11); c.ArchTitle = S(r, 12); c.ArchText = S(r, 13);
            }
            if (level >= 4) { c.ComfortTitle = S(r, 14); c.ComfortSubtitle = S(r, 15); }
            if (level >= 5) c.BuyTitle = S(r, 16);
            if (level >= 6)
            {
                c.LocationTitle = S(r, 17); c.LocationText = S(r, 18); c.LocationMunicipality = S(r, 19);
                if (!r.IsDBNull(20)) c.LocationLat = Convert.ToDouble(r.GetDecimal(20));
                if (!r.IsDBNull(21)) c.LocationLng = Convert.ToDouble(r.GetDecimal(21));
            }
            if (level >= 7) { c.ContactTitle = S(r, 22); c.ContactText = S(r, 23); }
        }
        if (r.NextResult()) while (r.Read()) c.Kpis.Add(new V4Fact { Label = r.GetString(0), Value = r.GetString(1) });
        if (withMap && r.NextResult())
            while (r.Read())
                c.Shapes[r.GetInt32(0)] = new V4LotShape { Polygon = r.GetString(1), LabelX = Convert.ToDouble(r.GetDecimal(2)), LabelY = Convert.ToDouble(r.GetDecimal(3)) };
        if (level >= 3)
        {
            if (r.NextResult()) while (r.Read()) c.StoryItems.Add(new V4Figure { ImageUrl = S0(r, 0), Text = S0(r, 1) });
            if (r.NextResult()) while (r.Read()) c.Quotes.Add(new V4Quote { Text = r.GetString(0), Person = S0(r, 1) });
            if (r.NextResult()) while (r.Read()) c.Details.Add(new V4Material { ImageUrl = S0(r, 0), Title = r.GetString(1), Text = S0(r, 2) });
            if (level >= 4 && r.NextResult()) while (r.Read()) c.ComfortItems.Add(new V4TitleText { Title = r.GetString(0), Text = S0(r, 1) });
            if (level >= 5 && r.NextResult()) while (r.Read()) c.BuySteps.Add(new V4TitleText { Title = r.GetString(0), Text = S0(r, 1) });
            if (level >= 5 && r.NextResult()) while (r.Read()) c.FaqItems.Add(new V4TitleText { Title = r.GetString(0), Text = r.GetString(1) });
            if (level >= 6 && r.NextResult()) while (r.Read()) c.GuideItems.Add(new V4TitleText { Title = r.GetString(0), Text = S0(r, 1) });
            if (level >= 6 && r.NextResult())
                while (r.Read())
                    c.Pois.Add(new V4Poi { Category = r.GetString(0), Name = r.GetString(1), Lat = Convert.ToDouble(r.GetDecimal(2)), Lng = Convert.ToDouble(r.GetDecimal(3)), Distance = S0(r, 4), Time = S0(r, 5) });
            if (level >= 6 && r.NextResult()) while (r.Read()) c.TravelTimes.Add(new V4Travel { Destination = r.GetString(0), Duration = r.GetString(1) });
        }
        return c.HasAnyContent || c.Shapes.Count > 0 ? c : null;
    }

    public ProjectWebsiteContent Load(int projectId)
    {
        if (projectId <= 0) return null;
        var key = "pdv4-web-" + projectId;
        if (_cache.TryGetValue(key, out object cached) && cached != null) return ReferenceEquals(cached, Missing) ? null : (ProjectWebsiteContent)cached;

        ProjectWebsiteContent result = null;
        try
        {
            for (var level = 7; level >= 0; level--)
            {
                try { result = Query(projectId, level); break; }
                catch { if (level == 0) throw; }
            }
        }
        catch { result = null; }
        _cache.Set(key, result ?? Missing, TimeSpan.FromMinutes(CacheMinutes));
        return result;
    }

    /// <summary>Eigen SEO-titel en -omschrijving van het project (kolommen Project.SeoTitle/SeoDescription); leeg bij fout.</summary>
    public (string Title, string Description) LoadSeo(int projectId)
    {
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT SeoTitle, SeoDescription FROM Project WHERE ProjectID = @id", conn);
            cmd.Parameters.AddWithValue("@id", projectId);
            using var r = cmd.ExecuteReader();
            if (r.Read()) return (S(r, 0), S(r, 1));
        }
        catch { }
        return (null, null);
    }
}
