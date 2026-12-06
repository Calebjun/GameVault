using GameVault.Api.Data;
using GameVault.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Tests.Repositories;

public class StudioRepository : IStudioRepository
{
    private readonly AppDbContext _dbContext;

    public StudioRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<GameStudio>> GetAllStudiosAsync()
    {
        var studios = await _dbContext.GameStudios
            .Include(studio => studio.Games)
            .ToListAsync();
        
        return studios;
    }
    
    public async Task<GameStudio?> GetStudioByIdAsync(int id)
    {
        var studio = await _dbContext.GameStudios
            .Include(studio => studio.Games)
            .FirstOrDefaultAsync(studio => studio.Id == id);
        
        return studio;
    }
    
    public async Task<GameStudio> AddStudioAsync(GameStudio studio)
    {
        _dbContext.GameStudios.Add(studio);
        await _dbContext.SaveChangesAsync();
        return studio;
    }
    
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

    public async Task DeleteStudioAsync(int id)
    {
        var studio = await GetStudioByIdAsync(id);
        if (studio != null)
        {
            _dbContext.GameStudios.Remove(studio);
            await _dbContext.SaveChangesAsync();
        }
    }
}