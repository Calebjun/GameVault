// Author: Alison
// Purpose: Domain model for VideoGame entity in GameVault application.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GameVault.Api.Models;

/// <summary>
/// Represents a video game in the GameVault application. A video game is associated with a game studio and can have multiple reviews.
/// Cascade deleted if parent game studio is deleted.
/// </summary>
public class VideoGame
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(120)]
    public string Title { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Genre { get; set; }
    
    [Range(1970, 2026)]
    public int ReleaseYear { get; set; }
    
    [Range(0, 500)]
    public decimal Price { get; set; }
    
    [ForeignKey(nameof(GameStudio))]
    public int GameStudioId { get; set; }

    // Fix: nullable so [ApiController] does not require a whole GameStudio object in POST/PUT /api/games (was a 400 error)
    public GameStudio? GameStudio { get; set; }
    
    [JsonIgnore]
    public ICollection<GameReview> Reviews { get; set; } = new List<GameReview>();
}