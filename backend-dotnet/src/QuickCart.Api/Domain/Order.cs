using System.Text.Json.Serialization;

namespace QuickCart.Api.Domain;

/// <summary>
/// A placed order. Items and the delivery address are copies taken when the
/// order was placed, so later product or address changes don't alter it.
/// </summary>
public class Order
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public List<OrderItem> Items { get; set; } = [];

    public decimal Subtotal { get; set; }

    public decimal Tax { get; set; }

    public decimal Amount { get; set; }

    public required ShippingAddress Address { get; set; }

    public OrderStatus Status { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public PaymentStatus PaymentStatus { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}

public class OrderItem
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    /// <summary>Not a foreign key: the order keeps its copy if the product is later removed.</summary>
    public Guid ProductId { get; set; }

    /// <summary>The product's seller at checkout (null for the starter catalog); drives seller order lists.</summary>
    public Guid? SellerId { get; set; }

    public required string Name { get; set; }

    public required string Image { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    /// <summary>Position in the order (the cart's order); keeps item order stable.</summary>
    public int Position { get; set; }
}

/// <summary>The delivery address as it was when the order was placed (stored in the orders table).</summary>
public class ShippingAddress
{
    /// <summary>The saved address it was copied from.</summary>
    public Guid AddressId { get; set; }

    public required string FullName { get; set; }

    public required string PhoneNumber { get; set; }

    public required string PostalCode { get; set; }

    public required string Area { get; set; }

    public required string City { get; set; }

    public required string State { get; set; }
}

/// <summary>Order totals are stored as numeric(10,2).</summary>
public static class OrderLimits
{
    public const decimal MaxAmount = 99_999_999.99m;
}

// JSON names are the spec's lowercase values; the database stores the C# names.
public enum OrderStatus
{
    [JsonStringEnumMemberName("placed")] Placed,
    [JsonStringEnumMemberName("shipped")] Shipped,
    [JsonStringEnumMemberName("delivered")] Delivered,
    [JsonStringEnumMemberName("cancelled")] Cancelled,
}

public enum PaymentMethod
{
    [JsonStringEnumMemberName("cod")] Cod,
}

public enum PaymentStatus
{
    [JsonStringEnumMemberName("pending")] Pending,
    [JsonStringEnumMemberName("paid")] Paid,
}
