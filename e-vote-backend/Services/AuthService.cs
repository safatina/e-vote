using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EVote.Data;
using EVote.DTOs.Auth;
using EVote.Exceptions;
using EVote.Models;
using EVote.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EVote.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            throw new AppException("Email sudah terdaftar.", 409);

        var user = new User
        {
            Name = string.IsNullOrWhiteSpace(dto.Name) ? email.Split('@')[0] : dto.Name.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "User"
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return BuildResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new AppException("Email atau password salah.", 401);
        return BuildResponse(user);
    }

    public async Task<AuthResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new AppException("Pengguna tidak ditemukan.", 404);

        var name = dto.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new AppException("Nama wajib diisi.", 400);
        user.Name = name;

        if (!string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            if (string.IsNullOrWhiteSpace(dto.CurrentPassword) ||
                !BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                throw new AppException("Password saat ini salah.", 400);

            if (dto.NewPassword.Length < 6)
                throw new AppException("Password baru minimal 6 karakter.", 400);

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        }

        if (dto.AvatarUrl is not null)
        {
            if (dto.AvatarUrl.Length > 4_000_000)
                throw new AppException("Ukuran foto profil terlalu besar.", 400);

            user.AvatarUrl = string.IsNullOrWhiteSpace(dto.AvatarUrl)
                ? null
                : dto.AvatarUrl.Trim();
        }

        await _db.SaveChangesAsync();
        return BuildResponse(user);
    }

    private AuthResponseDto BuildResponse(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var hours = double.Parse(_config["Jwt:ExpireHours"] ?? "12");
        var jwt = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(hours),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(jwt),
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            AvatarUrl = user.AvatarUrl
        };
    }
}
