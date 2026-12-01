namespace QuickCart.Api.Domain;

public class Product
{
    public Guid Id { get; set; }

    /// <summary>The user who listed it. Null for the starter catalog.</summary>
    public Guid? SellerId { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }

    public Category Category { get; set; }

    /// <summary>List price.</summary>
    public decimal Price { get; set; }

    /// <summary>The price customers pay. Never above <see cref="Price"/>.</summary>
    public decimal OfferPrice { get; set; }

    /// <summary>Image URLs (1 to 4); the first is the main image.</summary>
    public required string[] Images { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}

/// <summary>Limits from ProductInput in the spec.</summary>
public static class ProductLimits
{
    public const int Name = 200;
    public const int Description = 5000;
    public const int MinImages = 1;
    public const int MaxImages = 4;
    public const decimal MaxPrice = 99_999_999.99m;
}
