using System.Globalization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using DALCore.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
// Niet-ASCII-tekens (é, —, €) rechtstreeks in de HTML zetten i.p.v. als entiteiten
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(o => o.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All));

// Gegevenslaag: dezelfde Core-services als CPMCore en WWWCOPRO.Core
var connection = builder.Configuration.GetConnectionString("testdbSql")
    ?? throw new InvalidOperationException("ConnectionStrings:testdbSql ontbreekt (user secrets lokaal, appsettings.Production.json op de server).");
builder.Services.AddDbContext<cpmRunningContext>(options =>
    options.UseSqlServer(connection, sql => sql.CommandTimeout(5000).UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));
builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddScoped<DALCore.UnitOfWorkCore>();
builder.Services.AddScoped<FacadeCore.IProjectService, ServiceCore.ProjectService>();
builder.Services.AddScoped<FacadeCore.IUnitService, ServiceCore.UnitService>();
builder.Services.AddScoped<FacadeCore.ICompanyService, ServiceCore.CompanyService>();
builder.Services.AddSingleton<FacadeCore.IRouteService>(ServiceCore.NullRouteService.Instance);
builder.Services.AddScoped<WWWBCO.Services.BcoProjectProvider>();
builder.Services.AddSingleton<WWWBCO.Services.SmtpMailService>();
builder.Services.AddScoped<WWWBCO.Services.ReCaptchaValidator>();
builder.Services.AddRouting(o => { o.LowercaseUrls = true; o.LowercaseQueryStrings = false; });
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownIPNetworks.Clear();
    o.KnownProxies.Clear();
});

var app = builder.Build();

var nlBe = new CultureInfo("nl-BE");
CultureInfo.DefaultThreadCurrentCulture = nlBe;
CultureInfo.DefaultThreadCurrentUICulture = nlBe;

app.UseForwardedHeaders();

// Fouten: onverwachte fout -> /fout/500 (en loggen), 404 e.d. -> /fout/{code}, in de stijl van de site
app.UseExceptionHandler("/fout/500");
app.UseStatusCodePagesWithReExecute("/fout/{0}");

// Eén vorm: https en met www (bouwenconstructie.be -> https://www.bouwenconstructie.be). Niet voor lokale ontwikkeling of een testsite.
var siteUrl = (app.Configuration["SiteUrl"] ?? "https://www.bouwenconstructie.be").TrimEnd('/');
var siteHost = new Uri(siteUrl).Host;
var skipRedirect = app.Configuration.GetValue<bool>("SkipCanonicalRedirect");
app.Use(async (context, next) =>
{
    var host = context.Request.Host.Host;
    var local = host is "localhost" or "127.0.0.1" || skipRedirect;
    if (!local && (!context.Request.IsHttps || !host.Equals(siteHost, StringComparison.OrdinalIgnoreCase)))
    {
        context.Response.Redirect(siteUrl + context.Request.PathBase + context.Request.Path + context.Request.QueryString, permanent: true);
        return;
    }
    await next();
});

// Eén adres per pagina: kleine letters en geen slash op het einde. Oude adressen (zie OudeAdressenController) regelen hun eigen doorverwijzing.
string[] oudePrefixen = { "/references", "/projects", "/woonprojecten", "/team", "/aboutus", "/newsletter" };
app.Use(async (context, next) =>
{
    var pad = context.Request.Path.Value ?? "/";
    var oud = oudePrefixen.Any(x => pad.StartsWith(x, StringComparison.OrdinalIgnoreCase));
    if (!oud && HttpMethods.IsGet(context.Request.Method) && !pad.StartsWith("/assets/", StringComparison.OrdinalIgnoreCase))
    {
        var nieuw = pad.Length > 1 ? pad.TrimEnd('/').ToLowerInvariant() : pad;
        if (nieuw.Length == 0) nieuw = "/";
        if (nieuw != pad)
        {
            context.Response.Redirect(context.Request.PathBase + nieuw + context.Request.QueryString, permanent: true);
            return;
        }
    }
    await next();
});

var contentTypes = new FileExtensionContentTypeProvider();
contentTypes.Mappings[".webp"] = "image/webp";
contentTypes.Mappings[".woff2"] = "font/woff2";
contentTypes.Mappings[".svg"] = "image/svg+xml";
app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = contentTypes,
    OnPrepareResponse = ctx =>
    {
        // Bestanden met een versienummer in het adres (asp-append-version) mogen lang bewaard worden
        if (ctx.Context.Request.Query.ContainsKey("v") || ctx.File.Name.EndsWith(".woff2", StringComparison.OrdinalIgnoreCase))
            ctx.Context.Response.Headers.CacheControl = "public,max-age=31536000,immutable";
    }
});

app.UseRouting();
app.MapControllers();

app.Run();
