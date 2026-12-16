using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TeknikServisSistemi.Application.Auth;
using TeknikServisSistemi.Application.Dtos;
using TeknikServisSistemi.Infrastructure.Auth;
using TeknikServisSistemi.Persistence.Persistence;

namespace TeknikServisSistemi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtTokenService _jwtTokenService;
    private readonly JwtOptions _jwtOptions;

    public AuthController(
        AppDbContext db,
        JwtTokenService jwtTokenService,
        IOptions<JwtOptions> jwtOptions)
    {
        _db = db;
        _jwtTokenService = jwtTokenService;
        _jwtOptions = jwtOptions.Value;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.IsActive && u.Email.ToLower() == email, ct);

        if (user is null || string.IsNullOrWhiteSpace(request.Password))
            return Unauthorized(new ProblemDetails { Title = "Giriş başarısız", Detail = "E-posta veya şifre hatalı." });

        // Not: Gerçek ortamda PasswordHash alanını BCrypt/Argon2/Identity PasswordHasher ile doğrulayın.
        var token = _jwtTokenService.GenerateToken(user);
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes);

        return Ok(new LoginResponse(token, expiresAtUtc, user.FullName, user.Role));
    }
}
