namespace ElaionEngineering.Application.DTOs;

public class ServiceItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public List<string> ScopeItems { get; set; } = new();
    public string Icon { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class IndustryItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public List<string> KeyAreas { get; set; } = new();
}

public class ProjectCapabilityDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> RepresentativeAreas { get; set; } = new();
}
