using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using WWWCOPRO.Infrastructure;
using WWWCOPRO.Models.Blog;

namespace WWWCOPRO.Controllers;

public class BlogController : Controller
{
    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;
    private readonly string _connectionString;

    public BlogController(IConfiguration config, IWebHostEnvironment env)
    {
        _config = config;
        _env = env;
        _connectionString = config.GetConnectionString("testdbSql") ?? throw new InvalidOperationException("ConnectionStrings:testdbSql ontbreekt.");
    }

    // GET: /Blog (en de oude alternatieve route /Nieuws, die permanent doorverwijst)
    [HttpGet("blog", Name = "Blog")]
    [HttpGet("nieuws", Name = "Nieuws")]
    public IActionResult Index()
    {
        if (Request.Path.StartsWithSegments("/nieuws", StringComparison.OrdinalIgnoreCase))
            return RedirectPermanent("/blog");
        return View(GetGepubliceerdeArtikelen());
    }

    // GET: /Blog/{slug}  (ook preview via ?prev=token)
    [HttpGet("blog/{slug}", Name = "BlogArtikel")]
    [HttpGet("nieuws/{slug}", Name = "NieuwsArtikel")]
    public IActionResult Artikel(string slug, string? prev)
    {
        if (Request.Path.StartsWithSegments("/nieuws", StringComparison.OrdinalIgnoreCase))
            return RedirectPermanent("/blog/" + slug);

        var verwachtToken = _config["PreviewToken"];
        var isPreview = !string.IsNullOrEmpty(verwachtToken) && !string.IsNullOrEmpty(prev) && prev == verwachtToken;

        var artikel = GetArtikelBySlug(slug, isPreview);
        if (artikel == null) return NotFound();

        foreach (var (type, id) in new[] { (artikel.Link1Type, artikel.Link1Id), (artikel.Link2Type, artikel.Link2Id), (artikel.Link3Type, artikel.Link3Id) })
        {
            if (string.IsNullOrEmpty(type) || !id.HasValue) continue;
            var item = LaadOntdekMeerItem(type, id.Value);
            if (item != null) artikel.OntdekMeer.Add(item);
        }

        if (isPreview) ViewData["IsVoorvertoning"] = true;

        // Zonder eigen omschrijving valt de view terug op de generieke sitetekst; knip dan een unieke uit de inhoud.
        if (string.IsNullOrWhiteSpace(artikel.MetaOmschrijving) && string.IsNullOrWhiteSpace(artikel.PreviewTekst))
            artikel.MetaOmschrijving = DeriveMetaOmschrijvingUitInhoud(artikel);

        return View(artikel);
    }

    private static string DeriveMetaOmschrijvingUitInhoud(BlogArtikelModel artikel)
    {
        const int maxLengte = 155;
        var opgebouwd = new StringBuilder();
        foreach (var blok in artikel.Blokken.OrderBy(b => b.SortOrder))
        {
            if (string.IsNullOrWhiteSpace(blok.RijkeTekst)) continue;
            var plat = StripHtml(blok.RijkeTekst);
            if (string.IsNullOrWhiteSpace(plat)) continue;
            if (opgebouwd.Length > 0) opgebouwd.Append(' ');
            opgebouwd.Append(plat);
            if (opgebouwd.Length >= maxLengte) break;
        }
        var resultaat = opgebouwd.ToString().Trim();
        if (resultaat.Length <= maxLengte) return resultaat;
        var afgeknipt = resultaat.Substring(0, maxLengte);
        var laatsteSpatie = afgeknipt.LastIndexOf(' ');
        if (laatsteSpatie > 0) afgeknipt = afgeknipt.Substring(0, laatsteSpatie);
        return afgeknipt.TrimEnd() + "…";
    }

    private static string StripHtml(string html)
    {
        var tekst = Regex.Replace(html, "<[^>]+>", " ");
        tekst = System.Net.WebUtility.HtmlDecode(tekst);
        return Regex.Replace(tekst, @"\s+", " ").Trim();
    }

