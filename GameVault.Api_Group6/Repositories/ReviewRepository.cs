// Author: Alison
// Purpose: Repository for managing GameReview entities in GameVault application.

using GameVault.Api.Data;
using GameVault.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Repositories;

/// <summary>
/// Repository for managing GameReview entities in the GameVault application.
/// </summary>
public class ReviewRepository : IReviewRepository   
{
    private readonly AppDbContext _dbContext;

    public ReviewRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    /// <inheritdoc />
    public async Task<IReadOnlyList<GameReview>> GetReviewsByGameAsync(int gameId)
    {
        var reviews = await _dbContext.GameReviews
            .Where(review => review.VideoGameId == gameId)
            .Include(review => review.VideoGame)
            .ToListAsync();
        return reviews;
    }
    
    /// <inheritdoc />
    public async Task<GameReview?> GetReviewByIdAsync(int id)
    {
        var review = await _dbContext.GameReviews
            .Include(review => review.VideoGame)
            .FirstOrDefaultAsync(review => review.Id == id);
        return review;
    }
    
    /// <inheritdoc />
    public async Task<GameReview> AddReviewAsync(GameReview review)
    {
        _dbContext.GameReviews.Add(review);
        await _dbContext.SaveChangesAsync();
        return review;
    }
    
    /// <inheritdoc />
    public async Task<bool> DeleteReviewAsync(int id)
    {
        var review = await GetReviewByIdAsync(id);
        if (review == null)
        {
            return false;
        }
        _dbContext.GameReviews.Remove(review);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}