using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickCart.Api.Contracts;
using QuickCart.Api.Services;

namespace QuickCart.Api.Controllers;

/// <summary>The signed-in user's orders (listMyOrders, placeOrder).</summary>
[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController(IUserService users, IOrderService orders) : ControllerBase
{
    /// <summary>Orders, newest first.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> List(CancellationToken cancellationToken)
    {
        var userId = await users.GetUserIdAsync(User, cancellationToken);
        return Ok(await orders.ListAsync(userId, cancellationToken));
    }

    /// <summary>
    /// Places an order from the cart. The request carries only the address;
    /// prices and totals come from the database.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Place(PlaceOrderRequest request, CancellationToken cancellationToken)
    {
        var userId = await users.GetUserIdAsync(User, cancellationToken);
        var result = await orders.PlaceAsync(userId, request.AddressId!.Value, cancellationToken);
        if (result.Order is null)
        {
            return Problem(title: "The order couldn't be placed.", detail: result.Error, statusCode: StatusCodes.Status400BadRequest);
        }

        return StatusCode(StatusCodes.Status201Created, result.Order);
    }
}
