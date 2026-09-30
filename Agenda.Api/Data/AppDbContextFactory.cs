using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Agenda.Api.Data;

public class AppDbContextFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(
        string[] args
    )
    {
        var diretorioAtual =
            Directory.GetCurrentDirectory();

        var diretorioApi =
            File.Exists(
                Path.Combine(
                    diretorioAtual,
                    "appsettings.json"
                )
            )
                ? diretorioAtual
                : Path.Combine(
                    diretorioAtual,
                    "Agenda.Api"
                );

        var configuration =
            new ConfigurationBuilder()
                .SetBasePath(diretorioApi)
                .AddJsonFile(
                    "appsettings.json",
                    optional: false
                )
                .AddJsonFile(
                    "appsettings.Development.json",
                    optional: true
                )
                .Build();

        var connectionString =
            configuration.GetConnectionString(
                "DefaultConnection"
            );

        if (
            string.IsNullOrWhiteSpace(
                connectionString
            )
        )
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' não encontrada."
            );
        }

        var optionsBuilder =
            new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseNpgsql(
            connectionString
        );

        return new AppDbContext(
            optionsBuilder.Options
        );
    }
}
