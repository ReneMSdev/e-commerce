using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickCart.Api.Contracts;
using QuickCart.Api.Services;

namespace QuickCart.Api.Controllers;

/// <summary>The signed-in user's cart (getCart, setCartItem).</summary>
[ApiController]
[Authorize]
[Route("api/cart")]
public class CartController(IUserService users, ICartService cart) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CartResponse>> Get(CancellationToken cancellationToken)
    {
        var userId = await users.GetUserIdAsync(User, cancellationToken);
        return Ok(await cart.GetAsync(userId, cancellationToken));
    }

    /// <summary>Sets a product's quantity (0 removes it). Unknown product: 404.</summary>
    [HttpPut("items/{productId}")]
    public async Task<ActionResult<CartResponse>> SetItem(Guid productId, SetCartItemRequest request, CancellationToken cancellationToken)
    {
        var userId = await users.GetUserIdAsync(User, cancellationToken);
        var updated = await cart.SetQuantityAsync(userId, productId, request.Quantity!.Value, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }
}
