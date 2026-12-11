using System.Net;
using ElaionEngineering.Web;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ElaionEngineering.IntegrationTests;

public class WebIntegrationTests : IClassFixture<WebApplicationFactory<WebMarker>>
{
    private readonly HttpClient _client;

    public WebIntegrationTests(WebApplicationFactory<WebMarker> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHomePage_ReturnsSuccessAndHtml()
    {
        // Act
        var response = await _client.GetAsync("/");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var contentType = response.Content.Headers.ContentType?.ToString();
        Assert.NotNull(contentType);
        Assert.Contains("text/html", contentType);

        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Elaion Engineering", html);
        Assert.Contains("Turnkey Process Engineering", html);
        Assert.Contains("Plant Solutions", html);
        Assert.Contains("Process Flow", html);
        Assert.Contains("Representative Capabilities", html);
        Assert.Contains("Request Technical Proposal", html);
        Assert.Contains("corporateContactForm", html);
        Assert.Contains("elaion-logo-dark.png", html);
        Assert.Contains("elaion-logo-white.png", html);
    }
}
