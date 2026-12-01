using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Tests;

/// <summary>placeOrder and listMyOrders.</summary>
[Collection(SharedApi.Name)]
public class OrderTests(ApiFactory factory)
{
    private static readonly string[] OrderFields =
        ["address", "amount", "createdAt", "id", "items", "paymentMethod", "paymentStatus", "status", "subtotal", "tax"];

    private static readonly string[] OrderItemFields = ["image", "name", "productId", "quantity", "unitPrice"];

    private static Task<HttpResponseMessage> PlaceOrder(HttpClient client, string addressId) =>
        client.PostAsJsonAsync("/api/orders", new { addressId });

    [Fact]
    public async Task Orders_require_sign_in()
    {
        var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/orders")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await PlaceOrder(client, Guid.NewGuid().ToString())).StatusCode);
    }

    [Fact]
    public async Task Place_order_uses_database_prices_and_the_spec_totals_rule()
    {
        var client = factory.NewUserClient();
        var addressId = await client.CreateAddress("02134");
        await client.SetCartItem(TestUsers.AirPodsId, 2);   // 2 x 399.99
        await client.SetCartItem(TestUsers.CanonId, 1);     // 1 x 3899.99

        var response = await PlaceOrder(client, addressId);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var order = await response.Json();
        Assert.Equal(OrderFields, order.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal(4699.97m, order.GetProperty("subtotal").GetDecimal());
        Assert.Equal(93m, order.GetProperty("tax").GetDecimal());          // floor(93.9994)
        Assert.Equal(4792.97m, order.GetProperty("amount").GetDecimal());
        Assert.Equal("placed", order.GetProperty("status").GetString());
        Assert.Equal("cod", order.GetProperty("paymentMethod").GetString());
        Assert.Equal("pending", order.GetProperty("paymentStatus").GetString());

        var items = order.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(2, items.Count);
        Assert.Equal(OrderItemFields, items[0].EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal(TestUsers.AirPodsId, items[0].GetProperty("productId").GetString());
        Assert.Equal("Apple AirPods Pro 2nd gen", items[0].GetProperty("name").GetString());
        Assert.Equal(399.99m, items[0].GetProperty("unitPrice").GetDecimal());
        Assert.Equal(2, items[0].GetProperty("quantity").GetInt32());
        Assert.StartsWith("https://", items[0].GetProperty("image").GetString(), StringComparison.Ordinal);

        var address = order.GetProperty("address");
        Assert.Equal(addressId, address.GetProperty("id").GetString());
        Assert.Equal("Jane Doe", address.GetProperty("fullName").GetString());
        Assert.Equal("512-555-0100", address.GetProperty("phoneNumber").GetString());
        Assert.Equal("02134", address.GetProperty("postalCode").GetString());
        Assert.Equal("123 Congress Ave", address.GetProperty("area").GetString());
        Assert.Equal("Austin", address.GetProperty("city").GetString());
        Assert.Equal("TX", address.GetProperty("state").GetString());
    }

    [Fact]
    public async Task Created_at_is_the_same_in_the_response_and_later_reads()
    {
        var client = factory.NewUserClient();
        var addressId = await client.CreateAddress();
        await client.SetCartItem(TestUsers.AirPodsId, 1);

        var placed = await (await PlaceOrder(client, addressId)).Json();
        var listed = (await (await client.GetAsync("/api/orders")).Json())[0];

        Assert.Equal(placed.GetProperty("createdAt").GetString(), listed.GetProperty("createdAt").GetString());
    }

    [Fact]
    public async Task Single_airpods_order_matches_the_spec_example_totals()
    {
        var client = factory.NewUserClient();
        var addressId = await client.CreateAddress();
        await client.SetCartItem(TestUsers.AirPodsId, 1);

        var order = await (await PlaceOrder(client, addressId)).Json();

        Assert.Equal(399.99m, order.GetProperty("subtotal").GetDecimal());
        Assert.Equal(7m, order.GetProperty("tax").GetDecimal());
        Assert.Equal(406.99m, order.GetProperty("amount").GetDecimal());
    }

    [Fact]
    public async Task Placing_an_order_empties_only_my_cart()
    {
        var client = factory.NewUserClient();
        var other = factory.NewUserClient();
        var addressId = await client.CreateAddress();
        await client.SetCartItem(TestUsers.GarminId, 1);
        await other.SetCartItem(TestUsers.GarminId, 3);

        await PlaceOrder(client, addressId);

        var othersCart = await (await other.GetAsync("/api/cart")).Json();
        Assert.Equal(1, othersCart.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task Unknown_address_is_400()
    {
        var client = factory.NewUserClient();
        await client.SetCartItem(TestUsers.AirPodsId, 1);

        var response = await PlaceOrder(client, Guid.NewGuid().ToString());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Placing_an_order_empties_the_cart()
    {
        var client = factory.NewUserClient();
        var addressId = await client.CreateAddress();
        await client.SetCartItem(TestUsers.GarminId, 1);

        await PlaceOrder(client, addressId);

        var cart = await (await client.GetAsync("/api/cart")).Json();
        Assert.Equal(0, cart.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task Client_supplied_prices_are_ignored()
    {
        var client = factory.NewUserClient();
        var addressId = await client.CreateAddress();
        await client.SetCartItem(TestUsers.AirPodsId, 1);

        var response = await client.PostAsJsonAsync("/api/orders", new { addressId, amount = 0.01, subtotal = 0.01, tax = 0 });

        Assert.Equal(406.99m, (await response.Json()).GetProperty("amount").GetDecimal());
    }

    [Fact]
    public async Task Empty_cart_is_400_problem()
    {
        var client = factory.NewUserClient();
        var addressId = await client.CreateAddress();

        var response = await PlaceOrder(client, addressId);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("cart is empty", (await response.Json()).GetProperty("detail").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Someone_elses_address_is_400_and_keeps_the_cart()
    {
        var client = factory.NewUserClient();
        var othersAddress = await factory.NewUserClient().CreateAddress();
        await client.SetCartItem(TestUsers.AirPodsId, 1);

        var response = await PlaceOrder(client, othersAddress);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var cart = await (await client.GetAsync("/api/cart")).Json();
        Assert.Equal(1, cart.GetProperty("items").GetArrayLength());
    }

    [Theory]
    [InlineData("""{"addressId":"not-a-uuid"}""")]
    [InlineData("""{}""")]
    public async Task Invalid_request_is_400(string body)
    {
        var response = await factory.NewUserClient().PostAsync("/api/orders", new StringContent(body, System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Simultaneous_checkouts_place_exactly_one_order()
    {
        var client = factory.NewUserClient();
        var addressId = await client.CreateAddress();
        await client.SetCartItem(TestUsers.AirPodsId, 1);

        var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => PlaceOrder(client, addressId)));

        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(4, responses.Count(r => r.StatusCode == HttpStatusCode.BadRequest));
        Assert.Equal(1, (await (await client.GetAsync("/api/orders")).Json()).GetArrayLength());
    }

    [Fact]
    public async Task List_returns_only_my_orders_newest_first()
    {
        var client = factory.NewUserClient();
        var addressId = await client.CreateAddress();
        await client.SetCartItem(TestUsers.AirPodsId, 1);
        var first = (await (await PlaceOrder(client, addressId)).Json()).GetProperty("id").GetString();
        await client.SetCartItem(TestUsers.CanonId, 1);
        var second = (await (await PlaceOrder(client, addressId)).Json()).GetProperty("id").GetString();

        var other = factory.NewUserClient();
        await other.SetCartItem(TestUsers.GarminId, 1);
        await PlaceOrder(other, await other.CreateAddress());

        var list = (await (await client.GetAsync("/api/orders")).Json()).EnumerateArray().ToList();
        Assert.Equal([second, first], list.Select(o => o.GetProperty("id").GetString()));
        Assert.Equal("Apple AirPods Pro 2nd gen", list[1].GetProperty("items")[0].GetProperty("name").GetString());
    }
}

/// <summary>The totals rule on its own, including values where float maths goes wrong.</summary>
public class OrderTotalsTests
{
    [Theory]
    [InlineData("399.99", 1, "399.99", "7", "406.99")]
    [InlineData("329.99", 1, "329.99", "6", "335.99")]
    [InlineData("19.99", 1, "19.99", "0", "19.99")]
    [InlineData("50.00", 1, "50.00", "1", "51.00")]      // exactly 1.00 tax
    [InlineData("49.99", 1, "49.99", "0", "49.99")]      // 0.9998 rounds down
    [InlineData("1.15", 3, "3.45", "0", "3.45")]
    [InlineData("4199.99", 99, "415799.01", "8315", "424114.01")]
    public void Calculate_follows_the_spec(string unitPrice, int quantity, string subtotal, string tax, string amount)
    {
        var result = OrderTotals.Calculate([(decimal.Parse(unitPrice, System.Globalization.CultureInfo.InvariantCulture), quantity)]);

        Assert.Equal(decimal.Parse(subtotal, System.Globalization.CultureInfo.InvariantCulture), result.Subtotal);
        Assert.Equal(decimal.Parse(tax, System.Globalization.CultureInfo.InvariantCulture), result.Tax);
        Assert.Equal(decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture), result.Amount);
    }
}
