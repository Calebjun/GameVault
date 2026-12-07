// Author: Layan Khalaf
// Purpose: Unit tests for the MVC client's GamesController (requirement 10).
//          IGameVaultApiService is mocked with Moq, so each test decides what the "API" answers
//          (200, 400, 401, 403, 404) and checks what the controller does with it.

using System.Net;
using GameVault.Tests.Helpers;
using GameVault.WebClient.Controllers;
using GameVault.WebClient.Infrastructure;
using GameVault.WebClient.Models;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

// New file for requirement 10 - Moq fakes IGameVaultApiService so no real API is needed

namespace GameVault.Tests.Controllers;

public class GamesControllerTests
{
    private readonly Mock<IGameVaultApiService> _api = new();

    // Helpers that build fake API answers (success or an HTTP error code)
    // ----- small helpers to build fake API answers -----
    private static ApiResult Ok() => new() { Success = true, StatusCode = HttpStatusCode.OK };
    private static ApiResult Fail(HttpStatusCode code, string? error = null) => new() { Success = false, StatusCode = code, Error = error };
    private static ApiResult<T> Ok<T>(T data) => new() { Success = true, StatusCode = HttpStatusCode.OK, Data = data };
    private static ApiResult<T> Fail<T>(HttpStatusCode code) => new() { Success = false, StatusCode = code };

    private GamesController CreateController(string method = "GET", string path = "/Games") =>
        new GamesController(_api.Object).WithContext(method, path);

    private static List<GameDto> SampleGames() => new()
    {
        new GameDto { Id = 1, Title = "Zelda", Genre = "Adventure", GameStudioId = 1 },
        new GameDto { Id = 2, Title = "Hades", Genre = "Roguelike", GameStudioId = 2 },
        new GameDto { Id = 3, Title = "Celeste", Genre = "adventure", GameStudioId = 2 },
    };

    // ===================== Index (Web Page 3) =====================

    // List page shows games A-Z and each genre once
    [Fact]
    public async Task Index_ReturnsView_GamesSortedByTitle_GenresDistinct()
    {
        _api.Setup(a => a.GetGamesAsync()).ReturnsAsync(Ok(SampleGames()));
        var controller = CreateController();

        var result = await controller.Index(genre: null);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<GameListViewModel>(view.Model);
        Assert.Equal(new[] { "Celeste", "Hades", "Zelda" }, model.Games.Select(g => g.Title));
        Assert.Equal(2, model.Genres.Count);   // "Adventure" and "adventure" count once
    }

    // Genre filter calls GET /api/games/genre/{genre}
    [Fact]
    public async Task Index_WithGenre_UsesGenreEndpoint()
    {
        _api.Setup(a => a.GetGamesAsync()).ReturnsAsync(Ok(SampleGames()));
        _api.Setup(a => a.GetGamesByGenreAsync("Roguelike"))
            .ReturnsAsync(Ok(new List<GameDto> { SampleGames()[1] }));
        var controller = CreateController();

        var result = await controller.Index(" Roguelike ");   // spaces are trimmed

        var model = Assert.IsType<GameListViewModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal("Hades", Assert.Single(model.Games).Title);
        _api.Verify(a => a.GetGamesByGenreAsync("Roguelike"), Times.Once);
    }

    // 401 = token missing/expired -> clear Session and go to Login
    [Fact]
    public async Task Index_Api401_ClearsSession_AndRedirectsToLogin()
    {
        _api.Setup(a => a.GetGamesAsync()).ReturnsAsync(Fail<List<GameDto>>(HttpStatusCode.Unauthorized));
        var controller = CreateController(path: "/Games");
        controller.HttpContext.Session.SetString(SessionKeys.Token, "expired-token");

        var result = await controller.Index(null);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Login", redirect.ActionName);
        Assert.Equal("Account", redirect.ControllerName);
        Assert.Equal("/Games", redirect.RouteValues!["returnUrl"]);           // comes back here after login
        Assert.Null(controller.HttpContext.Session.GetString(SessionKeys.Token)); // old JWT removed
        Assert.StartsWith("401", controller.TempData["Error"]?.ToString());
    }

    // ===================== Create (Admin) =====================

    // Invalid form never reaches the API
    [Fact]
    public async Task Create_Post_InvalidModel_ReturnsView_AndDoesNotCallApi()
    {
        _api.Setup(a => a.GetStudiosAsync()).ReturnsAsync(Ok(new List<StudioDto>()));
        var controller = CreateController("POST");
        controller.ModelState.AddModelError("Title", "Required");
        var game = new GameDto();

        var result = await controller.Create(game);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(game, view.Model);
        _api.Verify(a => a.CreateGameAsync(It.IsAny<GameDto>()), Times.Never);
    }

