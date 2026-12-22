using System.Text;

namespace WWWCOPRO.Infrastructure;

/// <summary>Schrijft onverwachte fouten naar App_Data/app-error.txt, zoals Application_Error in de oude site.</summary>
public static class ErrorLog
{
    private static readonly object Lock = new();

    /// <summary>Losse regel (met optionele uitzondering) naar App_Data/error-log.txt, zoals LogError in de oude controllers.</summary>
    public static void Line(IWebHostEnvironment env, string message, Exception? ex = null)
    {
        try
        {
            var folder = Path.Combine(env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(folder);
            var sb = new StringBuilder().AppendLine("--------------------------------------------------")
                .AppendLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).AppendLine(message);
            if (ex != null) sb.AppendLine("EXCEPTION:").AppendLine(ex.ToString());
            lock (Lock) File.AppendAllText(Path.Combine(folder, "error-log.txt"), sb.AppendLine().ToString());
        }
        catch { }
    }

    public static void Write(IServiceProvider services, string? path, Exception ex)
    {
        try
        {
            var env = services.GetRequiredService<IWebHostEnvironment>();
            var folder = Path.Combine(env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(folder);
            var sb = new StringBuilder()
                .Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append(" | url=").Append(path ?? "(onbekend)")
                .Append(" | ").Append(ex.GetType().Name).Append(": ").Append(ex.Message).AppendLine()
                .AppendLine(ex.ToString()).AppendLine("---");
            lock (Lock) File.AppendAllText(Path.Combine(folder, "app-error.txt"), sb.ToString());
        }
        catch
        {
            // loggen mag nooit zelf een fout veroorzaken
        }
        services.GetService<ILoggerFactory>()?.CreateLogger("WWWCOPRO").LogError(ex, "Onverwachte fout op {Path}", path);
    }
}
