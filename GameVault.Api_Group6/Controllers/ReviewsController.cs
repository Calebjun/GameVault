// Author: Utsah
// Purpose: REST endpoints for community reviews.
// using GameVault.Api.Models;

using GameVault.Api.Models;
using GameVault.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers
{
    /// <summary>
    /// Community reviews. Any authenticated user can read and post; only Admins can delete (moderation).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewRepository _reviews;
        private readonly IGameRepository _games;

        public ReviewsController(IReviewRepository reviews, IGameRepository games)
        {
            _reviews = reviews;
            _games = games;
        }

        /// <summary>Gets all reviews for a game (empty list if it has none).</summary>
        /// <param name="gameId">Game id.</param>
        /// <response code="200">Reviews returned.</response>
        /// <response code="401">Missing or invalid token.</response>
        [HttpGet("game/{gameId:int}")]
        [ProducesResponseType(typeof(IEnumerable<GameReview>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<GameReview>>> GetByGame(int gameId)
        {
            return Ok(await _reviews.GetReviewsByGameAsync(gameId));
        }

        /// <summary>Submits a new review (Gamer or Admin).</summary>
        /// <response code="201">Review created.</response>
        /// <response code="400">Validation failed or the game does not exist.</response>
        /// <response code="401">Missing or invalid token.</response>
        [HttpPost]
        [ProducesResponseType(typeof(GameReview), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GameReview>> Create([FromBody] GameReview review)
        {
            if (await _games.GetGameByIdAsync(review.VideoGameId) == null)
            {
                return BadRequest(new { message = $"Game {review.VideoGameId} does not exist." });
            }

            // Never trust client-supplied Id or timestamp.
            review.Id = 0;
            review.CreatedAt = DateTime.UtcNow;

            var created = await _reviews.AddReviewAsync(review);
            return CreatedAtAction(nameof(GetByGame), new { gameId = created.VideoGameId }, created);
        }

        /// <summary>Deletes any review (Admin only, moderation).</summary>
        /// <param name="id">Review id.</param>
        /// <response code="204">Review deleted.</response>
        /// <response code="401">Missing or invalid token.</response>
        /// <response code="403">Authenticated but not an Admin.</response>
        /// <response code="404">No review with that id.</response>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _reviews.DeleteReviewAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}