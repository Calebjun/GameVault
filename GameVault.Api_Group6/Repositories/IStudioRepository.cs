// Author: Alison
// Purpose: Interface for GameStudio repository in GameVault application.

using GameVault.Api.Models;

namespace GameVault.Api.Repositories;

/// <summary>
/// Defines the contract for a repository that manages GameStudio entities in the GameVault application.
/// </summary>
public interface IStudioRepository
{
    /// <summary>
    /// Retrieves a list of all game studios in the repository, including their associated video games.
    /// </summary>
    /// <returns>A read-only list of GameStudio entities.</returns>
    Task<IReadOnlyList<GameStudio>> GetAllStudiosAsync(); 
    
    /// <summary>
    /// Retrieves a game studio by its ID including its associated video games.
    /// </summary>
    /// <param name="id">The ID of the game studio to retrieve.</param>
    /// <returns>The GameStudio entity if found; otherwise, null.</returns>
    Task<GameStudio?> GetStudioByIdAsync(int id);
    
    /// <summary>
    /// Adds a new game studio to the repository.
    /// </summary>
    /// <param name="studio">The GameStudio entity to add.</param>
    /// <returns>The added GameStudio entity.</returns>
    Task<GameStudio> AddStudioAsync(GameStudio studio);
    
    /// <summary>
    /// Deletes a game studio from the repository by its ID. This operation will also cascade delete any associated video games.
    /// </summary>
    /// <param name="id">The ID of the game studio to delete.</param>
    /// <returns>True if the game studio was deleted; otherwise, false.</returns>
    Task<bool> DeleteStudioAsync(int id);
    
    /// <summary>
    /// Updates an existing game studio in the repository.
    /// </summary>
    /// <param name="studio">The GameStudio entity to update.</param>
    /// <returns>The updated GameStudio entity if found; otherwise, null.</returns>
    Task<GameStudio?> UpdateStudioAsync(GameStudio studio);
}