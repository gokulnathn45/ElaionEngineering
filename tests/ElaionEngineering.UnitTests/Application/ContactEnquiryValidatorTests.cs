using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Validation;
using Xunit;

namespace ElaionEngineering.UnitTests.Application;

public class ContactEnquiryValidatorTests
{
    [Fact]
    public void Validate_WithValidEnquiry_ReturnsSuccess()
    {
        // Arrange
        var enquiry = new ContactEnquiryDto
        {
            Name = "John Doe",
            CompanyName = "Global Energy Corp",
            Email = "john.doe@globalenergy.com",
            PhoneNumber = "+1 555-123-4567",
            IndustryOrService = "Industrial Infrastructure",
            ProjectLocation = "Houston, TX",
            Message = "We are seeking engineering advisory for a plant modernization program."
        };

        // Act
        var result = ContactEnquiryValidator.Validate(enquiry);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_WithEmptyName_ReturnsFailure(string? invalidName)
    {
        // Arrange
        var enquiry = new ContactEnquiryDto
        {
            Name = invalidName!,
            Email = "valid@example.com",
            Message = "This is a valid message describing our project."
        };

        // Act
        var result = ContactEnquiryValidator.Validate(enquiry);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(result.Errors, e => e.Contains("Name is required"));
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("test@")]
    [InlineData("@domain.com")]
    [InlineData("user@domain")]
    public void Validate_WithInvalidEmail_ReturnsFailure(string invalidEmail)
    {
        // Arrange
        var enquiry = new ContactEnquiryDto
        {
            Name = "Valid Name",
            Email = invalidEmail,
            Message = "This is a valid message describing our project."
        };

        // Act
        var result = ContactEnquiryValidator.Validate(enquiry);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(result.Errors, e => e.Contains("valid email address"));
    }

    [Fact]
    public void Validate_WithMessageTooShort_ReturnsFailure()
    {
        // Arrange
        var enquiry = new ContactEnquiryDto
        {
            Name = "Valid Name",
            Email = "valid@example.com",
            Message = "Too short"
        };

        // Act
        var result = ContactEnquiryValidator.Validate(enquiry);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(result.Errors, e => e.Contains("at least 10 characters"));
    }

    [Fact]
    public void Validate_WithNameExceeding100Chars_ReturnsFailure()
    {
        // Arrange
        var enquiry = new ContactEnquiryDto
        {
            Name = new string('A', 101),
            Email = "valid@example.com",
            Message = "This is a valid message describing our project."
        };

        // Act
        var result = ContactEnquiryValidator.Validate(enquiry);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(result.Errors, e => e.Contains("Name cannot exceed 100 characters"));
    }
}
