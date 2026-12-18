using Microsoft.EntityFrameworkCore;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Data
{
    public static class DataInitializer
    {
        public static async Task InitializeAsync(
       ApplicationDbContext context)
        {
            // Skapar databasen om den inte finns
            // och applicerar eventuella migrations.
            await context.Database.MigrateAsync();

            // Seed spelare om tabellen är tom
            if (!await context.Players.AnyAsync())
            {
                var players = new List<Player>
            {
                new() { FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@snooker.com" },
                new() { FirstName = "Judd", LastName = "Trump", Email = "judd@snooker.com" },
                new() { FirstName = "Mark", LastName = "Selby", Email = "selby@snooker.com" },
                new() { FirstName = "Neil", LastName = "Robertson", Email = "neil@snooker.com" },
                new() { FirstName = "John", LastName = "Higgins", Email = "john@snooker.com" },
                new() { FirstName = "Mark", LastName = "Williams", Email = "williams@snooker.com" },
                new() { FirstName = "Shaun", LastName = "Murphy", Email = "murphy@snooker.com" },
                new() { FirstName = "Kyren", LastName = "Wilson", Email = "kyren@snooker.com" },
                new() { FirstName = "Robert", LastName = "Johansson", Email = "robert@snooker.com" }
            };

                await context.Players.AddRangeAsync(players);
                await context.SaveChangesAsync();
            }

            // Seed turnering om tabellen är tom
            if (!await context.Tournaments.AnyAsync())
            {
                var tournament = new Tournament
                {
                    Name = "Karlstad Snooker Open"
                };

                context.Tournaments.Add(tournament);
                await context.SaveChangesAsync();
            }
        }
    }
}
