using System.ComponentModel.DataAnnotations;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Contracts;

/// <summary>The PlaceOrderRequest schema. Prices and totals are never taken from the client.</summary>
public class PlaceOrderRequest
{
    [Required]
    public Guid? AddressId { get; init; }
}

/// <summary>The OrderItem schema.</summary>
public record OrderItemResponse(Guid ProductId, string Name, string Image, decimal UnitPrice, int Quantity);

/// <summary>The Order schema.</summary>
public record OrderResponse(
    Guid Id,
    IReadOnlyList<OrderItemResponse> Items,
    decimal Subtotal,
    decimal Tax,
    decimal Amount,
    AddressResponse Address,
    OrderStatus Status,
    PaymentMethod PaymentMethod,
    PaymentStatus PaymentStatus,
    DateTimeOffset CreatedAt)
{
    public static OrderResponse From(Order order) => new(
        order.Id,
        order.Items.OrderBy(i => i.Position)
            .Select(i => new OrderItemResponse(i.ProductId, i.Name, i.Image, i.UnitPrice, i.Quantity))
            .ToList(),
        order.Subtotal,
        order.Tax,
        order.Amount,
        AddressResponse.From(order.Address),
        order.Status,
        order.PaymentMethod,
        order.PaymentStatus,
        order.CreatedAt);
}
