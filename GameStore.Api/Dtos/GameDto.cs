namespace GameStore.Api.Dtos;

public record GameDto(
    int Id, string Title, string Description, decimal Price, DateTime ReleaseDate
    );

