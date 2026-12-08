using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameVault.WebClient.Models;

/// <summary>
/// Client-side copy of the API's VideoGame
/// </summary>
public class GameDto
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(50)]
    public string Genre { get; set; } = string.Empty;

    [Range(1970, 2026)]
    // Fix: changed ReleaseYear from decimal to int (the API uses int)
    public int ReleaseYear { get; set; } = 2024;

    [Range(0, 500)]
    [Display(Name ="Price ($)")]
    public Decimal Price { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a Studio")]
    [Display(Name = "Studio")]
    public int GameStudioId { get; set; }

    /// <summary>
    /// Filled by the API on GET. Left out of POST/PUT bodies so the API
    /// doesn't try to validate or insert a nested studio
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StudioDto? GameStudio { get; set; }

    // Fix: GET /api/games/{id} sends the studio as "studioName" (not a GameStudio object), so the Details page showed "Unknown"
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StudioName { get; set; }
}