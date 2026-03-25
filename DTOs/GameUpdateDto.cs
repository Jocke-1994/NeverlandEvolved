using NeverlandEvolved.Models;

namespace NeverlandEvolved.DTOs
{
    public class GameUpdateDto
    {
        public string Title { get; set; }
        public string Platform { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public GameStatus Status { get; set; }
    }
}
