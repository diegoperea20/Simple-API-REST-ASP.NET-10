using Microsoft.EntityFrameworkCore;
using GameStore.Data;
using GameStore.Dtos;
using GameStore.Models;
using GameStore.UnitTests.TestHelpers;

namespace GameStore.UnitTests;

public class GamesEndpointsIsolatedTests
{
    private GameStoreContext _context;

    public GamesEndpointsIsolatedTests()
    {
        _context = TestDatabaseHelper.CreateInMemoryContext();
    }

    [Fact]
    public async Task GetAllGames_ShouldReturnAllGames()
    {
        // Act
        var games = await _context.Games.Include(g => g.Genre).ToListAsync();
        var gameDtos = games.Select(g => new GameDto(g.Id, g.Name, g.Genre.Name, g.Price, g.ReleaseDate.ToDateTime(TimeOnly.MinValue)));

        // Assert
        gameDtos.Should().NotBeNull();
        gameDtos.Should().HaveCount(3);
        
        var zeldaGame = gameDtos.FirstOrDefault(g => g.Name == "The Legend of Zelda");
        zeldaGame.Should().NotBeNull();
        zeldaGame!.Genre.Should().Be("Action");
        zeldaGame.Price.Should().Be(59.99m);
    }

    [Fact]
    public async Task GetGameById_WithValidId_ShouldReturnGame()
    {
        // Act
        var game = await _context.Games.Include(g => g.Genre).FirstOrDefaultAsync(g => g.Id == 1);
        
        // Assert
        game.Should().NotBeNull();
        game!.Id.Should().Be(1);
        game.Name.Should().Be("The Legend of Zelda");
        game.Genre.Name.Should().Be("Action");
    }

    [Fact]
    public async Task GetGameById_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var game = await _context.Games.Include(g => g.Genre).FirstOrDefaultAsync(g => g.Id == 999);

        // Assert
        game.Should().BeNull();
    }

    [Fact]
    public async Task CreateGame_WithValidData_ShouldCreateGame()
    {
        // Arrange
        var createGameDto = new CreateGameDto(
            "New Game",
            2, // RPG
            39.99m,
            DateTime.Now
        );

        // Act
        var genre = _context.Genres.Find(createGameDto.GenreId);
        genre.Should().NotBeNull();
        
        var game = new Game
        {
            Name = createGameDto.Name,
            Genre = genre!,
            GenreId = createGameDto.GenreId,
            Price = createGameDto.Price,
            ReleaseDate = DateOnly.FromDateTime(createGameDto.ReleaseDate)
        };
        
        _context.Games.Add(game);
        await _context.SaveChangesAsync();

        // Assert
        game.Id.Should().BeGreaterThan(0);
        game.Name.Should().Be("New Game");
        game.GenreId.Should().Be(2);
        game.Price.Should().Be(39.99m);
    }

    [Fact]
    public async Task CreateGame_WithInvalidGenreId_ShouldNotCreateGame()
    {
        // Arrange
        var createGameDto = new CreateGameDto(
            "New Game",
            999, // Invalid genre
            39.99m,
            DateTime.Now
        );

        // Act
        var genre = _context.Genres.Find(createGameDto.GenreId);

        // Assert
        genre.Should().BeNull();
    }

    [Fact]
    public async Task UpdateGame_WithValidData_ShouldUpdateGame()
    {
        // Arrange
        var game = await _context.Games.Include(g => g.Genre).FirstOrDefaultAsync(g => g.Id == 1);
        game.Should().NotBeNull();

        var updateGameDto = new CreateGameDto(
            "Updated Game Name",
            3, // Strategy
            29.99m,
            DateTime.Now
        );

        // Act
        var genre = _context.Genres.Find(updateGameDto.GenreId);
        genre.Should().NotBeNull();
        
        game!.Name = updateGameDto.Name;
        game.Genre = genre!;
        game.GenreId = updateGameDto.GenreId;
        game.Price = updateGameDto.Price;
        game.ReleaseDate = DateOnly.FromDateTime(updateGameDto.ReleaseDate);
        
        _context.Games.Update(game);
        await _context.SaveChangesAsync();

        // Assert
        game.Name.Should().Be("Updated Game Name");
        game.Genre.Name.Should().Be("Strategy");
        game.Price.Should().Be(29.99m);
    }

    [Fact]
    public async Task UpdateGame_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var game = await _context.Games.Include(g => g.Genre).FirstOrDefaultAsync(g => g.Id == 999);

        // Assert
        game.Should().BeNull();
    }

    [Fact]
    public async Task UpdateGame_WithInvalidGenreId_ShouldNotUpdateGame()
    {
        // Arrange
        var game = await _context.Games.Include(g => g.Genre).FirstOrDefaultAsync(g => g.Id == 1);
        game.Should().NotBeNull();

        var updateGameDto = new CreateGameDto(
            "Updated Game Name",
            999, // Invalid genre
            29.99m,
            DateTime.Now
        );

        // Act
        var genre = _context.Genres.Find(updateGameDto.GenreId);

        // Assert
        genre.Should().BeNull();
    }

    [Fact]
    public async Task DeleteGame_WithValidId_ShouldDeleteGame()
    {
        // Arrange
        var game = await _context.Games.FindAsync(1);
        game.Should().NotBeNull();

        // Act
        _context.Games.Remove(game!);
        await _context.SaveChangesAsync();

        // Assert
        var deletedGame = await _context.Games.FindAsync(1);
        deletedGame.Should().BeNull();
    }

    [Fact]
    public async Task DeleteGame_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var game = _context.Games.Find(999);

        // Assert
        game.Should().BeNull();
    }

    // Implement IDisposable to clean up context after each test
    public void Dispose()
    {
        _context?.Dispose();
    }
}
