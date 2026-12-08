// Author: Alison
// Purpose: Repository for managing VideoGame entities in GameVault application.

using GameVault.Api.Data;
using GameVault.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Repositories;

/// <summary>
/// Repository for managing video game entities in the GameVault application.
/// </summary>
public class GameRepository: IGameRepository
{
    private readonly AppDbContext _dbContext;
    
    public GameRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    /// <inheritdoc />
    public async Task<IReadOnlyList<VideoGame>> GetAllGamesAsync()
    {
       var games = await _dbContext.VideoGames
           .Include(game => game.Reviews)
           .Include(game => game.GameStudio)
           .ToListAsync();
       return games;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<VideoGame?>> GetGamesByGenreAsync(string genre)
    {
        var games = await _dbContext.VideoGames
            .Where(game => game.Genre == genre)
            .Include(game => game.Reviews)
            .Include(game => game.GameStudio)
            .ToListAsync();
        return games;
    }

    /// <inheritdoc />
    public async Task<VideoGame?> GetGameByIdAsync(int id)
    {
        var game = await _dbContext.VideoGames
            .Include(game => game.Reviews)
            .Include(game => game.GameStudio)
            .FirstOrDefaultAsync(game => game.Id == id);
        return game;
    }

    /// <inheritdoc />
    public async Task<VideoGame> AddGameAsync(VideoGame game)
    {
        _dbContext.VideoGames.Add(game);
        await _dbContext.SaveChangesAsync();
        return game;
    }
    
    /// <inheritdoc />
    public async Task<VideoGame?> UpdateGameAsync(VideoGame game)
    {
        var existingGame = await GetGameByIdAsync(game.Id);
        if (existingGame != null)
        {
            existingGame.Title = game.Title;
            existingGame.Genre = game.Genre;
            existingGame.ReleaseYear = game.ReleaseYear;
            existingGame.Price = game.Price;
            existingGame.GameStudioId = game.GameStudioId;
            await _dbContext.SaveChangesAsync();
        }
        return existingGame;
    }

    /// <inheritdoc />
        public async Task<bool> DeleteGameAsync(int id)
    {
        var game = await GetGameByIdAsync(id);
        if (game == null)
        {
            return false;
        }
        _dbContext.VideoGames.Remove(game);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}