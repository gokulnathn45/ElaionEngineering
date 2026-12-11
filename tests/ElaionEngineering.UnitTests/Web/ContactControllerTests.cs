using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using ElaionEngineering.Web.Controllers;
using ElaionEngineering.Web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace ElaionEngineering.UnitTests.Web;

public class WebContactControllerTests
{
    private readonly Mock<IContactEnquiryService> _contactServiceMock;
    private readonly ContactController _sut;

    public WebContactControllerTests()
    {
        _contactServiceMock = new Mock<IContactEnquiryService>();
        _sut = new ContactController(_contactServiceMock.Object, NullLogger<ContactController>.Instance);

        // Setup HttpContext
        var httpContext = new DefaultHttpContext();
        _sut.ControllerContext = new ControllerContext { HttpContext = httpContext };
        _sut.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
    }

    [Fact]
    public async Task Submit_WhenAjaxAndValid_ReturnsJsonSuccess()
    {
        // Arrange
        _sut.HttpContext.Request.Headers["X-Requested-With"] = "XMLHttpRequest";

        var model = new ContactFormViewModel
        {
            Name = "John Doe",
            Email = "john@example.com",
            Message = "Detailed scope description here."
        };

        _contactServiceMock
            .Setup(x => x.ProcessEnquiryAsync(It.IsAny<ContactEnquiryDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ContactSubmissionResultDto.Successful("Submitted successfully."));

        // Act
        var result = await _sut.Submit(model, CancellationToken.None);

        // Assert
        var jsonResult = Assert.IsType<JsonResult>(result);
        var successProp = jsonResult.Value?.GetType().GetProperty("success")?.GetValue(jsonResult.Value);
        Assert.Equal(true, successProp);
    }

    [Fact]
    public async Task Submit_WhenAjaxAndInvalidModel_ReturnsJsonFailureWithErrors()
    {
        // Arrange
        _sut.HttpContext.Request.Headers["X-Requested-With"] = "XMLHttpRequest";
        _sut.ModelState.AddModelError("Email", "Please provide a valid email.");

        var model = new ContactFormViewModel();

        // Act
        var result = await _sut.Submit(model, CancellationToken.None);

        // Assert
        var jsonResult = Assert.IsType<JsonResult>(result);
        var successProp = jsonResult.Value?.GetType().GetProperty("success")?.GetValue(jsonResult.Value);
        Assert.Equal(false, successProp);
        var errorsProp = jsonResult.Value?.GetType().GetProperty("errors")?.GetValue(jsonResult.Value);
        Assert.NotNull(errorsProp);
    }

    [Fact]
    public async Task Submit_WhenStandardPostAndValid_RedirectsToIndexWithTempData()
    {
        // Arrange (Standard POST without Ajax header)
        var model = new ContactFormViewModel
        {
            Name = "John Doe",
            Email = "john@example.com",
            Message = "Valid message text here."
        };

        _contactServiceMock
            .Setup(x => x.ProcessEnquiryAsync(It.IsAny<ContactEnquiryDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ContactSubmissionResultDto.Successful("All good!"));

        // Act
        var result = await _sut.Submit(model, CancellationToken.None);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Home", redirectResult.ControllerName);
        Assert.Equal("contact", redirectResult.Fragment);
        Assert.Equal("All good!", _sut.TempData["SubmissionMessage"]);
        Assert.Equal(true, _sut.TempData["SubmissionSuccess"]);
    }

    [Fact]
    public async Task Submit_WhenValidWithPlantCapacityAndScope_ForwardsAllFieldsToService()
    {
        // Arrange
        _sut.HttpContext.Request.Headers["X-Requested-With"] = "XMLHttpRequest";

        var model = new ContactFormViewModel
        {
            Name = "John Doe",
            Email = "john@example.com",
            CompanyName = "Energy Corp",
            PhoneNumber = "+1 555 123 4567",
            IndustryOrService = "Used Lube Oil Re-Refining Plant",
            PlantCapacity = "20 - 50 TPD",
            ScopeOfWork = "Turnkey EPC (Concept to Commissioning)",
            ProjectLocation = "Houston, TX",
            Message = "Need a 30 TPD thin film plant proposal."
        };

        ContactEnquiryDto? capturedDto = null;
        _contactServiceMock
            .Setup(x => x.ProcessEnquiryAsync(It.IsAny<ContactEnquiryDto>(), It.IsAny<CancellationToken>()))
            .Callback<ContactEnquiryDto, CancellationToken>((dto, _) => capturedDto = dto)
            .ReturnsAsync(ContactSubmissionResultDto.Successful("Submitted successfully."));

        // Act
        var result = await _sut.Submit(model, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedDto);
        Assert.Equal("20 - 50 TPD", capturedDto.PlantCapacity);
        Assert.Equal("Turnkey EPC (Concept to Commissioning)", capturedDto.ScopeOfWork);
        Assert.Equal("Used Lube Oil Re-Refining Plant", capturedDto.IndustryOrService);
    }
}
