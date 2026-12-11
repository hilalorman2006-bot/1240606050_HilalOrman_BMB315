using System.ComponentModel.DataAnnotations;
using CinemaApi.Models;

namespace CinemaApi.Dtos;

// JSON alan adları ön yüzdeki film nesnesiyle aynıdır (duration, rating, color)
public class MovieDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public int Duration { get; set; }
    public string Rating { get; set; } = "";
    public string Synopsis { get; set; } = "";
    public string Color { get; set; } = "";

    public static MovieDto From(Movie m) => new()
    {
        Id = m.Id, Title = m.Title, Genre = m.Genre, Duration = m.DurationMinutes,
        Rating = m.AgeRating, Synopsis = m.Synopsis, Color = m.PosterColor
    };
}

public class MovieRequest
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Title { get; set; } = "";

    [Required, StringLength(50)]
    public string Genre { get; set; } = "";

    [Range(30, 300)]
    public int Duration { get; set; }

    [Required, StringLength(10)]
    public string Rating { get; set; } = "Genel";

    [Required, StringLength(1000, MinimumLength = 10)]
    public string Synopsis { get; set; } = "";

    [Required, RegularExpression(@"^#[0-9a-fA-F]{6}$", ErrorMessage = "Renk #rrggbb biçiminde olmalıdır.")]
    public string Color { get; set; } = "#b08a5f";
}
