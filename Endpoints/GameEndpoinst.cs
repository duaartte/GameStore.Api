
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Endpoints;

public static class GameEndpoinst
{
    private static readonly List<GameDto> games =  [ 
        new (1, "Hunger Games", 3, 86.45M, new DateOnly(2011, 2, 2)), 
        new GameDto(2, "NFS", 1, 73.3M, new DateOnly(2006, 5, 21)),
        new (3, "Resident Evil 1", 2,100.1M, new DateOnly(2007, 6, 7))  
    ] ;
    
    const string endPointname = "GetGame";

    public static void MapGameEndpoinst(this WebApplication app)
    {

        var group = app.MapGroup("/games");

        app.MapGet("/", async (GameStoreContext dbContext) =>
        {
            await dbContext.Games.Include(game => game.Genre).Select(game => new GameDto(
                game.id, game.Name,   game.GenreId, game.Price, game.ReleaseDate
            )).AsNoTracking().ToListAsync();

            return Results.Ok();

        });
 
        app.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>{
            var game  = await dbContext.Games.FindAsync(id);

            return game is null ? Results.NotFound() : Results.Ok(
                new GameDto(game.id, game.Name,  game.GenreId, game.Price, game.ReleaseDate));

        }).WithName(endPointname);

        app.MapPost("/", async (CreateGameDto newGame, GameStoreContext dbContext) =>{
            
            Game game = new()
            {
                Name = newGame.Name,
                GenreId = newGame.GenreId,
                ReleaseDate = newGame.ReleaseDate
            };

            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync();
            
            return Results.CreatedAtRoute(endPointname);
        });

        app.MapPut("/{id}", async (int Id, UpdateGameDto updateGame, GameStoreContext dbContext) =>{
            
            var existingGame = await dbContext.Games.FindAsync(Id);
            
            if(existingGame is null)
            {
                return Results.NotFound();
            }

            existingGame.id = updateGame.Id;
            existingGame.Name = updateGame.Name;
            existingGame.GenreId = updateGame.GenreId;
            existingGame.Price = updateGame.Price;
            existingGame.ReleaseDate = updateGame.ReleaseDate;

            await dbContext.SaveChangesAsync();

            return Results.NoContent();

        });

        app.MapDelete("/{Id}", async (int Id, GameStoreContext dbContext) =>
        {
            await dbContext.Games.Where(game => game.id == Id).ExecuteDeleteAsync();

            return Results.NoContent();    
        });
        
    }

}
