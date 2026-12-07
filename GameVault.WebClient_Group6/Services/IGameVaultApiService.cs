// Author: Layan Khalaf
// Purpose: Every call the MVC client makes to the GameVault Web API (requirement 9).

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