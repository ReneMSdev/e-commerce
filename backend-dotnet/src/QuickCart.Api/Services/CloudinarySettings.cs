using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace QuickCart.Api.Services;

/// <summary>The "Cloudinary" config section. All three keys are needed for uploads.</summary>
public class CloudinarySettings
{
    public const string SectionName = "Cloudinary";

    public string? CloudName { get; set; }

    public string? ApiKey { get; set; }

    /// <summary>Never sent to clients; only used to sign upload parameters.</summary>
    public string? ApiSecret { get; set; }

    public string Folder { get; set; } = "quickcart/products";

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(CloudName) && !string.IsNullOrWhiteSpace(ApiKey) && !string.IsNullOrWhiteSpace(ApiSecret);
}

/// <summary>Signs direct browser uploads (Cloudinary's signed upload: SHA-1 of the sorted parameters plus the API secret).</summary>
public static class CloudinarySigner
{
    public static string Sign(IReadOnlyDictionary<string, string> parameters, string apiSecret)
    {
        var toSign = string.Join('&', parameters.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => $"{p.Key}={p.Value}")) + apiSecret;
#pragma warning disable CA5350 // Cloudinary's signature scheme is defined as SHA-1.
        var hash = SHA1.HashData(Encoding.UTF8.GetBytes(toSign));
#pragma warning restore CA5350
        return Convert.ToHexStringLower(hash);
    }

    public static Dictionary<string, string> UploadParameters(string folder, long timestamp) => new()
    {
        ["folder"] = folder,
        ["timestamp"] = timestamp.ToString(CultureInfo.InvariantCulture),
    };
}
