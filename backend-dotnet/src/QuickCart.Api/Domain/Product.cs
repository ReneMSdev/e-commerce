namespace QuickCart.Api.Domain;

public class Product
{
    public Guid Id { get; set; }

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
