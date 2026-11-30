namespace QuickCart.Api.Domain;

/// <summary>
/// The local record of a Clerk user, created on their first authenticated
/// request. The seller role isn't stored: it's read from the token each time.
/// </summary>
public class User
{
    public Guid Id { get; set; }

    /// <summary>The token's `sub` claim (Clerk user ID).</summary>
    public required string ExternalId { get; set; }

    public required string Name { get; set; }

    public required string Email { get; set; }

    public string? ImageUrl { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}

/// <summary>Column sizes. A token's sub and email must fit (else 401); name and image are trimmed to fit.</summary>
public static class UserLimits
{
    public const int ExternalId = 200;
    public const int Name = 200;
    public const int Email = 320;
    public const int ImageUrl = 2000;
}
