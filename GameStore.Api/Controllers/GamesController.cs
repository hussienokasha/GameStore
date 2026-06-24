using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController(GameStoreDbContext gameStoreDb) : ControllerBase
{
    private readonly GameStoreDbContext gameStoreDb = gameStoreDb;

    [HttpGet]
    public async Task<IActionResult> GetAllGames()
    {
        var games = await gameStoreDb.Games
            .Select(g => new GameDto(
                g.Id,
                g.Title,
                g.Description,
                g.Price,
                g.ReleaseDate))
            .ToListAsync();

        return Ok(games);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetGameById(int id)
    {
        var game = await gameStoreDb.Games.FirstOrDefaultAsync(g => g.Id == id);
        if (game is null)
        {
            return NotFound();
        }

        var gameDto = new GameDto(
            game.Id,
            game.Title,
            game.Description,
            game.Price,
            game.ReleaseDate);

        return Ok(gameDto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateGame([FromBody] CreateGameDto createGameDto)
    {
        var game = new Game
        {
            Title = createGameDto.Title,
            Description = createGameDto.Description,
            Price = createGameDto.Price,
            ReleaseDate = createGameDto.ReleaseDate,
            GenreId = createGameDto.GenreId
        };

        await gameStoreDb.Games.AddAsync(game);
        await gameStoreDb.SaveChangesAsync();

        return CreatedAtAction(nameof(GetGameById), new { id = game.Id }, new GameDto(
            game.Id,
            game.Title,
            game.Description,
            game.Price,
            game.ReleaseDate));
    }

    [HttpPut]
    public async Task<IActionResult> UpdateGame([FromQuery] int id, [FromBody] CreateGameDto updateGameDto)
    {
        var game = await gameStoreDb.Games.FirstOrDefaultAsync(g => g.Id == id);
        if (game is null)
        {
            return NotFound();
        }

        game.Title = updateGameDto.Title;
        game.Description = updateGameDto.Description;
        game.Price = updateGameDto.Price;
        game.ReleaseDate = updateGameDto.ReleaseDate;

        await gameStoreDb.SaveChangesAsync();

        return Ok(new GameDto(
            game.Id,
            game.Title,
            game.Description,
            game.Price,
            game.ReleaseDate));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGame(int id)
    {
        var game = await gameStoreDb.Games.FirstOrDefaultAsync(g => g.Id == id);
        if (game is null)
        {
            return NotFound();
        }

        gameStoreDb.Games.Remove(game);
        await gameStoreDb.SaveChangesAsync();

        return Ok("Game deleted successfully");
    }
}
