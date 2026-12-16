using Microsoft.AspNetCore.Mvc;

namespace Carglass.TechnicalAssessment.Backend.Api.Controllers;

[ApiController]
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
