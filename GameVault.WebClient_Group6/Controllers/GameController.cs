using System.Net;
using GameVault.WebClient.Infrastructure;
using GameVault.WebClient.Models;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameVault.WebClient.Controllers;

/// <summary>
/// Web Page 3 (list + genre filter + Admin CRUD) and
/// Web Page 4 (details + community reviews).
/// Admin rules are enforced by the API. The buttons stay visible so a Gamer
/// sees the 403 banner when they try them.
/// </summary>
public class GamesController : GameVaultControllerBase
{
    private readonly IGameVaultApiService _api;

    public GamesController(IGameVaultApiService api) => _api = api;

    // ---------- Web Page 3: list and filter ----------

    /// <summary>Lists all games, or games in one genre.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? genre)
    {
        var all = await _api.GetGamesAsync();
        if (!all.Success)
        {
            return HandleFailure(all, RedirectToAction("Index", "Home"));
        }

        var games = all.Data ?? new List<GameDto>();

        if (!string.IsNullOrWhiteSpace(genre))
        {
            var filtered = await _api.GetGamesByGenreAsync(genre.Trim());
            if (filtered.Success)
            {
                games = filtered.Data ?? new List<GameDto>();
            }
            else if (filtered.StatusCode == HttpStatusCode.NotFound)
            {
                games = new List<GameDto>(); // API returned 404 for an empty genre
            }
            else
            {
                return HandleFailure(filtered, RedirectToAction("Index", "Home"));
            }
        }

        var model = new GameListViewModel
        {
            Games = games.OrderBy(g => g.Title).ToList(),
            Genre = genre,
            Genres = (all.Data ?? new List<GameDto>())
                .Select(g => g.Genre)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g)
                .ToList(),
        };

