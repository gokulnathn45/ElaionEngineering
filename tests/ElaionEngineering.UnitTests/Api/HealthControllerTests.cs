using ElaionEngineering.Api.Controllers;
using ElaionEngineering.Application.DTOs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ElaionEngineering.UnitTests.Api;

public class HealthControllerTests
{
    [Fact]
    public void GetHealth_ReturnsOkResultWithHealthyStatus()
    {
        // Arrange
        var envMock = new Mock<IWebHostEnvironment>();
        envMock.Setup(e => e.EnvironmentName).Returns("Testing");
        var controller = new HealthController(envMock.Object);

        // Act
        var actionResult = controller.GetHealth();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<HealthCheckResponseDto>(okResult.Value);
        Assert.Equal("Healthy", response.Status);
        Assert.Equal("Elaion Engineering API", response.Service);
        Assert.Equal("Testing", response.Environment);
    }
}
