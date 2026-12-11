namespace CinemaApi.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public int DurationMinutes { get; set; }
    public string AgeRating { get; set; } = "Genel";
    public string Synopsis { get; set; } = "";
    public string PosterColor { get; set; } = "#b08a5f";

    public List<Showtime> Showtimes { get; set; } = new();
}
