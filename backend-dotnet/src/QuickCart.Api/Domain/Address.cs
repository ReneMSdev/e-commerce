namespace QuickCart.Api.Domain;

/// <summary>A user's saved delivery address.</summary>
public class Address
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public required string FullName { get; set; }

    public required string PhoneNumber { get; set; }

    /// <summary>Text, so leading zeros survive.</summary>
    public required string PostalCode { get; set; }

    /// <summary>Street address.</summary>
    public required string Area { get; set; }

    public required string City { get; set; }

    public required string State { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}

/// <summary>Column sizes, matching AddressInput in the spec.</summary>
public static class AddressLimits
{
    public const int FullName = 100;
    public const int PhoneNumber = 30;
    public const int PostalCode = 20;
    public const int Area = 300;
    public const int City = 100;
    public const int State = 100;
}
