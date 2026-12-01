namespace QuickCart.Api.Domain;

/// <summary>One product in a user's cart. Keyed by (UserId, ProductId).</summary>
public class CartItem
{
    public Guid UserId { get; set; }

    public Guid ProductId { get; set; }

    public int Quantity { get; set; }

    /// <summary>When the product was first added; keeps the cart's order stable.</summary>
    public DateTimeOffset AddedAt { get; set; }
}
