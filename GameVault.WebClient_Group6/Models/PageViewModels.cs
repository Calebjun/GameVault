using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace GameVault.WebClient.Models;

/// <summary>
/// Web Page 3: game list plus genre filter state.
/// </summary>
public class GameListViewModel
{
    public List<GameDto> Games { get; set; } = new();

    /// <summary>Distinct genres for the filter dropdown</summary>
    public List<String> Genres { get; set; } = new();

    /// <summary>The genre currently filtered on, or null for all</summary>
    public string? Genre { get; set; }
}

/// <summary>
/// Web Page 4: one game, its reviews, and the empty review form.
/// </summary>
public class GameDetailsViewModel
{
    public GameDto Game { get; set; } = new();

    public List<ReviewDto> Reviews { get; set; } = new();

    public ReviewDto NewReview { get; set; } = new();

    public double? AverageRating => Reviews.Count == 0 ? null : Reviews.Average(r => r.Rating);
}