    // Admin creates a game -> back to the list with a success message
    [Fact]
    public async Task Create_Post_Success_RedirectsToIndex()
    {
        _api.Setup(a => a.CreateGameAsync(It.IsAny<GameDto>())).ReturnsAsync(Ok());
        var controller = CreateController("POST");

        var result = await controller.Create(new GameDto { Title = "Hades", Genre = "Roguelike", GameStudioId = 2 });

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(GamesController.Index), redirect.ActionName);
        Assert.Contains("Hades", controller.TempData["Success"]?.ToString());
    }

    // 400 from the API shows its message on the form
    [Fact]
    public async Task Create_Post_Api400_ReturnsView_WithApiMessageInModelState()
    {
        _api.Setup(a => a.CreateGameAsync(It.IsAny<GameDto>()))
            .ReturnsAsync(Fail(HttpStatusCode.BadRequest, "Studio 9 does not exist."));
        _api.Setup(a => a.GetStudiosAsync()).ReturnsAsync(Ok(new List<StudioDto>()));
        var controller = CreateController("POST");

        var result = await controller.Create(new GameDto { Title = "X", GameStudioId = 9 });

        Assert.IsType<ViewResult>(result);
        Assert.False(controller.ModelState.IsValid);
        Assert.Equal("Studio 9 does not exist.", controller.ModelState[string.Empty]!.Errors[0].ErrorMessage);
    }

    // 403 = Gamer is not Admin -> red banner
    [Fact]
    public async Task Create_Post_Api403_ShowsForbiddenBanner_AndRedirectsToIndex()
    {
        // A Gamer (not Admin) tries to create a game
        _api.Setup(a => a.CreateGameAsync(It.IsAny<GameDto>())).ReturnsAsync(Fail(HttpStatusCode.Forbidden));
        var controller = CreateController("POST");

        var result = await controller.Create(new GameDto { Title = "X", GameStudioId = 1 });

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(GamesController.Index), redirect.ActionName);
        Assert.Equal("403 Forbidden: Admin role required!", controller.TempData["Error"]);
    }

    // ===================== Edit / Delete (Admin) =====================

    // Edit sends the id from the URL to PUT /api/games/{id}
    [Fact]
    public async Task Edit_Post_SetsIdFromRoute_AndRedirectsToDetails()
    {
        _api.Setup(a => a.UpdateGameAsync(7, It.Is<GameDto>(g => g.Id == 7))).ReturnsAsync(Ok());
        var controller = CreateController("POST");

        var result = await controller.Edit(7, new GameDto { Id = 0, Title = "New title", GameStudioId = 1 });

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(GamesController.Details), redirect.ActionName);
        Assert.Equal(7, redirect.RouteValues!["id"]);
    }

    // Delete calls DELETE /api/games/{id} once
    [Fact]
    public async Task Delete_Success_RedirectsToIndex_WithSuccessMessage()
    {
        _api.Setup(a => a.DeleteGameAsync(3)).ReturnsAsync(Ok());
        var controller = CreateController("POST");

        var result = await controller.Delete(3);

        Assert.Equal(nameof(GamesController.Index), Assert.IsType<RedirectToActionResult>(result).ActionName);
        Assert.NotNull(controller.TempData["Success"]);
        _api.Verify(a => a.DeleteGameAsync(3), Times.Once);
    }

    // ===================== Details + reviews (Web Page 4) =====================

    // Details page: newest review first + average rating
    [Fact]
    public async Task Details_ReturnsGame_WithReviewsNewestFirst()
    {
        _api.Setup(a => a.GetGameAsync(1)).ReturnsAsync(Ok(SampleGames()[0]));
        _api.Setup(a => a.GetReviewsForGameAsync(1)).ReturnsAsync(Ok(new List<ReviewDto>
        {
            new ReviewDto { Id = 1, Rating = 6, CreatedAt = new DateTime(2025, 1, 1) },
            new ReviewDto { Id = 2, Rating = 10, CreatedAt = new DateTime(2026, 1, 1) },
        }));
        var controller = CreateController();

        var result = await controller.Details(1);

        var model = Assert.IsType<GameDetailsViewModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal("Zelda", model.Game.Title);
        Assert.Equal(new[] { 2, 1 }, model.Reviews.Select(r => r.Id));
        Assert.Equal(8.0, model.AverageRating);   // (6 + 10) / 2
        Assert.Equal(1, model.NewReview.VideoGameId);
    }

    // 404 = game does not exist -> banner, reviews not loaded
    [Fact]
    public async Task Details_Api404_ShowsNotFoundBanner_AndRedirectsToIndex()
    {
        _api.Setup(a => a.GetGameAsync(999)).ReturnsAsync(Fail<GameDto>(HttpStatusCode.NotFound));
        var controller = CreateController();

        var result = await controller.Details(999);

        Assert.Equal(nameof(GamesController.Index), Assert.IsType<RedirectToActionResult>(result).ActionName);
        Assert.StartsWith("404", controller.TempData["Error"]?.ToString());
        _api.Verify(a => a.GetReviewsForGameAsync(It.IsAny<int>()), Times.Never);
    }

    // New review gets the game id from the URL
    [Fact]
    public async Task AddReview_SetsGameIdFromRoute_AndPostsToApi()
    {
        _api.Setup(a => a.CreateReviewAsync(It.IsAny<ReviewDto>())).ReturnsAsync(Ok());
        var controller = CreateController("POST");

        var result = await controller.AddReview(5, new ReviewDto { ReviewerName = "Layan", Rating = 9, Comment = "Great" });

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(GamesController.Details), redirect.ActionName);
        _api.Verify(a => a.CreateReviewAsync(It.Is<ReviewDto>(r => r.VideoGameId == 5 && r.Rating == 9)), Times.Once);
    }

    // Only Admin can delete a review -> 403 banner
    [Fact]
    public async Task DeleteReview_Api403_ShowsForbiddenBanner_AndStaysOnDetails()
    {
        _api.Setup(a => a.DeleteReviewAsync(42)).ReturnsAsync(Fail(HttpStatusCode.Forbidden));
        var controller = CreateController("POST");

        var result = await controller.DeleteReview(id: 1, reviewId: 42);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(GamesController.Details), redirect.ActionName);
        Assert.Equal("403 Forbidden: Admin role required!", controller.TempData["Error"]);
    }
}
