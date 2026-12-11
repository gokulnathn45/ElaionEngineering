using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Domain.Entities;

namespace ElaionEngineering.Application.Interfaces;

public interface IGoogleFormsSubmissionService
{
    Task<ContactSubmissionResultDto> SubmitEnquiryAsync(ContactEnquiry enquiry, CancellationToken cancellationToken = default);
    string? GetDirectFormUrl();
}
