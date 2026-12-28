using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TeknikServisSistemi.Persistence;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? TryReadConnectionStringFromDevSettings();

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection bulunamadi. ConnectionStrings__DefaultConnection veya appsettings.Development.json ayarlayin.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseMySQL(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }

    private static string? TryReadConnectionStringFromDevSettings()
    {
        var candidates = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), "src", "TeknikServisSistemi.Api", "appsettings.Development.json"),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "TeknikServisSistemi.Api", "appsettings.Development.json")
        };

        foreach (var path in candidates)
        {
            var fullPath = Path.GetFullPath(path);
            if (!File.Exists(fullPath))
                continue;

            using var doc = JsonDocument.Parse(File.ReadAllText(fullPath));
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                cs.TryGetProperty("DefaultConnection", out var conn))
            {
                return conn.GetString();
            }
        }

        return null;
    }
}
