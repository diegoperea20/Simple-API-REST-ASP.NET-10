namespace GameStore.Endpoints;
using GameStore.Dtos;
using GameStore.Data;
using GameStore.Models;
using Microsoft.EntityFrameworkCore;

public static class GenresEndpoints
{
    public static void MapGenresEndpoints(this WebApplication app)
    {
        var genresGroup = app.MapGroup("/genres");

        // Get all genres
        genresGroup.MapGet("/", async (GameStoreContext dbContext) => 
        {
            var genres = await dbContext.Genres.ToListAsync();
            var genreDtos = genres.Select(g => new GenreDto(g.Id, g.Name));
            return Results.Ok(genreDtos);
        });

        // Get a genre by ID
        genresGroup.MapGet("/{id}", async (int id, GameStoreContext dbContext) => 
        {
            var genre = await dbContext.Genres.FindAsync(id);
            if (genre is null)
            {
                return Results.NotFound();
            }
            var genreDto = new GenreDto(genre.Id, genre.Name);
            return Results.Ok(genreDto);
        });

        // Post a new genre
        genresGroup.MapPost("/", async (CreateGenreDto createDto, GameStoreContext dbContext) =>
        {
            var genre = new Genre
            {
                Name = createDto.Name
            };
            
            dbContext.Genres.Add(genre);
            await dbContext.SaveChangesAsync();

            var genreDto = new GenreDto(genre.Id, genre.Name);
            return Results.Created($"/genres/{genre.Id}", genreDto);
        });

        // PUT Update a genre by ID
        genresGroup.MapPut("/{id}", async (int id, CreateGenreDto updateDto, GameStoreContext dbContext) =>
        {
            var genre = await dbContext.Genres.FindAsync(id);
            if (genre is null)
            {
                return Results.NotFound();
            }
            
            genre.Name = updateDto.Name;
            
            dbContext.Genres.Update(genre);
            await dbContext.SaveChangesAsync();
            
            var genreDto = new GenreDto(genre.Id, genre.Name);
            return Results.Ok(genreDto);
        });

        // DELETE a genre by ID
        genresGroup.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            var genre = await dbContext.Genres.FindAsync(id);
            if (genre is null)
            {
                return Results.NotFound();
            }
            
            dbContext.Genres.Remove(genre);
            await dbContext.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}