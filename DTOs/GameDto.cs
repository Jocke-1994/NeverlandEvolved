using NeverlandEvolved.Models;

namespace NeverlandEvolved.DTOs
{
    public class GameDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public GameStatus Status { get; set; }
        public int UserId { get; set; }
    }
}
