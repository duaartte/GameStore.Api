using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record class CreateGameDto([Required][StringLength(45)]string Name, 
[Range(1,50)] int GenreId,[Range(1, 100)] decimal Price, 
[Required] DateOnly ReleaseDate)
{

}
