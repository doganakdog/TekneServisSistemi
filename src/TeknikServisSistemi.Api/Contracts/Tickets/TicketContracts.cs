namespace TeknikServisSistemi.Api.Contracts.Tickets;

public enum ServiceTicketStatus
{
    Acik = 0,
    Kapali = 1,
    Faturalandi = 2
}

public enum SummaryPeriod
{
    Day = 0,
    Month = 1
}

public sealed record TicketSummaryQueryDto(
    SummaryPeriod Period = SummaryPeriod.Month,
    DateOnly? AnchorDate = null,
    int? TechnicianId = null
);

public sealed record TicketStatusBucketDto(
    ServiceTicketStatus Status,
    int Count,
    decimal SubtotalAmount,
    decimal TaxAmount,
    decimal TotalAmount
);

public sealed record TicketSummaryResponseDto(
    SummaryPeriod Period,
    DateTimeOffset RangeStartUtc,
    DateTimeOffset RangeEndUtc,
    TicketStatusBucketDto Open,
    TicketStatusBucketDto ClosedPendingInvoice,
    TicketStatusBucketDto Invoiced,
    int TotalCount,
    decimal GrandTotalAmount
);

public sealed record TicketMaterialPricingItemDto(
    int MaterialLineId,
    decimal UnitPrice,
    decimal TaxRatePercent // Örn: 20m
);

public sealed record UpdateTicketPricingRequestDto(
    decimal LaborHours,
    decimal LaborHourlyRate,
    decimal DiscountAmount,
    decimal LaborTaxRatePercent,
    IReadOnlyList<TicketMaterialPricingItemDto> Materials,
    bool MarkInvoiceReady,
    string? AccountingNotes
);

public sealed record TicketPricingResponseDto(
    int TicketId,
    ServiceTicketStatus Status,
    decimal MaterialsSubtotal,
    decimal LaborSubtotal,
    decimal DiscountAmount,
    decimal TaxTotal,
    decimal GrandTotal,
    bool IsInvoiceReady,
    DateTimeOffset? InvoicedAt
);
