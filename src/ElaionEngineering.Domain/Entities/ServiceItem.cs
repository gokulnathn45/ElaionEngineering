using ElaionEngineering.Domain.Enums;

namespace ElaionEngineering.Domain.Entities;

public class ServiceItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public List<string> ScopeItems { get; set; } = new();
    public string Icon { get; set; } = string.Empty;
    public ServiceCategory Category { get; set; }

    public ServiceItem() { }

    public ServiceItem(int id, string title, string shortDescription, List<string> scopeItems, string icon, ServiceCategory category)
    {
        Id = id;
        Title = title;
        ShortDescription = shortDescription;
        ScopeItems = scopeItems;
        Icon = icon;
        Category = category;
    }
}
