namespace TeknikServisSistemi.Api.Contracts;

public sealed record BoatDto(
    int Id,
    int CustomerId,
    string Name,
    string? HullNumber,
    string? Marina,
    string? WatermakerModel);

public sealed record CreateBoatRequest(
    int CustomerId,
    string Name,
    string? HullNumber,
    string? Marina,
    string? WatermakerModel);

public sealed record UpdateBoatRequest(
    string Name,
    string? HullNumber,
    string? Marina,
    string? WatermakerModel);
