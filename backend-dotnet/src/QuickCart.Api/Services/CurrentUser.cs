using System.Security.Claims;

namespace QuickCart.Api.Services;

public static class CurrentUserExtensions
{
    /// <summary>The signed-in user's local ID, creating the user record on first sight.</summary>
    public static async Task<Guid> GetUserIdAsync(this IUserService users, ClaimsPrincipal principal, CancellationToken cancellationToken) =>
        (await users.GetOrCreateAsync(principal, cancellationToken)).Id;
}
