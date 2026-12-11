namespace ElaionEngineering.Application.DTOs;

public class ContactEnquiryDto
{
    public string Name { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? IndustryOrService { get; set; }
    public string? PlantCapacity { get; set; }
    public string? ScopeOfWork { get; set; }
    public string? ProjectLocation { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class ContactSubmissionResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? FallbackUrl { get; set; }
    public bool RequiresFallbackRedirect { get; set; }
    public IReadOnlyList<string> ValidationErrors { get; set; } = Array.Empty<string>();

    public static ContactSubmissionResultDto Successful(string message = "Thank you. Your project enquiry has been submitted successfully.") =>
        new() { Success = true, Message = message };

    public static ContactSubmissionResultDto Failed(string message, IEnumerable<string>? errors = null, string? fallbackUrl = null, bool requiresFallback = false) =>
        new()
        {
            Success = false,
            Message = message,
            ValidationErrors = errors?.ToList().AsReadOnly() ?? (IReadOnlyList<string>)Array.Empty<string>(),
            FallbackUrl = fallbackUrl,
            RequiresFallbackRedirect = requiresFallback
        };
}
