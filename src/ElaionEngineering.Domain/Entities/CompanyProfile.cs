namespace ElaionEngineering.Domain.Entities;

public class CompanyProfile
{
    public string Name { get; set; } = "Elaion Engineering";
    public string Tagline { get; set; } = "Advanced Process Plants & Petroleum Engineering";
    public string Subtitle { get; set; } = "Turnkey waste oil re-refining plants, automated lube oil blending facilities, and industrial process engineering solutions.";
    public string Overview { get; set; } = string.Empty;
    public string Mission { get; set; } = string.Empty;
    public string Vision { get; set; } = string.Empty;
    
    // Contact placeholders
    public string Email { get; set; } = "contact@elaionengineering.com";
    public string Phone { get; set; } = "+1 (555) 019-2834";
    public string Address { get; set; } = "Petrochemical & Engineering Park, Building 4";
    public string WorkingHours { get; set; } = "Monday – Friday: 08:30 – 17:30";

    public List<CoreValue> CoreValues { get; set; } = new();
    public List<ApproachStep> ApproachSteps { get; set; } = new();
    public List<ProcessStep> ProcessSteps { get; set; } = new();
}
