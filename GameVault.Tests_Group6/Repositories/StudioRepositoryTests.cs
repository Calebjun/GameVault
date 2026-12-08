// Author: Layan Khalaf
// Purpose: Repository unit tests for StudioRepository (requirement 10).
//          EF Core InMemory database seeded with GameDataSeeder. Pattern: Arrange-Act-Assert.
// Updated Dec 8: uses the repository method names now on main (e.g. GetGameByIdAsync, AddGameAsync, DeleteGameAsync).

using GameVault.Api.Data;
using GameVault.Api.Models;
using GameVault.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Tests.Repositories;

public class StudioRepositoryTests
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
    public async Task AddStudioAsync_AddsStudio_AndGivesItAnId()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new StudioRepository(context);
        var studio = new GameStudio { Name = "Team Cherry", Country = "Australia", FoundedYear = 2014 };

        // Act
        var created = await repository.AddStudioAsync(studio);

        // Assert
        Assert.True(created.Id > 0);
        Assert.Equal(6, await context.GameStudios.CountAsync());   // 5 seeded + 1 new
    }

    [Fact]
    public async Task GetStudioByIdAsync_ExistingId_ReturnsStudioWithItsGames()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new StudioRepository(context);

        // Act
        var studio = await repository.GetStudioByIdAsync(1);   // CD Projekt Red

        // Assert
        Assert.NotNull(studio);
        Assert.Equal("CD Projekt Red", studio!.Name);
        Assert.Equal(2, studio.Games.Count);                       // Cyberpunk 2077 + The Witcher 3
    }

    [Fact]
    public async Task GetStudioByIdAsync_UnknownId_ReturnsNull()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new StudioRepository(context);

        // Act
        var studio = await repository.GetStudioByIdAsync(999);

        // Assert
        Assert.Null(studio);
    }

    [Fact]
    public async Task DeleteStudioAsync_ExistingId_RemovesStudio_AndReturnsTrue()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new StudioRepository(context);

        // Act
        var deleted = await repository.DeleteStudioAsync(5);   // Nintendo EPD

        // Assert
        Assert.True(deleted);
        Assert.Null(await context.GameStudios.FindAsync(5));
        Assert.Equal(4, await context.GameStudios.CountAsync());
    }

    [Fact]
    public async Task DeleteStudioAsync_UnknownId_ReturnsFalse()
    {
        // Arrange
        await using var context = await CreateSeededContextAsync();
        var repository = new StudioRepository(context);

        // Act
        var deleted = await repository.DeleteStudioAsync(999);

        // Assert
        Assert.False(deleted);
        Assert.Equal(5, await context.GameStudios.CountAsync());
    }
}
