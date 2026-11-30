using System.Net;
using System.Text.Json;

namespace QuickCart.Api.Tests;

/// <summary>Checks the products and health endpoints against api-spec/openapi.yaml.</summary>
[Collection(SharedApi.Name)]
public class ProductsEndpointTests(ApiFactory factory)
{
    private const string AirPodsId = "3f6c1a52-8b1e-4d6a-9c2f-1a7e5b9d0c11";

    private static readonly string[] ProductFields =
        ["category", "createdAt", "description", "id", "images", "name", "offerPrice", "price"];

    private readonly HttpClient _client = factory.CreateClient();

    private static async Task<JsonElement> ReadJson(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

    [Fact]
    public async Task Health_returns_ok()
    {
        var response = await _client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("ok", (await ReadJson(response)).GetProperty("status").GetString());
    }

    [Fact]
    public async Task List_returns_all_seeded_products_newest_first_with_spec_fields()
    {
        var response = await _client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = (await ReadJson(response)).EnumerateArray().ToList();
        Assert.Equal(10, products.Count);

        foreach (var product in products)
        {
            Assert.Equal(ProductFields, product.EnumerateObject().Select(p => p.Name).Order());
        }

        var createdAt = products.Select(p => p.GetProperty("createdAt").GetDateTimeOffset()).ToList();
        Assert.Equal(createdAt.OrderByDescending(d => d), createdAt);
        Assert.Equal("ASUS ROG Zephyrus G16", products[0].GetProperty("name").GetString());
    }

    [Fact]
    public async Task List_filters_by_category()
    {
        var response = await _client.GetAsync("/api/products?category=Watch");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var product = Assert.Single((await ReadJson(response)).EnumerateArray());
        Assert.Equal("Garmin Venu 2", product.GetProperty("name").GetString());
        Assert.Equal("Watch", product.GetProperty("category").GetString());
    }

    [Theory]
    [InlineData("Foo")]
    [InlineData("2")]
    [InlineData("watch")]
    [InlineData("")]
    [InlineData("Watch&category=Laptop")]
    public async Task List_rejects_invalid_category_with_problem_details(string category)
    {
        var response = await _client.GetAsync($"/api/products?category={category}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await ReadJson(response);
        Assert.Equal(400, problem.GetProperty("status").GetInt32());
        Assert.True(problem.GetProperty("errors").TryGetProperty("category", out _));
    }

    [Fact]
    public async Task Get_returns_the_product()
    {
        var response = await _client.GetAsync($"/api/products/{AirPodsId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var product = await ReadJson(response);
        Assert.Equal(AirPodsId, product.GetProperty("id").GetString());
        Assert.Equal("Apple AirPods Pro 2nd gen", product.GetProperty("name").GetString());
        Assert.Equal("Earphone", product.GetProperty("category").GetString());
        Assert.Equal(499.99m, product.GetProperty("price").GetDecimal());
        Assert.Equal(399.99m, product.GetProperty("offerPrice").GetDecimal());
        Assert.Equal(4, product.GetProperty("images").GetArrayLength());
        Assert.Equal(new DateTimeOffset(2025, 2, 4, 11, 7, 16, TimeSpan.Zero), product.GetProperty("createdAt").GetDateTimeOffset());
    }

    [Fact]
    public async Task Every_product_has_valid_spec_values()
    {
        var products = (await ReadJson(await _client.GetAsync("/api/products"))).EnumerateArray().ToList();

        foreach (var product in products)
        {
            var price = product.GetProperty("price").GetDecimal();
            var offerPrice = product.GetProperty("offerPrice").GetDecimal();
            Assert.InRange(offerPrice, 0m, price);
            Assert.Equal(decimal.Round(price, 2), price);
            Assert.Equal(decimal.Round(offerPrice, 2), offerPrice);
            Assert.InRange(product.GetProperty("images").GetArrayLength(), 1, 4);
            Assert.True(Guid.TryParse(product.GetProperty("id").GetString(), out _));
            Assert.Equal(TimeSpan.Zero, product.GetProperty("createdAt").GetDateTimeOffset().Offset);
        }
    }

    [Fact]
    public async Task Money_is_written_as_plain_decimals()
    {
        var body = await _client.GetStringAsync("/api/products/8de13a7f-1cac-59d9-9b54-4a8124ca6ce3");

        Assert.Contains("\"price\":4199.99", body, StringComparison.Ordinal);
        Assert.Contains("\"offerPrice\":3899.99", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Get_with_malformed_id_is_400()
    {
        var response = await _client.GetAsync("/api/products/not-a-uuid");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Get_with_unknown_id_is_404()
    {
        var response = await _client.GetAsync("/api/products/00000000-0000-4000-8000-000000000000");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(404, (await ReadJson(response)).GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Cors_allows_the_frontend_origin_only()
    {
        using var allowed = new HttpRequestMessage(HttpMethod.Get, "/api/products");
        allowed.Headers.Add("Origin", ApiFactory.AllowedOrigin);
        using var other = new HttpRequestMessage(HttpMethod.Get, "/api/products");
        other.Headers.Add("Origin", "http://evil.example");

        var allowedResponse = await _client.SendAsync(allowed);
        var otherResponse = await _client.SendAsync(other);

        Assert.Equal(ApiFactory.AllowedOrigin, Assert.Single(allowedResponse.Headers.GetValues("Access-Control-Allow-Origin")));
        Assert.False(otherResponse.Headers.Contains("Access-Control-Allow-Origin"));
    }
}
