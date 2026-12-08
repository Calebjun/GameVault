// Author: Layan Khalaf
// Purpose: Repository unit tests for GameRepository (requirement 10).
//          Each test gets its own EF Core InMemory database, filled with the provided
//          GameDataSeeder data (5 studios, 8 games, 8 reviews). Pattern: Arrange-Act-Assert.
// Updated Dec 8: uses the repository method names now on main (e.g. GetGameByIdAsync, AddGameAsync, DeleteGameAsync).

using GameVault.Api.Data;
using GameVault.Api.Models;
using GameVault.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Tests.Repositories;

public class GameRepositoryTests
{
    /// <summary>
    /// New InMemory database for every test (unique name), seeded with GameDataSeeder.
    /// </summary>
    private static async Task<AppDbContext> CreateSeededContextAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);
        await GameDataSeeder.SeedAsync(context);
        return context;
    }

    [Fact]
    public async Task AddGameAsync_AddsGame_AndGivesItAnId()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new GameRepository(context);
        var newGame = new VideoGame
        {
            Title = "Hollow Knight", Genre = "Metroidvania", ReleaseYear = 2017, Price = 14.99m, GameStudioId = 4
        };

        // Act
        var created = await repository.AddGameAsync(newGame);

        // Assert
        Assert.True(created.Id > 0);
        Assert.Equal(9, await context.VideoGames.CountAsync());   // 8 seeded + 1 new
        Assert.NotNull(await context.VideoGames.FindAsync(created.Id));
    }

    [Fact]
    public async Task GetGameByIdAsync_ExistingId_ReturnsGameWithStudioAndReviews()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new GameRepository(context);

        // Act
        var game = await repository.GetGameByIdAsync(3);   // Elden Ring

        // Assert
        Assert.NotNull(game);
        Assert.Equal("Elden Ring", game!.Title);
        Assert.Equal("FromSoftware", game.GameStudio?.Name);     // studio loaded
        var review = Assert.Single(game.Reviews);                 // reviews loaded
        Assert.Equal("Marcus Vance", review.ReviewerName);
    }

    [Fact]
    public async Task GetGameByIdAsync_UnknownId_ReturnsNull()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new GameRepository(context);

        // Act
        var game = await repository.GetGameByIdAsync(999);

        // Assert
        Assert.Null(game);
    }

    [Fact]
    public async Task GetGamesByGenreAsync_ReturnsOnlyGamesInThatGenre()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new GameRepository(context);

        // Act
        var games = await repository.GetGamesByGenreAsync("Roguelike");

        // Assert
        var game = Assert.Single(games);
        Assert.Equal("Hades", game!.Title);
    }

    [Fact]
    public async Task GetGamesByGenreAsync_UnknownGenre_ReturnsEmptyList()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new GameRepository(context);

        // Act
        var games = await repository.GetGamesByGenreAsync("Sports");

        // Assert
        Assert.Empty(games);
    }

    [Fact]
    public async Task DeleteGameAsync_ExistingId_RemovesGame_AndReturnsTrue()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new GameRepository(context);

        // Act
        var deleted = await repository.DeleteGameAsync(7);   // Hades

        // Assert
        Assert.True(deleted);
        Assert.Null(await context.VideoGames.FindAsync(7));
        Assert.Equal(7, await context.VideoGames.CountAsync());
    }

    [Fact]
    public async Task DeleteGameAsync_UnknownId_ReturnsFalse()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new GameRepository(context);

        // Act
        var deleted = await repository.DeleteGameAsync(999);

        // Assert
        Assert.False(deleted);
        Assert.Equal(8, await context.VideoGames.CountAsync());   // nothing removed
    }
}
