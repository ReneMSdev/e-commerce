namespace QuickCart.Api.Services;

/// <summary>The "Products" config section.</summary>
public class ProductSettings
{
    public const string SectionName = "Products";

    /// <summary>
    /// Hosts product image URLs may point at (https only). Production: the
    /// store's Cloudinary (res.cloudinary.com). The frontend's next.config.mjs
    /// must allow the same hosts.
    /// </summary>
    public string[] AllowedImageHosts { get; set; } = [];

    public bool IsAllowedImageUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && uri.Scheme == Uri.UriSchemeHttps
        && string.IsNullOrEmpty(uri.UserInfo)
        && AllowedImageHosts.Contains(uri.Host, StringComparer.OrdinalIgnoreCase);
}
