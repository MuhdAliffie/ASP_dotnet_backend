using System;

namespace GameStore.API.Models;

public class Game
{
    public int Id { get; set; }

    public String Name { get; set; } = string.Empty; //or String? for nullable

    public Genre? Genre { get; set; }

    public int GenreId { get; set; }

    public decimal Price { get; set; }

    public DateOnly ReleaseDate { get; set; }

}
