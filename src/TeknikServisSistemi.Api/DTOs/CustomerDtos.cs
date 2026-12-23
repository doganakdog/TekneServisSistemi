namespace TeknikServisSistemi.Api.DTOs;

public record CustomerCreateDto(
    string FullName,
    string? Phone,
    string? Email,
    string? TaxNumber,
    string? Address
);

public record CustomerUpdateDto(
    string FullName,
    string? Phone,
    string? Email,
    string? TaxNumber,
    string? Address
);

public record CustomerResponseDto(
    int Id,
    string FullName,
    string? Phone,
    string? Email,
    string? TaxNumber,
    string? Address
);
