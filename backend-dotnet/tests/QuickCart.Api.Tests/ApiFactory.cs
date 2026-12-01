using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using QuickCart.Api.Auth;
using Testcontainers.PostgreSql;

namespace QuickCart.Api.Tests;

/// <summary>
/// Runs the real API in memory against a throwaway Postgres container
/// (Testcontainers, so Docker must be running). Migrations, including the
/// seed data, are applied at startup. Auth uses development tokens signed
/// with <see cref="SigningKey"/>; <see cref="Tokens"/> issues them.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string AllowedOrigin = "http://localhost:3000";
    public const string SigningKey = "test-signing-key-0123456789-0123456789-0123456789";

    public DevTokenIssuer Tokens { get; } = new(SigningKey);

    /// <summary>The test database, for tests that need to act on it directly.</summary>
    public string ConnectionString => _postgres.GetConnectionString();

    protected virtual string EnvironmentName => "Testing";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public async Task InitializeAsync() => await _postgres.StartAsync();

    async Task IAsyncLifetime.DisposeAsync()
    {
        // Stop the API before the database it uses.
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(EnvironmentName);
        builder.UseSetting("ConnectionStrings:Default", _postgres.GetConnectionString());
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Cors:AllowedOrigins:0", AllowedOrigin);
        builder.UseSetting("Auth:DevSigningKey", SigningKey);
        ConfigureSettings(builder);
    }

    /// <summary>Extra settings for subclasses.</summary>
    protected virtual void ConfigureSettings(IWebHostBuilder builder)
    {
    }

    /// <summary>A client that sends the given bearer token.</summary>
    public HttpClient CreateClient(string token)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}

/// <summary>The same API in the Development environment (enables the dev sign-in endpoint).</summary>
public sealed class DevelopmentApiFactory : ApiFactory
{
    protected override string EnvironmentName => "Development";
}

[CollectionDefinition(Name)]
public sealed class SharedApi : ICollectionFixture<ApiFactory>
{
    public const string Name = "api";
}

/// <summary>
/// A separate API and database for tests that create products, so the shared
/// catalog tests keep exactly the 10 seeded products. Cloudinary is configured
/// with test values.
/// </summary>
public sealed class SellerApiFactory : ApiFactory
{
    public const string CloudName = "test-cloud";
    public const string CloudinaryKey = "123456789012345";
    public const string CloudinarySecret = "test-secret-abc";

    protected override void ConfigureSettings(IWebHostBuilder builder)
    {
        builder.UseSetting("Cloudinary:CloudName", CloudName);
        builder.UseSetting("Cloudinary:ApiKey", CloudinaryKey);
        builder.UseSetting("Cloudinary:ApiSecret", CloudinarySecret);
    }
}

[CollectionDefinition(Name)]
public sealed class SellerApi : ICollectionFixture<SellerApiFactory>
{
    public const string Name = "seller-api";
}
