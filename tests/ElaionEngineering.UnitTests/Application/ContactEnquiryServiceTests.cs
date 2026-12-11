using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using ElaionEngineering.Application.Services;
using ElaionEngineering.Domain.Entities;
using Moq;
using Xunit;

namespace ElaionEngineering.UnitTests.Application;

public class ContactEnquiryServiceTests
{
    private readonly Mock<IGoogleFormsSubmissionService> _googleFormsMock;
    private readonly ContactEnquiryService _sut;

    public ContactEnquiryServiceTests()
    {
        _googleFormsMock = new Mock<IGoogleFormsSubmissionService>();
        _sut = new ContactEnquiryService(_googleFormsMock.Object);
    }

    [Fact]
    public async Task ProcessEnquiryAsync_WithInvalidData_DoesNotCallIntegrationAndReturnsFailure()
    {
        // Arrange
        var invalidEnquiry = new ContactEnquiryDto
        {
            Name = "", // Invalid: empty
            Email = "invalid-email",
            Message = "Short"
        };

        // Act
        var result = await _sut.ProcessEnquiryAsync(invalidEnquiry);

        // Assert
        Assert.False(result.Success);
        Assert.NotEmpty(result.ValidationErrors);
        _googleFormsMock.Verify(x => x.SubmitEnquiryAsync(It.IsAny<ContactEnquiry>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ProcessEnquiryAsync_WithValidData_CallsIntegrationAndReturnsResult()
    {
        // Arrange
        var validEnquiry = new ContactEnquiryDto
        {
            Name = "Jane Smith",
            CompanyName = "Apex Industrial",
            Email = "jane@apexindustrial.com",
            PhoneNumber = "+1 555-987-6543",
            IndustryOrService = "Factory Setup",
            ProjectLocation = "Chicago, IL",
            Message = "Requesting assistance for production line layout."
        };

        _googleFormsMock
            .Setup(x => x.SubmitEnquiryAsync(It.IsAny<ContactEnquiry>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ContactSubmissionResultDto.Successful("Enquiry submitted successfully."));

        // Act
        var result = await _sut.ProcessEnquiryAsync(validEnquiry);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Enquiry submitted successfully.", result.Message);
        _googleFormsMock.Verify(x => x.SubmitEnquiryAsync(It.IsAny<ContactEnquiry>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
