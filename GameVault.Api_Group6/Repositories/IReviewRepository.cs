// Author: Alison
// Purpose: Interface for GameReview repository in GameVault application.

using GameVault.Api.Models;

namespace GameVault.Api.Repositories;

/// <summary>
/// Defines the contract for a repository that manages GameReview entities in the GameVault application.
/// </summary>
public interface IReviewRepository
{
    /// <summary>
    /// Retrieves a list of reviews associated with a specific video game by its ID.
    /// </summary>
    /// <param name="gameId">The ID of the video game.</param>
    /// <returns>A read-only list of reviews for the specified video game.</returns>
    Task<IReadOnlyList<GameReview>> GetReviewsByGameAsync(int gameId);
    
    /// <summary>
    /// Retrieves a review by its ID.
    /// </summary>
    /// <param name="id">The ID of the review.</param>
    /// <returns>The review with the specified ID, or null if not found.</returns>
    Task<GameReview?> GetReviewByIdAsync(int id);
    
    /// <summary>
    /// Adds a new review to the repository.
    /// </summary>
    /// <param name="review">The review to add.</param>
    /// <returns>The added review.</returns>
    Task<GameReview> AddReviewAsync(GameReview review);
    
    /// <summary>
    /// Deletes a review from the repository by its ID.
    /// </summary>
    /// <param name="id">The ID of the review to delete.</param>
    /// <returns>True if the review was deleted; false if it does not exist.</returns>
    Task<bool> DeleteReviewAsync(int id);
    
    
    
}