    private static string? Str(SqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetString(i);
    private static int? Int(SqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetInt32(i);

    private List<BlogArtikelModel> GetGepubliceerdeArtikelen()
    {
        var result = new List<BlogArtikelModel>();
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(@"SELECT a.Id, a.Titel, a.Slug, a.PreviewTekst, a.FotoBestand, a.Datum,
                            CAST(ISNULL((SELECT SUM(LEN(b.RijkeTekst)) FROM BlogArtikelBlok b WHERE b.ArtikelId = a.Id), 0) AS INT) AS TotaalChars
                       FROM BlogArtikel a
                      WHERE a.IsGepubliceerd = 1
                      ORDER BY a.Datum DESC", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var totaalChars = reader.GetInt32(6);
                result.Add(new BlogArtikelModel
                {
                    ID = reader.GetInt32(0),
                    Titel = reader.GetString(1).Trim(),
                    Slug = reader.GetString(2),
                    PreviewTekst = Str(reader, 3)?.Trim(),
                    FotoBestand = Str(reader, 4),
                    Datum = reader.GetDateTime(5),
                    LeestijdMinuten = totaalChars == 0 ? 0 : (int)Math.Max(1, Math.Round(totaalChars / 1000.0, MidpointRounding.ToEven))
                });
            }
        }
        catch (Exception ex) { ErrorLog.Line(_env, "BLOG INDEX", ex); }
        return result;
    }

    private BlogArtikelModel? GetArtikelBySlug(string slug, bool inclConcept)
    {
        BlogArtikelModel? artikel = null;
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var where = inclConcept ? "Slug = @slug" : "Slug = @slug AND IsGepubliceerd = 1";
            using (var cmd = new SqlCommand(@"SELECT Id, Titel, Slug, PreviewTekst, DetailTitel, DetailTitelTekst, FotoBestand, Datum,
                            MetaTitel, MetaOmschrijving, MetaKeywords, GeoRegio, GeoPlaatsnaam, GeoPositie,
                            Link1Type, Link1Id, Link2Type, Link2Id, Link3Type, Link3Id
                       FROM BlogArtikel WHERE " + where, conn))
            {
                cmd.Parameters.AddWithValue("@slug", slug);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    artikel = new BlogArtikelModel
                    {
                        ID = reader.GetInt32(0), Titel = reader.GetString(1).Trim(), Slug = reader.GetString(2),
                        PreviewTekst = Str(reader, 3)?.Trim(), DetailTitel = Str(reader, 4)?.Trim(), DetailTitelTekst = Str(reader, 5),
                        FotoBestand = Str(reader, 6), Datum = reader.GetDateTime(7),
                        MetaTitel = Str(reader, 8)?.Trim(), MetaOmschrijving = Str(reader, 9)?.Trim(), MetaKeywords = Str(reader, 10),
                        GeoRegio = Str(reader, 11), GeoPlaatsnaam = Str(reader, 12), GeoPositie = Str(reader, 13),
                        Link1Type = Str(reader, 14), Link1Id = Int(reader, 15), Link2Type = Str(reader, 16), Link2Id = Int(reader, 17),
                        Link3Type = Str(reader, 18), Link3Id = Int(reader, 19)
                    };
                }
            }
            if (artikel == null) return null;

            using (var cmd = new SqlCommand(@"SELECT Id, SortOrder, ISNULL(BlokType, 'tekst'), Titel, RijkeTekst, FotoBestand, KnopTekst, KnopUrl
                       FROM BlogArtikelBlok WHERE ArtikelId = @id ORDER BY SortOrder", conn))
            {
                cmd.Parameters.AddWithValue("@id", artikel.ID);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    artikel.Blokken.Add(new BlogArtikelBlokModel
                    {
                        ID = reader.GetInt32(0), SortOrder = reader.GetInt32(1), BlokType = reader.GetString(2), Titel = Str(reader, 3),
                        RijkeTekst = Str(reader, 4), FotoBestand = Str(reader, 5), KnopTekst = Str(reader, 6), KnopUrl = Str(reader, 7)
                    });
            }

            using (var cmd = new SqlCommand("SELECT Id, SortOrder, Vraag, Antwoord FROM BlogArtikelFaq WHERE ArtikelId = @id ORDER BY SortOrder", conn))
            {
                cmd.Parameters.AddWithValue("@id", artikel.ID);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    artikel.FaqItems.Add(new BlogArtikelFaqModel { ID = reader.GetInt32(0), SortOrder = reader.GetInt32(1), Vraag = Str(reader, 2), Antwoord = Str(reader, 3) });
            }
        }
        catch (Exception ex) { ErrorLog.Line(_env, "BLOG ARTIKEL slug=" + slug, ex); }
        return artikel;
    }

    private OntdekMeerItemModel? LaadOntdekMeerItem(string itemType, int itemId)
    {
        var imgBase = _config["ImageWebURL"];
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            if (itemType == "artikel")
            {
                using var cmd = new SqlCommand("SELECT Titel, Slug, PreviewTekst, FotoBestand, Datum FROM BlogArtikel WHERE Id = @id AND IsGepubliceerd = 1", conn);
                cmd.Parameters.AddWithValue("@id", itemId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return new OntdekMeerItemModel
                    {
                        ItemType = "artikel", Titel = reader.GetString(0).Trim(), Slug = reader.GetString(1),
                        PreviewTekst = Str(reader, 2)?.Trim(), FotoUrl = Str(reader, 3), Datum = reader.GetDateTime(4)
                    };
            }
            else if (itemType == "project")
            {
                using var cmd = new SqlCommand(ProjectOntdekSql, conn);
                cmd.Parameters.AddWithValue("@id", itemId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var picName = Str(reader, 3);
                    var isVideo = !reader.IsDBNull(4) && reader.GetInt32(4) == 1;
                    string? fotoUrl = null, videoUrl = null;
                    if (!string.IsNullOrEmpty(picName) && !string.IsNullOrEmpty(imgBase))
                    {
                        if (isVideo) videoUrl = imgBase + "videos/" + picName;
                        else fotoUrl = imgBase + "pictures/447/" + picName;
                    }
                    var straat = Str(reader, 5);
                    var gemeente = Str(reader, 6);
                    var adres = string.Join(", ", new[] { straat, gemeente }.Where(s => !string.IsNullOrEmpty(s)));
                    var aantal = reader.IsDBNull(9) ? 0 : reader.GetInt32(9);
                    return new OntdekMeerItemModel
                    {
                        ItemType = "project", Titel = reader.GetString(1), Slug = Str(reader, 2), IsVideo = isVideo,
                        FotoUrl = fotoUrl, VideoUrl = videoUrl, Street = adres, Gemeente = gemeente,
                        MinSlaapkamers = Int(reader, 7), MaxSlaapkamers = Int(reader, 8),
                        AantalEenheden = aantal > 0 ? aantal + " " + (aantal == 1 ? "eenheid" : "eenheden") : null,
                        VanafPrijs = reader.IsDBNull(11) ? null : reader.GetDecimal(11),
                        IsCasco = !reader.IsDBNull(12) && reader.GetString(12).ToLower().Contains("casco")
                    };
                }
            }
        }
        catch (Exception ex) { ErrorLog.Line(_env, "BLOG ONTDEKMEER type=" + itemType + " id=" + itemId, ex); }
        return null;
    }

    private const string ProjectOntdekSql = @"SELECT p.ProjectName, ISNULL(p.CommercialTitleNL, p.ProjectName), p.Slug,
                                pic.Name AS PicName, ISNULL(pic.MediaType, 0) AS MediaType,
                                ISNULL(p.Street, '') AS Straat, pc.Gemeente,
                                (SELECT MIN(sub.SlaapCount) FROM (
                                    SELECT u2.Id, SUM(ISNULL(ur.Number,0)) AS SlaapCount
                                    FROM Units u2 LEFT JOIN UnitRooms ur ON ur.UnitId = u2.Id AND ur.Type = 7
                                    WHERE u2.ProjectId = p.ProjectID AND u2.IsOption = 0 AND u2.AttachedUnitId IS NULL AND u2.LinkedUnitId IS NULL
                                    GROUP BY u2.Id HAVING SUM(ISNULL(ur.Number,0)) > 0) sub) AS MinSlaap,
                                (SELECT MAX(sub.SlaapCount) FROM (
                                    SELECT u2.Id, SUM(ISNULL(ur.Number,0)) AS SlaapCount
                                    FROM Units u2 LEFT JOIN UnitRooms ur ON ur.UnitId = u2.Id AND ur.Type = 7
                                    WHERE u2.ProjectId = p.ProjectID AND u2.IsOption = 0 AND u2.AttachedUnitId IS NULL AND u2.LinkedUnitId IS NULL
                                    GROUP BY u2.Id HAVING SUM(ISNULL(ur.Number,0)) > 0) sub) AS MaxSlaap,
                                (SELECT COUNT(*) FROM Units u2 WHERE u2.ProjectId = p.ProjectID AND u2.IsOption = 0) AS AantalEenheden,
                                0 AS _unused,
                                (SELECT MIN(sub.UnitPrice)
                                 FROM (
                                     SELECT ISNULL(u2.LandValue, 0) +
                                            CASE WHEN EXISTS (SELECT 1 FROM UnitFinishingOption ufo WHERE ufo.UnitId = u2.Id)
                                                 THEN ISNULL((
                                                     SELECT MIN(opt.OptTotal) FROM (
                                                         SELECT ufo2.Id, SUM(ISNULL(ucv.Value, 0)) AS OptTotal
                                                         FROM UnitFinishingOption ufo2
                                                         JOIN UnitConstructionValue ucv ON ucv.FinishingOptionId = ufo2.Id
                                                         WHERE ufo2.UnitId = u2.Id
                                                         GROUP BY ufo2.Id
                                                     ) opt), 0)
                                                 ELSE ISNULL((SELECT SUM(ISNULL(ucv.Value, 0)) FROM UnitConstructionValue ucv WHERE ucv.UnitId = u2.Id), 0)
                                            END AS UnitPrice
                                     FROM Units u2
                                     WHERE u2.ProjectId = p.ProjectID AND u2.IsOption = 0 AND u2.ClientAccountId IS NULL
                                       AND u2.TypeId IN (SELECT t.Id FROM UnitTypes t WHERE t.GroupId IN (1, 4))
                                 ) sub
                                 WHERE sub.UnitPrice > 0
                                ) AS VanafPrijs,
                                (SELECT TOP 1 ufo2.Name
                                 FROM Units u2
                                 JOIN UnitFinishingOption ufo2 ON ufo2.UnitId = u2.Id
                                 CROSS APPLY (SELECT SUM(ISNULL(ucv.Value, 0)) AS OptTotal FROM UnitConstructionValue ucv WHERE ucv.FinishingOptionId = ufo2.Id) ocv
                                 WHERE u2.ProjectId = p.ProjectID AND u2.IsOption = 0 AND u2.ClientAccountId IS NULL
                                   AND u2.TypeId IN (SELECT t.Id FROM UnitTypes t WHERE t.GroupId IN (1, 4))
                                 ORDER BY (ISNULL(u2.LandValue, 0) + ocv.OptTotal) ASC
                                ) AS MinOptieNaam
                           FROM Project p
                           LEFT JOIN ProjectPictures pic ON pic.Id = p.DefaultPictureId
                           LEFT JOIN PostalCode pc ON pc.PostcodeID = p.PostalCodeID
                          WHERE p.ProjectID = @id AND p.IsPublished = 1";
}
