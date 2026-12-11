namespace ElaionEngineering.Domain.Entities;

public class ContactEnquiry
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
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
}
