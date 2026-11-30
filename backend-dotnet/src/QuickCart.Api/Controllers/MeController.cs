using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickCart.Api.Auth;
using QuickCart.Api.Contracts;
using QuickCart.Api.Services;

namespace QuickCart.Api.Controllers;

/// <summary>The signed-in user (getMe in the spec).</summary>
[ApiController]
[Authorize]
[Route("api/me")]
public class MeController(IUserService users) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<MeResponse>> Get(CancellationToken cancellationToken)
    {
        var user = await users.GetOrCreateAsync(User, cancellationToken);
        var isSeller = User.HasClaim(TokenClaims.Role, TokenClaims.SellerRole);
        return Ok(new MeResponse(user.Id, user.Name, user.Email, user.ImageUrl, isSeller));
    }
}
