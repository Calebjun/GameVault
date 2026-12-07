// Author: Layan Khalaf
// Purpose: Calls the GameVault Web API with IHttpClientFactory and attaches the JWT
//          from HttpContext.Session as "Authorization: Bearer <token>" (requirement 9).

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using GameVault.WebClient.Infrastructure;
using GameVault.WebClient.Models;

namespace GameVault.WebClient.Services;

/// <summary>
/// The one place where the MVC client sends HTTP requests to the Web API.
/// Every method calls CreateAuthorizedClient(), so the Bearer token is attached automatically.
/// </summary>
public class GameVaultApiService : IGameVaultApiService
{
    /// <summary>Name of the HttpClient registered in Program.cs.</summary>
    public const string ClientName = "GameVaultApi";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    // The API sends "title", our classes use "Title": ignore upper/lower case.
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    /// <summary>Both come from dependency injection (registered in Program.cs).</summary>
    public GameVaultApiService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Gets the HttpClient from the factory and attaches the JWT from Session.
    /// </summary>
    private HttpClient CreateAuthorizedClient()
    {
        var client = _httpClientFactory.CreateClient(ClientName);

        var token = _httpContextAccessor.HttpContext?.Session.GetString(SessionKeys.Token);
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return client;
    }

    // ===== Auth =====

    /// <summary>POST /api/auth/register (no token needed).</summary>
    public async Task<ApiResult> RegisterAsync(RegisterViewModel model)
    {
        var client = _httpClientFactory.CreateClient(ClientName);
        var body = new { model.FullName, model.Email, model.Password, model.Role };
        var response = await client.PostAsync("api/auth/register", ToJson(body));
        return await ToResultAsync(response);
    }

    /// <summary>POST /api/auth/login. Data = the JWT string.</summary>
    public async Task<ApiResult<string>> LoginAsync(LoginViewModel model)
    {
        var client = _httpClientFactory.CreateClient(ClientName);
        var body = new { model.Email, model.Password };
        var response = await client.PostAsync("api/auth/login", ToJson(body));

        // The API returns { token, email, fullName, role, expiresAt }. We only keep the token.
        var result = await ToResultAsync<TokenResponse>(response);
        return new ApiResult<string>
        {
            Success = result.Success && !string.IsNullOrEmpty(result.Data?.Token),
            StatusCode = result.StatusCode,
            Error = result.Error,
            Data = result.Data?.Token,
        };
    }

    // ===== Studios =====

    /// <summary>GET /api/studios</summary>
    public async Task<ApiResult<List<StudioDto>>> GetStudiosAsync()
    {
        var response = await CreateAuthorizedClient().GetAsync("api/studios");
        return await ToResultAsync<List<StudioDto>>(response);
    }

    /// <summary>GET /api/studios/{id}</summary>
    public async Task<ApiResult<StudioDto>> GetStudioAsync(int id)
    {
        var response = await CreateAuthorizedClient().GetAsync($"api/studios/{id}");
        return await ToResultAsync<StudioDto>(response);
    }

    /// <summary>POST /api/studios (Admin)</summary>
    public async Task<ApiResult> CreateStudioAsync(StudioDto studio)
    {
        var response = await CreateAuthorizedClient().PostAsync("api/studios", ToJson(studio));
        return await ToResultAsync(response);
    }

    /// <summary>PUT /api/studios/{id} (Admin)</summary>
    public async Task<ApiResult> UpdateStudioAsync(int id, StudioDto studio)
    {
        var response = await CreateAuthorizedClient().PutAsync($"api/studios/{id}", ToJson(studio));
        return await ToResultAsync(response);
    }

    /// <summary>DELETE /api/studios/{id} (Admin)</summary>
    public async Task<ApiResult> DeleteStudioAsync(int id)
    {
        var response = await CreateAuthorizedClient().DeleteAsync($"api/studios/{id}");
        return await ToResultAsync(response);
    }

    // ===== Games =====

    /// <summary>GET /api/games</summary>
    public async Task<ApiResult<List<GameDto>>> GetGamesAsync()
    {
        var response = await CreateAuthorizedClient().GetAsync("api/games");
        return await ToResultAsync<List<GameDto>>(response);
    }

