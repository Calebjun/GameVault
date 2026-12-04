using GameVault.WebClient.Models;

namespace GameVault.WebClient.Services;

/// <summary>
/// Contract between the MVC pages and the API client.
/// The real implementation reads the JWT from session and sends
/// "Authorization: Bearer &lt;token&gt;" on every request.
/// </summary>
public interface IGameVaultApiService
{
    // Auth: POST /api/auth/register, POST /api/auth/login
    Task<ApiResult> RegisterAsync(RegisterViewModel model);

    /// <summary>Returns the JWT string on success. The API responds with { "token": "..." }.</summary>
    Task<ApiResult<string>> LoginAsync(LoginViewModel model);

    // Games: /api/games
    Task<ApiResult<List<GameDto>>> GetGamesAsync();
    Task<ApiResult<List<GameDto>>> GetGamesByGenreAsync(string genre);
    Task<ApiResult<GameDto>> GetGameAsync(int id);
    Task<ApiResult<GameDto>> CreateGameAsync(GameDto game);
    Task<ApiResult> UpdateGameAsync(int id, GameDto game);
    Task<ApiResult> DeleteGameAsync(int id);

    // Studios: /api/studios
    Task<ApiResult<List<StudioDto>>> GetStudiosAsync();
    Task<ApiResult<StudioDto>> GetStudioAsync(int id);
    Task<ApiResult<StudioDto>> CreateStudioAsync(StudioDto studio);
    Task<ApiResult> UpdateStudioAsync(int id, StudioDto studio);
    Task<ApiResult> DeleteStudioAsync(int id);

    // Reviews: /api/reviews
    Task<ApiResult<List<ReviewDto>>> GetReviewsForGameAsync(int gameId);
    Task<ApiResult<ReviewDto>> CreateReviewAsync(ReviewDto Review);
    Task<ApiResult> DeleteReviewAsync(int id);
}



