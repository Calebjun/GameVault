// Author: Layan Khalaf
// Purpose: Controller unit tests for the API's ReviewsController (requirement 10).
//          IReviewRepository and IGameRepository are mocked with Moq.
//          Pattern: Arrange-Act-Assert.
// Updated Dec 8: uses the repository method names now on main (e.g. GetGameByIdAsync, AddGameAsync, DeleteGameAsync).

using GameVault.Api.Controllers;
using GameVault.Api.Models;
using GameVault.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace GameVault.Tests.Controllers;

public class ReviewsControllerTests
{
    private readonly Mock<IReviewRepository> _reviews = new();
    private readonly Mock<IGameRepository> _games = new();

    private ReviewsController CreateController() => new ReviewsController(_reviews.Object, _games.Object);

    private static GameReview SampleReview(int gameId = 7) => new GameReview
    {
        Id = 0,
        ReviewerName = "Priya Patel",
        Rating = 9,
        Comment = "Tight controls and a phenomenal soundtrack.",
        VideoGameId = gameId
    };

    [Fact]
    public async Task GetByGame_Returns200Ok_WithReviews()
    {
        // Arrange
        _reviews.Setup(r => r.GetReviewsByGameAsync(7)).ReturnsAsync(new List<GameReview> { SampleReview(), SampleReview() });
        var controller = CreateController();

        // Act
        var result = await controller.GetByGame(7);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var reviews = Assert.IsAssignableFrom<IEnumerable<GameReview>>(ok.Value);
        Assert.Equal(2, reviews.Count());
    }

    [Fact]
    public async Task Create_ValidReview_Returns201CreatedAtAction()
    {
        // Arrange
        var review = SampleReview();
        _games.Setup(r => r.GetGameByIdAsync(7)).ReturnsAsync(new VideoGame { Id = 7, Title = "Hades", Genre = "Roguelike", ReleaseYear = 2020, Price = 24.99m, GameStudioId = 4 });
        _reviews.Setup(r => r.AddReviewAsync(review)).ReturnsAsync(() => { review.Id = 9; return review; });
        var controller = CreateController();

        // Act
        var result = await controller.Create(review);

        // Assert
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(ReviewsController.GetByGame), created.ActionName);
        Assert.Equal(7, created.RouteValues!["gameId"]);
        _reviews.Verify(r => r.AddReviewAsync(review), Times.Once);
    }

    [Fact]
    public async Task Create_UnknownGame_Returns400BadRequest_AndDoesNotSave()
    {
        // Arrange
        _games.Setup(r => r.GetGameByIdAsync(It.IsAny<int>())).ReturnsAsync((VideoGame?)null);
        var controller = CreateController();

        // Act
        var result = await controller.Create(SampleReview(999));

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
        _reviews.Verify(r => r.AddReviewAsync(It.IsAny<GameReview>()), Times.Never);
    }

    [Fact]
    public async Task Delete_ExistingReview_Returns204NoContent()
    {
        // Arrange
        _reviews.Setup(r => r.DeleteReviewAsync(3)).ReturnsAsync(true);
        var controller = CreateController();

        // Act
        var result = await controller.Delete(3);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_UnknownReview_Returns404NotFound()
    {
        // Arrange
        _reviews.Setup(r => r.DeleteReviewAsync(999)).ReturnsAsync(false);
        var controller = CreateController();

        // Act
        var result = await controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
