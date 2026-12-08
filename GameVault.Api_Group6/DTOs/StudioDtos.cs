//Author: Utsah
//Purpose: Returns a studio together with its games.

namespace GameVault.Api.DTOs
{
    /// <summary>
    /// A studio together with its games. Needed because GameStudio.Games is [JsonIgnore],
    /// so returning the entity directly would hide the games.
    /// </summary>
    public class StudioDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public int FoundedYear { get; set; }
        public List<GameSummaryDto> Games { get; set; } = new();
    }

    /// <summary>Lightweight game info used inside studio details.</summary>
    public class GameSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public decimal Price { get; set; }
    }
}