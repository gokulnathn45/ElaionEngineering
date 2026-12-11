namespace ElaionEngineering.Domain.Entities;

public class ApproachStep
{
    public int StepNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public ApproachStep() { }

    public ApproachStep(int stepNumber, string title, string description)
    {
        StepNumber = stepNumber;
        Title = title;
        Description = description;
    }
}
