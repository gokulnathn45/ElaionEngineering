namespace ElaionEngineering.Domain.Entities;

public class ProjectCapability
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> RepresentativeAreas { get; set; } = new();

    public ProjectCapability() { }

    public ProjectCapability(int id, string title, string category, string description, List<string> representativeAreas)
    {
        Id = id;
        Title = title;
        Category = category;
        Description = description;
        RepresentativeAreas = representativeAreas;
    }
}
