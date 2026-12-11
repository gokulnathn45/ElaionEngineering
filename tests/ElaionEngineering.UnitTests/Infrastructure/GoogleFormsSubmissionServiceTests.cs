using System.Net;
using ElaionEngineering.Domain.Entities;
using ElaionEngineering.Infrastructure.Configuration;
using ElaionEngineering.Infrastructure.Integrations.GoogleForms;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using Xunit;

namespace ElaionEngineering.UnitTests.Infrastructure;

public class GoogleFormsSubmissionServiceTests
{
    [Fact]
    public async Task SubmitEnquiryAsync_WhenNotConfigured_ReturnsSetupNoticeWithFallback()
    {
        // Arrange
        var unconfiguredOptions = new GoogleFormsOptions
        {
            IsEnabled = true,
            FormId = "REPLACE_WITH_GOOGLE_FORM_ID",
            DirectFormUrl = "https://forms.google.com/test",
            FieldEntries = new GoogleFormsFieldEntries()
        };

        var optionsWrapper = Options.Create(unconfiguredOptions);
        var httpClient = new HttpClient();
        var service = new GoogleFormsSubmissionService(httpClient, optionsWrapper, NullLogger<GoogleFormsSubmissionService>.Instance);

        var enquiry = new ContactEnquiry
        {
            Name = "Test User",
            Email = "test@example.com",
            Message = "Test message for enquiry."
        };

        // Act
        var result = await service.SubmitEnquiryAsync(enquiry);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("initialized by the administration", result.Message);
        Assert.Equal("https://forms.google.com/test", result.FallbackUrl);
    }

    [Fact]
    public async Task SubmitEnquiryAsync_WhenConfiguredAndHttpSucceeds_ReturnsSuccess()
    {
        // Arrange
        var configuredOptions = new GoogleFormsOptions
        {
            IsEnabled = true,
            FormId = "1FAIpQLSc_EXAMPLE_ID",
            FieldEntries = new GoogleFormsFieldEntries
            {
                NameEntryId = "entry.1001",
                EmailEntryId = "entry.1002",
                MessageEntryId = "entry.1003"
            }
        };

        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK
            });

        var httpClient = new HttpClient(handlerMock.Object);
        var service = new GoogleFormsSubmissionService(httpClient, Options.Create(configuredOptions), NullLogger<GoogleFormsSubmissionService>.Instance);

        var enquiry = new ContactEnquiry
        {
            Name = "Alex Vance",
            Email = "alex@example.com",
            Message = "Valid project inquiry details here."
        };

        // Act
        var result = await service.SubmitEnquiryAsync(enquiry);

        // Assert
        Assert.True(result.Success);
        Assert.Contains("successfully", result.Message);
    }

    [Fact]
    public async Task SubmitEnquiryAsync_WhenHttpFails_ReturnsFailureWithFallback()
    {
        // Arrange
        var configuredOptions = new GoogleFormsOptions
        {
            IsEnabled = true,
            FormId = "1FAIpQLSc_EXAMPLE_ID",
            FieldEntries = new GoogleFormsFieldEntries
            {
                NameEntryId = "entry.1001",
                EmailEntryId = "entry.1002",
                MessageEntryId = "entry.1003"
            }
        };

        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.InternalServerError
            });

        var httpClient = new HttpClient(handlerMock.Object);
        var service = new GoogleFormsSubmissionService(httpClient, Options.Create(configuredOptions), NullLogger<GoogleFormsSubmissionService>.Instance);

        var enquiry = new ContactEnquiry
        {
            Name = "Alex Vance",
            Email = "alex@example.com",
            Message = "Valid project inquiry details here."
        };

        // Act
        var result = await service.SubmitEnquiryAsync(enquiry);

        // Assert
        Assert.False(result.Success);
        Assert.True(result.RequiresFallbackRedirect);
    }
}
