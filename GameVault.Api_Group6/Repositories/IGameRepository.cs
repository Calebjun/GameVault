// Author: Alison
// Purpose: Interface for GameRepository in GameVault application, defining methods for managing video game data.

using GameVault.Api.Models;

namespace GameVault.Api.Repositories;

/// <summary>
/// Defines the contract for a repository that manages video game data in the GameVault application.
/// </summary>
public interface IGameRepository
{
    /// <summary>
    /// Retrieves all video games from the repository, including their associated reviews and game studio information.
    /// </summary>
    /// <returns>A read-only list of all video games.</returns>
    Task<IReadOnlyList<VideoGame>> GetAllGamesAsync();
    
    /// <summary>
    /// Retrieves a list of video games filtered by the specified genre, including their associated reviews and game studio information.
    /// </summary>
    /// <param name="genre">The genre to filter video games by.</param>
    /// <returns>A read-only list of the video games of the specified genre.</returns>
    Task<IReadOnlyList<VideoGame?>> GetGamesByGenreAsync(string genre);
    
    /// <summary>
    /// Retrieves a video game by its id, including its associated reviews and game studio information.
    /// </summary>
    /// <param name="id">The id of the video game to retrieve.</param>
    /// <returns>The video game with the specified id, or null if not found.</returns>
    Task<VideoGame?> GetGameByIdAsync(int id);
    
    /// <summary>
    /// Adds a new video game to the repository.
    /// </summary>
    /// <param name="game">The video game to add.</param>
    /// <returns>The added video game.</returns>
    Task<VideoGame> AddGameAsync(VideoGame game);
    
    /// <summary>
    /// Updates an existing video game in the repository.
    /// </summary>
    /// <param name="game">The video game to update.</param>
    /// <returns>The updated video game, or null if the video game does not exist.</returns>
    Task<VideoGame?> UpdateGameAsync(VideoGame game);
    
    /// <summary>
    /// Deletes a video game from the repository by its id. This operation will also cascade delete any associated reviews.
    /// </summary>
    /// <param name="id">The id of the video game to delete.</param>
    /// <returns>True if the video game was deleted; false if it does not exist.</returns>
    Task<bool> DeleteGameAsync(int id);
}