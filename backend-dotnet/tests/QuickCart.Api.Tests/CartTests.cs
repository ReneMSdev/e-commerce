using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace QuickCart.Api.Tests;

/// <summary>getCart and setCartItem.</summary>
[Collection(SharedApi.Name)]
public class CartTests(ApiFactory factory)
{
    private static async Task<List<(string ProductId, int Quantity)>> Items(HttpResponseMessage response) =>
        (await response.Json()).GetProperty("items").EnumerateArray()
            .Select(i => (i.GetProperty("productId").GetString()!, i.GetProperty("quantity").GetInt32()))
            .ToList();

    [Fact]
    public async Task Cart_requires_sign_in()
    {
        var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/cart")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.SetCartItem(TestUsers.AirPodsId, 1)).StatusCode);
    }

    [Fact]
    public async Task New_user_has_an_empty_cart()
    {
        var response = await factory.NewUserClient().GetAsync("/api/cart");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(await Items(response));
    }

    [Fact]
    public async Task Set_adds_replaces_and_removes_items_in_order_added()
    {
        var client = factory.NewUserClient();

        await client.SetCartItem(TestUsers.CanonId, 1);
        await client.SetCartItem(TestUsers.AirPodsId, 2);
        var replaced = await client.SetCartItem(TestUsers.CanonId, 5);
        Assert.Equal([(TestUsers.CanonId, 5), (TestUsers.AirPodsId, 2)], await Items(replaced));

        var removed = await client.SetCartItem(TestUsers.CanonId, 0);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal([(TestUsers.AirPodsId, 2)], await Items(removed));
        Assert.Equal([(TestUsers.AirPodsId, 2)], await Items(await client.GetAsync("/api/cart")));
    }

    [Fact]
    public async Task Removing_an_item_not_in_the_cart_is_fine()
    {
        var response = await factory.NewUserClient().SetCartItem(TestUsers.GarminId, 0);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(await Items(response));
    }

    [Fact]
    public async Task Carts_are_per_user()
    {
        var alice = factory.NewUserClient();
        var bob = factory.NewUserClient();

        await alice.SetCartItem(TestUsers.AirPodsId, 3);

        Assert.Empty(await Items(await bob.GetAsync("/api/cart")));
    }

    [Fact]
    public async Task Removing_an_item_only_affects_my_cart()
    {
        var alice = factory.NewUserClient();
        var bob = factory.NewUserClient();
        await alice.SetCartItem(TestUsers.AirPodsId, 1);
        await bob.SetCartItem(TestUsers.AirPodsId, 4);

        await alice.SetCartItem(TestUsers.AirPodsId, 0);

        Assert.Equal([(TestUsers.AirPodsId, 4)], await Items(await bob.GetAsync("/api/cart")));
    }

    [Fact]
    public async Task Validation_errors_use_the_json_field_name()
    {
        var response = await factory.NewUserClient().SetCartItem(TestUsers.AirPodsId, 100);

        var errors = (await response.Json()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("quantity", out _), errors.ToString());
    }

    [Fact]
    public async Task Cart_change_waits_for_a_checkout_holding_the_users_lock()
    {
        var client = factory.NewUserClient();
        var userId = Guid.Parse((await (await client.GetAsync("/api/me")).Json()).GetProperty("id").GetString()!);
        // Change an item that's already in the cart: updating an existing row takes
        // no foreign-key lock on the user, so only the explicit user lock makes it wait.
        await client.SetCartItem(TestUsers.AirPodsId, 1);

        // Hold the same row lock a checkout holds.
        await using var connection = new Npgsql.NpgsqlConnection(factory.ConnectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        await using (var lockCommand = new Npgsql.NpgsqlCommand("SELECT 1 FROM users WHERE id = @id FOR UPDATE", connection, transaction))
        {
            lockCommand.Parameters.AddWithValue("id", userId);
            await lockCommand.ExecuteNonQueryAsync();
        }

        var change = client.SetCartItem(TestUsers.AirPodsId, 5);
        await Task.Delay(700);
        Assert.False(change.IsCompleted, "the cart change didn't wait for the lock");

        await transaction.CommitAsync();
        Assert.Equal(HttpStatusCode.OK, (await change).StatusCode);
    }

    [Fact]
    public async Task Unknown_product_is_404()
    {
        var response = await factory.NewUserClient().SetCartItem("00000000-0000-4000-8000-000000000000", 1);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("""{"quantity":-1}""")]
    [InlineData("""{"quantity":100}""")]
    [InlineData("""{"quantity":1.5}""")]
    [InlineData("""{"quantity":"2"}""")]
    [InlineData("""{}""")]
    public async Task Invalid_quantity_is_400_and_changes_nothing(string body)
    {
        var client = factory.NewUserClient();
        await client.SetCartItem(TestUsers.AirPodsId, 2);

        var response = await client.PutAsync($"/api/cart/items/{TestUsers.AirPodsId}", new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal([(TestUsers.AirPodsId, 2)], await Items(await client.GetAsync("/api/cart")));
    }

    [Fact]
    public async Task Malformed_product_id_is_400()
    {
        var response = await factory.NewUserClient().SetCartItem("not-a-uuid", 1);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Concurrent_sets_of_the_same_new_item_leave_one_line()
    {
        var client = factory.NewUserClient();

        var responses = await Task.WhenAll(Enumerable.Range(1, 8).Select(q => client.SetCartItem(TestUsers.AirPodsId, q)));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        var items = await Items(await client.GetAsync("/api/cart"));
        Assert.Single(items);
        Assert.InRange(items[0].Quantity, 1, 8);
    }

    [Fact]
    public async Task Max_quantity_99_is_allowed()
    {
        var response = await factory.NewUserClient().SetCartItem(TestUsers.AirPodsId, 99);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([(TestUsers.AirPodsId, 99)], await Items(response));
    }
}
