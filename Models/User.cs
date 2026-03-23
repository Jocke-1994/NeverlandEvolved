using System.Text.Json.Serialization;

namespace NeverlandEvolved.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }

        [JsonIgnore]
        public List<Game> Games { get; set; } = new List<Game>();
        public List<Review> Reviews { get; set; } = new List<Review>();

    }
}
