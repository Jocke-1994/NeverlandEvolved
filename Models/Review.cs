namespace NeverlandEvolved.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int Rating { get; set; } // e.g., 1 to 5
        public string Comment { get; set; }

        //Relation to Game
        public int GameId { get; set; }
        public Game? Game { get; set; }

        //Relation to User
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
