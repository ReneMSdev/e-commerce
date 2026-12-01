namespace QuickCart.Api.Services;

/// <summary>The "Products" config section.</summary>
public class ProductSettings
{
    public const string SectionName = "Products";

    /// <summary>
    /// Hosts product image URLs may point at (https only). Production:
    /// res.cloudinary.com (and only the store's own account, see
    /// <see cref="ImageUrlPolicy"/>). The frontend's next.config.mjs must allow
    /// the same hosts.
    /// </summary>
    public string[] AllowedImageHosts { get; set; } = [];
}

/// <summary>Which product image URLs are accepted (the spec's ProductInput rules).</summary>
public class ImageUrlPolicy(ProductSettings products, CloudinarySettings cloudinary)
{
    public const int MaxLength = 2000;
    private const string CloudinaryHost = "res.cloudinary.com";

    public bool IsAllowed(string? url)
    {
        if (string.IsNullOrEmpty(url) || url.Length > MaxLength
            || !Uri.TryCreate(url, UriKind.Absolute, out var uri)
            // Only the canonical form: rejects stray whitespace, quotes, odd
            // casing or escaping, so what's stored is exactly what's checked.
            || uri.AbsoluteUri != url
            || uri.Scheme != Uri.UriSchemeHttps
            || !uri.IsDefaultPort
            || !string.IsNullOrEmpty(uri.UserInfo)
            || !products.AllowedImageHosts.Contains(uri.Host, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        if (string.Equals(uri.Host, CloudinaryHost, StringComparison.OrdinalIgnoreCase))
        {
            // The store's own account and plain uploads only: other accounts, and
            // image/fetch URLs (which proxy any remote image), are rejected.
            return cloudinary.CloudName is { Length: > 0 } cloud
                && uri.AbsolutePath.StartsWith($"/{cloud}/image/upload/", StringComparison.Ordinal);
        }

        return true;
    }
}
