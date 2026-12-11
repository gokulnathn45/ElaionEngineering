namespace ElaionEngineering.Domain.Entities;

public class IndustryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public List<string> KeyAreas { get; set; } = new();

    public IndustryItem() { }

    public IndustryItem(int id, string name, string description, string icon, List<string> keyAreas)
    {
        Id = id;
        Name = name;
        Description = description;
        Icon = icon;
        KeyAreas = keyAreas;
    }
}
