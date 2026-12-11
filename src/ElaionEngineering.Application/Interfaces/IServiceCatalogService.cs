using ElaionEngineering.Application.DTOs;

namespace ElaionEngineering.Application.Interfaces;

public interface IServiceCatalogService
{
    Task<IReadOnlyList<PlantSolutionDto>> GetPlantSolutionsAsync(CancellationToken cancellationToken = default);
    Task<PlantSolutionDto?> GetPlantSolutionByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServiceItemDto>> GetAllServicesAsync(CancellationToken cancellationToken = default);
    Task<ServiceItemDto?> GetServiceByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<IndustryItemDto>> GetIndustriesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectCapabilityDto>> GetProjectCapabilitiesAsync(CancellationToken cancellationToken = default);
}
