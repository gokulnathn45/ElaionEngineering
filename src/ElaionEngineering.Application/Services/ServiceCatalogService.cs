using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using ElaionEngineering.Domain.Entities;
using ElaionEngineering.Domain.Enums;

namespace ElaionEngineering.Application.Services;

public class ServiceCatalogService : IServiceCatalogService
{
    private readonly List<PlantSolution> _plantSolutions;
    private readonly List<ServiceItem> _services;
    private readonly List<IndustryItem> _industries;
    private readonly List<ProjectCapability> _capabilities;

    public ServiceCatalogService()
    {
        _plantSolutions = new List<PlantSolution>
        {
            new(
                1,
                "Waste Oil Re-Refining Plants",
                "Turnkey Plants",
                "Complete turnkey plants converting used engine and industrial oils into high-purity API Group I and II base oils.",
                "5 TPD to 150+ TPD",
                "Wiped Film Evaporator (WFE) + Vacuum Distillation",
                "API Group I/II (SN 150, SN 300, SN 500)",
                new List<string>
                {
                    "High recovery yield between 85% and 95%",
                    "No cracking with short residence time thin-film evaporation",
                    "Zero liquid discharge (ZLD) and eco-friendly off-gas scrubbing",
                    "Fully automated PLC/SCADA supervisory control"
                },
                "recycle"
            ),
            new(
                2,
                "Automated Lube Oil Blending Plants (LOBP)",
                "Turnkey Plants",
                "Modular and automated blending plants engineered for automotive, industrial, marine, and grease formulations.",
                "10 TPD to 200+ TPD",
                "Automated Batch Blending (ABB) & In-Line Dosing",
                "SAE, ISO VG, API Specification Compliant",
                new List<string>
                {
                    "High-precision load-cell weighing and mass flowmeters",
                    "Piggable manifolds minimizing cross-contamination and waste",
                    "Homogeneous thermal jacketed blending kettles",
                    "Integrated automated drum, pail, and IBC filling systems"
                },
                "beaker"
            ),
            new(
                3,
                "Transformer Oil Regeneration Units",
                "Specialty Plants",
                "High-vacuum purification, dehydration, and degassing systems designed to restore dielectric properties to used transformer oils.",
                "1,000 LPH to 15,000 LPH",
                "Multi-Stage Vacuum Degasification & Microfiltration",
                "Moisture < 5 ppm, Breakdown Voltage > 70 kV",
                new List<string>
                {
                    "Mobile trailer-mounted or stationary plant designs",
                    "Online moisture and dissolved gas monitoring (DGA)",
                    "Sub-micron particulate filter elements",
                    "Full color and acidity neutralization"
                },
                "zap"
            ),
            new(
                4,
                "Solvent Extraction & Decolorization Units",
                "Process Technology",
                "Continuous counter-current solvent extraction units that remove polycyclic aromatics (PCA) and sulfur compounds.",
                "10 TPD to 100 TPD",
                "Counter-Current Extraction + Closed-Loop Solvent Recovery",
                "Color < 1.0 ASTM, Low Carbon Residue",
                new List<string>
                {
                    "Closed-loop solvent recovery exceeding 99.5%",
                    "Replacement for clay polishing reducing solid waste",
                    "Dramatic reduction of sulfur, PCA, and odor",
                    "Low operating energy consumption"
                },
                "droplet"
            ),
            new(
                5,
                "Wiped Film Evaporators (WFE) & Distillation",
                "Equipment Fabrication",
                "ASME-certified agitated thin film evaporators and distillation columns built for heat-sensitive petroleum products.",
                "Custom Engineered",
                "Agitated Thin Film Technology (ATFE / WFE)",
                "Ultra-High Vacuum Down to 0.1 mbar",
                new List<string>
                {
                    "Custom fabricated rotor assemblies and heated jackets",
                    "Stainless steel 304/316L and special alloy constructions",
                    "Internal condenser designs for minimal pressure drop",
                    "Continuous self-cleaning wiping elements"
                },
                "cylinder"
            ),
            new(
                6,
                "Turnkey EPC Engineering & Commissioning",
                "EPC Services",
                "End-to-end execution covering feasibility, P&ID engineering, modular skid manufacturing, field erection, and commissioning.",
                "Turnkey Facility Delivery",
                "Integrated EPC & Project Management",
                "Turnkey Handover with Performance Guarantee",
                new List<string>
                {
                    "3D plant modeling, civil layouts, and structural engineering",
                    "Hazardous area classification and environmental compliance",
                    "Factory acceptance testing (FAT) and field erection oversight",
                    "Cold/hot commissioning and technical operator training"
                },
                "hard-hat"
            )
        };

        _services = new List<ServiceItem>
        {
            new(
                1,
                "Engineering Consultancy",
                "Technical consultation, plant feasibility assessments, and mass-energy balance modeling for petroleum and process facilities.",
                new List<string>
                {
                    "Process feasibility and feedstock characterization",
                    "P&ID development, 3D piping and equipment layouts",
                    "Environmental clearance and safety zoning documentation"
                },
                "compass",
                ServiceCategory.EngineeringConsultancy
            ),
            new(
                2,
                "Industrial Project Execution",
                "Comprehensive on-site coordination, contractor alignment, and project management for plant installations.",
                new List<string>
                {
                    "Turnkey project planning and execution coordination",
                    "Mechanical, electrical, and civil contractor alignment",
                    "Milestone progress tracking and quality inspection"
                },
                "cogs",
                ServiceCategory.ProjectManagement
            ),
            new(
                3,
                "Factory and Manufacturing Setup",
                "Planning, design, and turnkey setup assistance for petroleum processing, recycling, and lube blending facilities.",
                new List<string>
                {
                    "Turnkey manufacturing facility layout planning",
                    "Modular skid assembly and utility integration",
                    "Storage terminal and warehouse logistics setup"
                },
                "factory",
                ServiceCategory.FacilityExecution
            ),
            new(
                4,
                "Petroleum and Process Industries",
                "Specialized process engineering coordination for oil re-refining, solvent extraction, and petrochemical units.",
                new List<string>
                {
                    "Thin-film evaporation and vacuum distillation engineering",
                    "Solvent extraction and chemical finishing systems",
                    "Process piping, heat exchangers, and vessel integration"
                },
                "flame",
                ServiceCategory.ProcessTechnology
            ),
            new(
                5,
                "Industrial Infrastructure",
                "Engineering coordination for plant utilities, tank farms, effluent treatment, and power sub-stations.",
                new List<string>
                {
                    "Tank farm storage and bulk terminal engineering",
                    "Utility distribution: steam, cooling towers, compressed air",
                    "Zero liquid discharge (ZLD) effluent treatment systems"
                },
                "building-2",
                ServiceCategory.EquipmentFabrication
            ),
            new(
                6,
                "Project Planning and Management",
                "Disciplined frameworks ensuring timely plant delivery, risk mitigation, and stringent safety adherence.",
                new List<string>
                {
                    "Critical path project scheduling and cost controls",
                    "Risk assessment, HAZOP reviews, and safety compliance",
                    "Performance guarantee testing and handover"
                },
                "calendar-check",
                ServiceCategory.ProjectManagement
            )
        };

        _industries = new List<IndustryItem>
        {
            new(
                1,
                "Used Oil Re-Refiners & Recyclers",
                "Custom plants converting spent crankcase and industrial oils into premium API base oils.",
                "recycle",
                new List<string> { "Re-Refining Plants", "WFE Distillation", "Solvent Polishing" }
            ),
            new(
                2,
                "Lubricant Manufacturers & Blenders",
                "Automated blending and packaging facilities for automotive and industrial lubricants.",
                "droplet",
                new List<string> { "LOBP Facilities", "In-Line Blending", "Grease Plants" }
            ),
            new(
                3,
                "Petroleum Refineries & Terminals",
                "Process fractionation, storage tank farms, and specialized heat exchange systems.",
                "flame",
                new List<string> { "Storage Terminals", "Fractionation Skids", "ASME Vessels" }
            ),
            new(
                4,
                "Transformer & Electrical Utilities",
                "Regeneration and high-vacuum purification systems for insulating oils.",
                "zap",
                new List<string> { "Dielectric Oil Systems", "Mobile Purifiers", "Degasification" }
            ),
            new(
                5,
                "Chemical & Solvent Processors",
                "Evaporators and closed-loop solvent recovery units for high-purity chemical processing.",
                "beaker",
                new List<string> { "Solvent Recovery", "Thin Film Units", "Vacuum Columns" }
            ),
            new(
                6,
                "Heavy Manufacturing & Steel Mills",
                "On-site lube recycling, hydraulic fluid reclamation, and industrial utility backbones.",
                "factory",
                new List<string> { "Fluid Reclamation", "Centralized Lube", "Plant Utilities" }
            )
        };

        _capabilities = new List<ProjectCapability>
        {
            new(
                1,
                "Turnkey Re-Refining Plant Setup",
                "Plant Engineering",
                "Turnkey delivery of used lube oil re-refining plants utilizing WFE and solvent extraction technology.",
                new List<string> { "WFE thin film distillation", "Solvent extraction modules", "Base oil fractionation" }
            ),
            new(
                2,
                "Automated LOBP Facility Engineering",
                "Lube Manufacturing",
                "End-to-end design and fabrication of automated batch lube oil blending and packaging plants.",
                new List<string> { "ABB blending kettles", "Piggable manifolds", "Automated drum filling" }
            ),
            new(
                3,
                "Thin Film & High-Vacuum Distillation",
                "Thermal Separation",
                "Specialized thermal separation systems operating under ultra-low vacuum for heat-sensitive fluids.",
                new List<string> { "ATFE & WFE evaporators", "Short path molecular units", "Internal condensers" }
            ),
            new(
                4,
                "Modular Process Skids & Piping",
                "Skid Fabrication",
                "Pre-assembled, factory-tested modular process skids minimizing on-site construction time.",
                new List<string> { "Pre-commissioned skids", "Process piping spools", "Integrated PLC cabinets" }
            ),
            new(
                5,
                "Brownfield Plant Modernization",
                "Facility Upgrades",
                "Retrofitting existing recycling or blending plants with modern thin-film evaporators and automation.",
                new List<string> { "Yield improvement", "Clay polishing replacement", "SCADA automation upgrades" }
            )
        };
    }

