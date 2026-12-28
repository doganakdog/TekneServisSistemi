using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Api.DTOs;
using TeknikServisSistemi.Infrastructure.Auth;
using TeknikServisSistemi.Persistence;
using TeknikServisSistemi.Services;

namespace TeknikServisSistemi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    AppDbContext context,
    IPasswordHasherService passwordHasher,
    JwtTokenService jwtTokenService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(
        [FromBody] LoginRequestDto dto,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Identifier) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new ProblemDetails { Title = "Eksik bilgi", Detail = "E-posta ve şifre zorunludur." });

        var normalizedEmail = dto.Identifier.Trim().ToLowerInvariant();

        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, ct);

        if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash))
            return Unauthorized(new ProblemDetails { Title = "Giriş başarısız", Detail = "Geçersiz e-posta veya şifre." });

        if (!user.IsActive)
            return Unauthorized(new ProblemDetails { Title = "Hesap pasif", Detail = "Kullanıcı hesabı pasif durumda." });

        if (!passwordHasher.VerifyPassword(dto.Password, user.PasswordHash))
            return Unauthorized(new ProblemDetails { Title = "Giriş başarısız", Detail = "Geçersiz e-posta veya şifre." });

        var fullName = string.IsNullOrWhiteSpace(user.FullName) ? user.Email : user.FullName;
        var role = string.IsNullOrWhiteSpace(user.Role) ? "Technician" : user.Role;
        var token = jwtTokenService.GenerateToken(user);

        return Ok(new LoginResponseDto(
            user.Id,
            fullName,
            role,
            Token: token,
            LoggedInAtUtc: DateTime.UtcNow
        ));
    }
}
