using System.Net;
using System.Text;
using System.Text.Json;
using GameVault.WebClient.Infrastructure;
using GameVault.WebClient.Models;

namespace GameVault.WebClient.Services;

/// <Summary>
/// TEMPORARY stand-in for the real API
/// Lets pages run before API is finished
/// Mimics API's rules: 401 when not logged in,
/// 403 when a gamer tries an admin action, 404 for missing records
/// DELETE FILE ONCE GameVaultApiService IS REGISTERED
/// </Summary>
public class FakeGameVaultApiService : IGameVaultApiService
{
    private static readonly object Gate = new();

    //Same records as GameDataSeeder.cs
    private static readonly List<StudioDto> Studios = new()
    {
        new() { Id = 1, Name = "CD Projekt Red", Country = "Poland", FoundedYear = 1994 },
        new() { Id = 2, Name = "FromSoftware", Country = "Japan", FoundedYear = 1986 },
        new() { Id = 3, Name = "Larian Studios", Country = "Belgium", FoundedYear = 1996 },
        new() { Id = 4, Name = "Supergiant Games", Country = "USA", FoundedYear = 2009 },
        new() { Id = 5, Name = "Nintendo EPD", Country = "Japan", FoundedYear = 2015 },
    };

    private static readonly List<GameDto> Games = new()
    {
        new() { Id = 1, Title = "Cyberpunk 2077", Genre = "RPG", ReleaseYear = 2020, Price = 59.99m, GameStudioId = 1 },
        new() { Id = 2, Title = "The Witcher 3: Wild Hunt", Genre = "RPG", ReleaseYear = 2015, Price = 39.99m, GameStudioId = 1 },
        new() { Id = 3, Title = "Elden Ring", Genre = "Action RPG", ReleaseYear = 2022, Price = 69.99m, GameStudioId = 2 },
        new() { Id = 4, Title = "Armored Core VI: Fires of Rubicon", Genre = "Action", ReleaseYear = 2023, Price = 59.99m, GameStudioId = 2 },
        new() { Id = 5, Title = "Baldur's Gate 3", Genre = "Turn-Based RPG", ReleaseYear = 2023, Price = 69.99m, GameStudioId = 3 },
        new() { Id = 6, Title = "Divinity: Original Sin 2", Genre = "Turn-Based RPG", ReleaseYear = 2017, Price = 44.99m, GameStudioId = 3 },
        new() { Id = 7, Title = "Hades", Genre = "Roguelike", ReleaseYear = 2020, Price = 24.99m, GameStudioId = 4 },
        new() { Id = 8, Title = "The Legend of Zelda: Tears of the Kingdom", Genre = "Action-Adventure", ReleaseYear = 2023, Price = 79.99m, GameStudioId = 5 },
    };

