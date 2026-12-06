using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameVault.WebClient.Models;

/// <summary>
/// Client-side copy of the API's GameReview
/// </summary>
public class ReviewDto
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    [Display(Name = "Reviewer Name")]
    public string ReviewerName { get; set; } = string.Empty;
 
    [Range(1, 10, ErrorMessage = "Picking a rating from 1 to 10")]
    public int Rating { get; set; }

    [Required, StringLength(500)]
    public string Comment { get; set; } = string.Empty;


    /// <summary>
    /// Set by the API. Nullable and skipped on POST so the client
    /// never overwrites the server's UtcNow default with 0001-01-01
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? CreatedAt { get; set; }
    public int VideoGameId { get; set; }
}