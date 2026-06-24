using System.ComponentModel.DataAnnotations;
using GameStore.Api.Models;

namespace GameStore.Api.Dtos;

public record CreateGameDto
(
     string Title,
     string Description,
     decimal Price,
     DateTime ReleaseDate,
     int GenreId
     
     
);