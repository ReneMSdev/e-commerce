using QuickCart.Api.Services;

namespace QuickCart.Api.Tests;

/// <summary>Product image URL rules, including the bypasses found in the Phase 6 review.</summary>
public class ImageUrlPolicyTests
{
    private static readonly ImageUrlPolicy Policy = new(
        new ProductSettings { AllowedImageHosts = ["res.cloudinary.com", "raw.githubusercontent.com"] },
        new CloudinarySettings { CloudName = "store-cloud", ApiKey = "k", ApiSecret = "s" });

    private const string Valid = "https://res.cloudinary.com/store-cloud/image/upload/v1738667237/quickcart/products/abc.png";

    [Theory]
    [InlineData(Valid)]
    [InlineData("https://res.cloudinary.com/store-cloud/image/upload/w_400,h_400/quickcart/products/abc.webp")]
    [InlineData("https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/k4dafzhwhgcn5tnoylrw.webp")]
    public void Accepts_canonical_https_urls_on_allowed_hosts(string url)
    {
        Assert.True(Policy.IsAllowed(url));
    }

    [Theory]
    [InlineData("https://res.cloudinary.com/attacker-cloud/image/upload/v1/x.png")]          // another account
    [InlineData("https://res.cloudinary.com/store-cloud/image/fetch/https://evil.example/x.png")] // proxies any URL
    [InlineData("https://res.cloudinary.com/store-cloud/video/upload/v1/x.mp4")]              // not an image upload
    [InlineData("https://res.cloudinary.com/x.png")]
    [InlineData("http://res.cloudinary.com/store-cloud/image/upload/x.png")]                  // not https
    [InlineData("HTTPS://res.cloudinary.com/store-cloud/image/upload/x.png")]                 // not canonical
    [InlineData("https://RES.cloudinary.com/store-cloud/image/upload/x.png")]
    [InlineData("https://res.cloudinary.com:8443/store-cloud/image/upload/x.png")]            // port
    [InlineData("https://evil@res.cloudinary.com/store-cloud/image/upload/x.png")]            // userinfo
    [InlineData(" https://res.cloudinary.com/store-cloud/image/upload/x.png")]                // whitespace
    [InlineData("https://res.cloudinary.com/store-cloud/image/upload/x.png ")]
    [InlineData("https://res.cloudinary.com/store-cloud/image/upload/x\".png")]               // quote
    [InlineData("https://res.cloudinary.com.evil.example/store-cloud/image/upload/x.png")]
    [InlineData("https://evil.example/x.png")]
    [InlineData("data:image/png;base64,AAAA")]
    [InlineData("javascript:alert(1)")]
    [InlineData("//res.cloudinary.com/store-cloud/image/upload/x.png")]
    [InlineData("")]
    [InlineData(null)]
    public void Rejects_everything_else(string? url)
    {
        Assert.False(Policy.IsAllowed(url));
    }

    [Fact]
    public void Rejects_urls_over_2000_characters_and_accepts_2000()
    {
        var prefix = "https://res.cloudinary.com/store-cloud/image/upload/";
        var atLimit = prefix + new string('a', ImageUrlPolicy.MaxLength - prefix.Length);
        Assert.True(Policy.IsAllowed(atLimit));
        Assert.False(Policy.IsAllowed(atLimit + "a"));
    }

    [Fact]
    public void Cloudinary_urls_are_rejected_when_no_cloud_is_configured()
    {
        var unconfigured = new ImageUrlPolicy(new ProductSettings { AllowedImageHosts = ["res.cloudinary.com"] }, new CloudinarySettings());
        Assert.False(unconfigured.IsAllowed(Valid));
    }
}
