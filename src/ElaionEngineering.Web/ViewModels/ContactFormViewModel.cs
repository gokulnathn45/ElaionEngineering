using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ElaionEngineering.Web.ViewModels;

public class ContactFormViewModel
{
    [Required(ErrorMessage = "Please provide your full name.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    [Display(Name = "Full Name *")]
    public string Name { get; set; } = string.Empty;

    [StringLength(120, ErrorMessage = "Company name cannot exceed 120 characters.")]
    [Display(Name = "Company / Organization")]
    public string? CompanyName { get; set; }

    [Required(ErrorMessage = "Please provide your corporate email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    [Display(Name = "Corporate Email *")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(30, ErrorMessage = "Phone number cannot exceed 30 characters.")]
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Industry or Service of Interest")]
    public string? IndustryOrService { get; set; }

    [StringLength(100, ErrorMessage = "Plant capacity cannot exceed 100 characters.")]
    [Display(Name = "Estimated Plant Capacity")]
    public string? PlantCapacity { get; set; }

    [StringLength(100, ErrorMessage = "Scope of work cannot exceed 100 characters.")]
    [Display(Name = "Scope of Engagement")]
    public string? ScopeOfWork { get; set; }

    [StringLength(150, ErrorMessage = "Project location cannot exceed 150 characters.")]
    [Display(Name = "Project Location / Site")]
    public string? ProjectLocation { get; set; }

    [Required(ErrorMessage = "Please provide a brief description of your project requirements.")]
    [StringLength(3000, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 3000 characters.")]
    [Display(Name = "Project Scope & Requirements *")]
    public string Message { get; set; } = string.Empty;

    public static List<SelectListItem> GetIndustryOrServiceOptions() => new()
    {
        new SelectListItem { Value = "", Text = "-- Select Technology or Service --" },
        new SelectListItem { Value = "Used Lube Oil Re-Refining Plant", Text = "Turnkey Used Lube Oil Re-Refining Plant (Thin Film / WFE)" },
        new SelectListItem { Value = "Automated LOBP", Text = "Automated Lube Oil Blending Plant (LOBP)" },
        new SelectListItem { Value = "Transformer Oil Regeneration", Text = "Transformer Oil Regeneration & High-Vacuum Dehydration" },
        new SelectListItem { Value = "Solvent Extraction Unit", Text = "Solvent Extraction & Dewaxing Unit" },
        new SelectListItem { Value = "Wiped Film Evaporator Fabrication", Text = "Wiped Film & Thin Film Evaporator Equipment (ASME)" },
        new SelectListItem { Value = "Turnkey EPC Project Execution", Text = "Turnkey EPC Plant Execution & Commissioning" },
        new SelectListItem { Value = "Engineering Consultancy", Text = "Engineering Consultancy & Advisory" },
        new SelectListItem { Value = "Industrial Infrastructure", Text = "Factory & Industrial Infrastructure Setup" },
        new SelectListItem { Value = "General Industrial Enquiry", Text = "General Industrial Enquiry / Other" }
    };

    public static List<SelectListItem> GetPlantCapacityOptions() => new()
    {
        new SelectListItem { Value = "", Text = "-- Select Plant Capacity (Optional) --" },
        new SelectListItem { Value = "5 - 15 TPD", Text = "5 – 15 TPD (Pilot / Modular Plant)" },
        new SelectListItem { Value = "20 - 50 TPD", Text = "20 – 50 TPD (Standard Commercial)" },
        new SelectListItem { Value = "50 - 100 TPD", Text = "50 – 100 TPD (High Capacity Industrial)" },
        new SelectListItem { Value = "100+ TPD", Text = "100+ TPD (Large-Scale Refinery)" },
        new SelectListItem { Value = "Custom Batch Blending", Text = "Custom Batch Blending (5,000 – 50,000 MT/Year)" },
        new SelectListItem { Value = "Not Applicable / Advisory", Text = "Not Applicable / Engineering Advisory Only" }
    };

    public static List<SelectListItem> GetScopeOfWorkOptions() => new()
    {
        new SelectListItem { Value = "", Text = "-- Select Scope of Work (Optional) --" },
        new SelectListItem { Value = "Turnkey EPC (Concept to Commissioning)", Text = "Turnkey EPC (Concept to Commissioning)" },
        new SelectListItem { Value = "Basic & Detailed Engineering Design", Text = "Basic & Detailed Engineering Design (FEED + P&ID)" },
        new SelectListItem { Value = "Process Equipment Fabrication & Supply", Text = "Process Equipment Fabrication & Supply (ASME)" },
        new SelectListItem { Value = "Plant Modernization & Yield Upgrade", Text = "Plant Modernization & Yield Upgrade" },
        new SelectListItem { Value = "Technical Consultancy & Feasibility Study", Text = "Technical Consultancy & Feasibility Study" }
    };
}
