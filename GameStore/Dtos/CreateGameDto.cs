using System.ComponentModel.DataAnnotations;

namespace GameStore.Dtos;

public record CreateGameDto
(
    [Required] [StringLength(50)] string Name,
    [Range(1, 10)] int GenreId,
    [Range(0, 1000)] decimal Price,
    DateTime ReleaseDate
);