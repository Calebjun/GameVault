// Author: Alison
// Purpose: Domain model for GameStudio entity in GameVault application.

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameVault.Api.Models;

/// <summary>
/// Represents a game studio in the GameVault application. A game studio can have multiple video games associated with it.
/// </summary>
public class GameStudio
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; }
    
    [Required]
    [StringLength(60)]
    public string Country { get; set; }
    
    [Range(1960, 2026)]
    public int FoundedYear { get; set; }
    
    [JsonIgnore]
    public ICollection<VideoGame> Games { get; set; } = new List<VideoGame>();
}