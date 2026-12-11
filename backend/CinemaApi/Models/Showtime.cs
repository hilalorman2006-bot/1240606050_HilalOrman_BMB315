namespace CinemaApi.Models;

// Seans: bir filmin belirli bir salonda, belirli gün ve saatteki gösterimi
public class Showtime
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int HallId { get; set; }
    public DateOnly ShowDate { get; set; }
    public TimeOnly StartTime { get; set; }

    public Movie Movie { get; set; } = null!;
    public Hall Hall { get; set; } = null!;
    public List<ReservationSeat> Seats { get; set; } = new();
}
