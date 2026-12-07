using System.Diagnostics;
using System.Runtime.InteropServices;

namespace CPMCore.Services.Planning;

/// <summary>
/// Zet een .mpp-bestand om naar MS Project-XML met het aparte programma MppConverter (map <c>mpp</c> naast de app, MPXJ.Net).
/// Het programma draait per import in een eigen proces en sluit daarna af: de grote MPXJ-bibliotheek komt zo nooit in het geheugen van de webapp,
/// en een fout of een vastgelopen bestand kan de site niet raken. Na de omzetting gaat het XML door dezelfde import als een gewone XML.
/// </summary>
public static class MppOmzetter
{
    private static readonly TimeSpan MaxDuur = TimeSpan.FromSeconds(90);

    /// <summary>De map met MppConverter.dll (of null als het programma niet mee gepubliceerd is).</summary>
    public static string? Map()
    {
        var map = Path.Combine(AppContext.BaseDirectory, "mpp");
        return File.Exists(Path.Combine(map, "MppConverter.dll")) ? map : null;
    }

    /// <summary>Zet het bestand om. Geeft het pad van het XML-bestand terug (de beller ruimt het op), of een foutmelding voor de gebruiker.</summary>
    public static async Task<(string? XmlPad, string? Fout)> Zet(Stream mpp, ILogger logger, CancellationToken ct = default)
    {
        var map = Map();
        if (map == null)
        {
            logger.LogWarning("MppConverter niet gevonden in {Map}.", Path.Combine(AppContext.BaseDirectory, "mpp"));
            return (null, "Een .mpp-bestand inlezen kan op deze server nog niet. Open het in MS Project, kies Bestand › Opslaan als › XML-indeling (*.xml) en kies dat bestand.");
        }

        var basis = Path.Combine(Path.GetTempPath(), "cpm-mpp-" + Guid.NewGuid().ToString("N"));
        var invoer = basis + ".mpp";
        var uitvoer = basis + ".xml";
        try
        {
            await using (var f = File.Create(invoer)) await mpp.CopyToAsync(f, ct);

            var psi = new ProcessStartInfo
            {
                FileName = DotnetHost(),
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
                WorkingDirectory = map,
            };
            psi.ArgumentList.Add(Path.Combine(map, "MppConverter.dll"));
            psi.ArgumentList.Add(invoer);
            psi.ArgumentList.Add(uitvoer);

            using var proces = Process.Start(psi);
            if (proces == null) return (null, Weg(uitvoer, "Het omzetten van het .mpp-bestand kon niet starten."));
            var fout = proces.StandardError.ReadToEndAsync(ct);
            _ = proces.StandardOutput.ReadToEndAsync(ct);
            using var klok = CancellationTokenSource.CreateLinkedTokenSource(ct);
            klok.CancelAfter(MaxDuur);
            try { await proces.WaitForExitAsync(klok.Token); }
            catch (OperationCanceledException)
            {
                try { proces.Kill(true); } catch { /* al gestopt */ }
                logger.LogWarning("MppConverter stopte niet binnen {Sec} s.", MaxDuur.TotalSeconds);
                return (null, Weg(uitvoer, "Het omzetten van het .mpp-bestand duurde te lang. Bewaar het in MS Project als XML en kies dat bestand."));
            }

            var reden = (await fout).Trim();
            if (proces.ExitCode != 0 || !File.Exists(uitvoer))
            {
                logger.LogWarning("MppConverter gaf code {Code}: {Reden}", proces.ExitCode, reden);
                return (null, Weg(uitvoer, proces.ExitCode == 2
                    ? "Dit .mpp-bestand kon niet gelezen worden (beschadigd, beveiligd met een wachtwoord of een te oude versie). Bewaar het in MS Project als XML en kies dat bestand."
                    : "Het omzetten van het .mpp-bestand is mislukt. Bewaar het in MS Project als XML en kies dat bestand."));
            }
            return (uitvoer, null);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Omzetten van een .mpp-bestand mislukt.");
            return (null, Weg(uitvoer, "Het omzetten van het .mpp-bestand is mislukt. Bewaar het in MS Project als XML en kies dat bestand."));
        }
        finally
        {
            try { File.Delete(invoer); } catch { /* tijdelijk bestand */ }
        }
    }

    private static string Weg(string pad, string melding)
    {
        try { if (File.Exists(pad)) File.Delete(pad); } catch { /* tijdelijk bestand */ }
        return melding;
    }

    /// <summary>
    /// De dotnet-host van de runtime waarop de app zelf draait (onder IIS is het eigen proces w3wp, niet dotnet):
    /// <c>…\dotnet\shared\Microsoft.NETCore.App\8.0.x\</c> → <c>…\dotnet\dotnet(.exe)</c>; anders "dotnet" uit het PATH.
    /// </summary>
    private static string DotnetHost()
    {
        var exe = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "dotnet.exe" : "dotnet";
        try
        {
            var runtime = RuntimeEnvironment.GetRuntimeDirectory().TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var root = Directory.GetParent(runtime)?.Parent?.Parent?.FullName;
            if (root != null && File.Exists(Path.Combine(root, exe))) return Path.Combine(root, exe);
        }
        catch { /* val terug op het PATH */ }
        return exe;
    }
}
