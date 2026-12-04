using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace EventApi.Data;

/// <summary>
/// Design-time factory for creating ApplicationDbContext during EF Core migrations.
/// Reads the password-free base connection string from appsettings.json and applies
/// POSTGRES_PASSWORD or ConnectionStrings__Default from environment variables.
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql(GetConnectionString());
        return new ApplicationDbContext(optionsBuilder.Options);
    }

    private static string GetConnectionString()
    {
        var directory = FindSettingsDirectory();
        var config = new ConfigurationBuilder()
            .SetBasePath(directory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.");

        var password = config["POSTGRES_PASSWORD"];
        if (!string.IsNullOrWhiteSpace(password))
        {
            var connectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString)
            {
                Password = password
            };
            connectionString = connectionStringBuilder.ConnectionString;
        }

        return connectionString;
    }

    private static string FindSettingsDirectory()
    {
        var dir = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(dir, "appsettings.json")))
        {
            var parent = Path.GetDirectoryName(dir);
            if (parent == null) break;
            dir = parent;
        }
        return dir;
    }
}