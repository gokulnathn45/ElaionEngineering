namespace ElaionEngineering.Domain.Entities;

public class PlantSolution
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

    public PlantSolution() { }

    public PlantSolution(
        int id,
        string title,
        string category,
        string shortDescription,
        string capacityRange,
        string coreTechnology,
        string outputQuality,
        List<string> keyFeatures,
        string icon)
    {
        Id = id;
        Title = title;
        Category = category;
        ShortDescription = shortDescription;
        CapacityRange = capacityRange;
        CoreTechnology = coreTechnology;
        OutputQuality = outputQuality;
        KeyFeatures = keyFeatures;
        Icon = icon;
    }
}
