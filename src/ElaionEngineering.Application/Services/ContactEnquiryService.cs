using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using ElaionEngineering.Application.Validation;
using ElaionEngineering.Domain.Entities;

namespace ElaionEngineering.Application.Services;

public class ContactEnquiryService : IContactEnquiryService
{
    private readonly IGoogleFormsSubmissionService _googleFormsService;

    public ContactEnquiryService(IGoogleFormsSubmissionService googleFormsService)
    {
        _googleFormsService = googleFormsService ?? throw new ArgumentNullException(nameof(googleFormsService));
    }

    public async Task<ContactSubmissionResultDto> ProcessEnquiryAsync(ContactEnquiryDto enquiryDto, CancellationToken cancellationToken = default)
    {
        if (enquiryDto == null)
        {
            return ContactSubmissionResultDto.Failed("Enquiry submission data was empty.");
        }

        var validationResult = ContactEnquiryValidator.Validate(enquiryDto);
        if (!validationResult.IsSuccess)
        {
            return ContactSubmissionResultDto.Failed("Validation failed. Please correct the highlighted errors.", validationResult.Errors);
        }

        var domainEntity = new ContactEnquiry
        {
            Name = enquiryDto.Name.Trim(),
            CompanyName = enquiryDto.CompanyName?.Trim(),
            Email = enquiryDto.Email.Trim(),
            PhoneNumber = enquiryDto.PhoneNumber?.Trim(),
            IndustryOrService = enquiryDto.IndustryOrService?.Trim(),
            PlantCapacity = enquiryDto.PlantCapacity?.Trim(),
            ScopeOfWork = enquiryDto.ScopeOfWork?.Trim(),
            ProjectLocation = enquiryDto.ProjectLocation?.Trim(),
            Message = enquiryDto.Message.Trim(),
            SubmittedAtUtc = DateTime.UtcNow
        };

        return await _googleFormsService.SubmitEnquiryAsync(domainEntity, cancellationToken);
    }

    public string? GetDirectFormUrl()
    {
        return _googleFormsService.GetDirectFormUrl();
    }
}
