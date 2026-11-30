using Microsoft.AspNetCore.Mvc;
using QuickCart.Api.Auth;

namespace QuickCart.Api.Controllers;

/// <summary>
/// Development-only sign-in: issues a locally signed token for a fixed demo
/// customer or seller, so the app can be used before Clerk is configured.
/// Not part of the API spec. Returns 404 unless running in Development with
/// Auth:DevSigningKey set and no Clerk authority.
/// </summary>
[ApiController]
[Route("api/dev/token")]
public class DevAuthController(IWebHostEnvironment environment, IServiceProvider services) : ControllerBase
{
    public record DevTokenRequest(string Role);

    public record DevTokenResponse(string Token);

    [HttpPost]
    public ActionResult<DevTokenResponse> Issue(DevTokenRequest request)
    {
        var issuer = services.GetService<DevTokenIssuer>();
        if (!environment.IsDevelopment() || issuer is null)
        {
            return NotFound();
        }

        return request.Role switch
        {
            "customer" => Ok(new DevTokenResponse(issuer.Issue("dev_customer", "Demo Customer", "customer@example.com"))),
            "seller" => Ok(new DevTokenResponse(issuer.Issue("dev_seller", "Demo Seller", "seller@example.com", TokenClaims.SellerRole))),
            _ => ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["role"] = ["Role must be 'customer' or 'seller'."],
            })),
        };
    }
}
