using System.ComponentModel.DataAnnotations;

namespace GameStore.Dtos;

public record CreateGenreDto
(
    [Required] [StringLength(50)] string Name
);
