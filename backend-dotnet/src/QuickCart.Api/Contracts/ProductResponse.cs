using QuickCart.Api.Domain;

namespace QuickCart.Api.Contracts;

/// <summary>The Product schema in api-spec/openapi.yaml.</summary>
public record ProductResponse(
    Guid Id,
    string Name,
    string Description,
    Category Category,
    decimal Price,
    decimal OfferPrice,
    IReadOnlyList<string> Images,
    DateTimeOffset CreatedAt)
{
    public static ProductResponse From(Product product) => new(
        product.Id,
        product.Name,
        product.Description,
        product.Category,
        product.Price,
        product.OfferPrice,
        product.Images,
        product.CreatedAt);
}
