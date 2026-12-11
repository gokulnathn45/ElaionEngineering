using System.Net;
using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using ElaionEngineering.Domain.Entities;
using ElaionEngineering.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ElaionEngineering.Infrastructure.Integrations.GoogleForms;

public class GoogleFormsSubmissionService : IGoogleFormsSubmissionService
{
    private readonly HttpClient _httpClient;
    private readonly GoogleFormsOptions _options;
    private readonly ILogger<GoogleFormsSubmissionService> _logger;

    public GoogleFormsSubmissionService(
        HttpClient httpClient,
        IOptions<GoogleFormsOptions> options,
        ILogger<GoogleFormsSubmissionService> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options?.Value ?? new GoogleFormsOptions();
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ContactSubmissionResultDto> SubmitEnquiryAsync(ContactEnquiry enquiry, CancellationToken cancellationToken = default)
    {
        if (enquiry == null)
        {
            return ContactSubmissionResultDto.Failed("Enquiry data cannot be null.");
        }

        if (!_options.IsConfigured)
        {
            _logger.LogWarning("Google Forms integration is not configured. FormId or field entries are missing in configuration.");
            
            return ContactSubmissionResultDto.Failed(
                "The proposal request form is currently being initialized by the administration. You can also reach our engineering team directly via email or the direct link below.",
                fallbackUrl: !string.IsNullOrWhiteSpace(_options.ViewUrl) ? _options.ViewUrl : null,
                requiresFallback: !string.IsNullOrWhiteSpace(_options.ViewUrl)
            );
        }

        try
        {
            var formFields = new Dictionary<string, string>();

            void AddIfConfigured(string? entryId, string? value)
            {
                if (!string.IsNullOrWhiteSpace(entryId) && !string.IsNullOrWhiteSpace(value))
                {
                    formFields[entryId.Trim()] = value.Trim();
                }
            }

            AddIfConfigured(_options.FieldEntries.NameEntryId, enquiry.Name);
            AddIfConfigured(_options.FieldEntries.CompanyEntryId, enquiry.CompanyName);
            AddIfConfigured(_options.FieldEntries.EmailEntryId, enquiry.Email);
            AddIfConfigured(_options.FieldEntries.PhoneEntryId, enquiry.PhoneNumber);
            AddIfConfigured(_options.FieldEntries.IndustryOrServiceEntryId, enquiry.IndustryOrService);
            AddIfConfigured(_options.FieldEntries.PlantCapacityEntryId, enquiry.PlantCapacity);
            AddIfConfigured(_options.FieldEntries.ScopeOfWorkEntryId, enquiry.ScopeOfWork);
            AddIfConfigured(_options.FieldEntries.LocationEntryId, enquiry.ProjectLocation);
            AddIfConfigured(_options.FieldEntries.MessageEntryId, enquiry.Message);

            _logger.LogInformation("Submitting contact enquiry for '{Email}' to Google Form ID '{FormId}'", enquiry.Email, _options.FormId);

            using var content = new FormUrlEncodedContent(formFields);
            using var response = await _httpClient.PostAsync(_options.SubmissionUrl, content, cancellationToken);

            if (response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.Redirect || response.StatusCode == HttpStatusCode.Found)
            {
                _logger.LogInformation("Successfully dispatched contact enquiry for '{Email}' to Google Forms", enquiry.Email);
                return ContactSubmissionResultDto.Successful("Thank you. Your proposal enquiry has been submitted successfully to Elaion Engineering.");
            }

            var statusCodeInt = (int)response.StatusCode;
            _logger.LogWarning("Google Forms returned non-success HTTP status {StatusCode}", statusCodeInt);

            return ContactSubmissionResultDto.Failed(
                "We were unable to verify submission directly with Google Forms. Please use our direct form link or email us directly.",
                fallbackUrl: _options.ViewUrl,
                requiresFallback: true
            );
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Network error occurred while communicating with Google Forms.");
            return ContactSubmissionResultDto.Failed(
                "A network error occurred while submitting your enquiry. Please use our direct link or contact us by email.",
                fallbackUrl: _options.ViewUrl,
                requiresFallback: true
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred during Google Forms submission.");
            return ContactSubmissionResultDto.Failed(
                "An unexpected error occurred. Please reach out to our team at contact@elaionengineering.com.",
                fallbackUrl: _options.ViewUrl,
                requiresFallback: true
            );
        }
    }

    public string? GetDirectFormUrl()
    {
        return !string.IsNullOrWhiteSpace(_options.ViewUrl) ? _options.ViewUrl : null;
    }
}
