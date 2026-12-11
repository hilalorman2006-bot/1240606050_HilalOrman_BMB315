namespace CinemaApi.Models;

public class Hall
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Capacity { get; set; } = HallLayout.Capacity;

    public List<Showtime> Showtimes { get; set; } = new();
}
