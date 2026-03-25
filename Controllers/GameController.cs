using Microsoft.AspNetCore.Mvc;
using NeverlandEvolved.Services;
using NeverlandEvolved.DTOs;
using NeverlandEvolved.Models;

namespace NeverlandEvolved.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private readonly IGameService _gameService;

        public GameController(IGameService gameService)
        {
            _gameService = gameService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GameDto>>> GetGames()
        {
            try 
            { 
            return Ok(await _gameService.GetAllGamesAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett internt fel uppstod när spelen skulle hämtas: {ex.Message}");
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<GameDto>> GetGame(int id)
        {
            try
            {
                var game = await _gameService.GetGameByIdAsync(id);
                if (game == null) return NotFound();
                return Ok(game);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett internt fel uppstod när spelet skulle hämtas: {ex.Message}");
            }
        }
        [HttpPost]
        public async Task<ActionResult<GameDto>> PostGame(GameCreateDto gameDto)
        {
            try
            {
                var createdGame = await _gameService.CreateGameAsync(gameDto);
                return CreatedAtAction(nameof(GetGame), new { id = createdGame.Id }, createdGame);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett internt fe uppstod när spelet skulle sparas: {ex.Message}");
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> PutGame(int id, GameUpdateDto gameDto)
        {
            try
            {
                var updatedGame = await _gameService.UpdateGameAsync(id, gameDto);
                if (updatedGame == null) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett internt fel uppstod när spelet skulle uppdateras: {ex.Message}");
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGame(int id)
        {
            try
            {
                var success = await _gameService.DeleteGameAsync(id);
                if (!success)
                    return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett internt fel uppstod när spelet skulle tas bort: {ex.Message}");
            }
        }
        [HttpGet("genre/{genre}")]
        public async Task<ActionResult<IEnumerable<GameDto>>> GetGamesByGenre(string genre)
        {
            try
            {
                return Ok(await _gameService.GetGamesByGenreAsync(genre));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett internt fel uppstod: {ex.Message}");
            }
        }
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<GameDto>>> GetGamesByStatus(GameStatus status)
        {
            try
            {
                return Ok(await _gameService.GetGamesByStatusAsync(status));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett internt fel uppstod: {ex.Message}");
            }
        }
        [HttpGet("{id}/average-rating")]
        public async Task<ActionResult<double>> GetAverageRatingForGame(int id)
        {
            try
            {
                var averageRating = await _gameService.GetAverageRatingForGameAsync(id);
                return Ok(averageRating);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett internt fel uppstod: {ex.Message}");
            }
        }
    }
}
