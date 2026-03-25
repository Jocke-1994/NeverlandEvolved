using NeverlandEvolved.DTOs;
using NeverlandEvolved.Models;


namespace NeverlandEvolved.Services
{
    public interface IGameService
    {
        Task<IEnumerable<GameDto>> GetAllGamesAsync();
        Task<IEnumerable<GameDto>> GetGamesByGenreAsync(string genre);
        Task<IEnumerable<GameDto>> GetGamesByStatusAsync(GameStatus status);
        Task<GameDto?>GetGameByIdAsync(int id);
        Task<GameDto> CreateGameAsync(GameCreateDto gameDto);
        Task<GameDto?> UpdateGameAsync(int id, GameUpdateDto gameDto);
        Task<bool> DeleteGameAsync(int id);
        Task<double> GetAverageRatingForGameAsync(int id);
    }
}
