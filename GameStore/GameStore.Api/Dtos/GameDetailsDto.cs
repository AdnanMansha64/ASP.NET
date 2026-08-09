namespace GameStore.Api.Dtos;

// A DTO is a contact between the client and Server since it represents
// a shared agreement about how data will be transferred and used
public record GameDetailsDto(
    int Id,
    string Name,
    int GenreId,
    decimal Price,
    DateOnly ReleaseDate
    );