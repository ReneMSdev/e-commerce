using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using QuickCart.Api.Auth;

namespace QuickCart.Api.Tests;

/// <summary>Seller endpoints (listSellerProducts, createProduct, listSellerOrders, createUploadSignature).</summary>
[Collection(SellerApi.Name)]
public class SellerTests(SellerApiFactory factory)
{
    private const string Image = "https://res.cloudinary.com/test-cloud/image/upload/v1/quickcart/products/a.png";

    private static object Product(string name = "Test Camera", decimal price = 19.99m, decimal offerPrice = 14.99m, string category = "Camera", string[]? images = null) =>
        new { name, description = "A product made by a test", category, price, offerPrice, images = images ?? [Image] };

    private HttpClient Seller() => factory.NewUserClient(TokenClaims.SellerRole);

    private static async Task<string> CreateProduct(HttpClient seller, string name = "Test Camera")
    {
        var response = await seller.PostAsJsonAsync("/api/seller/products", Product(name));
        response.EnsureSuccessStatusCode();
        return (await response.Json()).GetProperty("id").GetString()!;
    }

    [Theory]
    [InlineData("GET", "/api/seller/products")]
    [InlineData("POST", "/api/seller/products")]
    [InlineData("GET", "/api/seller/orders")]
    [InlineData("POST", "/api/seller/uploads/signature")]
    public async Task Seller_endpoints_need_sign_in_and_the_seller_role(string method, string path)
    {
        HttpRequestMessage Request() => new(new HttpMethod(method), path) { Content = method == "POST" ? JsonContent.Create(Product()) : null };

        var anonymous = await factory.CreateClient().SendAsync(Request());
        var customer = await factory.NewUserClient().SendAsync(Request());
        var seller = await Seller().SendAsync(Request());

        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, customer.StatusCode);
        Assert.Equal("application/problem+json", customer.Content.Headers.ContentType?.MediaType);
        Assert.True(seller.IsSuccessStatusCode, $"seller got {(int)seller.StatusCode}");
    }

    [Fact]
    public async Task Created_product_is_201_and_appears_in_the_store_and_the_sellers_list()
    {
        var seller = Seller();

        var response = await seller.PostAsJsonAsync("/api/seller/products", Product("  Trimmed Camera  ", 1999.99m, 1499.5m));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var product = await response.Json();
        var id = product.GetProperty("id").GetString();
        Assert.Equal(["category", "createdAt", "description", "id", "images", "name", "offerPrice", "price"], product.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal("Trimmed Camera", product.GetProperty("name").GetString());
        Assert.Equal(1499.5m, product.GetProperty("offerPrice").GetDecimal());

        var store = await (await factory.CreateClient().GetAsync("/api/products")).Json();
        Assert.Equal(id, store[0].GetProperty("id").GetString());   // newest first
        Assert.Equal(HttpStatusCode.OK, (await factory.CreateClient().GetAsync($"/api/products/{id}")).StatusCode);
        var mine = await (await seller.GetAsync("/api/seller/products")).Json();
        Assert.Equal([id], mine.EnumerateArray().Select(p => p.GetProperty("id").GetString()));
    }

    [Fact]
    public async Task Sellers_see_only_their_own_products()
    {
        var alice = Seller();
        var bob = Seller();
        var alicesProduct = await CreateProduct(alice, "Alice's");
        await CreateProduct(bob, "Bob's");

        var list = await (await alice.GetAsync("/api/seller/products")).Json();

        Assert.Equal([alicesProduct], list.EnumerateArray().Select(p => p.GetProperty("id").GetString()));
    }

    public static TheoryData<string, object> InvalidProducts => new()
    {
        { "offerPrice above price", Product(price: 10m, offerPrice: 10.01m) },
        { "three decimals", Product(price: 10.005m, offerPrice: 5m) },
        { "negative price", Product(price: -1m, offerPrice: -2m) },
        { "price over max", Product(price: 100_000_000m, offerPrice: 1m) },
        { "no images", Product(images: []) },
        { "five images", Product(images: [Image, Image, Image, Image, Image]) },
        { "http image", Product(images: ["http://res.cloudinary.com/test-cloud/a.png"]) },
        { "image on another host", Product(images: ["https://evil.example/a.png"]) },
        { "image that isn't a URL", Product(images: ["not a url"]) },
        { "blank name", Product(name: "   ") },
        { "unknown category", Product(category: "Toaster") },
        { "lowercase category", Product(category: "camera") },
        { "name too long", Product(name: new string('n', 201)) },
        { "NUL in name", Product(name: "Bad\u0000Name") },
        { "image on another Cloudinary account", Product(images: ["https://res.cloudinary.com/attacker-cloud/image/upload/v1/x.png"]) },
        { "Cloudinary fetch URL", Product(images: ["https://res.cloudinary.com/test-cloud/image/fetch/https://evil.example/x.png"]) },
        { "image URL over 2000 characters", Product(images: ["https://res.cloudinary.com/test-cloud/image/upload/" + new string('a', 2000)]) },
        { "missing fields", new { name = "Only a name" } },
    };

    [Theory]
    [MemberData(nameof(InvalidProducts))]
    public async Task Invalid_product_is_400_and_not_saved(string reason, object product)
    {
        var seller = Seller();

        var response = await seller.PostAsJsonAsync("/api/seller/products", product);

        Assert.True(response.StatusCode == HttpStatusCode.BadRequest, $"{reason}: got {(int)response.StatusCode}");
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(0, (await (await seller.GetAsync("/api/seller/products")).Json()).GetArrayLength());
    }

    [Fact]
    public async Task Product_with_a_dev_only_image_host_is_rejected_outside_development()
    {
        var product = new { name = "X", description = "Y", category = "Camera", price = 1m, offerPrice = 1m, images = new[] { "https://raw.githubusercontent.com/a.png" } };

        var response = await factory.NewUserClient(TokenClaims.SellerRole).PostAsJsonAsync("/api/seller/products", product);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Description_may_contain_line_breaks()
    {
        var product = new { name = "Multi-line", description = "Line one\nLine two\r\n\tIndented", category = "Camera", price = 1m, offerPrice = 1m, images = new[] { Image } };

        var response = await Seller().PostAsJsonAsync("/api/seller/products", product);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Order_over_the_maximum_total_is_400_not_500()
    {
        var seller = Seller();
        var expensive = await (await seller.PostAsJsonAsync("/api/seller/products", Product("Very expensive", 99_999_999.99m, 99_999_999.99m))).Json();
        var customer = factory.NewUserClient();
        var addressId = await customer.CreateAddress();
        await customer.SetCartItem(expensive.GetProperty("id").GetString()!, 2);

        var response = await customer.PostAsJsonAsync("/api/orders", new { addressId });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("maximum", (await response.Json()).GetProperty("detail").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Numeric_category_is_400()
    {
        var body = """{"name":"X","description":"Y","category":2,"price":1,"offerPrice":1,"images":["https://res.cloudinary.com/x.png"]}""";

        var response = await Seller().PostAsync("/api/seller/products", new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Seller_orders_contain_orders_with_their_products_returned_whole()
    {
        var alice = Seller();
        var bob = Seller();
        var alicesProduct = await CreateProduct(alice, "Alice's lens");
        await CreateProduct(bob, "Bob's tripod");

        var customer = factory.NewUserClient();
        var addressId = await customer.CreateAddress();
        await customer.SetCartItem(alicesProduct, 2);
        await customer.SetCartItem(TestUsers.AirPodsId, 1);   // starter catalog, no seller
        var order = await (await customer.PostAsJsonAsync("/api/orders", new { addressId })).Json();

        var alicesOrders = await (await alice.GetAsync("/api/seller/orders")).Json();
        var bobsOrders = await (await bob.GetAsync("/api/seller/orders")).Json();

        var only = Assert.Single(alicesOrders.EnumerateArray());
        Assert.Equal(order.GetProperty("id").GetString(), only.GetProperty("id").GetString());
        Assert.Equal(2, only.GetProperty("items").GetArrayLength());   // whole order, including the other item
        Assert.Equal(0, bobsOrders.GetArrayLength());
    }

    [Fact]
    public async Task Upload_signature_is_cloudinarys_sha1_of_folder_and_timestamp()
    {
        var response = await Seller().PostAsync("/api/seller/uploads/signature", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Json();
        Assert.Equal(["apiKey", "cloudName", "folder", "signature", "timestamp"], body.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal(SellerApiFactory.CloudName, body.GetProperty("cloudName").GetString());
        Assert.Equal(SellerApiFactory.CloudinaryKey, body.GetProperty("apiKey").GetString());
        var timestamp = body.GetProperty("timestamp").GetInt64();
        Assert.InRange(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - timestamp, 0, 60);
        var folder = body.GetProperty("folder").GetString();
        // Independent recomputation of Cloudinary's scheme: sha1("folder=...&timestamp=..." + secret).
#pragma warning disable CA5350
        var expected = Convert.ToHexStringLower(SHA1.HashData(Encoding.UTF8.GetBytes(
            $"folder={folder}&timestamp={timestamp.ToString(CultureInfo.InvariantCulture)}{SellerApiFactory.CloudinarySecret}")));
#pragma warning restore CA5350
        Assert.Equal(expected, body.GetProperty("signature").GetString());
        Assert.DoesNotContain(SellerApiFactory.CloudinarySecret, await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }
}

/// <summary>Uploads without Cloudinary configured (the shared API has none).</summary>
[Collection(SharedApi.Name)]
public class UploadsNotConfiguredTests(ApiFactory factory)
{
    [Fact]
    public async Task Upload_signature_is_503_problem_when_cloudinary_is_not_configured()
    {
        var response = await factory.NewUserClient(TokenClaims.SellerRole).PostAsync("/api/seller/uploads/signature", null);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
