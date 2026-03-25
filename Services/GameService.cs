using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NeverlandEvolved.Data;
using NeverlandEvolved.DTOs;
using NeverlandEvolved.Models;

namespace NeverlandEvolved.Services
{
    public class GameService : IGameService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public GameService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GameDto>> GetAllGamesAsync()
        {
            var games = await _context.Games.ToListAsync();
            return _mapper.Map<IEnumerable<GameDto>>(games);
        }
        public async Task<IEnumerable<GameDto>> GetGamesByStatusAsync(GameStatus status)
        {
            var games = await _context.Games
                .Where(g => g.Status == status)
                .ToListAsync();
            return _mapper.Map<IEnumerable<GameDto>>(games);
        }
        public async Task<IEnumerable<GameDto>> GetGamesByGenreAsync(string genre)
        {
            var games = await _context.Games
                .Where(g => g.Genre.ToLower() == genre)
                .ToListAsync();
            return _mapper.Map<IEnumerable<GameDto>>(games);
        }
        public async Task<GameDto?> GetGameByIdAsync(int id)
        {
            var game = await _context.Games.FindAsync(id);
            return game == null ? null : _mapper.Map<GameDto>(game);
        }
        public async Task<GameDto> CreateGameAsync(GameCreateDto gameDto)
        {
            var game = _mapper.Map<Game>(gameDto);
            _context.Games.Add(game);
            await _context.SaveChangesAsync();
            return _mapper.Map<GameDto>(game);
        }
        public async Task<GameDto?> UpdateGameAsync(int id, GameUpdateDto gameDto)
        {
            var existingGame = await _context.Games.FindAsync(id);
            if (existingGame == null) return null;
            _mapper.Map(gameDto, existingGame);
            await _context.SaveChangesAsync();
            return _mapper.Map<GameDto>(existingGame);
        }
        public async Task<bool> DeleteGameAsync(int id)
        {
            var game = await _context.Games.FindAsync(id);
            if (game == null) return false;
            _context.Games.Remove(game);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<double> GetAverageRatingForGameAsync(int id)
        {
            var reviews = await _context.Reviews
                .Where(r => r.GameId == id)
                .ToListAsync();

            if (!reviews.Any())
            {
                return 0;
            }
            return reviews.Average(r => r.Rating);
        }
    }
}
