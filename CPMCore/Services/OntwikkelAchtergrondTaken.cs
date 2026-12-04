using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CPMCore.Services;

/// <summary>
/// Een ontwikkel-pc werkt op dezelfde database als de server: daar starten de eigen achtergrondtaken niet,
/// anders vertrekken er echte mails en lopen facturen, trajecten of synchronisaties dubbel.
/// Alleen de registratie als <see cref="IHostedService"/> verdwijnt; de diensten zelf blijven bestaan.
/// </summary>
public static class OntwikkelAchtergrondTaken
{
    /// <summary>Verwijdert elke achtergrondtaak uit <paramref name="eigenAssembly"/>; die van het framework blijven. Roep dit aan na alle registraties.</summary>
    public static void VerwijderAchtergrondTaken(this IServiceCollection services, Assembly eigenAssembly)
    {
        var eigen = services
            .Where(d => d.ServiceType == typeof(IHostedService)
                && (d.ImplementationType?.Assembly == eigenAssembly
                    || d.ImplementationFactory?.Method.DeclaringType?.Assembly == eigenAssembly))
            .ToList();

        foreach (var descriptor in eigen)
            services.Remove(descriptor);
    }
}
