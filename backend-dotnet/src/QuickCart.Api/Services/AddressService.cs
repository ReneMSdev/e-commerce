using Microsoft.EntityFrameworkCore;
using QuickCart.Api.Contracts;
using QuickCart.Api.Data;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Services;

public interface IAddressService
{
    Task<IReadOnlyList<AddressResponse>> ListAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Saves a new address. The input must already be validated.</summary>
    Task<AddressResponse> CreateAsync(Guid userId, AddressInput input, CancellationToken cancellationToken);
}

public class AddressService(AppDbContext db, TimeProvider clock) : IAddressService
{
    public async Task<IReadOnlyList<AddressResponse>> ListAsync(Guid userId, CancellationToken cancellationToken)
    {
        var addresses = await db.Addresses.AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.CreatedAt).ThenBy(a => a.Id)
            .ToListAsync(cancellationToken);
        return addresses.Select(AddressResponse.From).ToList();
    }

    public async Task<AddressResponse> CreateAsync(Guid userId, AddressInput input, CancellationToken cancellationToken)
    {
        var address = new Address
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FullName = input.FullName!.Trim(),
            PhoneNumber = input.PhoneNumber!.Trim(),
            PostalCode = input.PostalCode!.Trim(),
            Area = input.Area!.Trim(),
            City = input.City!.Trim(),
            State = input.State!.Trim(),
            CreatedAt = clock.GetUtcNowForDatabase(),
        };
        db.Addresses.Add(address);
        await db.SaveChangesAsync(cancellationToken);
        return AddressResponse.From(address);
    }
}
