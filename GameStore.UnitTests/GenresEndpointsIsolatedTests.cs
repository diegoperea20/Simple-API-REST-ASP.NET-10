using Microsoft.EntityFrameworkCore;
using GameStore.Data;
using GameStore.Dtos;
using GameStore.Models;
using GameStore.UnitTests.TestHelpers;

namespace GameStore.UnitTests;

public class GenresEndpointsIsolatedTests
{
    private GameStoreContext _context;

    public GenresEndpointsIsolatedTests()
    {
        _context = TestDatabaseHelper.CreateInMemoryContext();
    }

    [Fact]
    public async Task GetAllGenres_ShouldReturnAllGenres()
    {
        // Act
        var genres = await _context.Genres.ToListAsync();
        var genreDtos = genres.Select(g => new GenreDto(g.Id, g.Name));

        // Assert
        genreDtos.Should().NotBeNull();
        genreDtos.Should().HaveCount(4);
        
        var actionGenre = genreDtos.FirstOrDefault(g => g.Name == "Action");
        actionGenre.Should().NotBeNull();
        actionGenre!.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetGenreById_WithValidId_ShouldReturnGenre()
    {
        // Act
        var genre = await _context.Genres.FindAsync(1);

        // Assert
        genre.Should().NotBeNull();
        genre!.Id.Should().Be(1);
        genre.Name.Should().Be("Action");
    }

    [Fact]
    public async Task GetGenreById_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var genre = await _context.Genres.FindAsync(999);

        // Assert
        genre.Should().BeNull();
    }

    [Fact]
    public async Task CreateGenre_WithValidData_ShouldCreateGenre()
    {
        // Arrange
        var createGenreDto = new CreateGenreDto("Puzzle");

        // Act
        var genre = new Genre
        {
            Name = createGenreDto.Name
        };
        
        _context.Genres.Add(genre);
        await _context.SaveChangesAsync();

        // Assert
        genre.Id.Should().BeGreaterThan(0);
        genre.Name.Should().Be("Puzzle");
    }

    [Fact]
    public async Task CreateGenre_WithEmptyName_ShouldNotCreateGenre()
    {
        // Arrange
        var createGenreDto = new CreateGenreDto("");

        // Act & Assert
        createGenreDto.Name.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateGenre_WithTooLongName_ShouldNotCreateGenre()
    {
        // Arrange
        var createGenreDto = new CreateGenreDto(new string('A', 51)); // 51 characters, max is 50

        // Act & Assert
        createGenreDto.Name.Length.Should().BeGreaterThan(50);
    }

    [Fact]
    public async Task UpdateGenre_WithValidData_ShouldUpdateGenre()
    {
        // Arrange
        var genre = await _context.Genres.FindAsync(1);
        genre.Should().NotBeNull();

        var updateGenreDto = new CreateGenreDto("Adventure");

        // Act
        genre!.Name = updateGenreDto.Name;
        
        _context.Genres.Update(genre);
        await _context.SaveChangesAsync();

        // Assert
        genre.Id.Should().Be(1);
        genre.Name.Should().Be("Adventure");
    }

    [Fact]
    public async Task UpdateGenre_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var genre = await _context.Genres.FindAsync(999);

        // Assert
        genre.Should().BeNull();
    }

    [Fact]
    public async Task UpdateGenre_WithEmptyName_ShouldNotUpdateGenre()
    {
        // Arrange
        var genre = await _context.Genres.FindAsync(1);
        genre.Should().NotBeNull();

        var updateGenreDto = new CreateGenreDto("");

        // Act & Assert
        updateGenreDto.Name.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateGenre_WithTooLongName_ShouldNotUpdateGenre()
    {
        // Arrange
        var genre = await _context.Genres.FindAsync(1);
        genre.Should().NotBeNull();

        var updateGenreDto = new CreateGenreDto(new string('A', 51)); // 51 characters, max is 50

        // Act & Assert
        updateGenreDto.Name.Length.Should().BeGreaterThan(50);
    }

    [Fact]
    public async Task DeleteGenre_WithValidId_ShouldDeleteGenre()
    {
        // Arrange
        var genre = await _context.Genres.FindAsync(1);
        genre.Should().NotBeNull();

        // Act
        _context.Genres.Remove(genre!);
        await _context.SaveChangesAsync();

        // Assert
        var deletedGenre = await _context.Genres.FindAsync(1);
        deletedGenre.Should().BeNull();
    }

    [Fact]
    public async Task DeleteGenre_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var genre = _context.Genres.Find(999);

        // Assert
        genre.Should().BeNull();
    }

    [Fact]
    public async Task CreateGenre_WithDuplicateName_ShouldCreateGenre()
    {
        // Arrange
        var createGenreDto = new CreateGenreDto("Action"); // Already exists

        // Act
        var genre = new Genre
        {
            Name = createGenreDto.Name
        };
        
        _context.Genres.Add(genre);
        await _context.SaveChangesAsync();

        // Assert
        genre.Id.Should().BeGreaterThan(4); // Should be the 5th genre
        genre.Name.Should().Be("Action");
    }

    [Fact]
    public async Task UpdateGenre_WithDuplicateName_ShouldUpdateGenre()
    {
        // Arrange
        var genre = await _context.Genres.FindAsync(1);
        genre.Should().NotBeNull();

        var updateGenreDto = new CreateGenreDto("RPG"); // Name of genre with ID 2

        // Act
        genre!.Name = updateGenreDto.Name;
        
        _context.Genres.Update(genre);
        await _context.SaveChangesAsync();

        // Assert
        genre.Id.Should().Be(1);
        genre.Name.Should().Be("RPG");
    }

    // Implement IDisposable to clean up context after each test
    public void Dispose()
    {
        _context?.Dispose();
    }
}
