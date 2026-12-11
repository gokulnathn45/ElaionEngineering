using ElaionEngineering.Application.Services;
using Xunit;

namespace ElaionEngineering.UnitTests.Application;

public class CompanyServiceTests
{
    private readonly CompanyService _sut;

    public CompanyServiceTests()
    {
        _sut = new CompanyService();
    }

    [Fact]
    public async Task GetCompanyProfileAsync_ReturnsCompleteProfile()
    {
        // Act
        var result = await _sut.GetCompanyProfileAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Elaion Engineering", result.Name);
        Assert.Equal("Turnkey Process Engineering & Industrial Plant Solutions", result.Tagline);
        Assert.False(string.IsNullOrWhiteSpace(result.Overview));
        Assert.False(string.IsNullOrWhiteSpace(result.Mission));
        Assert.False(string.IsNullOrWhiteSpace(result.Vision));
        Assert.Equal(6, result.CoreValues.Count);
        Assert.Equal(5, result.ApproachSteps.Count);
        Assert.Equal(5, result.ProcessSteps.Count);
    }

    [Fact]
    public async Task GetCoreValuesAsync_ReturnsSixCoreValues()
    {
        // Act
        var values = await _sut.GetCoreValuesAsync();

        // Assert
        Assert.NotNull(values);
        Assert.Equal(6, values.Count);
        Assert.Contains(values, v => v.Title == "Engineering Excellence");
        Assert.Contains(values, v => v.Title == "Safety Awareness");
        Assert.Contains(values, v => v.Title == "Integrity");
    }

    [Fact]
    public async Task GetApproachStepsAsync_ReturnsFiveStepsInOrder()
    {
        // Act
        var steps = await _sut.GetApproachStepsAsync();

        // Assert
        Assert.NotNull(steps);
        Assert.Equal(5, steps.Count);
        for (int i = 0; i < steps.Count; i++)
        {
            Assert.Equal(i + 1, steps[i].StepNumber);
        }
        Assert.Equal("Understand Requirements", steps[0].Title);
        Assert.Equal("Monitor Progress", steps[4].Title);
    }

    [Fact]
    public async Task GetProcessStepsAsync_ReturnsFiveProcessStepsInOrder()
    {
        // Act
        var steps = await _sut.GetProcessStepsAsync();

        // Assert
        Assert.NotNull(steps);
        Assert.Equal(5, steps.Count);
        for (int i = 0; i < steps.Count; i++)
        {
            Assert.Equal(i + 1, steps[i].StepNumber);
        }
        Assert.Equal("Feedstock Pretreatment", steps[0].Title);
        Assert.Equal("Lube Blending & Packaging", steps[4].Title);
    }
}
