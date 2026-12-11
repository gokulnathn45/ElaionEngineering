namespace ElaionEngineering.Domain.Entities;

public class ProcessStep
{
    public int StepNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string StageName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string InputOutput { get; set; } = string.Empty;
    public string KeyTech { get; set; } = string.Empty;

    public ProcessStep() { }

    public ProcessStep(int stepNumber, string title, string stageName, string description, string inputOutput, string keyTech)
    {
        StepNumber = stepNumber;
        Title = title;
        StageName = stageName;
        Description = description;
        InputOutput = inputOutput;
        KeyTech = keyTech;
    }
}
