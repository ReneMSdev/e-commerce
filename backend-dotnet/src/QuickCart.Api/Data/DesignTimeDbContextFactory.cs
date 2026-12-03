using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace QuickCart.Api.Data;

/// <summary>
/// Used by EF Core tools (<c>dotnet ef</c>) and migration bundles instead of the
/// app's startup code, so creating or applying migrations doesn't need the API's
/// runtime settings (auth, CORS). Must configure the context the same way as
/// <c>Program.cs</c>. The connection string comes from
/// <c>ConnectionStrings__Default</c>, else the local development database;
/// a bundle's <c>--connection</c> argument overrides it.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string LocalDevelopment =
        "Host=localhost;Port=5432;Database=quickcart;Username=quickcart;Password=quickcart_dev;GSS Encryption Mode=Disable";

    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Default") ?? LocalDevelopment;
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;
        return new AppDbContext(options);
    }
}
