using ElaionEngineering.Application.Services;
using Xunit;

namespace ElaionEngineering.UnitTests.Application;

public class ServiceCatalogServiceTests
{
    private readonly ServiceCatalogService _sut;

    public ServiceCatalogServiceTests()
    {
        _sut = new ServiceCatalogService();
    }

    [Fact]
    public async Task GetAllServicesAsync_ReturnsSixCoreServices()
    {
        // Act
        var services = await _sut.GetAllServicesAsync();

        // Assert
        Assert.NotNull(services);
        Assert.Equal(6, services.Count);
        Assert.Contains(services, s => s.Title == "Engineering Consultancy");
        Assert.Contains(services, s => s.Title == "Industrial Project Execution");
        Assert.Contains(services, s => s.Title == "Factory and Manufacturing Setup");
        Assert.Contains(services, s => s.Title == "Petroleum and Process Industries");
        Assert.Contains(services, s => s.Title == "Industrial Infrastructure");
        Assert.Contains(services, s => s.Title == "Project Planning and Management");
    }

    [Fact]
    public async Task GetServiceByIdAsync_WithValidId_ReturnsService()
    {
        // Act
        var service = await _sut.GetServiceByIdAsync(1);

        // Assert
        Assert.NotNull(service);
        Assert.Equal(1, service.Id);
        Assert.Equal("Engineering Consultancy", service.Title);
        Assert.NotEmpty(service.ScopeItems);
    }

    [Fact]
    public async Task GetServiceByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Act
        var service = await _sut.GetServiceByIdAsync(999);

        // Assert
        Assert.Null(service);
    }

    [Fact]
    public async Task GetIndustriesAsync_ReturnsSixIndustries()
    {
        // Act
        var industries = await _sut.GetIndustriesAsync();

        // Assert
        Assert.NotNull(industries);
        Assert.Equal(6, industries.Count);
        Assert.Contains(industries, i => i.Name.Contains("Manufacturing"));
        Assert.Contains(industries, i => i.Name.Contains("Petroleum"));
    }

    [Fact]
    public async Task GetProjectCapabilitiesAsync_ReturnsCapabilitiesList()
    {
        // Act
        var capabilities = await _sut.GetProjectCapabilitiesAsync();

        // Assert
        Assert.NotNull(capabilities);
        Assert.Equal(5, capabilities.Count);
        Assert.All(capabilities, c => Assert.False(string.IsNullOrWhiteSpace(c.Description)));
    }

    [Fact]
    public async Task GetPlantSolutionsAsync_ReturnsSixTurnkeyPlantSolutions()
    {
        // Act
        var plants = await _sut.GetPlantSolutionsAsync();

        // Assert
        Assert.NotNull(plants);
        Assert.Equal(6, plants.Count);
        Assert.Contains(plants, p => p.Title.Contains("Re-Refining"));
        Assert.Contains(plants, p => p.Title.Contains("Lube Oil Blending"));
        Assert.Contains(plants, p => p.Title.Contains("Transformer Oil"));
        Assert.Contains(plants, p => p.Title.Contains("Solvent Extraction"));
        Assert.Contains(plants, p => p.Title.Contains("Evaporator"));
        Assert.Contains(plants, p => p.Title.Contains("EPC"));
    }

    [Fact]
    public async Task GetPlantSolutionByIdAsync_WithValidId_ReturnsPlantSolution()
    {
        // Act
        var plant = await _sut.GetPlantSolutionByIdAsync(1);

        // Assert
        Assert.NotNull(plant);
        Assert.Equal(1, plant.Id);
        Assert.Contains("Re-Refining", plant.Title);
        Assert.False(string.IsNullOrWhiteSpace(plant.CapacityRange));
        Assert.False(string.IsNullOrWhiteSpace(plant.CoreTechnology));
        Assert.NotEmpty(plant.KeyFeatures);
    }

    [Fact]
    public async Task GetPlantSolutionByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Act
        var plant = await _sut.GetPlantSolutionByIdAsync(999);

        // Assert
        Assert.Null(plant);
    }
}
