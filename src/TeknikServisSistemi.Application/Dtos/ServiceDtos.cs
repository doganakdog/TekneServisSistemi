namespace TeknikServisSistemi.Application.Dtos;

public sealed record LoginRequest(string Email, string Password);

public sealed record LoginResponse(string Token, DateTime ExpiresAtUtc, string FullName, string Role);

public sealed record RegisterRequest(string FullName, string Email, string Password, string? Role = null);

public sealed record RegisterResponse(int Id, string FullName, string Email, string Role);

public sealed record CustomerDto(
    int Id,
    string FullName,
    string? Phone,
    string? Email,
    string? TaxNumber,
    string? Address);

public sealed record BoatDto(
    int Id,
    int CustomerId,
    string Name,
    string? HullNumber,
    string? Model,
    int? Year,
    decimal? LengthMeters,
    string? MarinaLocation);
