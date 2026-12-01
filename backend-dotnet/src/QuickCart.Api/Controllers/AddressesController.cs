using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickCart.Api.Contracts;
using QuickCart.Api.Services;

namespace QuickCart.Api.Controllers;

/// <summary>The signed-in user's saved addresses (listAddresses, createAddress).</summary>
[ApiController]
[Authorize]
[Route("api/addresses")]
public class AddressesController(IUserService users, IAddressService addresses) : ControllerBase
{
    /// <summary>Saved addresses, oldest first.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AddressResponse>>> List(CancellationToken cancellationToken)
    {
        var userId = await users.GetUserIdAsync(User, cancellationToken);
        return Ok(await addresses.ListAsync(userId, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<AddressResponse>> Create(AddressInput input, CancellationToken cancellationToken)
    {
        var userId = await users.GetUserIdAsync(User, cancellationToken);
        var address = await addresses.CreateAsync(userId, input, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, address);
    }
}
