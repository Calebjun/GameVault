using Microsoft.EntityFrameworkCore;
using GameVault.Api.Models;

namespace GameVault.Api.Data
{
    /// <summary>
    /// Provided domain seed data for GameVault (5 Studios, 8 Video Games, 8 Game Reviews).
    /// 
    /// HOW TO USE THIS FILE (STEP-BY-STEP):
    ///   • Step 1: Copy this file into your Web API project's Data/ folder
    ///             (ensure the namespace matches your project's Data namespace).
    ///   • Step 2: Generate and apply your EF Core SQLite migration first:
    ///               Add-Migration InitialCreate
    ///               Update-Database
    ///   • Step 3: In Program.cs (after `var app = builder.Build();`), create a scope
    ///             and invoke this seeder on startup:
    ///               using (var scope = app.Services.CreateScope())
    ///               {
    ///                   var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    ///                   await GameDataSeeder.SeedAsync(db);
    ///               }
    ///   • Step 4: User accounts and roles are NOT seeded by this file. After running
    ///             the API, register the two required grading accounts via POST /api/auth/register
    ///             (or the MVC Register page):
    ///               1) Admin Account -> Email: admin@gamevault.com | Password: Admin123! | Role: Admin
    ///               2) Gamer Account -> Email: gamer@gamevault.com | Password: Gamer123! | Role: Gamer
    /// </summary>
    public static class GameDataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (await context.GameStudios.AnyAsync())
            {
                return; // Database already contains domain test data
            }

            var studios = new List<GameStudio>
            {
                new GameStudio { Id = 1, Name = "CD Projekt Red", Country = "Poland", FoundedYear = 1994 },
                new GameStudio { Id = 2, Name = "FromSoftware", Country = "Japan", FoundedYear = 1986 },
                new GameStudio { Id = 3, Name = "Larian Studios", Country = "Belgium", FoundedYear = 1996 },
                new GameStudio { Id = 4, Name = "Supergiant Games", Country = "USA", FoundedYear = 2009 },
                new GameStudio { Id = 5, Name = "Nintendo EPD", Country = "Japan", FoundedYear = 2015 }
            };

            await context.GameStudios.AddRangeAsync(studios);
            await context.SaveChangesAsync();

            var games = new List<VideoGame>
            {
                new VideoGame { Id = 1, Title = "Cyberpunk 2077", Genre = "RPG", ReleaseYear = 2020, Price = 59.99m, GameStudioId = 1 },
                new VideoGame { Id = 2, Title = "The Witcher 3: Wild Hunt", Genre = "RPG", ReleaseYear = 2015, Price = 39.99m, GameStudioId = 1 },
                new VideoGame { Id = 3, Title = "Elden Ring", Genre = "Action RPG", ReleaseYear = 2022, Price = 69.99m, GameStudioId = 2 },
                new VideoGame { Id = 4, Title = "Armored Core VI: Fires of Rubicon", Genre = "Action", ReleaseYear = 2023, Price = 59.99m, GameStudioId = 2 },
                new VideoGame { Id = 5, Title = "Baldur's Gate 3", Genre = "Turn-Based RPG", ReleaseYear = 2023, Price = 69.99m, GameStudioId = 3 },
                new VideoGame { Id = 6, Title = "Divinity: Original Sin 2", Genre = "Turn-Based RPG", ReleaseYear = 2017, Price = 44.99m, GameStudioId = 3 },
                new VideoGame { Id = 7, Title = "Hades", Genre = "Roguelike", ReleaseYear = 2020, Price = 24.99m, GameStudioId = 4 },
                new VideoGame { Id = 8, Title = "The Legend of Zelda: Tears of the Kingdom", Genre = "Action-Adventure", ReleaseYear = 2023, Price = 79.99m, GameStudioId = 5 }
            };

            await context.VideoGames.AddRangeAsync(games);
            await context.SaveChangesAsync();

            var reviews = new List<GameReview>
            {
                new GameReview { Id = 1, ReviewerName = "Alex Mercer", Rating = 9, Comment = "Night City looks incredible and the Phantom Liberty expansion is top-tier.", CreatedAt = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 1 },
                new GameReview { Id = 2, ReviewerName = "Sarah Chen", Rating = 10, Comment = "One of the greatest open-world narratives and side-quest designs ever crafted.", CreatedAt = new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 2 },
                new GameReview { Id = 3, ReviewerName = "Marcus Vance", Rating = 10, Comment = "Challenging boss encounters and unmatched sense of open-world discovery.", CreatedAt = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 3 },
                new GameReview { Id = 4, ReviewerName = "Devon Brooks", Rating = 8, Comment = "Fast-paced mech combat with deep customization options.", CreatedAt = new DateTime(2026, 3, 18, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 4 },
                new GameReview { Id = 5, ReviewerName = "Elena Rostova", Rating = 10, Comment = "Unbelievable player freedom, memorable companions, and tactical combat.", CreatedAt = new DateTime(2026, 4, 12, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 5 },
                new GameReview { Id = 6, ReviewerName = "Liam O'Connor", Rating = 9, Comment = "Elemental combo mechanics make every battle feel creative.", CreatedAt = new DateTime(2026, 5, 2, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 6 },
                new GameReview { Id = 7, ReviewerName = "Priya Patel", Rating = 9, Comment = "Tight controls, phenomenal soundtrack, and rewarding progression.", CreatedAt = new DateTime(2026, 5, 20, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 7 },
                new GameReview { Id = 8, ReviewerName = "Noah Kim", Rating = 10, Comment = "Ultrahand physics sandbox turns every puzzle into an engineering playground.", CreatedAt = new DateTime(2026, 6, 8, 0, 0, 0, DateTimeKind.Utc), VideoGameId = 8 }
            };

            await context.GameReviews.AddRangeAsync(reviews);
            await context.SaveChangesAsync();
        }
    }
}
