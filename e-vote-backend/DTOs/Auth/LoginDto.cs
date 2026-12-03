using System.ComponentModel.DataAnnotations;

namespace EVote.DTOs.Auth;

public class LoginDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public class AuthResponseDto
{
    public string Token { get; set; } = "";
    public int UserId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public string? AvatarUrl { get; set; }
}

public class UpdateProfileDto
{
    [Required, MaxLength(80)] public string Name { get; set; } = "";
    public string? CurrentPassword { get; set; }
    [MinLength(6)] public string? NewPassword { get; set; }
    public string? AvatarUrl { get; set; }
}
