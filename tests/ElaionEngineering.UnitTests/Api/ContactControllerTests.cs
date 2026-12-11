using ElaionEngineering.Api.Controllers;
using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace ElaionEngineering.UnitTests.Api;

public class ContactControllerTests
{
    private readonly Mock<IContactEnquiryService> _contactServiceMock;
    private readonly ContactController _sut;

    public ContactControllerTests()
    {
        _contactServiceMock = new Mock<IContactEnquiryService>();
        _sut = new ContactController(_contactServiceMock.Object, NullLogger<ContactController>.Instance);
    }

    [Fact]
    public async Task SubmitContactEnquiry_WhenSuccess_ReturnsOk()
    {
        // Arrange
        var enquiryDto = new ContactEnquiryDto
        {
            Name = "John Doe",
            Email = "john@example.com",
            Message = "Valid project message here."
        };

        _contactServiceMock
            .Setup(x => x.ProcessEnquiryAsync(enquiryDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ContactSubmissionResultDto.Successful());

        // Act
        var result = await _sut.SubmitContactEnquiry(enquiryDto, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ContactSubmissionResultDto>(okResult.Value);
        Assert.True(response.Success);
    }

    [Fact]
    public async Task SubmitContactEnquiry_WhenValidationFails_ReturnsBadRequest()
    {
        // Arrange
        var enquiryDto = new ContactEnquiryDto();
        var failure = ContactSubmissionResultDto.Failed("Validation failed", new[] { "Name is required." });

        _contactServiceMock
            .Setup(x => x.ProcessEnquiryAsync(enquiryDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failure);

        // Act
        var result = await _sut.SubmitContactEnquiry(enquiryDto, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        var response = Assert.IsType<ContactSubmissionResultDto>(badRequestResult.Value);
        Assert.False(response.Success);
        Assert.Single(response.ValidationErrors);
    }
}
