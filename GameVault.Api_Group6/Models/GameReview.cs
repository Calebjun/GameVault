// Author: Alison
// Purpose: Domain model for GameReview entity in GameVault application.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameVault.Api.Models;

/// <summary>
/// Represents a review for a video game in the GameVault application. Each review is associated with a specific video game and contains information about the reviewer, rating, and comments.
/// Cascade deleted if parent video game is deleted.
/// </summary>
public class GameReview
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(80)]
    public string ReviewerName { get; set; }
    
    [Range(1, 10)]
    public int Rating { get; set; }
    
    [Required]
    [StringLength(500)]
    public string Comment { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    [ForeignKey(nameof(VideoGame))]
    public int VideoGameId { get; set; }
    
    // Fix: nullable so [ApiController] does not require a whole VideoGame object in POST /api/reviews (was a 400 error)
    public VideoGame? VideoGame { get; set; }
}