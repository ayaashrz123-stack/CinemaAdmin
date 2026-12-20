using CinemaAdmin.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(CinemaDbContext db)
    {
        // Seed only once; do not resurrect deleted records when the app restarts.
        await db.Database.ExecuteSqlRawAsync("CREATE TABLE IF NOT EXISTS AppMetadata (Key TEXT PRIMARY KEY)");
        var seeded = await db.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM AppMetadata WHERE Key='seeded'").SingleAsync();
        if (seeded > 0) return;
        await using var transaction = await db.Database.BeginTransactionAsync();
        var categories = new[] {
            new Category { Name = "Adventure", Description = "Journeys, discoveries and daring escapes." },
            new Category { Name = "Drama", Description = "Character-driven stories." },
            new Category { Name = "Science Fiction", Description = "Future worlds and new ideas." }
        };
        var cinemas = new[] {
            new Cinema { Name = "City Lights Cinema", Address = "New Cairo", Description = "A modern city cinema." },
            new Cinema { Name = "Grand Screen", Address = "Nasr City", Description = "Large-screen movie experiences." }
        };
        var actors = new[] {
            new Actor { Name = "Adam Nasser", Description = "Demo cast member." },
            new Actor { Name = "Lina Hassan", Description = "Demo cast member." },
            new Actor { Name = "Omar Salem", Description = "Demo cast member." }
        };
        db.AddRange(categories); db.AddRange(cinemas); db.AddRange(actors);
        db.Movies.AddRange(
            new Movie { Name = "Beyond the Horizon", Description = "A crew ventures beyond the known world.", Price = 140m, Status = MovieStatus.NowShowing, ShowDateTime = DateTime.Today.AddHours(19), Category = categories[0], Cinema = cinemas[0], Actors = new List<Actor> { actors[0], actors[1] } },
            new Movie { Name = "The Last Signal", Description = "A mysterious signal changes the course of a journey.", Price = 160m, Status = MovieStatus.Upcoming, ShowDateTime = DateTime.Today.AddDays(5).AddHours(20), Category = categories[2], Cinema = cinemas[1], Actors = new List<Actor> { actors[2] } },
            new Movie { Name = "A Quiet Morning", Description = "Two strangers find an unexpected connection.", Price = 110m, Status = MovieStatus.NowShowing, ShowDateTime = DateTime.Today.AddDays(1).AddHours(16), Category = categories[1], Cinema = cinemas[0], Actors = new List<Actor> { actors[1] } }
        );
        await db.SaveChangesAsync();
        await db.Database.ExecuteSqlRawAsync("INSERT INTO AppMetadata (Key) VALUES ('seeded')");
        await transaction.CommitAsync();
    }
}
