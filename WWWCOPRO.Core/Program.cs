using System.Globalization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRouting(o => o.LowercaseUrls = true);
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownIPNetworks.Clear();
    o.KnownProxies.Clear();
});

var app = builder.Build();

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
    var host = context.Request.Host.Host;
    var local = host is "localhost" or "127.0.0.1";
    if (!local && (!context.Request.IsHttps || host.Equals("groupln.be", StringComparison.OrdinalIgnoreCase)))
    {
        var target = "https://www.groupln.be" + context.Request.PathBase + context.Request.Path + context.Request.QueryString;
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

// Tijdelijk (stap 1): startpagina wordt vervangen door HomeController in stap 3
app.MapGet("/", () => Results.Text("WWWCOPRO.Core - in opbouw", "text/plain"));

app.Run();
