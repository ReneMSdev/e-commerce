using Microsoft.EntityFrameworkCore;
using QuickCart.Api.Contracts;
using QuickCart.Api.Data;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Services;

public interface ISellerService
{
    Task<IReadOnlyList<ProductResponse>> ListProductsAsync(Guid sellerId, CancellationToken cancellationToken);

    /// <summary>Lists a new product. The input must already be validated.</summary>
    Task<ProductResponse> CreateProductAsync(Guid sellerId, ProductInput input, CancellationToken cancellationToken);

    /// <summary>Orders containing at least one of the seller's products, returned whole, newest first.</summary>
    Task<IReadOnlyList<OrderResponse>> ListOrdersAsync(Guid sellerId, CancellationToken cancellationToken);
}

public class SellerService(AppDbContext db, TimeProvider clock) : ISellerService
{
    public async Task<IReadOnlyList<ProductResponse>> ListProductsAsync(Guid sellerId, CancellationToken cancellationToken)
    {
        var products = await db.Products.AsNoTracking()
            .Where(p => p.SellerId == sellerId)
            .OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id)
            .ToListAsync(cancellationToken);
        return products.Select(ProductResponse.From).ToList();
    }

    public async Task<ProductResponse> CreateProductAsync(Guid sellerId, ProductInput input, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            SellerId = sellerId,
            Name = input.Name!.Trim(),
            Description = input.Description!.Trim(),
            Category = input.GetCategory(),
            Price = input.Price!.Value,
            OfferPrice = input.OfferPrice!.Value,
            Images = [.. input.Images!],
            CreatedAt = clock.GetUtcNowForDatabase(),
        };
        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);
        return ProductResponse.From(product);
    }

    public async Task<IReadOnlyList<OrderResponse>> ListOrdersAsync(Guid sellerId, CancellationToken cancellationToken)
    {
        var orders = await db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.Items.Any(i => i.SellerId == sellerId))
            .OrderByDescending(o => o.CreatedAt).ThenBy(o => o.Id)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
        return orders.Select(OrderResponse.From).ToList();
    }
}
