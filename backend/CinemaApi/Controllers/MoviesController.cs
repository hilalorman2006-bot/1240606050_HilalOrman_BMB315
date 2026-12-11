using CinemaApi.Data;
using CinemaApi.Dtos;
using CinemaApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Controllers;

[ApiController]
[Route("api/movies")]
public class MoviesController(CinemaDbContext db) : ControllerBase
{
    /// <summary>Filmleri listeler (herkese açık). İsteğe bağlı: search, genre.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<MovieDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? genre)
    {
        var query = db.Movies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(m => m.Title.ToLower().Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(m => m.Genre == genre);

        var movies = await query.OrderBy(m => m.Title).ToListAsync();
        return Ok(movies.Select(MovieDto.From));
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
