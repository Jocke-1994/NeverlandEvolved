using System.Text.Json.Serialization;
namespace NeverlandEvolved.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Platform { get; set; }
        public string Genre { get; set; }
        public GameStatus Status { get; set; }  = GameStatus.Backlog;

        // Foreign key to User  
        public int UserId { get; set; } 
        public User? User { get; set; }

        // Navigation property for reviews
        [JsonIgnore]
        public List<Review> Reviews { get; set; } = new List<Review>();

    }
}