        return View(model);
    }

    // ---------- Web Page 3: Admin create / edit / delete ----------

    /// <summary>Shows the Create form.</summary>
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (BlockNonAdmin() is { } blocked)
        {
            return blocked;
        }

        var studios = await LoadStudiosAsync();
        if (!studios.Success)
        {
            return HandleFailure(studios, RedirectToAction(nameof(Index)));
        }

        return View(new GameDto());
    }

    /// <summary>Posts to POST /api/games (Admin).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GameDto game)
    {
        if (!ModelState.IsValid)
        {
            await LoadStudiosAsync(game.GameStudioId);
            return View(game);
        }

        var result = await _api.CreateGameAsync(game);
        if (result.Success)
        {
            TempData["Success"] = $"Created \"{game.Title}\".";
            return RedirectToAction(nameof(Index));
        }

        if (result.StatusCode == HttpStatusCode.BadRequest)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "400 Bad Request: the API rejected this game.");
            await LoadStudiosAsync(game.GameStudioId);
            return View(game);
        }

        return HandleFailure(result, RedirectToAction(nameof(Index)));
    }

    /// <summary>Shows the Edit form.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (BlockNonAdmin() is { } blocked)
        {
            return blocked;
        }

        var game = await _api.GetGameAsync(id);
        if (!game.Success || game.Data is null)
        {
            return HandleFailure(game, RedirectToAction(nameof(Index)));
        }

        var studios = await LoadStudiosAsync(game.Data.GameStudioId);
        if (!studios.Success)
        {
            return HandleFailure(studios, RedirectToAction(nameof(Index)));
        }

        return View(game.Data);
    }

    /// <summary>Posts to PUT /api/games/{id} (Admin).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GameDto game)
    {
        game.Id = id;

        if (!ModelState.IsValid)
        {
            await LoadStudiosAsync(game.GameStudioId);
            return View(game);
        }

        var result = await _api.UpdateGameAsync(id, game);
        if (result.Success)
        {
            TempData["Success"] = $"Updated \"{game.Title}\".";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (result.StatusCode == HttpStatusCode.BadRequest)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "400 Bad Request: the API rejected this update.");
            await LoadStudiosAsync(game.GameStudioId);
            return View(game);
        }

        return HandleFailure(result, RedirectToAction(nameof(Index)));
    }

    /// <summary>Posts to DELETE /api/games/{id} (Admin).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _api.DeleteGameAsync(id);
        if (result.Success)
        {
            TempData["Success"] = "Game deleted, along with its reviews.";
            return RedirectToAction(nameof(Index));
        }

        return HandleFailure(result, RedirectToAction(nameof(Index)));
    }

    // ---------- Web Page 4: details and reviews ----------

    /// <summary>Shows one game with its community reviews.</summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var (model, failure) = await BuildDetailsAsync(id);
        return failure ?? View(model);
    }

    /// <summary>Posts to POST /api/reviews (Gamer and Admin).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int id, [Bind(Prefix = "NewReview")] ReviewDto review)
    {
        review.VideoGameId = id;

        if (!ModelState.IsValid)
        {
            // Re-show the page with the user's input and the error messages.
            var (model, failure) = await BuildDetailsAsync(id);
            if (failure is not null)
            {
                return failure;
            }

            model!.NewReview = review;
            return View(nameof(Details), model);
        }

        var result = await _api.CreateReviewAsync(review);
        if (result.Success)
        {
            TempData["Success"] = "Your review was posted.";
            return RedirectToAction(nameof(Details), new { id });
        }

        return HandleFailure(result, RedirectToAction(nameof(Details), new { id }));
    }

    /// <summary>Posts to DELETE /api/reviews/{reviewId} (Admin moderation).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(int id, int reviewId)
    {
        var result = await _api.DeleteReviewAsync(reviewId);
        if (result.Success)
        {
            TempData["Success"] = "Review removed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        return HandleFailure(result, RedirectToAction(nameof(Details), new { id }));
    }

    // ---------- Helpers ----------

    /// <summary>
    /// Loads the game, then its reviews from GET /api/reviews/game/{id}.
    /// Reviews come from their own endpoint because VideoGame.Reviews has [JsonIgnore].
    /// </summary>
    private async Task<(GameDetailsViewModel? Model, IActionResult? Failure)> BuildDetailsAsync(int id)
    {
        var game = await _api.GetGameAsync(id);
        if (!game.Success || game.Data is null)
        {
            return (null, HandleFailure(game, RedirectToAction(nameof(Index))));
        }

        var reviews = await _api.GetReviewsForGameAsync(id);
        if (!reviews.Success && reviews.StatusCode != HttpStatusCode.NotFound)
        {
            return (null, HandleFailure(reviews, RedirectToAction(nameof(Index))));
        }

        var model = new GameDetailsViewModel
        {
            Game = game.Data,
            Reviews = (reviews.Data ?? new List<ReviewDto>()).OrderByDescending(r => r.CreatedAt).ToList(),
            NewReview = new ReviewDto { VideoGameId = id },
        };

        return (model, null);
    }

    /// <summary>Fills ViewBag.Studios for the studio dropdown.</summary>
    private async Task<ApiResult<List<StudioDto>>> LoadStudiosAsync(int selectedId = 0)
    {
        var result = await _api.GetStudiosAsync();
        ViewBag.Studios = (result.Data ?? new List<StudioDto>())
            .OrderBy(s => s.Name)
            .Select(s => new SelectListItem(s.Name, s.Id.ToString(), s.Id == selectedId))
            .ToList();
        return result;
    }

    /// <summary>
    /// Stops non-Admins before an Admin-only form opens.
    /// Not logged in: go to Login. Logged in as Gamer: 403 banner on the list page.
    /// The API still enforces the Admin rule on save; this check only gives the banner sooner.
    /// </summary>
    private IActionResult? BlockNonAdmin()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString(SessionKeys.Token)))
        {
            TempData["Error"] = "401 Unauthorized: please log in to continue.";
            return RedirectToAction("Login", "Account", new { returnUrl = $"{Request.Path}{Request.QueryString}" });
        }

        if (HttpContext.Session.GetString(SessionKeys.Role) != "Admin")
        {
            TempData["Error"] = "403 Forbidden: Admin role required!";
            return RedirectToAction(nameof(Index));
        }

        return null;
    }
}
