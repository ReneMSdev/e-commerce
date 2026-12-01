using System.Net.Http.Json;
using System.Text.Json;

namespace QuickCart.Api.Tests;

/// <summary>Helpers for tests that act as a signed-in user. Each call makes a new user, so tests don't share carts or orders.</summary>
public static class TestUsers
{
    public const string AirPodsId = "3f6c1a52-8b1e-4d6a-9c2f-1a7e5b9d0c11";   // offerPrice 399.99
    public const string CanonId = "8de13a7f-1cac-59d9-9b54-4a8124ca6ce3";     // offerPrice 3899.99
    public const string GarminId = "43f724d6-6313-52a5-9e9a-d24b444e12ee";    // offerPrice 349.99

    public static HttpClient NewUserClient(this ApiFactory factory, string? role = null)
    {
        var subject = $"user_{Guid.NewGuid():N}";
        return factory.CreateClient(factory.Tokens.Issue(subject, "Test User", $"{subject}@example.com", role));
    }

    public static async Task<JsonElement> Json(this HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

    public static Task<HttpResponseMessage> SetCartItem(this HttpClient client, string productId, int quantity) =>
        client.PutAsJsonAsync($"/api/cart/items/{productId}", new { quantity });

    public static object NewAddress(string postalCode = "78701") => new
    {
        fullName = "Jane Doe",
        phoneNumber = "512-555-0100",
        postalCode,
        area = "123 Congress Ave",
        city = "Austin",
        state = "TX",
    };

    public static async Task<string> CreateAddress(this HttpClient client, string postalCode = "78701")
    {
        var response = await client.PostAsJsonAsync("/api/addresses", NewAddress(postalCode));
        response.EnsureSuccessStatusCode();
        return (await response.Json()).GetProperty("id").GetString()!;
    }
}
