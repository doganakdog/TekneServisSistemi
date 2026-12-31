namespace TeknikServisSistemi.Api.Contracts.History;

using TeknikServisSistemi.Api.Contracts.Tickets;

public sealed record ServiceHistoryFilterDto(
    string? BoatName,
    string? CustomerName,
    ServiceTicketStatus? Status,
    DateOnly? FromDate,
    DateOnly? ToDate,
    int Page = 1,
    int PageSize = 25
);

public sealed record ServiceHistoryItemDto(
    int TicketId,
    string TicketNumber,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ClosedAt,
    DateTimeOffset? InvoicedAt,
    string BoatName,
    string CustomerName,
    string TechnicianEmail,
    ServiceTicketStatus Status,
    int MaterialCount,
    decimal GrandTotal,
    IReadOnlyList<string> UsedMaterialsSummary
);
