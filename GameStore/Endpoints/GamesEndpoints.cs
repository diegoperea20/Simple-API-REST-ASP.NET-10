namespace GameStore.Endpoints;
using GameStore.Dtos;
using GameStore.Data;
using GameStore.Models;
using Microsoft.EntityFrameworkCore;

public static class GamesEndpoints
{
    

    public static void MapGamesEndpoints(this WebApplication app)
    {

        var gamesGroup = app.MapGroup("/games");
         
            // Get all games
            gamesGroup.MapGet("/", async (GameStoreContext dbContext) => 
            {
                var games = await dbContext.Games.Include(g => g.Genre).ToListAsync();
                var gameDtos = games.Select(g => new GameDto(g.Id, g.Name, g.Genre.Name, g.Price, g.ReleaseDate.ToDateTime(TimeOnly.MinValue)));
                return Results.Ok(gameDtos);
            });

            // Get a game by ID
            gamesGroup.MapGet("/{id}", async (int id, GameStoreContext dbContext) => 
            {
                var game = await dbContext.Games.Include(g => g.Genre).FirstOrDefaultAsync(g => g.Id == id);
                if (game is null)
                {
                    return Results.NotFound();
                }
                var gameDto = new GameDto(game.Id, game.Name, game.Genre.Name, game.Price, game.ReleaseDate.ToDateTime(TimeOnly.MinValue));
                return Results.Ok(gameDto);
            });

            // Post a new game
            gamesGroup.MapPost("/", async (CreateGameDto createDto, GameStoreContext dbContext) =>
            {
                var genre = dbContext.Genres.Find(createDto.GenreId);
                if (genre is null)
                {
                    return Results.NotFound();
                }
               
                var game = new Game
                {
                    Name = createDto.Name,
                    Genre = genre,
                    GenreId = createDto.GenreId,
                    Price = createDto.Price,
                    ReleaseDate = DateOnly.FromDateTime(createDto.ReleaseDate)
                };
                
                dbContext.Games.Add(game);
                await dbContext.SaveChangesAsync();

                var gameDetails = new GameDetailsDto(game.Id, game.Name, genre.Id, game.Price, game.ReleaseDate.ToDateTime(TimeOnly.MinValue));
                return Results.Created($"/games/{game.Id}", gameDetails);
            });

            // PUT  Update a game by ID
            gamesGroup.MapPut("/{id}", async (int id, CreateGameDto updateDto, GameStoreContext dbContext) =>
            {
                var game = await dbContext.Games.Include(g => g.Genre).FirstOrDefaultAsync(g => g.Id == id);
                if (game is null)
                {
                    return Results.NotFound();
                }
                
                var genre = dbContext.Genres.Find(updateDto.GenreId);
                if (genre is null)
                {
                    return Results.NotFound();
                }
                
                game.Name = updateDto.Name;
                game.Genre = genre;
                game.GenreId = updateDto.GenreId;
                game.Price = updateDto.Price;
                game.ReleaseDate = DateOnly.FromDateTime(updateDto.ReleaseDate);
                
                dbContext.Games.Update(game);
                await dbContext.SaveChangesAsync();
                
                var gameDto = new GameDto(game.Id, game.Name, game.Genre.Name, game.Price, game.ReleaseDate.ToDateTime(TimeOnly.MinValue));
                return Results.Ok(gameDto);
            });

            // DELETE a game by ID
            gamesGroup.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
            {
                var game = dbContext.Games.Find(id);
                if (game is null)
                {
                    return Results.NotFound();
                }
                
                dbContext.Games.Remove(game);
                await dbContext.SaveChangesAsync();
                return Results.NoContent();
            });
    }
       
    
}
