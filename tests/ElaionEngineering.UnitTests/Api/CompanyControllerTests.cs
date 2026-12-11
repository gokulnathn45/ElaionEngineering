using ElaionEngineering.Api.Controllers;
using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace ElaionEngineering.UnitTests.Api;

public class CompanyControllerTests
{
    private readonly Mock<ICompanyService> _companyServiceMock;
    private readonly CompanyController _sut;

    public CompanyControllerTests()
    {
        _companyServiceMock = new Mock<ICompanyService>();
        _sut = new CompanyController(_companyServiceMock.Object, NullLogger<CompanyController>.Instance);
    }

    [Fact]
    public async Task GetCompanyInfo_ReturnsOkWithProfile()
    {
        // Arrange
        var mockProfile = new CompanyProfileDto
        {
            Name = "Elaion Engineering",
            Tagline = "Advanced Process Plants & Petroleum Engineering"
        };

        _companyServiceMock
            .Setup(x => x.GetCompanyProfileAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockProfile);

        // Act
        var result = await _sut.GetCompanyInfo(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedProfile = Assert.IsType<CompanyProfileDto>(okResult.Value);
        Assert.Equal("Elaion Engineering", returnedProfile.Name);
    }

    [Fact]
    public async Task GetCoreValues_ReturnsOkWithValues()
    {
        // Arrange
        var mockValues = new List<CoreValueDto>
        {
            new() { Title = "Quality", Description = "High standards" }
        };

        _companyServiceMock
            .Setup(x => x.GetCoreValuesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockValues);

        // Act
        var result = await _sut.GetCoreValues(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var values = Assert.IsAssignableFrom<IReadOnlyList<CoreValueDto>>(okResult.Value);
        Assert.Single(values);
    }

    [Fact]
    public async Task GetProcessFlow_ReturnsOkWithSteps()
    {
        // Arrange
        var mockSteps = new List<ProcessStepDto>
        {
            new() { StepNumber = 1, Title = "Feedstock Pretreatment", StageName = "Phase 01" }
        };

        _companyServiceMock
            .Setup(x => x.GetProcessStepsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockSteps);

        // Act
        var result = await _sut.GetProcessFlow(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var steps = Assert.IsAssignableFrom<IReadOnlyList<ProcessStepDto>>(okResult.Value);
        Assert.Single(steps);
        Assert.Equal("Feedstock Pretreatment", steps[0].Title);
    }
}