    private static readonly List<ReviewDto> Reviews = new()
    {
        new() { Id = 1, ReviewerName = "Alex Mercer", Rating = 9, Comment = "Night City looks incredible and the Phantom Liberty expansion is top-tier.", CreatedAt = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 1 },
        new() { Id = 2, ReviewerName = "Sarah Chen", Rating = 10, Comment = "One of the greatest open-world narratives and side-quest designs ever crafted.", CreatedAt = new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 2 },
        new() { Id = 3, ReviewerName = "Marcus Vance", Rating = 10, Comment = "Challenging boss encounters and unmatched sense of open-world discovery.", CreatedAt = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 3 },
        new() { Id = 4, ReviewerName = "Devon Brooks", Rating = 8, Comment = "Fast-paced mech combat with deep customization options.", CreatedAt = new DateTime(2026, 3, 18, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 4 },
        new() { Id = 5, ReviewerName = "Elena Rostova", Rating = 10, Comment = "Unbelievable player freedom, memorable companions, and tactical combat.", CreatedAt = new DateTime(2026, 4, 12, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 5 },
        new() { Id = 6, ReviewerName = "Liam O'Connor", Rating = 9, Comment = "Elemental combo mechanics make every battle feel creative.", CreatedAt = new DateTime(2026, 5, 2, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 6 },
        new() { Id = 7, ReviewerName = "Priya Patel", Rating = 9, Comment = "Tight controls, phenomenal soundtrack, and rewarding progression.", CreatedAt = new DateTime(2026, 5, 20, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 7 },
        new() { Id = 8, ReviewerName = "Noah Kim", Rating = 10, Comment = "Ultrahand physics sandbox turns every puzzle into an engineering playground.", CreatedAt = new DateTime(2026, 6, 8, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 8 },
    };

    // Starts empty, like the real API: register the two grading accounts yourself.
    private static readonly List<(string FullName, string Email, string Password, string Role)> Users = new();

    private readonly IHttpContextAccessor _http;

    public FakeGameVaultApiService(IHttpContextAccessor http) => _http = http;

    // ---------- Auth ----------

    public Task<ApiResult> RegisterAsync(RegisterViewModel model)
    {
        lock (Gate)
        {
            if (Users.Any(u => u.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return Task.FromResult(ApiResult.Fail(HttpStatusCode.BadRequest, $"Email '{model.Email}' is already registered."));
            }

            Users.Add((model.FullName, model.Email, model.Password, model.Role));
            return Task.FromResult(ApiResult.Ok());
        }
    }

    public Task<ApiResult<string>> LoginAsync(LoginViewModel model)
    {
        lock (Gate)
        {
            var user = Users.FirstOrDefault(u =>
                u.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase) && u.Password == model.Password);

            if (user.Email is null)
            {
                return Task.FromResult(ApiResult<string>.Fail(HttpStatusCode.Unauthorized, "Invalid email or password."));
            }

            return Task.FromResult(ApiResult<string>.Ok(FakeToken(user.Email, user.Role)));
        }
    }

    // ---------- Games ----------

    public Task<ApiResult<List<GameDto>>> GetGamesAsync()
    {
        if (AuthFailure(adminOnly: false) is { } code) return Task.FromResult(ApiResult<List<GameDto>>.Fail(code));
        lock (Gate)
        {
            return Task.FromResult(ApiResult<List<GameDto>>.Ok(Games.Select(WithStudio).ToList()));
        }
    }

    public Task<ApiResult<List<GameDto>>> GetGamesByGenreAsync(string genre)
    {
        if (AuthFailure(adminOnly: false) is { } code) return Task.FromResult(ApiResult<List<GameDto>>.Fail(code));
        lock (Gate)
        {
            var list = Games.Where(g => g.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase)).Select(WithStudio).ToList();
            return Task.FromResult(ApiResult<List<GameDto>>.Ok(list));
        }
    }

    public Task<ApiResult<GameDto>> GetGameAsync(int id)
    {
        if (AuthFailure(adminOnly: false) is { } code) return Task.FromResult(ApiResult<GameDto>.Fail(code));
        lock (Gate)
        {
            var game = Games.FirstOrDefault(g => g.Id == id);
            return Task.FromResult(game is null
                ? ApiResult<GameDto>.Fail(HttpStatusCode.NotFound)
                : ApiResult<GameDto>.Ok(WithStudio(game)));
        }
    }

    public Task<ApiResult<GameDto>> CreateGameAsync(GameDto game)
    {
        if (AuthFailure(adminOnly: true) is { } code) return Task.FromResult(ApiResult<GameDto>.Fail(code));
        lock (Gate)
        {
            if (Studios.All(s => s.Id != game.GameStudioId))
            {
                return Task.FromResult(ApiResult<GameDto>.Fail(HttpStatusCode.BadRequest, "Studio does not exist."));
            }

            game.Id = Games.Count == 0 ? 1 : Games.Max(g => g.Id) + 1;
            game.GameStudio = null;
            Games.Add(game);
            return Task.FromResult(ApiResult<GameDto>.Ok(WithStudio(game), HttpStatusCode.Created));
        }
    }

    public Task<ApiResult> UpdateGameAsync(int id, GameDto game)
    {
        if (AuthFailure(adminOnly: true) is { } code) return Task.FromResult(ApiResult.Fail(code));
        lock (Gate)
        {
            var existing = Games.FirstOrDefault(g => g.Id == id);
            if (existing is null) return Task.FromResult(ApiResult.Fail(HttpStatusCode.NotFound));

            existing.Title = game.Title;
            existing.Genre = game.Genre;
            existing.ReleaseYear = game.ReleaseYear;
            existing.Price = game.Price;
            existing.GameStudioId = game.GameStudioId;
            return Task.FromResult(ApiResult.Ok(HttpStatusCode.NoContent));
        }
    }

    public Task<ApiResult> DeleteGameAsync(int id)
    {
        if (AuthFailure(adminOnly: true) is { } code) return Task.FromResult(ApiResult.Fail(code));
        lock (Gate)
        {
            var removed = Games.RemoveAll(g => g.Id == id);
            if (removed == 0) return Task.FromResult(ApiResult.Fail(HttpStatusCode.NotFound));

            Reviews.RemoveAll(r => r.VideoGameId == id); // cascade
            return Task.FromResult(ApiResult.Ok(HttpStatusCode.NoContent));
        }
    }

    // ---------- Studios ----------

    public Task<ApiResult<List<StudioDto>>> GetStudiosAsync()
    {
        if (AuthFailure(adminOnly: false) is { } code) return Task.FromResult(ApiResult<List<StudioDto>>.Fail(code));
        lock (Gate)
        {
            return Task.FromResult(ApiResult<List<StudioDto>>.Ok(Studios.ToList()));
        }
    }

    public Task<ApiResult<StudioDto>> GetStudioAsync(int id)
    {
        if (AuthFailure(adminOnly: false) is { } code) return Task.FromResult(ApiResult<StudioDto>.Fail(code));
        lock (Gate)
        {
            var studio = Studios.FirstOrDefault(s => s.Id == id);
            return Task.FromResult(studio is null
                ? ApiResult<StudioDto>.Fail(HttpStatusCode.NotFound)
                : ApiResult<StudioDto>.Ok(studio));
        }
    }

    public Task<ApiResult<StudioDto>> CreateStudioAsync(StudioDto studio)
    {
        if (AuthFailure(adminOnly: true) is { } code) return Task.FromResult(ApiResult<StudioDto>.Fail(code));
        lock (Gate)
        {
            studio.Id = Studios.Count == 0 ? 1 : Studios.Max(s => s.Id) + 1;
            Studios.Add(studio);
            return Task.FromResult(ApiResult<StudioDto>.Ok(studio, HttpStatusCode.Created));
        }
    }

    public Task<ApiResult> UpdateStudioAsync(int id, StudioDto studio)
    {
        if (AuthFailure(adminOnly: true) is { } code) return Task.FromResult(ApiResult.Fail(code));
        lock (Gate)
        {
            var existing = Studios.FirstOrDefault(s => s.Id == id);
            if (existing is null) return Task.FromResult(ApiResult.Fail(HttpStatusCode.NotFound));

            existing.Name = studio.Name;
            existing.Country = studio.Country;
            existing.FoundedYear = studio.FoundedYear;
            return Task.FromResult(ApiResult.Ok(HttpStatusCode.NoContent));
        }
    }

    public Task<ApiResult> DeleteStudioAsync(int id)
    {
        if (AuthFailure(adminOnly: true) is { } code) return Task.FromResult(ApiResult.Fail(code));
        lock (Gate)
        {
            if (Studios.RemoveAll(s => s.Id == id) == 0) return Task.FromResult(ApiResult.Fail(HttpStatusCode.NotFound));

            // Cascade: studio -> games -> reviews
            var gameIds = Games.Where(g => g.GameStudioId == id).Select(g => g.Id).ToHashSet();
            Games.RemoveAll(g => gameIds.Contains(g.Id));
            Reviews.RemoveAll(r => gameIds.Contains(r.VideoGameId));
            return Task.FromResult(ApiResult.Ok(HttpStatusCode.NoContent));
        }
    }

    // ---------- Reviews ----------

    public Task<ApiResult<List<ReviewDto>>> GetReviewsForGameAsync(int gameId)
    {
        if (AuthFailure(adminOnly: false) is { } code) return Task.FromResult(ApiResult<List<ReviewDto>>.Fail(code));
        lock (Gate)
        {
            return Task.FromResult(ApiResult<List<ReviewDto>>.Ok(Reviews.Where(r => r.VideoGameId == gameId).ToList()));
        }
    }

    public Task<ApiResult<ReviewDto>> CreateReviewAsync(ReviewDto review)
    {
        // Any logged-in role can post a review.
        if (AuthFailure(adminOnly: false) is { } code) return Task.FromResult(ApiResult<ReviewDto>.Fail(code));
        lock (Gate)
        {
            if (Games.All(g => g.Id != review.VideoGameId))
            {
                return Task.FromResult(ApiResult<ReviewDto>.Fail(HttpStatusCode.BadRequest, "Game does not exist."));
            }

            review.Id = Reviews.Count == 0 ? 1 : Reviews.Max(r => r.Id) + 1;
            review.CreatedAt = DateTime.UtcNow;
            Reviews.Add(review);
            return Task.FromResult(ApiResult<ReviewDto>.Ok(review, HttpStatusCode.Created));
        }
    }

    public Task<ApiResult> DeleteReviewAsync(int id)
    {
        if (AuthFailure(adminOnly: true) is { } code) return Task.FromResult(ApiResult.Fail(code));
        lock (Gate)
        {
            return Task.FromResult(Reviews.RemoveAll(r => r.Id == id) == 0
                ? ApiResult.Fail(HttpStatusCode.NotFound)
                : ApiResult.Ok(HttpStatusCode.NoContent));
        }
    }

    // ---------- Helpers ----------

    /// <summary>Returns 401 or 403 the way [Authorize] would, or null when allowed.</summary>
    private HttpStatusCode? AuthFailure(bool adminOnly)
    {
        var session = _http.HttpContext?.Session;
        if (session is null || string.IsNullOrEmpty(session.GetString(SessionKeys.Token)))
        {
            return HttpStatusCode.Unauthorized;
        }

        if (adminOnly && session.GetString(SessionKeys.Role) != "Admin")
        {
            return HttpStatusCode.Forbidden;
        }

        return null;
    }

    private static GameDto WithStudio(GameDto game)
    {
        game.GameStudio = Studios.FirstOrDefault(s => s.Id == game.GameStudioId);
        return game;
    }

    /// <summary>Builds an unsigned JWT-shaped string so JwtPayloadReader works the same as with the real API.</summary>
    private static string FakeToken(string email, string role)
    {
        static string Encode(object value) =>
            Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value)))
                .TrimEnd('=').Replace('+', '-').Replace('/', '_');

        return $"{Encode(new { alg = "none", typ = "JWT" })}.{Encode(new { sub = email, email, role })}.fake-signature";
    }
}