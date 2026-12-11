namespace ElaionEngineering.Application.DTOs;

public class CoreValueDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}

public class ApproachStepDto
{
    public int StepNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class CompanyProfileDto
{
    public string Name { get; set; } = string.Empty;
    public string Tagline { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Overview { get; set; } = string.Empty;
    public string Mission { get; set; } = string.Empty;
    public string Vision { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string WorkingHours { get; set; } = string.Empty;
    public List<CoreValueDto> CoreValues { get; set; } = new();
    public List<ApproachStepDto> ApproachSteps { get; set; } = new();
    public List<ProcessStepDto> ProcessSteps { get; set; } = new();
}
