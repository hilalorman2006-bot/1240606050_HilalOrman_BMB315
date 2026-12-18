using System.ComponentModel.DataAnnotations;
using CinemaApi.Models;

namespace CinemaApi.Dtos;

public class SeatRequest
{
    [Required, RegularExpression("^[A-Ja-j]$", ErrorMessage = "Koltuk sırası A-J arasında tek harf olmalıdır.")]
    public string Row { get; set; } = "";

    [Range(1, HallLayout.SeatsPerRow)]
    public int Number { get; set; }

    public TicketType TicketType { get; set; } = TicketType.Full;
}

public class CreateReservationRequest
{
    [Range(1, int.MaxValue)]
    public int ShowtimeId { get; set; }

    [Required, MinLength(1), MaxLength(HallLayout.MaxSeatsPerReservation)]
    public List<SeatRequest> Seats { get; set; } = new();
}

public class ReservationSeatDto
{
    public string Seat { get; set; } = "";
    public TicketType TicketType { get; set; }
    public decimal Price { get; set; }
    public decimal ServiceFee { get; set; }
}

public class ReservationDto
{
    public int Id { get; set; }
    public string UserEmail { get; set; } = "";
    public int ShowtimeId { get; set; }
    public string MovieTitle { get; set; } = "";
    public string HallName { get; set; } = "";
    public DateOnly ShowDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ReservationSeatDto> Seats { get; set; } = new();
}
