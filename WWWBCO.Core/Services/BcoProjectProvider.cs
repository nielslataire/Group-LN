#nullable disable
using BOCore;
using FacadeCore;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace WWWBCO.Services;

/// <summary>
/// Projecten van de bouwheer BCO uit CPMCore (zelfde gegevens als Group LN) + de BCO-velden (ProjectBcoWebsite, migratie 191).
/// Status komt altijd uit CPMCore: Opgeleverd = realisatie, In uitvoering = op de werf. 5 minuten gecachet.
/// Ontbreken de BCO-tabellen nog, dan werkt alles met enkel de CPMCore-gegevens.
/// </summary>
public class BcoProjectProvider
{
    private const int CacheMinutes = 5;
    private readonly IProjectService _projects;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _config;
    private readonly string _connectionString;
    private readonly int _builderId;

    public BcoProjectProvider(IProjectService projects, IMemoryCache cache, IConfiguration config)
    {
        _projects = projects;
        _cache = cache;
        _config = config;
        _connectionString = config.GetConnectionString("testdbSql") ?? throw new InvalidOperationException("ConnectionStrings:testdbSql ontbreekt.");
        _builderId = config.GetValue("BuilderId", 1039);
    }

    public string ImageBase => _config["ImageWebURL"] ?? "";

    public IReadOnlyList<BcoProject> Alle()
    {
        if (_cache.TryGetValue("bco-projecten", out List<BcoProject> cached)) return cached;
        var lijst = Laad();
        _cache.Set("bco-projecten", lijst, TimeSpan.FromMinutes(CacheMinutes));
        return lijst;
    }

    /// <summary>Opgeleverde projecten, nieuwste eerst; zonder jaar achteraan.</summary>
    public IReadOnlyList<BcoProject> Realisaties() => Alle().Where(p => p.Opgeleverd)
        .OrderByDescending(p => p.Jaar ?? 0).ThenBy(p => p.Naam).ToList();

    public IReadOnlyList<BcoProject> Werven() => Alle().Where(p => !p.Opgeleverd)
        .OrderByDescending(p => p.Fase ?? 0).ThenBy(p => p.Naam).ToList();

    public BcoProject PerSlug(string slug) => string.IsNullOrWhiteSpace(slug) ? null
        : Alle().FirstOrDefault(p => string.Equals(p.Slug, slug.Trim(), StringComparison.OrdinalIgnoreCase));

    public string ImageUrl(BcoFoto foto, int maxBreedte) => foto == null ? null
        : new V4Pic { Base = ImageBase, Name = foto.Naam, Width = foto.Breedte, Height = foto.Hoogte, HasVariants = foto.HeeftVarianten }.BestUrl(maxBreedte);

    private List<BcoProject> Laad()
    {
        var resultaat = new List<BcoProject>();
        var respons = _projects.GetProjectsForList(ProjectType.Woonproject, 0, null, _builderId, true);
        if (!respons.Success || respons.Values == null) return resultaat;

        var bo = respons.Values.Where(p => p.IsPublished && p.Status != null
            && (p.Status.Id == (int)ProjectStatusType.Opgeleverd || p.Status.Id == (int)ProjectStatusType.Uitvoering)).ToList();
        if (bo.Count == 0) return resultaat;
        var ids = bo.Select(p => p.Id).ToList();

        var extra = LaadBcoVelden(ids);
        var verloop = LaadVerloop(ids);
        var eenheden = LaadEenheden(ids);
        var postcodes = LaadPostcodes(ids);
        var uitgelicht = LaadUitgelicht(ids);
        var fotos = LaadFotos(ids);

        foreach (var p in bo)
        {
            extra.TryGetValue(p.Id, out var x);
            var project = new BcoProject
            {
                Id = p.Id,
                Naam = p.Name?.Trim(),
                Slug = p.Slug,
                Gemeente = Netjes(p.Postalcode?.Gemeente),
                Provincie = !string.IsNullOrWhiteSpace(p.Postalcode?.Provincie?.Name) ? p.Postalcode.Provincie.Name : ProvincieVanPostcode(postcodes.TryGetValue(p.Id, out var pc) ? pc : p.Postalcode?.Postcode),
                Straat = p.Street,
                Huisnummer = p.HouseNumber,
                Opgeleverd = p.Status.Id == (int)ProjectStatusType.Opgeleverd,
                Architect = p.Architect != null && !string.IsNullOrWhiteSpace(p.Architect.Display) ? p.Architect.Display.Trim() : null,
                Jaar = p.DeliveryDate?.Year,
                Type = x?.Type,
                Omvang = !string.IsNullOrWhiteSpace(x?.Omvang) ? x.Omvang : eenheden.TryGetValue(p.Id, out var o) ? o : null,
                KorteZin = x?.KorteZin,
                SeoTitle = x?.SeoTitle,
                SeoDescription = x?.SeoDescription,
                Fase = x?.Fase,
                StartWerken = x?.StartWerken ?? (p.StartDateConstruction ?? p.ProjectStartDate),
                Opdracht = x?.Opdracht,
                VerhaalTitel = x?.VerhaalTitel,
                VerhaalTekst = x?.VerhaalTekst,
                BcoTekst = x?.BcoTekst,
                VerkoopLink = x?.VerkoopLink,
                HomeVolgorde = x?.HomeVolgorde,
                UitgelichteFoto = uitgelicht.TryGetValue(p.Id, out var uf) ? uf : null,
            };
            if (fotos.TryGetValue(p.Id, out var fl))
            {
                project.Fotos = fl.OrderBy(f => f.Volgorde).ToList();
                var hoofdNaam = p.DefaultPicture?.Name;
                project.Hoofdfoto = (!string.IsNullOrEmpty(hoofdNaam) ? fl.FirstOrDefault(f => string.Equals(f.Naam, hoofdNaam, StringComparison.OrdinalIgnoreCase)) : null) ?? fl.OrderBy(f => f.Volgorde).FirstOrDefault();
            }
            else if (!string.IsNullOrEmpty(p.DefaultPicture?.Name))
            {
                project.Hoofdfoto = new BcoFoto { Naam = p.DefaultPicture.Name };
            }
            if (project.Hoofdfoto != null && string.IsNullOrWhiteSpace(project.Hoofdfoto.Alt))
                project.Hoofdfoto.Alt = AltTekst(project);
            foreach (var f in project.Fotos.Where(f => string.IsNullOrWhiteSpace(f.Alt))) f.Alt = AltTekst(project);
            if (verloop.TryGetValue(p.Id, out var vl)) project.Verloop = vl.OrderByDescending(v => v.Fase).ToList();
            resultaat.Add(project);
        }
        return resultaat;
    }

