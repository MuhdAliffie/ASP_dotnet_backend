using System;

namespace GameStore.API.Models;

public class Genre
{
    public int Id { get; set; }

    public String Name { get; set; } = string.Empty; //or String? for nullable

}
