//Author:Utsah 
//Purpose:Returns a game together wiht its studio and reviews.
 namespace GameVault.Api.DTOs
{
    /// <summary>
    /// A game with its studio name and reviews. Needed because VideoGame.Reviews is [JsonIgnore].
    /// </summary>
    public class GameDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public decimal Price { get; set; }
        public int GameStudioId { get; set; }
        public string StudioName { get; set; } = string.Empty;
        public List<ReviewDto> Reviews { get; set; } = new();
    }

    /// <summary>Review info used inside game details.</summary>
    public class ReviewDto
    {
        public int Id { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}