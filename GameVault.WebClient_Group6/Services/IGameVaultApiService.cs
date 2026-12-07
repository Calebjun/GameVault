// Author: Layan Khalaf
// Purpose: Every call the MVC client makes to the GameVault Web API 

using GameVault.WebClient.Models;

namespace GameVault.WebClient.Services;

/// <summary>
/// The MVC client talks to the API only through this service. It never uses AppDbContext.
/// </summary>
public interface IGameVaultApiService
{
    //  Auth

    /// <summary>POST /api/auth/register</summary>
    Task<ApiResult> RegisterAsync(RegisterViewModel model);

    /// <summary>POST /api/auth/login. Data holds the JWT string.</summary>
    Task<ApiResult<string>> LoginAsync(LoginViewModel model);
    // ---------- Studios ----------

    /// <summary>GET /api/studios</summary>
    Task<ApiResult<List<StudioDto>>> GetStudiosAsync();

    /// <summary>GET /api/studios/{id}</summary>
    Task<ApiResult<StudioDto>> GetStudioAsync(int id);

    /// <summary>POST /api/studios (Admin)</summary>
    Task<ApiResult> CreateStudioAsync(StudioDto studio);

    /// <summary>PUT /api/studios/{id} (Admin)</summary>
    Task<ApiResult> UpdateStudioAsync(int id, StudioDto studio);

    /// <summary>DELETE /api/studios/{id} (Admin)</summary>
    Task<ApiResult> DeleteStudioAsync(int id);

    // ---------- Games ----------

    /// <summary>GET /api/games</summary>
    Task<ApiResult<List<GameDto>>> GetGamesAsync();

    /// <summary>GET /api/games/genre/{genre}</summary>
    Task<ApiResult<List<GameDto>>> GetGamesByGenreAsync(string genre);

    /// <summary>GET /api/games/{id}</summary>
    Task<ApiResult<GameDto>> GetGameAsync(int id);

    /// <summary>POST /api/games (Admin)</summary>
    Task<ApiResult> CreateGameAsync(GameDto game);

    /// <summary>PUT /api/games/{id} (Admin)</summary>
    Task<ApiResult> UpdateGameAsync(int id, GameDto game);

    /// <summary>DELETE /api/games/{id} (Admin)</summary>
    Task<ApiResult> DeleteGameAsync(int id);

    // ---------- Reviews ----------

    /// <summary>GET /api/reviews/game/{gameId}</summary>
    Task<ApiResult<List<ReviewDto>>> GetReviewsForGameAsync(int gameId);

    /// <summary>POST /api/reviews (Gamer and Admin)</summary>
    Task<ApiResult> CreateReviewAsync(ReviewDto review);

    /// <summary>DELETE /api/reviews/{id} (Admin)</summary>
    Task<ApiResult> DeleteReviewAsync(int id);
}