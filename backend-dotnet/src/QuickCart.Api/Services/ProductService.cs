using Microsoft.EntityFrameworkCore;
using QuickCart.Api.Contracts;
using QuickCart.Api.Data;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Services;

public interface IProductService
{
    Task<IReadOnlyList<ProductResponse>> ListAsync(Category? category, CancellationToken cancellationToken);

    Task<ProductResponse?> GetAsync(Guid id, CancellationToken cancellationToken);
}

public class ProductService(AppDbContext db) : IProductService
{
    public async Task<IReadOnlyList<ProductResponse>> ListAsync(Category? category, CancellationToken cancellationToken)
    {
        var query = db.Products.AsNoTracking();
        if (category is not null)
        {
            query = query.Where(p => p.Category == category);
        }

        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .ThenBy(p => p.Id)
            .ToListAsync(cancellationToken);

        return products.Select(ProductResponse.From).ToList();
    }

    public async Task<ProductResponse?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        return product is null ? null : ProductResponse.From(product);
    }
}