    public Task<IReadOnlyList<PlantSolutionDto>> GetPlantSolutionsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PlantSolutionDto> dtos = _plantSolutions.Select(p => new PlantSolutionDto
        {
            Id = p.Id,
            Title = p.Title,
            Category = p.Category,
            ShortDescription = p.ShortDescription,
            CapacityRange = p.CapacityRange,
            CoreTechnology = p.CoreTechnology,
            OutputQuality = p.OutputQuality,
            KeyFeatures = new List<string>(p.KeyFeatures),
            Icon = p.Icon
        }).ToList().AsReadOnly();

        return Task.FromResult(dtos);
    }

    public Task<PlantSolutionDto?> GetPlantSolutionByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _plantSolutions.FirstOrDefault(p => p.Id == id);
        if (item == null) return Task.FromResult<PlantSolutionDto?>(null);

        var dto = new PlantSolutionDto
        {
            Id = item.Id,
            Title = item.Title,
            Category = item.Category,
            ShortDescription = item.ShortDescription,
            CapacityRange = item.CapacityRange,
            CoreTechnology = item.CoreTechnology,
            OutputQuality = item.OutputQuality,
            KeyFeatures = new List<string>(item.KeyFeatures),
            Icon = item.Icon
        };

        return Task.FromResult<PlantSolutionDto?>(dto);
    }

    public Task<IReadOnlyList<ServiceItemDto>> GetAllServicesAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ServiceItemDto> dtos = _services.Select(s => new ServiceItemDto
        {
            Id = s.Id,
            Title = s.Title,
            ShortDescription = s.ShortDescription,
            ScopeItems = new List<string>(s.ScopeItems),
            Icon = s.Icon,
            Category = s.Category.ToString()
        }).ToList().AsReadOnly();

        return Task.FromResult(dtos);
    }

    public Task<ServiceItemDto?> GetServiceByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _services.FirstOrDefault(s => s.Id == id);
        if (item == null) return Task.FromResult<ServiceItemDto?>(null);

        var dto = new ServiceItemDto
        {
            Id = item.Id,
            Title = item.Title,
            ShortDescription = item.ShortDescription,
            ScopeItems = new List<string>(item.ScopeItems),
            Icon = item.Icon,
            Category = item.Category.ToString()
        };

        return Task.FromResult<ServiceItemDto?>(dto);
    }

    public Task<IReadOnlyList<IndustryItemDto>> GetIndustriesAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<IndustryItemDto> dtos = _industries.Select(i => new IndustryItemDto
        {
            Id = i.Id,
            Name = i.Name,
            Description = i.Description,
            Icon = i.Icon,
            KeyAreas = new List<string>(i.KeyAreas)
        }).ToList().AsReadOnly();

        return Task.FromResult(dtos);
    }

    public Task<IReadOnlyList<ProjectCapabilityDto>> GetProjectCapabilitiesAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ProjectCapabilityDto> dtos = _capabilities.Select(c => new ProjectCapabilityDto
        {
            Id = c.Id,
            Title = c.Title,
            Category = c.Category,
            Description = c.Description,
            RepresentativeAreas = new List<string>(c.RepresentativeAreas)
        }).ToList().AsReadOnly();

        return Task.FromResult(dtos);
    }
}
