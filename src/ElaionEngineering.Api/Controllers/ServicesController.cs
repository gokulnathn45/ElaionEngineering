using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElaionEngineering.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ServicesController : ControllerBase
{
    private readonly IServiceCatalogService _catalogService;
    private readonly ILogger<ServicesController> _logger;

    public ServicesController(IServiceCatalogService catalogService, ILogger<ServicesController> logger)
    {
        _catalogService = catalogService ?? throw new ArgumentNullException(nameof(catalogService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Retrieves all available engineering services.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of service items.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ServiceItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ServiceItemDto>>> GetAllServices(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrieving all services");
        var services = await _catalogService.GetAllServicesAsync(cancellationToken);
        return Ok(services);
    }

    /// <summary>
    /// Retrieves a specific service by ID.
    /// </summary>
    /// <param name="id">The service identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The requested service item or 404.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ServiceItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceItemDto>> GetServiceById(int id, CancellationToken cancellationToken)
    {
        var service = await _catalogService.GetServiceByIdAsync(id, cancellationToken);
        if (service == null)
        {
            return NotFound(new { message = $"Service with ID {id} was not found." });
        }
        return Ok(service);
    }

    /// <summary>
    /// Retrieves target industry sectors served by the company.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of industry sectors.</returns>
    [HttpGet("industries")]
    [ProducesResponseType(typeof(IReadOnlyList<IndustryItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<IndustryItemDto>>> GetIndustries(CancellationToken cancellationToken)
    {
        var industries = await _catalogService.GetIndustriesAsync(cancellationToken);
        return Ok(industries);
    }

    /// <summary>
    /// Retrieves representative project capability categories.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of capability categories.</returns>
    [HttpGet("capabilities")]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectCapabilityDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProjectCapabilityDto>>> GetCapabilities(CancellationToken cancellationToken)
    {
        var capabilities = await _catalogService.GetProjectCapabilitiesAsync(cancellationToken);
        return Ok(capabilities);
    }

    /// <summary>
    /// Retrieves turnkey process plant solutions (Erdol Rahmen reference: re-refining, LOBP, WFE, transformer oil).
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of turnkey plant solutions.</returns>
    [HttpGet("plants")]
    [ProducesResponseType(typeof(IReadOnlyList<PlantSolutionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PlantSolutionDto>>> GetPlantSolutions(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrieving turnkey plant solutions");
        var plants = await _catalogService.GetPlantSolutionsAsync(cancellationToken);
        return Ok(plants);
    }

    /// <summary>
    /// Retrieves a specific plant solution by identifier.
    /// </summary>
    /// <param name="id">Plant solution ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Requested plant solution details or 404.</returns>
    [HttpGet("plants/{id:int}")]
    [ProducesResponseType(typeof(PlantSolutionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlantSolutionDto>> GetPlantSolutionById(int id, CancellationToken cancellationToken)
    {
        var plant = await _catalogService.GetPlantSolutionByIdAsync(id, cancellationToken);
        if (plant == null)
        {
            return NotFound(new { message = $"Plant solution with ID {id} was not found." });
        }
        return Ok(plant);
    }
}
