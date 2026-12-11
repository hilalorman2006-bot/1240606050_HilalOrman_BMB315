using CinemaApi.Data;
using CinemaApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Controllers;

[ApiController]
[Route("api/halls")]
public class HallsController(CinemaDbContext db) : ControllerBase
{
    /// <summary>Salonları listeler (her salon 100 kişilik).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<HallDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var halls = await db.Halls.AsNoTracking().OrderBy(h => h.Name)
            .Select(h => new HallDto { Id = h.Id, Name = h.Name, Capacity = h.Capacity })
            .ToListAsync();
        return Ok(halls);
    }
}
