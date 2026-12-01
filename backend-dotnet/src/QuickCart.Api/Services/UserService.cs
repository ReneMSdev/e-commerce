using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuickCart.Api.Auth;
using QuickCart.Api.Contracts;
using QuickCart.Api.Data;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Services;

public interface IUserService
{
    /// <summary>
    /// Returns the local user for an authenticated principal, creating it on
    /// first sight and updating name, email and image when the token changes.
    /// </summary>
    Task<User> GetOrCreateAsync(ClaimsPrincipal principal, CancellationToken cancellationToken);
}

public class UserService(AppDbContext db, TimeProvider clock) : IUserService
{
    public async Task<User> GetOrCreateAsync(ClaimsPrincipal principal, CancellationToken cancellationToken)
    {
        var externalId = principal.FindFirstValue(TokenClaims.Subject)!;
        var email = principal.FindFirstValue(TokenClaims.Email)!;
        // sub and email lengths are validated with the token; name and image are trimmed to fit.
        var name = principal.FindFirstValue(TokenClaims.Name) is { Length: > 0 } n ? n : email;
        if (name.Length > UserLimits.Name) name = name[..UserLimits.Name];
        var imageUrl = principal.FindFirstValue(TokenClaims.Picture) is { Length: > 0 and <= UserLimits.ImageUrl } p ? p : null;

        var user = await db.Users.FirstOrDefaultAsync(u => u.ExternalId == externalId, cancellationToken);
        if (user is null)
        {
            user = new User
            {
                Id = Guid.NewGuid(),
                ExternalId = externalId,
                Name = name,
                Email = email,
                ImageUrl = imageUrl,
                CreatedAt = clock.GetUtcNowForDatabase(),
            };
            db.Users.Add(user);
            try
            {
                await db.SaveChangesAsync(cancellationToken);
                return user;
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                // Another request created this user at the same moment; use that row.
                db.Entry(user).State = EntityState.Detached;
                return await db.Users.SingleAsync(u => u.ExternalId == externalId, cancellationToken);
            }
        }

        if (user.Name != name || user.Email != email || user.ImageUrl != imageUrl)
        {
            user.Name = name;
            user.Email = email;
            user.ImageUrl = imageUrl;
            await db.SaveChangesAsync(cancellationToken);
        }

        return user;
    }
}
