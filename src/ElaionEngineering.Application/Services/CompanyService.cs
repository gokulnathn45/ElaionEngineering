using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using ElaionEngineering.Domain.Entities;

namespace ElaionEngineering.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly CompanyProfile _profile;

    public CompanyService()
    {
        _profile = new CompanyProfile
        {
            Name = "Elaion Engineering",
            Tagline = "Turnkey Process Engineering & Industrial Plant Solutions",
            Subtitle = "Turnkey waste oil re-refining plants, automated lube oil blending facilities, and industrial process engineering solutions.",
            Overview = "Welcome to Elaion Engineering. We partner with industrial developers, facility owners, and petroleum refiners to deliver turnkey process plants, thin film re-refining systems, and custom engineering execution.",
            Mission = "To provide energy-efficient, environmentally compliant process plant technologies that transform petroleum residues into high-grade base oils and industrial fluids.",
            Vision = "To be your trusted, long-term engineering and turnkey process plant execution partner.",
            Email = "contact@elaionengineering.com",
            Phone = "+1 (555) 019-2834",
            Address = "Petrochemical & Engineering Park, Building 4",
            WorkingHours = "Monday – Friday: 08:30 – 17:30",
            CoreValues = new List<CoreValue>
            {
                new("Engineering Excellence", "Sound thermodynamic calculations, WFE modeling, and practical problem-solving.", "award"),
                new("Integrity", "Transparent communication and honest, dependable technical evaluations.", "shield-check"),
                new("Quality", "High standards across ASME vessel fabrication, piping, and milestone reviews.", "check-circle"),
                new("Safety Awareness", "Strict adherence to petroleum safety standards, ATEX zoning, and proactive risk mitigation.", "hard-hat"),
                new("Accountability", "Respecting project schedules, cost targets, and taking full ownership of deliverables.", "clipboard-check"),
                new("Client Collaboration", "Attentive listening and dedicated, responsive support for every client worldwide.", "users")
            },
            ApproachSteps = new List<ApproachStep>
            {
                new(1, "Understand Requirements", "We listen carefully to understand your operational goals, feedstock characteristics, and capacity expectations."),
                new(2, "Assess Project Scope", "We review technical feasibility, mass-energy balances, and regulatory standards to define clear boundaries."),
                new(3, "Plan and Coordinate", "We develop detailed P&IDs, 3D equipment layouts, procurement schedules, and civil-mechanical roadmaps."),
                new(4, "Support Implementation", "We provide attentive fabrication oversight, on-site erection management, and electrical/PLC integration."),
                new(5, "Monitor Progress", "We assist with cold/hot commissioning, performance guarantee testing, and operator training.")
            },
            ProcessSteps = new List<ProcessStep>
            {
                new(1, "Feedstock Pretreatment", "Phase 01: Pretreatment", "Filtering particulates, mechanical impurities, and gravity separation of free water.", "Feedstock: Used Oil / Black Oil", "Mesh filtration & settling tanks"),
                new(2, "Flash Dehydration", "Phase 02: Dehydration", "Atmospheric and low-vacuum stripping to remove light hydrocarbons, fuel cut, and residual moisture.", "Output: Dry Feedstock + Light Fuel Cut", "Flash distillation column"),
                new(3, "Thin Film Evaporation", "Phase 03: WFE Distillation", "High-vacuum wiped film distillation separating lube fractions from heavy asphalt flux residue without cracking.", "Output: Lube Distillate + Asphalt Residue", "Agitated Thin Film Evaporator (WFE)"),
                new(4, "Solvent Extraction & Finishing", "Phase 04: Extraction", "Solvent extraction and polishing reducing sulfur, aromatics, and dark color bodies.", "Output: Clear API Group I/II Base Oil", "Solvent extraction & recovery (>99.5%)"),
                new(5, "Lube Blending & Packaging", "Phase 05: Blending & Packaging", "Automated batch additive blending producing finished engine oils, hydraulic oils, and gear lubricants.", "Output: Finished Lubricants in Drums/IBC", "Automated Batch Blending (ABB) & Filling")
            }
        };
    }

    public Task<CompanyProfileDto> GetCompanyProfileAsync(CancellationToken cancellationToken = default)
    {
        var dto = new CompanyProfileDto
        {
            Name = _profile.Name,
            Tagline = _profile.Tagline,
            Subtitle = _profile.Subtitle,
            Overview = _profile.Overview,
            Mission = _profile.Mission,
            Vision = _profile.Vision,
            Email = _profile.Email,
            Phone = _profile.Phone,
            Address = _profile.Address,
            WorkingHours = _profile.WorkingHours,
            CoreValues = _profile.CoreValues.Select(v => new CoreValueDto
            {
                Title = v.Title,
                Description = v.Description,
                Icon = v.Icon
            }).ToList(),
            ApproachSteps = _profile.ApproachSteps.Select(s => new ApproachStepDto
            {
                StepNumber = s.StepNumber,
                Title = s.Title,
                Description = s.Description
            }).ToList(),
            ProcessSteps = _profile.ProcessSteps.Select(p => new ProcessStepDto
            {
                StepNumber = p.StepNumber,
                Title = p.Title,
                StageName = p.StageName,
                Description = p.Description,
                InputOutput = p.InputOutput,
                KeyTech = p.KeyTech
            }).ToList()
        };

        return Task.FromResult(dto);
    }

    public Task<IReadOnlyList<CoreValueDto>> GetCoreValuesAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CoreValueDto> values = _profile.CoreValues.Select(v => new CoreValueDto
        {
            Title = v.Title,
            Description = v.Description,
            Icon = v.Icon
        }).ToList().AsReadOnly();

        return Task.FromResult(values);
    }

    public Task<IReadOnlyList<ApproachStepDto>> GetApproachStepsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ApproachStepDto> steps = _profile.ApproachSteps.Select(s => new ApproachStepDto
        {
            StepNumber = s.StepNumber,
            Title = s.Title,
            Description = s.Description
        }).ToList().AsReadOnly();

        return Task.FromResult(steps);
    }

    public Task<IReadOnlyList<ProcessStepDto>> GetProcessStepsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ProcessStepDto> steps = _profile.ProcessSteps.Select(p => new ProcessStepDto
        {
            StepNumber = p.StepNumber,
            Title = p.Title,
            StageName = p.StageName,
            Description = p.Description,
            InputOutput = p.InputOutput,
            KeyTech = p.KeyTech
        }).ToList().AsReadOnly();

        return Task.FromResult(steps);
    }
}
