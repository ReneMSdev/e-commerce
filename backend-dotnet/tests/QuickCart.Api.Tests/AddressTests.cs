using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace QuickCart.Api.Tests;

/// <summary>listAddresses and createAddress.</summary>
[Collection(SharedApi.Name)]
public class AddressTests(ApiFactory factory)
{
    private static readonly string[] AddressFields = ["area", "city", "fullName", "id", "phoneNumber", "postalCode", "state"];

    [Fact]
    public async Task Addresses_require_sign_in()
    {
        var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/addresses")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/addresses", TestUsers.NewAddress())).StatusCode);
    }

    [Fact]
    public async Task Create_returns_201_with_spec_fields_and_keeps_leading_zeros()
    {
        var response = await factory.NewUserClient().PostAsJsonAsync("/api/addresses", TestUsers.NewAddress("02134"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var address = await response.Json();
        Assert.Equal(AddressFields, address.EnumerateObject().Select(p => p.Name).Order());
        Assert.True(Guid.TryParse(address.GetProperty("id").GetString(), out _));
        Assert.Equal("02134", address.GetProperty("postalCode").GetString());
        Assert.Equal("Jane Doe", address.GetProperty("fullName").GetString());
    }

    [Fact]
    public async Task List_returns_only_my_addresses_oldest_first()
    {
        var mine = factory.NewUserClient();
        var other = factory.NewUserClient();
        var first = await mine.CreateAddress("10001");
        var second = await mine.CreateAddress("10002");
        await other.CreateAddress("99999");

        var list = (await (await mine.GetAsync("/api/addresses")).Json()).EnumerateArray().Select(a => a.GetProperty("id").GetString()).ToList();

        Assert.Equal([first, second], list);
    }

    [Fact]
    public async Task Missing_and_blank_fields_are_400_with_field_errors()
    {
        var response = await factory.NewUserClient().PostAsJsonAsync("/api/addresses", new { fullName = "   ", phoneNumber = "512" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await response.Json()).GetProperty("errors");
        foreach (var field in new[] { "FullName", "PostalCode", "Area", "City", "State" })
        {
            Assert.True(errors.EnumerateObject().Any(e => string.Equals(e.Name, field, StringComparison.OrdinalIgnoreCase)), $"no error for {field}");
        }
    }

    [Fact]
    public async Task Overlong_field_is_400()
    {
        var address = new { fullName = new string('a', 101), phoneNumber = "1", postalCode = "1", area = "1", city = "1", state = "1" };

        var response = await factory.NewUserClient().PostAsJsonAsync("/api/addresses", address);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Control_characters_are_400_not_500()
    {
        var address = new { fullName = "Jane\u0000Doe", phoneNumber = "1", postalCode = "1", area = "1", city = "A", state = "T" };

        var response = await factory.NewUserClient().PostAsJsonAsync("/api/addresses", address);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await response.Json()).GetProperty("errors").TryGetProperty("fullName", out _));
    }

    [Fact]
    public async Task Numeric_postal_code_is_400()
    {
        var body = """{"fullName":"J","phoneNumber":"1","postalCode":2134,"area":"1","city":"A","state":"T"}""";

        var response = await factory.NewUserClient().PostAsync("/api/addresses", new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Values_are_trimmed()
    {
        var address = new { fullName = "  Jane  ", phoneNumber = " 1 ", postalCode = " 02134 ", area = " 1 Main ", city = " Austin ", state = " TX " };

        var saved = await (await factory.NewUserClient().PostAsJsonAsync("/api/addresses", address)).Json();

        Assert.Equal("Jane", saved.GetProperty("fullName").GetString());
        Assert.Equal("02134", saved.GetProperty("postalCode").GetString());
        Assert.Equal(JsonValueKind.String, saved.GetProperty("city").ValueKind);
    }
}
