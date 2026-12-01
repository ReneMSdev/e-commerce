using Microsoft.EntityFrameworkCore;
using QuickCart.Api.Contracts;
using QuickCart.Api.Data;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Services;

/// <summary>Either the placed order or the reason it couldn't be placed.</summary>
public record PlaceOrderResult(OrderResponse? Order, string? Error)
{
    public static PlaceOrderResult Failed(string error) => new(null, error);
}

public interface IOrderService
{
    Task<IReadOnlyList<OrderResponse>> ListAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Builds an order from the user's cart with current database prices,
    /// copies the address, and empties the cart, all in one transaction.
    /// </summary>
    Task<PlaceOrderResult> PlaceAsync(Guid userId, Guid addressId, CancellationToken cancellationToken);
}

public class OrderService(AppDbContext db, TimeProvider clock) : IOrderService
{
    public async Task<IReadOnlyList<OrderResponse>> ListAsync(Guid userId, CancellationToken cancellationToken)
    {
        var orders = await db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt).ThenBy(o => o.Id)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
        return orders.Select(OrderResponse.From).ToList();
    }

    public async Task<PlaceOrderResult> PlaceAsync(Guid userId, Guid addressId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        // Lock the user's row so simultaneous checkouts and cart changes run one
        // after the other: a second checkout then finds the cart already empty.
        await UserLock.AcquireAsync(db, userId, cancellationToken);

        var address = await db.Addresses.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId, cancellationToken);
        if (address is null)
        {
            return PlaceOrderResult.Failed("The address doesn't exist or isn't yours.");
        }

        var lines = await db.CartItems.AsNoTracking()
            .Where(i => i.UserId == userId)
            .OrderBy(i => i.AddedAt).ThenBy(i => i.ProductId)
            .Join(db.Products, item => item.ProductId, product => product.Id, (item, product) => new
            {
                product.Id,
                product.SellerId,
                product.Name,
                product.Images,
                product.OfferPrice,
                item.Quantity,
            })
            .ToListAsync(cancellationToken);
        if (lines.Count == 0)
        {
            return PlaceOrderResult.Failed("Your cart is empty.");
        }

        var (subtotal, tax, amount) = OrderTotals.Calculate(lines.Select(l => (l.OfferPrice, l.Quantity)));
        if (amount > OrderLimits.MaxAmount)
        {
            return PlaceOrderResult.Failed($"The order total is over the maximum of {OrderLimits.MaxAmount:0.00}.");
        }
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Items = lines.Select((line, index) => new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = line.Id,
                SellerId = line.SellerId,
                Name = line.Name,
                Image = line.Images[0],
                UnitPrice = line.OfferPrice,
                Quantity = line.Quantity,
                Position = index,
            }).ToList(),
            Subtotal = subtotal,
            Tax = tax,
            Amount = amount,
            Address = new ShippingAddress
            {
                AddressId = address.Id,
                FullName = address.FullName,
                PhoneNumber = address.PhoneNumber,
                PostalCode = address.PostalCode,
                Area = address.Area,
                City = address.City,
                State = address.State,
            },
            Status = OrderStatus.Placed,
            PaymentMethod = PaymentMethod.Cod,
            PaymentStatus = PaymentStatus.Pending,
            CreatedAt = clock.GetUtcNowForDatabase(),
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);
        await db.CartItems.Where(i => i.UserId == userId).ExecuteDeleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new PlaceOrderResult(OrderResponse.From(order), null);
    }
}
