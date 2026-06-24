using GameStore.Api.Data;
using GameStore.Api.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenreController(GameStoreDbContext gameStoreDbContext) : ControllerBase
{
   private readonly GameStoreDbContext gameStoreDbContext = gameStoreDbContext;


   [HttpGet]
   public IActionResult GetAllGenres()
   {
      var genres = gameStoreDbContext.Genres.ToList();
      return Ok(genres);
   }
   [HttpGet]
   [Route("{id}")]
    public IActionResult GetGenreById(int id)
    {
        var genre = gameStoreDbContext.Genres.FirstOrDefault(g => g.Id == id);
        if (genre == null)
        {
            return NotFound();
        }

        return Ok(genre);
    }

    [HttpPost]
    public IActionResult CreateGenre(string genreName)
    {
        var genre = new Genre
        {
            Name = genreName
        };
        gameStoreDbContext.Genres.Add(genre);
        gameStoreDbContext.SaveChanges();
        return Created();
    }

}
