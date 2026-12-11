using System.Net;
using System.Net.Http.Json;
using ElaionEngineering.Api;
using ElaionEngineering.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ElaionEngineering.IntegrationTests;

public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<ApiMarker>>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(WebApplicationFactory<ApiMarker> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ReturnsOk_WithHealthyStatus()
    {
        // Act
        var response = await _client.GetAsync("/api/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadFromJsonAsync<HealthCheckResponseDto>();
        Assert.NotNull(content);
        Assert.Equal("Healthy", content.Status);
        Assert.Equal("Elaion Engineering API", content.Service);
    }

    [Fact]
    public async Task GetCompany_ReturnsOk_WithCompanyProfile()
    {
        // Act
        var response = await _client.GetAsync("/api/company");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadFromJsonAsync<CompanyProfileDto>();
        Assert.NotNull(content);
        Assert.Equal("Elaion Engineering", content.Name);
        Assert.Equal("Turnkey Process Engineering & Industrial Plant Solutions", content.Tagline);
        Assert.Equal(6, content.CoreValues.Count);
        Assert.Equal(5, content.ApproachSteps.Count);
        Assert.Equal(5, content.ProcessSteps.Count);
    }

    [Fact]
    public async Task GetServices_ReturnsOk_WithSixServices()
    {
        // Act
        var response = await _client.GetAsync("/api/services");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadFromJsonAsync<List<ServiceItemDto>>();
        Assert.NotNull(content);
        Assert.Equal(6, content.Count);
    }

    [Fact]
    public async Task GetServiceById_ExistingId_ReturnsOk()
    {
        // Act
        var response = await _client.GetAsync("/api/services/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadFromJsonAsync<ServiceItemDto>();
        Assert.NotNull(content);
        Assert.Equal(1, content.Id);
        Assert.Equal("Engineering Consultancy", content.Title);
    }

    [Fact]
    public async Task GetServiceById_NonExistingId_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/services/9999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetPlantSolutions_ReturnsOk_WithSixPlants()
    {
        // Act
        var response = await _client.GetAsync("/api/services/plants");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadFromJsonAsync<List<PlantSolutionDto>>();
        Assert.NotNull(content);
        Assert.Equal(6, content.Count);
        Assert.Contains(content, p => p.Title.Contains("Re-Refining"));
        Assert.Contains(content, p => p.Title.Contains("LOBP"));
    }

    [Fact]
    public async Task GetProcessFlow_ReturnsOk_WithFiveSteps()
    {
        // Act
        var response = await _client.GetAsync("/api/company/process-flow");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadFromJsonAsync<List<ProcessStepDto>>();
        Assert.NotNull(content);
        Assert.Equal(5, content.Count);
        Assert.Equal("Feedstock Pretreatment", content[0].Title);
    }
}
