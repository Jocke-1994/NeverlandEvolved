namespace NeverlandEvolved.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int GameId { get; set; }
        public int UserId { get; set; }
    }
}
