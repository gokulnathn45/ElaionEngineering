using ElaionEngineering.Application.DTOs;

namespace ElaionEngineering.Application.Interfaces;

public interface ICompanyService
{
    Task<CompanyProfileDto> GetCompanyProfileAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CoreValueDto>> GetCoreValuesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApproachStepDto>> GetApproachStepsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProcessStepDto>> GetProcessStepsAsync(CancellationToken cancellationToken = default);
}
