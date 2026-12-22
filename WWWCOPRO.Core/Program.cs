using System.Globalization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using DALCore.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
// Niet-ASCII-tekens (é, —, €) rechtstreeks in de HTML zetten i.p.v. als entiteiten, zoals de oude site
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(o => o.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All));

// Gegevenslaag: dezelfde Core-services als CPMCore (DALCore + ServiceCore), enkel wat de publieke site nodig heeft
var connection = builder.Configuration.GetConnectionString("testdbSql")
    ?? throw new InvalidOperationException("ConnectionStrings:testdbSql ontbreekt (user secrets lokaal, appsettings.Production.json op de server).");
builder.Services.AddDbContext<cpmRunningContext>(options =>
    options.UseSqlServer(
        connection,
        sql => sql.CommandTimeout(5000)
            .UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<WWWCOPRO.ProjectPictureInfoReader>();
builder.Services.AddSingleton<WWWCOPRO.ProjectPromoReader>();
builder.Services.AddSingleton<WWWCOPRO.ProjectSlugHistoryReader>();
builder.Services.AddSingleton<WWWCOPRO.ProjectWebsiteReader>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<WWWCOPRO.Services.SmtpMailService>();
builder.Services.AddScoped<WWWCOPRO.Services.ReCaptchaValidator>();
builder.Services.AddScoped<WWWCOPRO.Services.ViewRenderer>();
builder.Services.AddSingleton<WWWCOPRO.Services.StorageDownloader>();
builder.Services.AddScoped<WWWCOPRO.Services.HomeHeroService>();
builder.Services.AddScoped<DALCore.UnitOfWorkCore>();
builder.Services.AddScoped<FacadeCore.IProjectService, ServiceCore.ProjectService>();
builder.Services.AddScoped<FacadeCore.IUnitService, ServiceCore.UnitService>();
builder.Services.AddScoped<FacadeCore.ICompanyService, ServiceCore.CompanyService>();
builder.Services.AddSingleton<FacadeCore.IRouteService>(ServiceCore.NullRouteService.Instance);
builder.Services.AddRouting(o => o.LowercaseUrls = true);
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownIPNetworks.Clear();
    o.KnownProxies.Clear();
});

var app = builder.Build();
WWWCOPRO.MailImageHelper.ImageWebUrl = app.Configuration["ImageWebURL"];
WWWCOPRO.PromoBadgeHtml.Accessor = app.Services.GetRequiredService<IHttpContextAccessor>();

// Nederlands (Belgie) als vaste cultuur, zoals globalization in de oude Web.config
var nlBe = new CultureInfo("nl-BE");
CultureInfo.DefaultThreadCurrentCulture = nlBe;
CultureInfo.DefaultThreadCurrentUICulture = nlBe;

app.UseForwardedHeaders();

// Fouten: onverwachte fout -> /error/500 (en loggen), 404 e.d. -> /error/{code}
app.UseExceptionHandler("/error/500");
app.UseStatusCodePagesWithReExecute("/error/{0}");

// groupln.be en http -> https://www.groupln.be (niet voor lokale ontwikkeling), zoals de rewrite-regels in Web.config
app.Use(async (context, next) =>
{
    // Controle-URL (nooit doorgestuurd): toont of de nieuwe site draait en of de redirect aan staat.
    if (context.Request.Path.Equals("/_core-ping", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync("WWWCOPRO.Core | skipRedirect=" + app.Configuration.GetValue<bool>("SkipCanonicalRedirect") + " | env=" + app.Environment.EnvironmentName + " | https=" + context.Request.IsHttps + " | host=" + context.Request.Host.Host);
        return;
    }
    var host = context.Request.Host.Host;
    var local = host is "localhost" or "127.0.0.1" || app.Configuration.GetValue<bool>("SkipCanonicalRedirect");
    if (!local && (!context.Request.IsHttps || host.Equals("groupln.be", StringComparison.OrdinalIgnoreCase)))
    {
        var target = "https://www.groupln.be" + context.Request.PathBase + context.Request.Path + context.Request.QueryString;
        context.Response.Headers["X-Redirect-By"] = "WWWCOPRO.Core";
        context.Response.Redirect(target, permanent: true);
        return;
    }
    await next();
});

// Statische bestanden
var contentTypes = new FileExtensionContentTypeProvider();
contentTypes.Mappings[".webp"] = "image/webp";
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = contentTypes });

// Ontwikkeling: de grote mappen nog rechtstreeks uit het oude project serveren (niet gekopieerd)
foreach (var folder in new[] { "Content", "Fonts", "Scripts", "Vendor" })
{
    var oldSite = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "WWWCOPRO", folder));
    var published = Path.Combine(app.Environment.WebRootPath, folder);
    if (Directory.Exists(oldSite) && !Directory.Exists(published))
    {
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(oldSite),
            RequestPath = "/" + folder,
            ContentTypeProvider = contentTypes
        });
    }
}

app.UseRouting();

app.MapControllers();


app.Run();
