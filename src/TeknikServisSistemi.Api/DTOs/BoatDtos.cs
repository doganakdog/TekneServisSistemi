namespace TeknikServisSistemi.Api.DTOs;

public record BoatCreateDto(
    int CustomerId,
    string Name,
    string? HullNumber,
    string? Model,
    int? Year,
    decimal? LengthMeters,
    string? MarinaLocation
);

public record BoatUpdateDto(
    int CustomerId,
    string Name,
    string? HullNumber,
    string? Model,
    int? Year,
    decimal? LengthMeters,
    string? MarinaLocation
);

public record BoatResponseDto(
    int Id,
    int CustomerId,
    string Name,
    string? HullNumber,
    string? Model,
    int? Year,
    decimal? LengthMeters,
    string? MarinaLocation,
    DateTime CreatedAt
);
