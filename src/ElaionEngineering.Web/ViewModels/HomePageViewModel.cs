using ElaionEngineering.Application.DTOs;

namespace ElaionEngineering.Web.ViewModels;

public class HomePageViewModel
{
    public CompanyProfileDto Company { get; set; } = new();
    public IReadOnlyList<PlantSolutionDto> PlantSolutions { get; set; } = Array.Empty<PlantSolutionDto>();
    public IReadOnlyList<ProcessStepDto> ProcessSteps { get; set; } = Array.Empty<ProcessStepDto>();
    public IReadOnlyList<ServiceItemDto> Services { get; set; } = Array.Empty<ServiceItemDto>();
    public IReadOnlyList<IndustryItemDto> Industries { get; set; } = Array.Empty<IndustryItemDto>();
    public IReadOnlyList<ProjectCapabilityDto> Capabilities { get; set; } = Array.Empty<ProjectCapabilityDto>();
    public ContactFormViewModel ContactForm { get; set; } = new();
    public string? GoogleFormsDirectUrl { get; set; }
    public string? SubmissionStatusMessage { get; set; }
    public bool IsSubmissionSuccessful { get; set; }
}
