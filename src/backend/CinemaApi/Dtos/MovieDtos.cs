using System.ComponentModel.DataAnnotations;
using CinemaApi.Models;
using CinemaApi.Validation;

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

// Entity yerine ayrı istek modeli kullanılır: istemci Id gibi alanları değiştiremez (over-posting koruması)
public class MovieRequest
{
    [Required, StringLength(150, MinimumLength = 2), SafeText]
    public string Title { get; set; } = "";

    [Required, AllowedValues("Dram", "Gerilim", "Romantik Komedi", "Bilim Kurgu", "Animasyon", "Komedi", "Aksiyon", "Belgesel",
        ErrorMessage = "Geçersiz film türü.")]
    public string Genre { get; set; } = "";

    [Range(30, 300)]
    public int Duration { get; set; }

    [Required, AllowedValues("Genel", "7+", "13+", "15+", "18+", ErrorMessage = "Geçersiz yaş sınırı.")]
    public string Rating { get; set; } = "Genel";

    [Required, StringLength(1000, MinimumLength = 10), SafeText(AllowNewLines = true)]
    public string Synopsis { get; set; } = "";

    [Required, RegularExpression(@"^#[0-9a-fA-F]{6}$", ErrorMessage = "Renk #rrggbb biçiminde olmalıdır.")]
    public string Color { get; set; } = "#b08a5f";
}
