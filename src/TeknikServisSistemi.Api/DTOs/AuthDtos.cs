namespace TeknikServisSistemi.Api.DTOs;

public record LoginRequestDto(
    string Identifier, // E-posta veya kullanıcı adı
    string Password
);

public record LoginResponseDto(
    int UserId,
    string FullName,
    string Role,
    string? Token,         // JWT eklenene kadar null veya üretilen token
    DateTime LoggedInAtUtc
);
