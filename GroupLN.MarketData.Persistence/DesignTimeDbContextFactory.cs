using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GroupLN.MarketData.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MarketDataDbContext>
{
    public MarketDataDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MarketDataDbContext>();

        var connectionString = Environment.GetEnvironmentVariable("MARKETDATA_CONNECTION_STRING")
            ?? throw new InvalidOperationException("Zet de omgevingsvariabele MARKETDATA_CONNECTION_STRING voor je migraties uitvoert.");

        optionsBuilder.UseSqlServer(
            connectionString,
            sql =>
            {
                sql.MigrationsAssembly(typeof(MarketDataDbContext).Assembly.FullName);
                sql.UseNetTopologySuite();
            });

        return new MarketDataDbContext(optionsBuilder.Options);
    }
}
