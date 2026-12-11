using CinemaApi.Data;
using CinemaApi.Dtos;
using CinemaApi.Models;
using CinemaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Controllers;

[ApiController]
[Route("api/showtimes")]
public class ShowtimesController(CinemaDbContext db) : ControllerBase
{
    /// <summary>Seansları listeler (herkese açık). Filtreler: movieId, date (yyyy-MM-dd).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ShowtimeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int? movieId, [FromQuery] DateOnly? date)
    {
        var query = db.Showtimes.AsNoTracking().AsQueryable();
        if (movieId is not null) query = query.Where(s => s.MovieId == movieId);
        if (date is not null) query = query.Where(s => s.ShowDate == date);
        else query = query.Where(s => s.ShowDate >= TimeHelper.Today);

        var rows = await query
            .OrderBy(s => s.ShowDate).ThenBy(s => s.StartTime)
            .Select(s => new
            {
                s.Id, s.MovieId, MovieTitle = s.Movie.Title, s.HallId, HallName = s.Hall.Name,
                s.ShowDate, s.StartTime, Capacity = s.Hall.Capacity, Taken = s.Seats.Count
            })
            .ToListAsync();

        return Ok(rows.Select(r => new ShowtimeDto
        {
            Id = r.Id, MovieId = r.MovieId, MovieTitle = r.MovieTitle, HallId = r.HallId, HallName = r.HallName,
            ShowDate = r.ShowDate, StartTime = r.StartTime,
            IsPublicDay = Pricing.IsPublicDay(r.ShowDate),
            AvailableSeats = r.Capacity - r.Taken
        }));
    }

    /// <summary>Seans detayı: dolu koltuklar ve o güne ait fiyatlar (herkese açık).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ShowtimeDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var s = await db.Showtimes.AsNoTracking()
            .Include(x => x.Movie).Include(x => x.Hall).Include(x => x.Seats)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (s is null)
            return Problem(detail: "Seans bulunamadı.", statusCode: StatusCodes.Status404NotFound);

        var dto = new ShowtimeDetailDto
        {
            Id = s.Id, MovieId = s.MovieId, MovieTitle = s.Movie.Title, HallId = s.HallId, HallName = s.Hall.Name,
            ShowDate = s.ShowDate, StartTime = s.StartTime,
            IsPublicDay = Pricing.IsPublicDay(s.ShowDate),
            Capacity = s.Hall.Capacity,
            AvailableSeats = s.Hall.Capacity - s.Seats.Count,
            OccupiedSeats = s.Seats.OrderBy(x => x.SeatRow).ThenBy(x => x.SeatNumber)
                .Select(x => x.SeatRow + x.SeatNumber).ToList(),
            Prices = new PricesDto
            {
                Full = Pricing.TicketPrice(s.ShowDate, TicketType.Full),
                Student = Pricing.TicketPrice(s.ShowDate, TicketType.Student),
                ServiceFee = Pricing.ServiceFee
            }
        };
        return Ok(dto);
    }

    /// <summary>Seans ekler (yalnızca Admin).</summary>
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(ShowtimeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(ShowtimeRequest request)
    {
        var date = request.ShowDate!.Value;
        var time = request.StartTime!.Value;

        var movie = await db.Movies.FindAsync(request.MovieId);
        if (movie is null)
            return Problem(detail: "Film bulunamadı.", statusCode: StatusCodes.Status404NotFound);
        var hall = await db.Halls.FindAsync(request.HallId);
        if (hall is null)
            return Problem(detail: "Salon bulunamadı.", statusCode: StatusCodes.Status404NotFound);

        if (TimeHelper.HasStarted(date, time))
            return Problem(detail: "Geçmiş bir tarih veya saat için seans eklenemez.", statusCode: StatusCodes.Status400BadRequest);

        if (await db.Showtimes.AnyAsync(s => s.HallId == hall.Id && s.ShowDate == date && s.StartTime == time))
            return Problem(detail: "Bu salonda aynı gün ve saatte başka bir seans var.", statusCode: StatusCodes.Status409Conflict);

        var showtime = new Showtime { MovieId = movie.Id, HallId = hall.Id, ShowDate = date, StartTime = time };
        db.Showtimes.Add(showtime);
        await db.SaveChangesAsync();

        var dto = new ShowtimeDto
        {
            Id = showtime.Id, MovieId = movie.Id, MovieTitle = movie.Title, HallId = hall.Id, HallName = hall.Name,
            ShowDate = date, StartTime = time, IsPublicDay = Pricing.IsPublicDay(date), AvailableSeats = hall.Capacity
        };
        return CreatedAtAction(nameof(GetById), new { id = showtime.Id }, dto);
    }

    /// <summary>Seansı siler (yalnızca Admin). Rezervasyonu olan seans silinemez.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var showtime = await db.Showtimes.FindAsync(id);
        if (showtime is null)
            return Problem(detail: "Seans bulunamadı.", statusCode: StatusCodes.Status404NotFound);

        if (await db.ReservationSeats.AnyAsync(s => s.ShowtimeId == id))
            return Problem(detail: "Bu seansta rezervasyon olduğu için seans silinemez.", statusCode: StatusCodes.Status409Conflict);

        db.Showtimes.Remove(showtime);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
