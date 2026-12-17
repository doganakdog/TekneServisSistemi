using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Application.Services;
using TeknikServisSistemi.Persistence;
using TekneServisSistemi.DTOs;
using TekneServisSistemi.Services;

namespace TeknikServisSistemi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasherService _passwordHasher;

    public AuthController(AppDbContext context, IPasswordHasherService passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(
        [FromBody] LoginRequestDto dto,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Identifier) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest("E-posta ve şifre zorunludur.");

        string normalizedEmail = dto.Identifier.Trim().ToLowerInvariant();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, ct);

        if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash))
            return Unauthorized("Geçersiz e-posta veya şifre.");

        if (!user.IsActive)
            return Unauthorized("Kullanıcı hesabı pasif durumda.");

        bool isValidPassword = _passwordHasher.VerifyPassword(dto.Password, user.PasswordHash);
        if (!isValidPassword)
            return Unauthorized("Geçersiz e-posta veya şifre.");

        return Ok(new LoginResponseDto(
            user.Id,
            string.IsNullOrWhiteSpace(user.FullName) ? user.Email : user.FullName,
            string.IsNullOrWhiteSpace(user.Role) ? "Technician" : user.Role,
            Token: null,
            LoggedInAtUtc: DateTime.UtcNow
        ));
    }
}
