// Author: Alison
// Purpose: Repository for managing GameStudio entities in GameVault application.

using GameVault.Api.Data;
using GameVault.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Repositories;

/// <summary>
/// Repository for managing game studio entities in the GameVault application.
/// </summary>
public class StudioRepository : IStudioRepository
{
    private readonly AppDbContext _dbContext;

    public StudioRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    /// <inheritdoc />
    public async Task<IReadOnlyList<GameStudio>> GetAllStudiosAsync()
    {
        var studios = await _dbContext.GameStudios
            .Include(studio => studio.Games)
            .ToListAsync();
        return studios;
    }
    
    /// <inheritdoc />
    public async Task<GameStudio?> GetStudioByIdAsync(int id)
    {
        var studio = await _dbContext.GameStudios
            .Include(studio => studio.Games)
            .FirstOrDefaultAsync(studio => studio.Id == id);
        return studio;
    }
    
    /// <inheritdoc />
    public async Task<GameStudio> AddStudioAsync(GameStudio studio)
    {
        _dbContext.GameStudios.Add(studio);
        await _dbContext.SaveChangesAsync();
        return studio;
    }
    
    /// <inheritdoc />
    public async Task<GameStudio?> UpdateStudioAsync(GameStudio updatedStudio)
    {
        var existingStudio = await GetStudioByIdAsync(updatedStudio.Id);
        if (existingStudio != null)
        {
            existingStudio.Name = updatedStudio.Name;
            existingStudio.Country = updatedStudio.Country;
            existingStudio.FoundedYear = updatedStudio.FoundedYear;
            await _dbContext.SaveChangesAsync();
        }
        return existingStudio;
    }
    
    /// <inheritdoc />
    public async Task<bool> DeleteStudioAsync(int id)
    {
        var studio = await GetStudioByIdAsync(id);
        if (studio == null)
        {
            return false;
        }
        _dbContext.GameStudios.Remove(studio);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}