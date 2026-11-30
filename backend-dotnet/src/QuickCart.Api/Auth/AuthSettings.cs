namespace QuickCart.Api.Auth;

/// <summary>
/// The "Auth" config section. Set <see cref="Authority"/> to validate Clerk
/// session tokens. Without it, <see cref="DevSigningKey"/> enables locally
/// signed tokens for development and tests (never in production).
/// </summary>
public class AuthSettings
{
    public const string SectionName = "Auth";

    /// <summary>Clerk issuer URL, e.g. https://your-app.clerk.accounts.dev.</summary>
    public string? Authority { get; set; }

    /// <summary>
    /// Allowed values of Clerk's `azp` claim (the frontend origins). Empty means
    /// not checked.
    /// </summary>
    public string[] AuthorizedParties { get; set; } = [];

    /// <summary>Symmetric key (at least 32 bytes) for development tokens.</summary>
    public string? DevSigningKey { get; set; }

    public bool UsesClerk => !string.IsNullOrWhiteSpace(Authority);

    public bool UsesDevTokens => !UsesClerk && !string.IsNullOrWhiteSpace(DevSigningKey);
}

/// <summary>Token claims the API reads. Clerk's session token must be customized to include them.</summary>
public static class TokenClaims
{
    public const string Subject = "sub";
    public const string Name = "name";
    public const string Email = "email";
    public const string Picture = "picture";
    public const string Role = "role";

    public const string SellerRole = "seller";
}

public static class Policies
{
    public const string Seller = "Seller";
}
