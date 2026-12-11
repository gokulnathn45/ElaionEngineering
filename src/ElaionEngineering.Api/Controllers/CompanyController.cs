using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElaionEngineering.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CompanyController : ControllerBase
{
    private readonly ICompanyService _companyService;
    private readonly ILogger<CompanyController> _logger;

    public CompanyController(ICompanyService companyService, ILogger<CompanyController> logger)
    {
        _companyService = companyService ?? throw new ArgumentNullException(nameof(companyService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Retrieves company information including overview, mission, vision, values, and contact details.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Public company profile information.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(CompanyProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CompanyProfileDto>> GetCompanyInfo(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrieving company profile information");
        var profile = await _companyService.GetCompanyProfileAsync(cancellationToken);
        return Ok(profile);
    }

    /// <summary>
    /// Retrieves company core values.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of core values.</returns>
    [HttpGet("values")]
    [ProducesResponseType(typeof(IReadOnlyList<CoreValueDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CoreValueDto>>> GetCoreValues(CancellationToken cancellationToken)
    {
        var values = await _companyService.GetCoreValuesAsync(cancellationToken);
        return Ok(values);
    }

    /// <summary>
    /// Retrieves the company's project approach methodology steps.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of approach steps.</returns>
    [HttpGet("approach")]
    [ProducesResponseType(typeof(IReadOnlyList<ApproachStepDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ApproachStepDto>>> GetApproach(CancellationToken cancellationToken)
    {
        var steps = await _companyService.GetApproachStepsAsync(cancellationToken);
        return Ok(steps);
    }

    /// <summary>
    /// Retrieves the company's 5-stage turnkey project execution process flow.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of turnkey process execution steps.</returns>
    [HttpGet("process-flow")]
    [ProducesResponseType(typeof(IReadOnlyList<ProcessStepDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProcessStepDto>>> GetProcessFlow(CancellationToken cancellationToken)
    {
        var steps = await _companyService.GetProcessStepsAsync(cancellationToken);
        return Ok(steps);
    }
}
