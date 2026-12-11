namespace ElaionEngineering.Application.DTOs;

public class PlantSolutionDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string CapacityRange { get; set; } = string.Empty;
    public string CoreTechnology { get; set; } = string.Empty;
    public string OutputQuality { get; set; } = string.Empty;
    public List<string> KeyFeatures { get; set; } = new();
    public string Icon { get; set; } = string.Empty;
}

public class ProcessStepDto
{
    public int StepNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string StageName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string InputOutput { get; set; } = string.Empty;
    public string KeyTech { get; set; } = string.Empty;
}