    private static string AltTekst(BcoProject p)
    {
        var soort = p.Type.HasValue ? BcoTypes.Naam(p.Type.Value).ToLowerInvariant() : null;
        return string.Join(" ", new[] { p.Naam, soort != null ? "(" + soort + ")" : null, string.IsNullOrWhiteSpace(p.Gemeente) ? null : "in " + p.Gemeente }.Where(s => !string.IsNullOrWhiteSpace(s)));
    }

    private class BcoVeld
    {
        public BcoType? Type; public string Omvang, KorteZin, SeoTitle, SeoDescription, Opdracht, VerhaalTitel, VerhaalTekst, BcoTekst, VerkoopLink;
        public int? Fase, HomeVolgorde; public DateOnly? StartWerken;
    }

    private Dictionary<int, BcoVeld> LaadBcoVelden(List<int> ids)
    {
        var d = new Dictionary<int, BcoVeld>();
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT ProjectId, BcoType, Omvang, KorteZin, SeoTitle, SeoDescription, Fase, StartWerken, Opdracht, VerhaalTitel, VerhaalTekst, BcoTekst, VerkoopLink, HomeVolgorde FROM dbo.ProjectBcoWebsite WHERE ProjectId IN (" + string.Join(",", ids) + ")", conn);
            using var r = cmd.ExecuteReader();
            string S(int i) => r.IsDBNull(i) ? null : r.GetString(i).Trim() is { Length: > 0 } t ? t : null;
            while (r.Read())
                d[r.GetInt32(0)] = new BcoVeld
                {
                    Type = BcoTypes.Parse(S(1)), Omvang = S(2), KorteZin = S(3), SeoTitle = S(4), SeoDescription = S(5),
                    Fase = r.IsDBNull(6) ? null : (int)r.GetByte(6),
                    StartWerken = r.IsDBNull(7) ? null : DateOnly.FromDateTime(r.GetDateTime(7)),
                    Opdracht = S(8), VerhaalTitel = S(9), VerhaalTekst = S(10), BcoTekst = S(11), VerkoopLink = S(12),
                    HomeVolgorde = r.IsDBNull(13) ? null : r.GetInt32(13)
                };
        }
        catch { /* tabel nog niet aangemaakt (migratie 191): enkel de CPMCore-gegevens gebruiken */ }
        return d;
    }

    private Dictionary<int, List<BcoVerloopFase>> LaadVerloop(List<int> ids)
    {
        var d = new Dictionary<int, List<BcoVerloopFase>>();
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT ProjectId, Fase, Periode, Tekst, Foto1, Foto2 FROM dbo.ProjectBcoVerloop WHERE ProjectId IN (" + string.Join(",", ids) + ")", conn);
            using var r = cmd.ExecuteReader();
            string S(int i) => r.IsDBNull(i) ? null : r.GetString(i).Trim() is { Length: > 0 } t ? t : null;
            while (r.Read())
            {
                var id = r.GetInt32(0);
                if (!d.TryGetValue(id, out var l)) d[id] = l = new List<BcoVerloopFase>();
                l.Add(new BcoVerloopFase { Fase = r.GetByte(1), Periode = S(2), Tekst = S(3), Foto1 = S(4), Foto2 = S(5) });
            }
        }
        catch { }
        return d;
    }

    /// <summary>"8 appartementen", "9 woningen" of "6 appartementen en 2 woningen", geteld uit de eenheden in CPMCore (zonder opties en gekoppelde eenheden).</summary>
    private Dictionary<int, string> LaadEenheden(List<int> ids)
    {
        var d = new Dictionary<int, string>();
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT ProjectId, TypeId, COUNT(*) FROM dbo.Units WHERE ProjectId IN (" + string.Join(",", ids) + ") AND IsOption = 0 AND AttachedUnitId IS NULL AND TypeId IN (1, 2) GROUP BY ProjectId, TypeId", conn);
            using var r = cmd.ExecuteReader();
            var apps = new Dictionary<int, int>(); var won = new Dictionary<int, int>();
            while (r.Read()) (r.GetInt32(1) == 1 ? apps : won)[r.GetInt32(0)] = r.GetInt32(2);
            foreach (var id in apps.Keys.Union(won.Keys))
            {
                var delen = new List<string>();
                if (apps.TryGetValue(id, out var a) && a > 0) delen.Add(a + (a == 1 ? " appartement" : " appartementen"));
                if (won.TryGetValue(id, out var w) && w > 0) delen.Add(w + (w == 1 ? " woning" : " woningen"));
                if (delen.Count > 0) d[id] = string.Join(" en ", delen);
            }
        }
        catch { }
        return d;
    }

    private Dictionary<int, List<BcoFoto>> LaadFotos(List<int> ids)
    {
        var d = new Dictionary<int, List<BcoFoto>>();
        foreach (var metExtra in new[] { true, false })
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var sql = "SELECT ProjectId, Name, WidthPx, HeightPx, SortOrder" + (metExtra ? ", HasVariants, AltText" : "") +
                          " FROM dbo.ProjectPictures WHERE ProjectId IN (" + string.Join(",", ids) + ") AND MediaType = 0 AND IsPublic = 1 AND Name IS NOT NULL";
                using var cmd = new SqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    var id = r.GetInt32(0);
                    if (!d.TryGetValue(id, out var l)) d[id] = l = new List<BcoFoto>();
                    l.Add(new BcoFoto
                    {
                        Naam = r.GetString(1), Breedte = r.IsDBNull(2) ? 0 : r.GetInt32(2), Hoogte = r.IsDBNull(3) ? 0 : r.GetInt32(3),
                        Volgorde = r.IsDBNull(4) ? 0 : r.GetInt32(4),
                        HeeftVarianten = metExtra && !r.IsDBNull(5) && r.GetBoolean(5),
                        Alt = metExtra && !r.IsDBNull(6) && !string.IsNullOrWhiteSpace(r.GetString(6)) ? r.GetString(6).Trim() : null
                    });
                }
                return d;
            }
            catch { d.Clear(); }
        }
        return d;
    }

    /// <summary>MERELBEKE → Merelbeke, MARIAKERKE (GENT) → Mariakerke (Gent).</summary>
    private static string Netjes(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return s;
        var ci = new System.Globalization.CultureInfo("nl-BE").TextInfo;
        return System.Text.RegularExpressions.Regex.Replace(s.Trim(), @"\p{L}+", m => m.Value.Length > 1 && m.Value == m.Value.ToUpperInvariant() ? ci.ToTitleCase(m.Value.ToLowerInvariant()) : m.Value);
    }

    // Aparte query: werkt ook als migratie 192 (kolom UitgelichteFoto) nog niet is uitgevoerd
    private Dictionary<int, string> LaadUitgelicht(List<int> ids)
    {
        var d = new Dictionary<int, string>();
        if (ids.Count == 0) return d;
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT ProjectId, UitgelichteFoto FROM dbo.ProjectBcoWebsite WHERE UitgelichteFoto IS NOT NULL AND ProjectId IN (" + string.Join(",", ids) + ")", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) d[r.GetInt32(0)] = r.GetString(1);
        }
        catch { }
        return d;
    }

    private Dictionary<int, string> LaadPostcodes(List<int> ids)
    {
        var d = new Dictionary<int, string>();
        if (ids.Count == 0) return d;
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT p.ProjectID, pc.Postcode FROM dbo.Project p JOIN dbo.PostalCode pc ON pc.PostcodeID = p.PostalCodeId WHERE p.ProjectID IN (" + string.Join(",", ids) + ")", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) d[r.GetInt32(0)] = r.IsDBNull(1) ? null : r.GetString(1);
        }
        catch { }
        return d;
    }

    private static string ProvincieVanPostcode(string postcode)
    {
        if (!int.TryParse(postcode?.Trim(), out var n)) return null;
        return n switch
        {
            >= 1000 and < 1300 => "Brussel", >= 1300 and < 1500 => "Waals-Brabant", >= 1500 and < 2000 => "Vlaams-Brabant",
            >= 2000 and < 3000 => "Antwerpen", >= 3000 and < 3500 => "Vlaams-Brabant", >= 3500 and < 4000 => "Limburg",
            >= 8000 and < 9000 => "West-Vlaanderen", >= 9000 and < 10000 => "Oost-Vlaanderen", _ => null
        };
    }
}
