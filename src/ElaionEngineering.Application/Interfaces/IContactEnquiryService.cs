using ElaionEngineering.Application.DTOs;

namespace ElaionEngineering.Application.Interfaces;

public interface IContactEnquiryService
{
    Task<ContactSubmissionResultDto> ProcessEnquiryAsync(ContactEnquiryDto enquiryDto, CancellationToken cancellationToken = default);
    string? GetDirectFormUrl();
}
