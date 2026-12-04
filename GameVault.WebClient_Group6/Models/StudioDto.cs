using System.ComponentModel.DataAnnotations;

namespace GameVault.WebClient.Models;

/// <Summary>
/// Client-side copy of the API's GameStudio. Validation rules match the API so
/// most bad inputs are caught before the request is sent.
/// </Summary>
public class StudioDto
{
    public int Id { get; set;  }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Country { get; set; } = string.Empty;

    [Range(1950, 2026)]
    [Display(Name = "Founded Year")]
    public int FoundedYear { get; set; } = 2000;
}
