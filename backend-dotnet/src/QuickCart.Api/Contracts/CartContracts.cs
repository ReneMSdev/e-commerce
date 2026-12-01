using System.ComponentModel.DataAnnotations;

namespace QuickCart.Api.Contracts;

/// <summary>The Cart schema.</summary>
public record CartResponse(IReadOnlyList<CartItemResponse> Items);

/// <summary>The CartItem schema.</summary>
public record CartItemResponse(Guid ProductId, int Quantity);

/// <summary>The SetCartItemRequest schema. Nullable so a missing quantity is a 400, not 0.</summary>
public class SetCartItemRequest
{
    [Required]
    [Range(0, 99)]
    public int? Quantity { get; init; }
}
