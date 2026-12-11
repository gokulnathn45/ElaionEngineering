using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElaionEngineering.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ContactController : ControllerBase
{
    private readonly IContactEnquiryService _contactService;
    private readonly ILogger<ContactController> _logger;

    public ContactController(IContactEnquiryService contactService, ILogger<ContactController> logger)
    {
        _contactService = contactService ?? throw new ArgumentNullException(nameof(contactService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Submits a client contact enquiry to the configured integration (Google Forms / Sheets).
    /// </summary>
    /// <param name="enquiryDto">Contact form payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Submission status result.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ContactSubmissionResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ContactSubmissionResultDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContactSubmissionResultDto>> SubmitContactEnquiry(
        [FromBody] ContactEnquiryDto enquiryDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Received contact enquiry from API for email '{Email}'", enquiryDto?.Email);

        var result = await _contactService.ProcessEnquiryAsync(enquiryDto!, cancellationToken);

        if (!result.Success && result.ValidationErrors.Count > 0)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
