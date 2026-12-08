// Author: Utsah
// Purpose: REST endpoints for video games, including genre filtering
using GameVault.Api.DTOs;
using GameVault.Api.Models;
using GameVault.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers
{
    /// <summary>
    /// Manages video games. Any authenticated user can read; only Admins can change data.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GamesController : ControllerBase
    {
        private readonly IGameRepository _games;
        private readonly IStudioRepository _studios;

        public GamesController(IGameRepository games, IStudioRepository studios)
        {
            _games = games;
            _studios = studios;
        }

        /// <summary>Lists all games with their studio.</summary>
        /// <response code="200">Games returned.</response>
        /// <response code="401">Missing or invalid token.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<VideoGame>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<VideoGame>>> GetAll()
        {
            return Ok(await _games.GetAllGamesAsync());
        }

        /// <summary>Gets one game with its studio and all reviews.</summary>
        /// <param name="id">Game id.</param>
        /// <response code="200">Game returned.</response>
        /// <response code="401">Missing or invalid token.</response>
        /// <response code="404">No game with that id.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(GameDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GameDetailDto>> GetById(int id)
        {
            var game = await _games.GetGameByIdAsync(id);
            if (game == null) return NotFound();

            // Map to a DTO because Reviews is [JsonIgnore] on the entity.
            return Ok(new GameDetailDto
            {
                Id = game.Id,
                Title = game.Title,
                Genre = game.Genre,
                ReleaseYear = game.ReleaseYear,
                Price = game.Price,
                GameStudioId = game.GameStudioId,
                StudioName = game.GameStudio?.Name ?? string.Empty,
                Reviews = game.Reviews
                    .OrderByDescending(r => r.CreatedAt)
                    .Select(r => new ReviewDto
                    {
                        Id = r.Id,
                        ReviewerName = r.ReviewerName,
                        Rating = r.Rating,
                        Comment = r.Comment,
                        CreatedAt = r.CreatedAt
                    }).ToList()
            });
        }

        /// <summary>Lists games in a genre. An unknown genre returns an empty list.</summary>
        /// <param name="genre">Genre name, e.g. RPG.</param>
        /// <response code="200">Matching games returned (possibly none).</response>
        /// <response code="401">Missing or invalid token.</response>
        [HttpGet("genre/{genre}")]
        [ProducesResponseType(typeof(IEnumerable<VideoGame>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<VideoGame>>> GetByGenre(string genre)
        {
            return Ok(await _games.GetGamesByGenreAsync(genre));
        }

        /// <summary>Creates a game (Admin only).</summary>
        /// <response code="201">Game created.</response>
        /// <response code="400">Validation failed or the studio does not exist.</response>
        /// <response code="401">Missing or invalid token.</response>
        /// <response code="403">Authenticated but not an Admin.</response>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(VideoGame), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<VideoGame>> Create([FromBody] VideoGame game)
        {
            // Check the foreign key ourselves so a bad studio id is a clean 400, not a 500.
            if (await _studios.GetStudioByIdAsync(game.GameStudioId) == null)
            {
                return BadRequest(new { message = $"Studio {game.GameStudioId} does not exist." });
            }

            var created = await _games.AddGameAsync(game);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>Updates a game (Admin only).</summary>
        /// <param name="id">Game id from the URL.</param>
        /// <param name="game">Updated game; its Id must match the URL.</param>
        /// <response code="204">Game updated.</response>
        /// <response code="400">Validation failed, id mismatch, or the studio does not exist.</response>
        /// <response code="401">Missing or invalid token.</response>
        /// <response code="403">Authenticated but not an Admin.</response>
        /// <response code="404">No game with that id.</response>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] VideoGame game)
        {
            if (id != game.Id) return BadRequest(new { message = "Id in URL does not match Id in body." });

            if (await _studios.GetStudioByIdAsync(game.GameStudioId) == null)
            {
                return BadRequest(new { message = $"Studio {game.GameStudioId} does not exist." });
            }

            var updated = await _games.UpdateGameAsync(game);
            if (updated == null) return NotFound();

            return NoContent();
        }

        /// <summary>Deletes a game and, by cascade, its reviews (Admin only).</summary>
        /// <param name="id">Game id.</param>
        /// <response code="204">Game deleted.</response>
        /// <response code="401">Missing or invalid token.</response>
        /// <response code="403">Authenticated but not an Admin.</response>
        /// <response code="404">No game with that id.</response>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _games.DeleteGameAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}