using Microsoft.AspNetCore.Mvc;

namespace QuickCart.Api.Controllers;

/// <summary>Liveness check for hosting probes (getHealth). Doesn't touch the database.</summary>
[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok" });
}
