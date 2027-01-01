using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PhotoMap.Api.Controllers;
using PhotoMap.Api.DTOs;
using PhotoMap.Api.Services;

namespace PhotoMap.Api.Services.Tests;

public class MapboxControllerTests
{
    [Fact]
    public void GetToken_ShouldReturnTheConfiguredAccessToken()
    {
        // Arrange
        var controller = CreateController("pk.test");

        // Act
        var result = controller.GetToken();

        // Assert
        var dto = Assert.IsType<MapboxTokenDto>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal("pk.test", dto.AccessToken);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GetToken_ShouldReturnNotFound_WhenNoAccessTokenIsConfigured(string? accessToken)
    {
        // Arrange
        var controller = CreateController(accessToken);

        // Act
        var result = controller.GetToken();

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    private static MapboxController CreateController(string? accessToken)
    {
        var settings = Options.Create(new MapboxSettings { AccessToken = accessToken });

        return new MapboxController(settings);
    }
}
