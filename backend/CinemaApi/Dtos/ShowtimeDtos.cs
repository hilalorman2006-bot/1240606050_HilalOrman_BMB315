using System.ComponentModel.DataAnnotations;

namespace CinemaApi.Dtos;

public class HallDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Capacity { get; set; }
}

public class ShowtimeDto
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = "";
    public int HallId { get; set; }
    public string HallName { get; set; } = "";
    public DateOnly ShowDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public bool IsPublicDay { get; set; }
    public int AvailableSeats { get; set; }
}

public class PricesDto
{
    public decimal Full { get; set; }
    public decimal Student { get; set; }
    public decimal ServiceFee { get; set; }
}

public class ShowtimeDetailDto : ShowtimeDto
{
    public int Capacity { get; set; }
    public List<string> OccupiedSeats { get; set; } = new();
    public PricesDto Prices { get; set; } = new();
}

public class ShowtimeRequest
{
    [Range(1, int.MaxValue)]
    public int MovieId { get; set; }

    [Range(1, int.MaxValue)]
    public int HallId { get; set; }

    [Required]
    public DateOnly? ShowDate { get; set; }

    [Required]
    public TimeOnly? StartTime { get; set; }
}
