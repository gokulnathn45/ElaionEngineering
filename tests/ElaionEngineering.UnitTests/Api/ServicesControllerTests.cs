using ElaionEngineering.Api.Controllers;
using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace ElaionEngineering.UnitTests.Api;

public class ServicesControllerTests
{
    private readonly Mock<IServiceCatalogService> _catalogServiceMock;
    private readonly ServicesController _sut;

    public ServicesControllerTests()
    {
        _catalogServiceMock = new Mock<IServiceCatalogService>();
        _sut = new ServicesController(_catalogServiceMock.Object, NullLogger<ServicesController>.Instance);
    }

    [Fact]
    public async Task GetAllServices_ReturnsOkWithServicesList()
    {
        // Arrange
        var mockServices = new List<ServiceItemDto>
        {
            new() { Id = 1, Title = "Engineering Consultancy" },
            new() { Id = 2, Title = "Industrial Project Execution" }
        };

        _catalogServiceMock
            .Setup(x => x.GetAllServicesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockServices);

        // Act
        var result = await _sut.GetAllServices(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var services = Assert.IsAssignableFrom<IReadOnlyList<ServiceItemDto>>(okResult.Value);
        Assert.Equal(2, services.Count);
    }

    [Fact]
    public async Task GetServiceById_WhenFound_ReturnsOk()
    {
        // Arrange
        var mockService = new ServiceItemDto { Id = 1, Title = "Engineering Consultancy" };

        _catalogServiceMock
            .Setup(x => x.GetServiceByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockService);

        // Act
        var result = await _sut.GetServiceById(1, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var service = Assert.IsType<ServiceItemDto>(okResult.Value);
        Assert.Equal(1, service.Id);
    }

    [Fact]
    public async Task GetServiceById_WhenNotFound_ReturnsNotFound()
    {
        // Arrange
        _catalogServiceMock
            .Setup(x => x.GetServiceByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ServiceItemDto?)null);

        // Act
        var result = await _sut.GetServiceById(999, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetPlantSolutions_ReturnsOkWithPlantsList()
    {
        // Arrange
        var mockPlants = new List<PlantSolutionDto>
        {
            new() { Id = 1, Title = "Used Lube Oil Re-Refining Plant", CoreTechnology = "Thin Film / WFE" },
            new() { Id = 2, Title = "Automated LOBP", CoreTechnology = "Automated Batch Blending" }
        };

        _catalogServiceMock
            .Setup(x => x.GetPlantSolutionsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockPlants);

        // Act
        var result = await _sut.GetPlantSolutions(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var plants = Assert.IsAssignableFrom<IReadOnlyList<PlantSolutionDto>>(okResult.Value);
        Assert.Equal(2, plants.Count);
    }

    [Fact]
    public async Task GetPlantSolutionById_WhenFound_ReturnsOk()
    {
        // Arrange
        var mockPlant = new PlantSolutionDto { Id = 1, Title = "Used Lube Oil Re-Refining Plant" };

        _catalogServiceMock
            .Setup(x => x.GetPlantSolutionByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockPlant);

        // Act
        var result = await _sut.GetPlantSolutionById(1, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var plant = Assert.IsType<PlantSolutionDto>(okResult.Value);
        Assert.Equal(1, plant.Id);
    }

    [Fact]
    public async Task GetPlantSolutionById_WhenNotFound_ReturnsNotFound()
    {
        // Arrange
        _catalogServiceMock
            .Setup(x => x.GetPlantSolutionByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PlantSolutionDto?)null);

        // Act
        var result = await _sut.GetPlantSolutionById(999, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }
}
