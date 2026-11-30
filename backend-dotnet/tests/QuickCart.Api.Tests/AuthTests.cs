using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using QuickCart.Api.Auth;

namespace QuickCart.Api.Tests;

/// <summary>Bearer-token auth, GET /api/me (getMe) and the Seller policy.</summary>
[Collection(SharedApi.Name)]
public class AuthTests(ApiFactory factory)
{
    private static readonly string[] MeFields = ["email", "id", "imageUrl", "isSeller", "name"];

    private static string NewSubject() => $"user_{Guid.NewGuid():N}";

    private static async Task<JsonElement> ReadJson(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

    private static async Task AssertUnauthorizedProblem(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(401, (await ReadJson(response)).GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Me_without_token_is_401_problem()
    {
        await AssertUnauthorizedProblem(await factory.CreateClient().GetAsync("/api/me"));
    }

    [Fact]
    public async Task Me_with_token_signed_by_another_key_is_401()
    {
        var forged = new DevTokenIssuer("some-other-key-0123456789-0123456789-0123456789").Issue(NewSubject(), "Eve", "eve@example.com", TokenClaims.SellerRole);
        await AssertUnauthorizedProblem(await factory.CreateClient(forged).GetAsync("/api/me"));
    }

    [Fact]
    public async Task Me_with_expired_token_is_401()
    {
        var expired = factory.Tokens.Issue(NewSubject(), "Old", "old@example.com", lifetime: TimeSpan.FromMinutes(-5));
        await AssertUnauthorizedProblem(await factory.CreateClient(expired).GetAsync("/api/me"));
    }

    [Fact]
    public async Task Me_with_wrong_issuer_is_401()
    {
        var token = factory.Tokens.Issue(NewSubject(), "Mallory", "m@example.com", issuer: "https://not-us.example");
        await AssertUnauthorizedProblem(await factory.CreateClient(token).GetAsync("/api/me"));
    }

    [Fact]
    public async Task Me_without_email_claim_is_401()
    {
        var token = factory.Tokens.Issue(NewSubject(), "No Email", email: null);
        await AssertUnauthorizedProblem(await factory.CreateClient(token).GetAsync("/api/me"));
    }

    [Fact]
    public async Task Me_creates_the_user_once_and_returns_spec_fields()
    {
        var client = factory.CreateClient(factory.Tokens.Issue(NewSubject(), "Jane Doe", "jane@example.com"));

        var first = await client.GetAsync("/api/me");
        var second = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var me = await ReadJson(first);
        Assert.Equal(MeFields, me.EnumerateObject().Select(p => p.Name).Order());
        Assert.True(Guid.TryParse(me.GetProperty("id").GetString(), out _));
        Assert.Equal("Jane Doe", me.GetProperty("name").GetString());
        Assert.Equal("jane@example.com", me.GetProperty("email").GetString());
        Assert.Equal(JsonValueKind.Null, me.GetProperty("imageUrl").ValueKind);
        Assert.False(me.GetProperty("isSeller").GetBoolean());
        Assert.Equal(me.GetProperty("id").GetString(), (await ReadJson(second)).GetProperty("id").GetString());
    }

    [Fact]
    public async Task Me_updates_the_profile_when_the_token_changes()
    {
        var subject = NewSubject();
        var before = await ReadJson(await factory.CreateClient(factory.Tokens.Issue(subject, "Old Name", "old@example.com")).GetAsync("/api/me"));

        var after = await ReadJson(await factory.CreateClient(
            factory.Tokens.Issue(subject, "New Name", "new@example.com", picture: "https://img.example/a.png")).GetAsync("/api/me"));

        Assert.Equal(before.GetProperty("id").GetString(), after.GetProperty("id").GetString());
        Assert.Equal("New Name", after.GetProperty("name").GetString());
        Assert.Equal("new@example.com", after.GetProperty("email").GetString());
        Assert.Equal("https://img.example/a.png", after.GetProperty("imageUrl").GetString());
    }

    [Fact]
    public async Task Me_trims_an_overlong_name_and_drops_an_overlong_image()
    {
        var token = factory.Tokens.Issue(NewSubject(), new string('n', 500), "long@example.com", picture: "https://img.example/" + new string('x', 3000));

        var response = await factory.CreateClient(token).GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var me = await ReadJson(response);
        Assert.Equal(200, me.GetProperty("name").GetString()!.Length);
        Assert.Equal(JsonValueKind.Null, me.GetProperty("imageUrl").ValueKind);
    }

    [Fact]
    public async Task Me_with_overlong_sub_is_401_not_500()
    {
        var token = factory.Tokens.Issue("user_" + new string('s', 300), "Long Sub", "sub@example.com");
        await AssertUnauthorizedProblem(await factory.CreateClient(token).GetAsync("/api/me"));
    }

    [Fact]
    public async Task Me_reports_seller_role_from_the_token()
    {
        var token = factory.Tokens.Issue(NewSubject(), "Sam Seller", "sam@example.com", TokenClaims.SellerRole);

        var me = await ReadJson(await factory.CreateClient(token).GetAsync("/api/me"));

        Assert.True(me.GetProperty("isSeller").GetBoolean());
    }

    [Fact]
    public async Task Concurrent_first_requests_create_a_single_user()
    {
        var token = factory.Tokens.Issue(NewSubject(), "Racer", "racer@example.com");

        var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => factory.CreateClient(token).GetAsync("/api/me")));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        var ids = await Task.WhenAll(responses.Select(async r => (await ReadJson(r)).GetProperty("id").GetString()));
        Assert.Single(ids.Distinct());
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("customer", false)]
    [InlineData("seller", true)]
    public async Task Seller_policy_requires_the_seller_role(string? role, bool allowed)
    {
        var claims = new List<Claim> { new(TokenClaims.Subject, "user_x"), new(TokenClaims.Email, "x@example.com") };
        if (role is not null) claims.Add(new Claim(TokenClaims.Role, role));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer"));

        var authorization = factory.Services.GetRequiredService<IAuthorizationService>();
        var result = await authorization.AuthorizeAsync(principal, Policies.Seller);

        Assert.Equal(allowed, result.Succeeded);
    }

    [Fact]
    public async Task Seller_policy_rejects_anonymous_users()
    {
        var authorization = factory.Services.GetRequiredService<IAuthorizationService>();
        var result = await authorization.AuthorizeAsync(new ClaimsPrincipal(new ClaimsIdentity()), Policies.Seller);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Dev_token_endpoint_is_404_outside_development()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/dev/token", new { role = "seller" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

/// <summary>The development sign-in endpoint (Development environment only).</summary>
public class DevSignInTests(DevelopmentApiFactory factory) : IClassFixture<DevelopmentApiFactory>
{
    private readonly DevelopmentApiFactory _factory = factory;

    [Theory]
    [InlineData("customer", false)]
    [InlineData("seller", true)]
    public async Task Dev_token_signs_in_as_demo_user(string role, bool isSeller)
    {
        var client = _factory.CreateClient();
        var issued = await client.PostAsJsonAsync("/api/dev/token", new { role });
        Assert.Equal(HttpStatusCode.OK, issued.StatusCode);
        var token = JsonDocument.Parse(await issued.Content.ReadAsStringAsync()).RootElement.GetProperty("token").GetString()!;

        var me = JsonDocument.Parse(await _factory.CreateClient(token).GetStringAsync("/api/me")).RootElement;

        Assert.Equal(isSeller, me.GetProperty("isSeller").GetBoolean());
    }

    [Fact]
    public async Task Dev_token_rejects_unknown_role()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/dev/token", new { role = "admin" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

/// <summary>Dev tokens must never be accepted in production.</summary>
public class AuthStartupGuardTests
{
    private sealed class ProductionWithDevKeyFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("ConnectionStrings:Default", "Host=unused");
            builder.UseSetting("Auth:DevSigningKey", ApiFactory.SigningKey);
        }
    }

    [Fact]
    public void Startup_fails_when_dev_tokens_are_configured_in_production()
    {
        using var factory = new ProductionWithDevKeyFactory();

        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
        Assert.Contains("only allowed in Development", error.Message, StringComparison.Ordinal);
    }

    private sealed class SettingsFactory(string environment, params (string Key, string Value)[] settings) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(environment);
            builder.UseSetting("ConnectionStrings:Default", "Host=unused");
            foreach (var (key, value) in settings) builder.UseSetting(key, value);
        }
    }

    [Fact]
    public void Startup_fails_with_a_short_dev_signing_key()
    {
        using var factory = new SettingsFactory("Testing", ("Auth:DevSigningKey", "too-short"));

        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
        Assert.Contains("at least 32 bytes", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Startup_fails_with_clerk_but_no_authorized_parties_outside_development()
    {
        using var factory = new SettingsFactory("Production", ("Auth:Authority", "https://example.clerk.accounts.dev"));

        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
        Assert.Contains("AuthorizedParties", error.Message, StringComparison.Ordinal);
    }
}
