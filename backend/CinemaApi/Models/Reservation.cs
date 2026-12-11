namespace CinemaApi.Models;

public class Reservation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ShowtimeId { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Showtime Showtime { get; set; } = null!;
    public List<ReservationSeat> Seats { get; set; } = new();
}

// Rezervasyondaki her koltuk. (ShowtimeId, SeatRow, SeatNumber) tekil olduğu için
// aynı koltuk aynı seansta iki kez satılamaz.
public class ReservationSeat
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public int ShowtimeId { get; set; }
    public string SeatRow { get; set; } = "";
    public int SeatNumber { get; set; }
    public TicketType TicketType { get; set; }
    public decimal Price { get; set; }
    public decimal ServiceFee { get; set; }

    public Reservation Reservation { get; set; } = null!;
    public Showtime Showtime { get; set; } = null!;
}
