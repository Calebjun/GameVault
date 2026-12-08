// Author: Layan Khalaf
// Purpose: Controller unit tests for the API's GamesController (requirement 10).
//          IGameRepository and IStudioRepository are mocked with Moq, so no database is used.
//          Checks 200 OK, 201 CreatedAtAction, 204 No Content, 400 Bad Request and 404 Not Found.
//          Pattern: Arrange-Act-Assert.
// Updated Dec 8: uses the repository method names now on main (e.g. GetGameByIdAsync, AddGameAsync, DeleteGameAsync).

using GameVault.Api.Controllers;
using GameVault.Api.DTOs;
using GameVault.Api.Models;
using GameVault.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace GameVault.Tests.Controllers;

public class GamesControllerTests
{
    private readonly Mock<IGameRepository> _games = new();
    private readonly Mock<IStudioRepository> _studios = new();

    private GamesController CreateController() => new GamesController(_games.Object, _studios.Object);

    private static VideoGame SampleGame(int id = 7) => new VideoGame
    {
        Id = id,
        Title = "Hades",
        Genre = "Roguelike",
        ReleaseYear = 2020,
        Price = 24.99m,
        GameStudioId = 4,
        GameStudio = new GameStudio { Id = 4, Name = "Supergiant Games", Country = "USA", FoundedYear = 2009 }
    };

    [Fact]
    public async Task GetAll_Returns200Ok_WithAllGames()
    {
        // Arrange
        _games.Setup(r => r.GetAllGamesAsync()).ReturnsAsync(new List<VideoGame> { SampleGame(1), SampleGame(2) });
        var controller = CreateController();

        // Act
        var result = await controller.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var games = Assert.IsAssignableFrom<IEnumerable<VideoGame>>(ok.Value);
        Assert.Equal(2, games.Count());
    }

    [Fact]
    public async Task GetById_ExistingGame_Returns200Ok_WithStudioName()
    {
        // Arrange
        _games.Setup(r => r.GetGameByIdAsync(7)).ReturnsAsync(SampleGame());
        var controller = CreateController();

        // Act
        var result = await controller.GetById(7);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<GameDetailDto>(ok.Value);
        Assert.Equal("Hades", dto.Title);
        Assert.Equal("Supergiant Games", dto.StudioName);
    }

    [Fact]
    public async Task GetById_UnknownGame_Returns404NotFound()
    {
        // Arrange
        _games.Setup(r => r.GetGameByIdAsync(999)).ReturnsAsync((VideoGame?)null);
        var controller = CreateController();

        // Act
        var result = await controller.GetById(999);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ValidGame_Returns201CreatedAtAction()
    {
        // Arrange
        var newGame = SampleGame(0);
        _studios.Setup(r => r.GetStudioByIdAsync(4)).ReturnsAsync(new GameStudio { Id = 4, Name = "Supergiant Games", Country = "USA", FoundedYear = 2009 });
        _games.Setup(r => r.AddGameAsync(newGame)).ReturnsAsync(() => { newGame.Id = 9; return newGame; });
        var controller = CreateController();

        // Act
        var result = await controller.Create(newGame);

        // Assert
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(GamesController.GetById), created.ActionName);
        Assert.Equal(9, created.RouteValues!["id"]);
        Assert.Same(newGame, created.Value);
    }

    [Fact]
    public async Task Create_UnknownStudio_Returns400BadRequest_AndDoesNotSave()
    {
        // Arrange
        _studios.Setup(r => r.GetStudioByIdAsync(It.IsAny<int>())).ReturnsAsync((GameStudio?)null);
        var controller = CreateController();

        // Act
        var result = await controller.Create(SampleGame(0));

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
        _games.Verify(r => r.AddGameAsync(It.IsAny<VideoGame>()), Times.Never);
    }

    [Fact]
    public async Task Update_ValidGame_Returns204NoContent()
    {
        // Arrange
        _studios.Setup(r => r.GetStudioByIdAsync(4)).ReturnsAsync(new GameStudio { Id = 4, Name = "Supergiant Games", Country = "USA", FoundedYear = 2009 });
        _games.Setup(r => r.UpdateGameAsync(It.IsAny<VideoGame>())).ReturnsAsync(SampleGame(7));
        var controller = CreateController();

        // Act
        var result = await controller.Update(7, SampleGame(7));

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Update_IdInUrlDoesNotMatchBody_Returns400BadRequest()
    {
        // Arrange
        var controller = CreateController();

        // Act
        var result = await controller.Update(1, SampleGame(7));

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
        _games.Verify(r => r.UpdateGameAsync(It.IsAny<VideoGame>()), Times.Never);
    }

    [Fact]
    public async Task Delete_ExistingGame_Returns204NoContent()
    {
        // Arrange
        _games.Setup(r => r.DeleteGameAsync(7)).ReturnsAsync(true);
        var controller = CreateController();

        // Act
        var result = await controller.Delete(7);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_UnknownGame_Returns404NotFound()
    {
        // Arrange
        _games.Setup(r => r.DeleteGameAsync(999)).ReturnsAsync(false);
        var controller = CreateController();

        // Act
        var result = await controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
