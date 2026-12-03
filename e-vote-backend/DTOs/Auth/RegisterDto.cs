using System.ComponentModel.DataAnnotations;

namespace EVote.DTOs.Auth;

public class RegisterDto
{
    [MaxLength(80)] public string? Name { get; set; }
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";
}
