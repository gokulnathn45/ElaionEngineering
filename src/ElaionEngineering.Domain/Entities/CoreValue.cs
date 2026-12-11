namespace ElaionEngineering.Domain.Entities;

public class CoreValue
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public CoreValue() { }

    public CoreValue(string title, string description, string icon)
    {
        Title = title;
        Description = description;
        Icon = icon;
    }
}
