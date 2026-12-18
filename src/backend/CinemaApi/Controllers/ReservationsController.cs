using CinemaApi.Data;
using CinemaApi.Dtos;
using CinemaApi.Models;
using CinemaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CinemaApi.Controllers;

[ApiController]
[Route("api/reservations")]
[Authorize]   // bu denetleyicideki tüm uç noktalar giriş gerektirir
public class ReservationsController(CinemaDbContext db) : ControllerBase
{
    /// <summary>Koltuk rezervasyonu oluşturur (giriş yapmış herkes).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateReservationRequest request)
    {
        var showtime = await db.Showtimes.FirstOrDefaultAsync(s => s.Id == request.ShowtimeId);
        if (showtime is null)
            return Problem(detail: "Seans bulunamadı.", statusCode: StatusCodes.Status404NotFound);

        if (TimeHelper.HasStarted(showtime.ShowDate, showtime.StartTime))
            return Problem(detail: "Başlamış veya geçmiş bir seans için rezervasyon yapılamaz.", statusCode: StatusCodes.Status400BadRequest);

        // Koltukları normalleştir ve doğrula
        var seats = request.Seats
            .Select(s => (Row: s.Row.Trim().ToUpperInvariant(), s.Number, s.TicketType))
            .ToList();

        if (seats.Any(s => s.Row.Length != 1 || !HallLayout.Rows.Contains(s.Row[0])))
            return Problem(detail: $"Koltuk sırası {HallLayout.Rows[0]}-{HallLayout.Rows[^1]} arasında olmalıdır.", statusCode: StatusCodes.Status400BadRequest);

        if (seats.Select(s => (s.Row, s.Number)).Distinct().Count() != seats.Count)
            return Problem(detail: "Aynı koltuk birden fazla kez seçilemez.", statusCode: StatusCodes.Status400BadRequest);

        // Dolu koltuk kontrolü
        var taken = await db.ReservationSeats
            .Where(x => x.ShowtimeId == showtime.Id)
            .Select(x => new { x.SeatRow, x.SeatNumber })
            .ToListAsync();
        var takenSet = taken.Select(t => (t.SeatRow, t.SeatNumber)).ToHashSet();
        var conflicts = seats.Where(s => takenSet.Contains((s.Row, s.Number))).Select(s => $"{s.Row}{s.Number}").ToList();
        if (conflicts.Count > 0)
            return Problem(detail: $"Şu koltuklar dolu: {string.Join(", ", conflicts)}.", statusCode: StatusCodes.Status409Conflict);

        // Fiyat hesabı: bilet fiyatı (çarşamba 250) + bilet başına hizmet bedeli
        var reservation = new Reservation { UserId = User.GetUserId(), ShowtimeId = showtime.Id };
        foreach (var s in seats)
        {
            reservation.Seats.Add(new ReservationSeat
            {
                ShowtimeId = showtime.Id,
                SeatRow = s.Row,
                SeatNumber = s.Number,
                TicketType = s.TicketType,
                Price = Pricing.TicketPrice(showtime.ShowDate, s.TicketType),
                ServiceFee = Pricing.ServiceFee
            });
        }
        reservation.TotalPrice = reservation.Seats.Sum(x => x.Price + x.ServiceFee);

        db.Reservations.Add(reservation);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // İki kişi aynı anda aynı koltuğu almaya çalışırsa veritabanı kısıtı devreye girer
            return Problem(detail: "Seçtiğiniz koltuklardan biri az önce başkası tarafından alındı.", statusCode: StatusCodes.Status409Conflict);
        }

        var dto = await Project(db.Reservations.AsNoTracking().Where(r => r.Id == reservation.Id)).FirstAsync();
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, dto);
    }

    /// <summary>Giriş yapan kullanıcının kendi rezervasyonları (sayfalı).</summary>
    [HttpGet("mine")]
    [ProducesResponseType(typeof(PagedResult<ReservationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Mine([FromQuery] PageQuery query)
    {
        var userId = User.GetUserId();
        return Ok(await PageAsync(db.Reservations.AsNoTracking().Where(r => r.UserId == userId), query));
    }

    /// <summary>Tüm rezervasyonlar, sayfalı (yalnızca Admin).</summary>
    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(PagedResult<ReservationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll([FromQuery] PageQuery query)
    {
        return Ok(await PageAsync(db.Reservations.AsNoTracking(), query));
    }

    /// <summary>Tek rezervasyon: sahibi veya Admin görebilir.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var ownerId = await db.Reservations.Where(r => r.Id == id).Select(r => (int?)r.UserId).FirstOrDefaultAsync();
        if (ownerId is null)
            return Problem(detail: "Rezervasyon bulunamadı.", statusCode: StatusCodes.Status404NotFound);
        if (ownerId != User.GetUserId() && !User.IsAdmin())
            return Problem(detail: "Bu rezervasyonu görüntüleme yetkiniz yok.", statusCode: StatusCodes.Status403Forbidden);

        var dto = await Project(db.Reservations.AsNoTracking().Where(r => r.Id == id)).FirstAsync();
        return Ok(dto);
    }

    /// <summary>Rezervasyonu iptal eder: sahibi veya Admin. Başlamış seans iptal edilemez.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(int id)
    {
        var reservation = await db.Reservations
            .Include(r => r.Showtime).Include(r => r.Seats)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation is null)
            return Problem(detail: "Rezervasyon bulunamadı.", statusCode: StatusCodes.Status404NotFound);
        if (reservation.UserId != User.GetUserId() && !User.IsAdmin())
            return Problem(detail: "Bu rezervasyonu iptal etme yetkiniz yok.", statusCode: StatusCodes.Status403Forbidden);
        if (TimeHelper.HasStarted(reservation.Showtime.ShowDate, reservation.Showtime.StartTime))
            return Problem(detail: "Başlamış seansın rezervasyonu iptal edilemez.", statusCode: StatusCodes.Status400BadRequest);

        db.Reservations.Remove(reservation);   // koltuklar da silinir, koltuklar yeniden boşalır
        await db.SaveChangesAsync();
        return NoContent();
    }

    // En yeni rezervasyon başta; toplam sayı + yalnızca istenen sayfa çekilir
    private static async Task<PagedResult<ReservationDto>> PageAsync(IQueryable<Reservation> source, PageQuery query)
    {
        var totalCount = await source.CountAsync();
        var items = await Project(source.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id))
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();
        return PagedResult<ReservationDto>.Create(items, query.Page, query.PageSize, totalCount);
    }

    private static IQueryable<ReservationDto> Project(IQueryable<Reservation> query) =>
        query.Select(r => new ReservationDto
        {
            Id = r.Id,
            UserEmail = r.User.Email,
            ShowtimeId = r.ShowtimeId,
            MovieTitle = r.Showtime.Movie.Title,
            HallName = r.Showtime.Hall.Name,
            ShowDate = r.Showtime.ShowDate,
            StartTime = r.Showtime.StartTime,
            TotalPrice = r.TotalPrice,
            CreatedAt = r.CreatedAt,
            Seats = r.Seats
                .OrderBy(s => s.SeatRow).ThenBy(s => s.SeatNumber)
                .Select(s => new ReservationSeatDto
                {
                    Seat = s.SeatRow + s.SeatNumber.ToString(),
                    TicketType = s.TicketType,
                    Price = s.Price,
                    ServiceFee = s.ServiceFee
                }).ToList()
        });
}
