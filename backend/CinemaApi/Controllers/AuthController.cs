using CinemaApi.Data;
using CinemaApi.Dtos;
using CinemaApi.Models;
using CinemaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(CinemaDbContext db, TokenService tokens) : ControllerBase
{
    /// <summary>Yeni kullanıcı kaydı. Kayıt olan herkes "User" rolünü alır.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email))
            return Problem(detail: "Bu e-posta adresiyle kayıtlı bir kullanıcı zaten var.", statusCode: StatusCodes.Status409Conflict);

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = Roles.User
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        return Created("/api/auth/me", BuildResponse(user));
    }

    /// <summary>E-posta ve şifre ile giriş; JWT döner.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Problem(detail: "E-posta veya şifre hatalı.", statusCode: StatusCodes.Status401Unauthorized);

        return Ok(BuildResponse(user));
    }

    /// <summary>Oturum açmış kullanıcının bilgileri.</summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me()
    {
        var user = await db.Users.FindAsync(User.GetUserId());
        if (user is null) return Unauthorized();
        return Ok(ToDto(user));
    }

    private AuthResponse BuildResponse(User user)
    {
        var (token, expires) = tokens.Create(user);
        return new AuthResponse { Token = token, ExpiresAt = expires, User = ToDto(user) };
    }

    private static UserDto ToDto(User u) => new() { Id = u.Id, Name = u.Name, Email = u.Email, Role = u.Role };
}
