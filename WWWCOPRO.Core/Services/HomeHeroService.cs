using BOCore;
using FacadeCore;
using Microsoft.Data.SqlClient;

namespace WWWCOPRO.Services;

/// <summary>Gedeelde data-logica voor de homepage-hero (zoekbalk-opties + uitgelicht project). Was HomeHeroDataHelper.</summary>
public class HomeHeroService
{
    private readonly IProjectService _projects;
    private readonly ProjectPictureInfoReader _pictures;
    private readonly string _connectionString;
    private readonly string _imageBase;
    private readonly ILogger<HomeHeroService> _log;

    public HomeHeroService(IProjectService projects, ProjectPictureInfoReader pictures, IConfiguration configuration, ILogger<HomeHeroService> log)
    {
        _projects = projects;
        _pictures = pictures;
        _log = log;
        _connectionString = configuration.GetConnectionString("testdbSql")
            ?? throw new InvalidOperationException("ConnectionStrings:testdbSql ontbreekt.");
        _imageBase = configuration["ImageWebURL"] ?? "";
    }

    public HashSet<int> GetCoordinationOnlyProjectIds()
    {
        var ids = new HashSet<int>();
        try
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT ProjectID FROM Project WHERE IsOnlyCoordinationProject = 1", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) ids.Add(reader.GetInt32(0));
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Coordinatie-projecten niet kunnen lezen");
        }
        return ids;
    }

    public HeroSearchOptionsModel BuildHeroSearchOptions()
    {
        var model = new HeroSearchOptionsModel();
        try
        {
            var response = _projects.GetProjectsForList((ProjectType)0, 0, null, 0, true);
            var projects = response.Success ? response.Values.Where(p => p.IsPublished).ToList() : new List<ProjectBO>();
            projects = projects.Where(p => p.Status.Id != (int)ProjectStatusType.Opgeleverd && p.Status.Id != (int)ProjectStatusType.Stopgezet).ToList();

            var coordinationIds = GetCoordinationOnlyProjectIds();
            projects = projects.Where(p => !coordinationIds.Contains(p.Id)).ToList();
            if (projects.Count == 0) return model;

            var projectIds = projects.Select(p => p.Id).ToList();
            var salesResponse = _projects.GetProjectSalesData(projectIds);
            var salesData = salesResponse.Success ? salesResponse.Values : new List<ProjectSalesDataBO>();
            // GetSalesSettings(ids) zet Success op False zodra ÉÉN project geen instellingen-record heeft:
            // .Values blijft wél correct gevuld, .Success bewust negeren.
            var settingsResponse = _projects.GetSalesSettings(projectIds);
            var salesSettings = settingsResponse.Values ?? new List<ProjectSalesSettingsBO>();

            var eligible = new List<ProjectBO>();
            var eligibleSales = new List<ProjectSalesDataBO>();
            foreach (var p in projects)
            {
                var sales = salesData.FirstOrDefault(s => s.ProjectId == p.Id);
                var settings = salesSettings.FirstOrDefault(s => s.ProjectId == p.Id);
                var saleVisible = settings?.SaleVisible == true;
                var beschikbaar = sales != null ? sales.LivingUnits - sales.LivingUnitsSold : 0;
                if (saleVisible && beschikbaar > 0)
                {
                    eligible.Add(p);
                    if (sales != null) eligibleSales.Add(sales);
                }
            }

            // Regio: DB-data heeft inconsistente casing, normaliseren vóór Distinct.
            model.Regios = eligible
                .Where(p => p.Postalcode != null && !string.IsNullOrWhiteSpace(p.Postalcode.Gemeente))
                .Select(p => NormalizeGemeenteCasing(p.Postalcode.Gemeente))
                .Distinct().OrderBy(g => g).ToList();

            // Prijs: cumulatieve "tot"-drempels + 1 ondergrens ("vanaf")
            var eligiblePrices = eligibleSales.Where(s => s.StartingPrice > 0m).Select(s => s.StartingPrice).ToList();
            var thresholds = new List<decimal> { 300000m, 400000m, 500000m, 600000m, 750000m, 1000000m };
            foreach (var threshold in thresholds)
            {
                if (eligiblePrices.Any(price => price <= threshold))
                {
                    model.PriceBrackets.Add(new HeroPriceBracket { MinValue = null, MaxValue = threshold, Label = "Tot " + FormatEuro(threshold) });
                }
            }
            if (eligiblePrices.Any(price => price >= 1000000m))
            {
                model.PriceBrackets.Add(new HeroPriceBracket { MinValue = 1000000m, MaxValue = null, Label = "Vanaf " + FormatEuro(1000000m) });
            }

            // Eenheidstype
            if (eligibleSales.Any(s => s.NumberAppartments > 0)) model.UnitCategories.Add(new HeroUnitCategory { Key = "Appartement", Label = "Appartementen" });
            if (eligibleSales.Any(s => s.NumberHouses > 0)) model.UnitCategories.Add(new HeroUnitCategory { Key = "Woning", Label = "Woningen" });
            if (eligibleSales.Any(s => s.NumberCommercial > 0)) model.UnitCategories.Add(new HeroUnitCategory { Key = "Handelspand", Label = "Handelspanden" });
            model.ShowTypeField = model.UnitCategories.Count > 1;
        }
        catch (Exception ex)
        {
            // Bij een fout blijft de zoekbalk gewoon met lege/inerte opties werken; homepage crasht niet
            _log.LogWarning(ex, "Hero-zoekopties niet kunnen opbouwen");
        }
        return model;
    }

    /// <summary>Uitgelicht project op de home-hero: geconfigureerd via CPMCore/Instellingen, in de gedeelde databank.</summary>
    public HomeHeroFeaturedModel? GetHomeHeroFeatured()
    {
        try
        {
            int heroProjectId;
            string? kicker = null, titel = null, tekst = null, projectTitelOverride = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using var cmd = new SqlCommand("SELECT TOP 1 ProjectId, Kicker, Titel, Tekst, ProjectTitelOverride FROM HomeHeroProject", conn);
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;
                heroProjectId = reader.GetInt32(0);
                if (!reader.IsDBNull(1)) kicker = reader.GetString(1);
                if (!reader.IsDBNull(2)) titel = reader.GetString(2);
                if (!reader.IsDBNull(3)) tekst = reader.GetString(3);
                if (!reader.IsDBNull(4)) projectTitelOverride = reader.GetString(4);
            }

            var projectResponse = _projects.GetProjectByID(heroProjectId);
            if (!projectResponse.Success || projectResponse.Values == null || projectResponse.Values.Count == 0) return null;
            var project = projectResponse.Values.First();

            var settingsResponse = _projects.GetSalesSettings(new List<int> { heroProjectId });
            var settings = (settingsResponse.Values ?? new List<ProjectSalesSettingsBO>()).FirstOrDefault(s => s.ProjectId == heroProjectId);
            if (settings?.SaleVisible != true) return null;

            // Zelfde media-logica als het "uitgelicht project"-blok op Projects/Index
            var videoExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".mp4", ".webm", ".mov", ".avi" };
            var isVideo = project.DefaultPicture != null &&
                (project.DefaultPicture.MediaType == 1 || videoExts.Contains(Path.GetExtension(project.DefaultPicture.Name ?? "")));

            // Breedte-varianten (srcset) voor de foto, zodat die op gsm een gsm-grote download is i.p.v. de vaste 800px-versie.
            V4Pic? pic = null;
            if (project.DefaultPicture != null && !isVideo)
            {
                try
                {
                    var map = _pictures.Load(heroProjectId);
                    if (map.TryGetValue(project.DefaultPicture.Name, out var info) && info.HasVariants)
                    {
                        pic = new V4Pic { Base = _imageBase, Name = project.DefaultPicture.Name, Width = info.Width, Height = info.Height, HasVariants = info.HasVariants };
                    }
                }
                catch { /* terugvallen op de vaste 800px-URL */ }
            }

            var model = new HomeHeroFeaturedModel
            {
                Kicker = kicker,
                Titel = titel,
                Tekst = tekst,
                ProjectTitel = !string.IsNullOrWhiteSpace(projectTitelOverride) ? projectTitelOverride : project.Name,
                IsVideo = isVideo,
                ImageSrc = project.DefaultPicture != null && !isVideo ? _imageBase + "pictures/800/" + project.DefaultPicture.Name : "/Content/img/no_image.jpg",
                VideoSrc = isVideo ? _imageBase + "videos/" + project.DefaultPicture!.Name : "",
                Pic = pic,
                DetailUrl = (project.ProjectType == ProjectType.Commerciëel ? "/commerciele-projecten/" : "/woonprojecten/") + project.Slug
            };
            return model;
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Uitgelicht project niet kunnen lezen");
            return null;
        }
    }

    private static string NormalizeGemeenteCasing(string gemeente)
    {
        var lower = gemeente.Trim().ToLowerInvariant();
        return char.ToUpperInvariant(lower[0]) + lower[1..];
    }

    private static string FormatEuro(decimal value)
    {
        // nl-BE's standaard groepscheidingsteken is een non-breaking space; hier expliciet een punt, zoals op Vlaamse vastgoedsites.
        var culture = (System.Globalization.CultureInfo)new System.Globalization.CultureInfo("nl-BE").Clone();
        culture.NumberFormat.NumberGroupSeparator = ".";
        return "€ " + value.ToString("N0", culture);
    }
}
