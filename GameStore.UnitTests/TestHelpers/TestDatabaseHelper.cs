using Microsoft.EntityFrameworkCore;
using GameStore.Data;
using GameStore.Models;

namespace GameStore.UnitTests.TestHelpers;

public static class TestDatabaseHelper
{
    public static GameStoreContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<GameStoreContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Unique database for each test
            .Options;

        var context = new GameStoreContext(options);
        
        SeedDatabase(context);
        
        return context;
    }

    private static void SeedDatabase(GameStoreContext context)
    {
        context.Database.EnsureCreated();

        // Seed genres
        var genres = new List<Genre>
        {
            new() { Name = "Action" },
            new() { Name = "RPG" },
            new() { Name = "Strategy" },
            new() { Name = "Sports" }
        };
        context.Genres.AddRange(genres);
        context.SaveChanges();

        // Load genres from database to get proper IDs
        var savedGenres = context.Genres.ToList();

        // Seed games
        var games = new List<Game>
        {
            new()
            {
                Name = "The Legend of Zelda",
                GenreId = savedGenres[0].Id,
                Genre = savedGenres[0],
                Price = 59.99m,
                ReleaseDate = DateOnly.FromDateTime(new DateTime(2023, 5, 12))
            },
            new()
            {
                Name = "Final Fantasy XVI",
                GenreId = savedGenres[1].Id,
                Genre = savedGenres[1],
                Price = 69.99m,
                ReleaseDate = DateOnly.FromDateTime(new DateTime(2023, 6, 22))
            },
            new()
            {
                Name = "Civilization VI",
                GenreId = savedGenres[2].Id,
                Genre = savedGenres[2],
                Price = 49.99m,
                ReleaseDate = DateOnly.FromDateTime(new DateTime(2016, 10, 21))
            }
        };
        context.Games.AddRange(games);
        context.SaveChanges();
    }
}
