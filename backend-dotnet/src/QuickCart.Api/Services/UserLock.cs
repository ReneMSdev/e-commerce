using Microsoft.EntityFrameworkCore;
using QuickCart.Api.Data;

namespace QuickCart.Api.Services;

/// <summary>
/// Serializes one user's cart changes and checkouts by locking their users row
/// (plain Postgres `SELECT ... FOR UPDATE`). Call inside a transaction; the
/// lock is released when it commits or rolls back.
/// </summary>
public static class UserLock
{
    public static async Task AcquireAsync(AppDbContext db, Guid userId, CancellationToken cancellationToken)
    {
        if (db.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException("UserLock needs an open transaction.");
        }

        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT 1 FROM users WHERE id = {userId} FOR UPDATE", cancellationToken);
    }
}