    /// <summary>GET /api/games/genre/{genre}</summary>
    public async Task<ApiResult<List<GameDto>>> GetGamesByGenreAsync(string genre)
    {
        // EscapeDataString makes genres with spaces or "/" safe inside the URL.
        var response = await CreateAuthorizedClient().GetAsync($"api/games/genre/{Uri.EscapeDataString(genre)}");
        return await ToResultAsync<List<GameDto>>(response);
    }

    /// <summary>GET /api/games/{id}</summary>
    public async Task<ApiResult<GameDto>> GetGameAsync(int id)
    {
        var response = await CreateAuthorizedClient().GetAsync($"api/games/{id}");
        return await ToResultAsync<GameDto>(response);
    }

    /// <summary>POST /api/games (Admin)</summary>
    public async Task<ApiResult> CreateGameAsync(GameDto game)
    {
        var response = await CreateAuthorizedClient().PostAsync("api/games", ToJson(game));
        return await ToResultAsync(response);
    }

    /// <summary>PUT /api/games/{id} (Admin)</summary>
    public async Task<ApiResult> UpdateGameAsync(int id, GameDto game)
    {
        var response = await CreateAuthorizedClient().PutAsync($"api/games/{id}", ToJson(game));
        return await ToResultAsync(response);
    }

    /// <summary>DELETE /api/games/{id} (Admin)</summary>
    public async Task<ApiResult> DeleteGameAsync(int id)
    {
        var response = await CreateAuthorizedClient().DeleteAsync($"api/games/{id}");
        return await ToResultAsync(response);
    }

    // ===== Reviews =====

    /// <summary>GET /api/reviews/game/{gameId}</summary>
    public async Task<ApiResult<List<ReviewDto>>> GetReviewsForGameAsync(int gameId)
    {
        var response = await CreateAuthorizedClient().GetAsync($"api/reviews/game/{gameId}");
        return await ToResultAsync<List<ReviewDto>>(response);
    }

    /// <summary>POST /api/reviews (Gamer and Admin)</summary>
    public async Task<ApiResult> CreateReviewAsync(ReviewDto review)
    {
        var response = await CreateAuthorizedClient().PostAsync("api/reviews", ToJson(review));
        return await ToResultAsync(response);
    }

    /// <summary>DELETE /api/reviews/{id} (Admin)</summary>
    public async Task<ApiResult> DeleteReviewAsync(int id)
    {
        var response = await CreateAuthorizedClient().DeleteAsync($"api/reviews/{id}");
        return await ToResultAsync(response);
    }

    // ===== Helpers =====

    /// <summary>Turns a C# object into a JSON request body.</summary>
    private StringContent ToJson(object value) =>
        new(JsonSerializer.Serialize(value), Encoding.UTF8, "application/json");

    /// <summary>For POST / PUT / DELETE: we only need to know if it worked.</summary>
    private static async Task<ApiResult> ToResultAsync(HttpResponseMessage response)
    {
        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            StatusCode = response.StatusCode,
            Error = response.IsSuccessStatusCode ? null : await ReadErrorAsync(response),
        };
    }

    /// <summary>For GET and login: also read the JSON body into Data.</summary>
    private async Task<ApiResult<T>> ToResultAsync<T>(HttpResponseMessage response)
    {
        var result = new ApiResult<T>
        {
            Success = response.IsSuccessStatusCode,
            StatusCode = response.StatusCode,
        };

        if (!response.IsSuccessStatusCode)
        {
            // Never deserialize an error body as T.
            result.Error = await ReadErrorAsync(response);
            return result;
        }

        var json = await response.Content.ReadAsStringAsync();
        result.Data = JsonSerializer.Deserialize<T>(json, _jsonOptions);
        return result;
    }

    /// <summary>
    /// Reads the error text the API sent, e.g. { "message": "Studio 9 does not exist." }.
    /// </summary>
    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(body))
        {
            // 401 and 403 usually have an empty body.
            return $"{(int)response.StatusCode} {response.ReasonPhrase}";
        }

        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                doc.RootElement.TryGetProperty("message", out var message))
            {
                return message.ToString();
            }
        }
        catch (JsonException)
        {
            // Not JSON: just use the text.
        }

        return body;
    }

    /// <summary>Shape of the API's login answer. We only need Token.</summary>
    private sealed class TokenResponse
    {
        public string Token { get; set; } = string.Empty;
    }
}