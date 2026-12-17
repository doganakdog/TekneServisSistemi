namespace TeknikServisSistemi.Application.DTOs;

public record ServiceItemDto(
    int Id,
    int ServiceTicketId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal Amount);

public record CreateServiceItemRequest(
    string Description,
    decimal Quantity,
    decimal UnitPrice);

public record ServiceTicketDto(
    int Id,
    int BoatId,
    string BoatName,
    string Title,
    string? Description,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt,
    decimal TotalAmount,
    IReadOnlyList<ServiceItemDto> Items);

public record CreateServiceTicketRequest(
    int BoatId,
    string Title,
    string? Description,
    string? Status,
    List<CreateServiceItemRequest>? Items);

public record UpdateServiceTicketRequest(
    string Title,
    string? Description,
    string Status,
    DateTimeOffset? CompletedAt);
