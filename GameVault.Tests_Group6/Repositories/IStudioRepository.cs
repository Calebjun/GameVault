using GameVault.Api.Models;

namespace GameVault.Tests.Repositories;

public interface IStudioRepository
{
    Task<IReadOnlyList<GameStudio>> GetAllStudiosAsync(); 
    Task<GameStudio?> GetStudioByIdAsync(int id);
    
    Task<GameStudio> AddStudioAsync(GameStudio studio);
    
    Task DeleteStudioAsync(int id);
    
    Task<GameStudio?> UpdateStudioAsync(GameStudio studio);
}