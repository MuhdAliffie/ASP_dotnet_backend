using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace GameStore.API.Dtos;

public record class UpdateGameDto
(
    [Required][StringLength(50)] string Name, //StringLength limit the amount of character
                                              // [Required][StringLength(20)] string Genre,
    [Required][Range(1, 50)] int GenreId,
    [Required][Range(1, 100)] decimal Price,
    DateOnly ReleaseDate
);
