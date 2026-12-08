
// Author: Utsah
// Purpose: REST endpoints for game studios. Any authenticated user can read; only Admins can create, update, or delete.
using GameVault.Api.DTOs;
using GameVault.Api.Models;
using GameVault.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers
{
    /// <summary>
    /// Manages game studios. Any authenticated user can read; only Admins can change data.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Class-level: every action requires a valid JWT (otherwise 401).
    public class StudiosController : ControllerBase
    {
        private readonly IStudioRepository _studios;

        public StudiosController(IStudioRepository studios)
        {
            _studios = studios;
        }

        /// <summary>Lists all studios.</summary>
        /// <response code="200">Studios returned.</response>
        /// <response code="401">Missing or invalid token.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<GameStudio>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<GameStudio>>> GetAll()
        {
            return Ok(await _studios.GetAllStudiosAsync());
        }

        /// <summary>Gets one studio including its games.</summary>
        /// <param name="id">Studio id.</param>
        /// <response code="200">Studio returned.</response>
        /// <response code="401">Missing or invalid token.</response>
        /// <response code="404">No studio with that id.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(StudioDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudioDetailDto>> GetById(int id)
        {
            var studio = await _studios.GetStudioByIdAsync(id);
            if (studio == null) return NotFound();

            // Map to a DTO because Games is [JsonIgnore] on the entity.
            return Ok(new StudioDetailDto
            {
                Id = studio.Id,
                Name = studio.Name,
                Country = studio.Country,
                FoundedYear = studio.FoundedYear,
                Games = studio.Games.Select(g => new GameSummaryDto
                {
                    Id = g.Id,
                    Title = g.Title,
                    Genre = g.Genre,
                    ReleaseYear = g.ReleaseYear,
                    Price = g.Price
                }).ToList()
            });
        }

        /// <summary>Creates a studio (Admin only).</summary>
        /// <response code="201">Studio created.</response>
        /// <response code="400">Validation failed.</response>
        /// <response code="401">Missing or invalid token.</response>
        /// <response code="403">Authenticated but not an Admin.</response>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(GameStudio), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<GameStudio>> Create([FromBody] GameStudio studio)
        {
            var created = await _studios.AddStudioAsync(studio);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>Updates a studio (Admin only).</summary>
        /// <param name="id">Studio id from the URL.</param>
        /// <param name="studio">Updated studio; its Id must match the URL.</param>
        /// <response code="204">Studio updated.</response>
        /// <response code="400">Validation failed or id mismatch.</response>
        /// <response code="401">Missing or invalid token.</response>
        /// <response code="403">Authenticated but not an Admin.</response>
        /// <response code="404">No studio with that id.</response>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] GameStudio studio)
        {
            if (id != studio.Id) return BadRequest(new { message = "Id in URL does not match Id in body." });

            var updated = await _studios.UpdateStudioAsync(studio);
            if (updated == null) return NotFound();

            return NoContent();
        }

        /// <summary>Deletes a studio and, by cascade, its games and their reviews (Admin only).</summary>
        /// <param name="id">Studio id.</param>
        /// <response code="204">Studio deleted.</response>
        /// <response code="401">Missing or invalid token.</response>
        /// <response code="403">Authenticated but not an Admin.</response>
        /// <response code="404">No studio with that id.</response>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _studios.DeleteStudioAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}