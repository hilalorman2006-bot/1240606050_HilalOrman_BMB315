using System.ComponentModel.DataAnnotations;
using CinemaApi.Validation;

namespace CinemaApi.Dtos;

public class RegisterRequest
{
    [Required, StringLength(100, MinimumLength = 2), SafeText]
    public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = "";

    // En fazla 72 karakter: bcrypt yalnızca ilk 72 baytı dikkate alır
    [Required, RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,72}$",
        ErrorMessage = "Şifre 8-72 karakter olmalı ve en az bir harf ile bir rakam içermelidir.")]
    public string Password { get; set; } = "";
}

public class LoginRequest
{
    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = "";

    [Required, StringLength(72)]
    public string Password { get; set; } = "";
}

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
}

public class AuthResponse
{
    public string Token { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public UserDto User { get; set; } = new();
}
