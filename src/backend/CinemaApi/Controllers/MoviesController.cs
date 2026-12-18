using CinemaApi.Data;
using CinemaApi.Dtos;
using CinemaApi.Models;
using CinemaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Controllers;

[ApiController]
[Route("api/movies")]
public class MoviesController(CinemaDbContext db) : ControllerBase
{
    /// <summary>
    /// Filmleri arama, tür filtresi, sıralama ve sayfalama ile listeler (herkese açık).
    /// Örnek: /api/movies?search=kahve&amp;genre=Dram&amp;sort=duration&amp;order=desc&amp;page=2&amp;pageSize=6
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<MovieDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll([FromQuery] MovieListQuery query)
    {
        IQueryable<Movie> source = db.Movies.AsNoTracking();

        // Arama: başlık veya özette, büyük/küçük harf duyarsız. Değer SQL'e parametre olarak gider.
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{SearchEscaper.EscapeLike(query.Search.Trim())}%";
            source = source.Where(m => EF.Functions.ILike(m.Title, pattern) || EF.Functions.ILike(m.Synopsis, pattern));
        }

        // Filtre: tür
        if (!string.IsNullOrWhiteSpace(query.Genre))
        {
            var genre = query.Genre.Trim();
            source = source.Where(m => m.Genre == genre);
        }

        // Sıralama (izin verilen alanlar doğrulamada sınırlandı); eşit değerlerde Id ile kararlı sıra
        var descending = query.Order == "desc";
        IOrderedQueryable<Movie> ordered = (query.Sort, descending) switch
        {
            ("duration", false) => source.OrderBy(m => m.DurationMinutes).ThenBy(m => m.Id),
            ("duration", true) => source.OrderByDescending(m => m.DurationMinutes).ThenBy(m => m.Id),
            ("newest", false) => source.OrderBy(m => m.Id),
            ("newest", true) => source.OrderByDescending(m => m.Id),
            (_, true) => source.OrderByDescending(m => m.Title).ThenBy(m => m.Id),
            _ => source.OrderBy(m => m.Title).ThenBy(m => m.Id)
        };

        // Sayfalama: önce toplam sayı, sonra yalnızca istenen sayfa veritabanından çekilir
        var totalCount = await source.CountAsync();
        var movies = await ordered
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        var items = movies.Select(MovieDto.From).ToList();
        return Ok(PagedResult<MovieDto>.Create(items, query.Page, query.PageSize, totalCount));
    }

    /// <summary>Tek film (herkese açık).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var movie = await db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        return movie is null ? NotFoundMovie() : Ok(MovieDto.From(movie));
    }

    /// <summary>Film ekler (yalnızca Admin).</summary>
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create(MovieRequest request)
    {
        var movie = new Movie();
        Apply(movie, request);
        db.Movies.Add(movie);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = movie.Id }, MovieDto.From(movie));
    }

    /// <summary>Filmi günceller (yalnızca Admin).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, MovieRequest request)
    {
        var movie = await db.Movies.FindAsync(id);
        if (movie is null) return NotFoundMovie();

        Apply(movie, request);
        await db.SaveChangesAsync();
        return Ok(MovieDto.From(movie));
    }

    /// <summary>Filmi siler (yalnızca Admin). Rezervasyonu olan film silinemez.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await db.Movies.FindAsync(id);
        if (movie is null) return NotFoundMovie();

        if (await db.ReservationSeats.AnyAsync(s => s.Showtime.MovieId == id))
            return Problem(detail: "Bu filme ait rezervasyonlar olduğu için film silinemez.", statusCode: StatusCodes.Status409Conflict);

        db.Movies.Remove(movie);   // seanslar veritabanında CASCADE ile silinir
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static void Apply(Movie movie, MovieRequest r)
    {
        movie.Title = r.Title.Trim();
        movie.Genre = r.Genre.Trim();
        movie.DurationMinutes = r.Duration;
        movie.AgeRating = r.Rating.Trim();
        movie.Synopsis = r.Synopsis.Trim();
        movie.PosterColor = r.Color;
    }

    private ObjectResult NotFoundMovie() =>
        Problem(detail: "Film bulunamadı.", statusCode: StatusCodes.Status404NotFound);
}
