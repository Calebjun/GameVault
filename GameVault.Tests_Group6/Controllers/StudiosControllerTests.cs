// Author: Layan Khalaf
// Purpose: Unit tests for the MVC client's StudiosController (requirement 10).

using System.Net;
using GameVault.Tests.Helpers;
using GameVault.WebClient.Controllers;
using GameVault.WebClient.Models;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

// Moq fakes IGameVaultApiService, so no real API is needed

namespace GameVault.Tests.Controllers;

public class StudiosControllerTests
{
    private readonly Mock<IGameVaultApiService> _api = new();

    private StudiosController CreateController(string method = "GET") =>
        new StudiosController(_api.Object).WithContext(method, "/Studios");

    // studios list is sorted A-Z by name
    [Fact]
    public async Task Index_ReturnsStudiosSortedByName()
    {
        _api.Setup(a => a.GetStudiosAsync()).ReturnsAsync(new ApiResult<List<StudioDto>>
        {
            Success = true,
            StatusCode = HttpStatusCode.OK,
            Data = new List<StudioDto> { new StudioDto { Id = 1, Name = "Nintendo" }, new StudioDto { Id = 2, Name = "Bungie" } }
        });
        var controller = CreateController();

        var result = await controller.Index();

        var model = Assert.IsAssignableFrom<List<StudioDto>>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal(new[] { "Bungie", "Nintendo" }, model.Select(s => s.Name));
    }

    // 403 = Gamer is not Admin -> red banner
    [Fact]
    public async Task Create_Post_Api403_ShowsForbiddenBanner()
    {
        _api.Setup(a => a.CreateStudioAsync(It.IsAny<StudioDto>()))
            .ReturnsAsync(new ApiResult { Success = false, StatusCode = HttpStatusCode.Forbidden });
        var controller = CreateController("POST");

        var result = await controller.Create(new StudioDto { Name = "Valve", Country = "USA", FoundedYear = 1996 });

        Assert.Equal(nameof(StudiosController.Index), Assert.IsType<RedirectToActionResult>(result).ActionName);
        Assert.Equal("403 Forbidden: Admin role required!", controller.TempData["Error"]);
    }

    // 404 = studio does not exist -> banner, back to the list
    [Fact]
    public async Task Edit_Get_Api404_RedirectsToIndex_WithNotFoundBanner()
    {
        _api.Setup(a => a.GetStudioAsync(99))
            .ReturnsAsync(new ApiResult<StudioDto> { Success = false, StatusCode = HttpStatusCode.NotFound });
        var controller = CreateController();

        var result = await controller.Edit(99);

        Assert.Equal(nameof(StudiosController.Index), Assert.IsType<RedirectToActionResult>(result).ActionName);
        Assert.StartsWith("404", controller.TempData["Error"]?.ToString());
    }

    // Edit sends the id from the URL to PUT /api/studios/{id}
    [Fact]
    public async Task Edit_Post_SendsRouteIdToApi()
    {
        _api.Setup(a => a.UpdateStudioAsync(4, It.Is<StudioDto>(s => s.Id == 4)))
            .ReturnsAsync(new ApiResult { Success = true, StatusCode = HttpStatusCode.NoContent });
        var controller = CreateController("POST");

        var result = await controller.Edit(4, new StudioDto { Name = "FromSoftware", Country = "Japan", FoundedYear = 1986 });

        Assert.Equal(nameof(StudiosController.Index), Assert.IsType<RedirectToActionResult>(result).ActionName);
        _api.Verify(a => a.UpdateStudioAsync(4, It.IsAny<StudioDto>()), Times.Once);
    }

    // Delete works -> back to the list with a success message
    [Fact]
    public async Task Delete_Success_RedirectsToIndex()
    {
        _api.Setup(a => a.DeleteStudioAsync(2))
            .ReturnsAsync(new ApiResult { Success = true, StatusCode = HttpStatusCode.NoContent });
        var controller = CreateController("POST");

        var result = await controller.Delete(2);

        Assert.Equal(nameof(StudiosController.Index), Assert.IsType<RedirectToActionResult>(result).ActionName);
        Assert.NotNull(controller.TempData["Success"]);
    }
}
