using CPMCore.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace ServiceCore.Tests;

public class OntwikkelAchtergrondTakenTests
{
    private sealed class DirecteTaak : BackgroundService
    {
        protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.CompletedTask;
    }

    private sealed class SingletonTaak : BackgroundService
    {
        protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.CompletedTask;
    }

    [Fact]
    public void Verwijdert_beide_registratievormen_en_houdt_de_dienst_zelf()
    {
        var services = new ServiceCollection();
        services.AddHostedService<DirecteTaak>();
        services.AddSingleton<SingletonTaak>();
        services.AddHostedService(sp => sp.GetRequiredService<SingletonTaak>());

        services.VerwijderAchtergrondTaken(typeof(DirecteTaak).Assembly);

        Assert.DoesNotContain(services, d => d.ServiceType == typeof(IHostedService));
        Assert.Contains(services, d => d.ServiceType == typeof(SingletonTaak));
    }

    [Fact]
    public void Laat_taken_van_een_andere_assembly_staan()
    {
        var services = new ServiceCollection();
        services.AddHostedService<DirecteTaak>();

        services.VerwijderAchtergrondTaken(typeof(BackgroundService).Assembly);

        Assert.Single(services, d => d.ServiceType == typeof(IHostedService));
    }
}
