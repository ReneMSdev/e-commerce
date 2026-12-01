using Microsoft.EntityFrameworkCore;
using QuickCart.Api.Contracts;
using QuickCart.Api.Data;

namespace QuickCart.Api.Services;

public interface ICartService
{
    Task<CartResponse> GetAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Sets (not adds) a quantity; 0 removes the item. Null if the product doesn't exist.</summary>
    Task<CartResponse?> SetQuantityAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken);
}

public class CartService(AppDbContext db, TimeProvider clock) : ICartService
{
    public async Task<CartResponse> GetAsync(Guid userId, CancellationToken cancellationToken)
    {
        var items = await db.CartItems.AsNoTracking()
            .Where(i => i.UserId == userId)
            .OrderBy(i => i.AddedAt).ThenBy(i => i.ProductId)
            .Select(i => new CartItemResponse(i.ProductId, i.Quantity))
            .ToListAsync(cancellationToken);
        return new CartResponse(items);
    }

    public async Task<CartResponse?> SetQuantityAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken)
    {
        if (!await db.Products.AnyAsync(p => p.Id == productId, cancellationToken))
        {
            return null;
        }

        if (quantity == 0)
        {
            await db.CartItems.Where(i => i.UserId == userId && i.ProductId == productId).ExecuteDeleteAsync(cancellationToken);
        }
        else
        {
            // One statement, so two requests for the same item can't both insert.
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO cart_items (user_id, product_id, quantity, added_at)
                VALUES ({userId}, {productId}, {quantity}, {clock.GetUtcNow()})
                ON CONFLICT (user_id, product_id) DO UPDATE SET quantity = EXCLUDED.quantity
                """, cancellationToken);
        }

        return await GetAsync(userId, cancellationToken);
    }
}
