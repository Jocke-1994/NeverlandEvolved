using Bogus;
using NeverlandEvolved.Models;

namespace NeverlandEvolved.Data
{
    public class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Users.Any()) return;

            var userFaker = new Faker<User>()
                .RuleFor(u => u.Username, f => f.Internet.UserName());

            var users = userFaker.Generate(5);
            context.Users.AddRange(users);
            context.SaveChanges();

            var gameFaker = new Faker<Game>()
                .RuleFor(g => g.Title, f => f.Commerce.ProductName() + " Game")
                .RuleFor(g => g.Platform, f => f.PickRandom(new[] { "PC", "Xbox", "PlayStation", "Switch" }))
                .RuleFor(g => g.Genre, f => f.PickRandom(new[] { "Action", "RPG", "Strategy", "Adventure" }))
                .RuleFor(g => g.Status, f => f.PickRandom<GameStatus>())
                .RuleFor(g => g.UserId, f => f.PickRandom(users).Id);

            var games = gameFaker.Generate(15);
            context.Games.AddRange(games);
            context.SaveChanges();

            var reviewFaker = new Faker<Review>()
                .RuleFor(r => r.Rating, f => f.Random.Int(1, 10))
                .RuleFor(r => r.Comment, f => f.Lorem.Sentence())
                .RuleFor(r => r.GameId, f => f.PickRandom(games).Id)
                .RuleFor(r => r.UserId, f => f.PickRandom(users).Id);

            var reviews = reviewFaker.Generate(20);
            context.Reviews.AddRange(reviews);
            context.SaveChanges();

            
        }
    }
}
