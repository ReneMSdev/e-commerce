using System.ComponentModel.DataAnnotations;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Contracts;

/// <summary>The AddressInput schema. [Required] also rejects empty and whitespace-only strings.</summary>
public class AddressInput
{
    [Required, StringLength(AddressLimits.FullName)]
    public string? FullName { get; init; }

    [Required, StringLength(AddressLimits.PhoneNumber)]
    public string? PhoneNumber { get; init; }

    [Required, StringLength(AddressLimits.PostalCode)]
    public string? PostalCode { get; init; }

    [Required, StringLength(AddressLimits.Area)]
    public string? Area { get; init; }

    [Required, StringLength(AddressLimits.City)]
    public string? City { get; init; }

    [Required, StringLength(AddressLimits.State)]
    public string? State { get; init; }
}

/// <summary>The Address schema.</summary>
public record AddressResponse(Guid Id, string FullName, string PhoneNumber, string PostalCode, string Area, string City, string State)
{
    public static AddressResponse From(Address a) => new(a.Id, a.FullName, a.PhoneNumber, a.PostalCode, a.Area, a.City, a.State);

    public static AddressResponse From(ShippingAddress a) => new(a.AddressId, a.FullName, a.PhoneNumber, a.PostalCode, a.Area, a.City, a.State);
}
