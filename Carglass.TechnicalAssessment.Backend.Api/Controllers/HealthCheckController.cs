using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Carglass.TechnicalAssessment.Backend.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("HealthCheck")]
public class HealthCheckController : ControllerBase
{
    [HttpGet("KeepAlive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult KeepAlive()
    {
        return Ok();
    }
}
