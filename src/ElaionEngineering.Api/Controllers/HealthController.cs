using ElaionEngineering.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ElaionEngineering.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HealthController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public HealthController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    /// <summary>
    /// Confirms that the API service is operational.
    /// </summary>
    /// <returns>Health check response.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(HealthCheckResponseDto), StatusCodes.Status200OK)]
    public ActionResult<HealthCheckResponseDto> GetHealth()
    {
        return Ok(new HealthCheckResponseDto
        {
            Status = "Healthy",
            Service = "Elaion Engineering API",
            Version = "1.0.0",
            TimestampUtc = DateTime.UtcNow,
            Environment = _environment.EnvironmentName
        });
    }
}
