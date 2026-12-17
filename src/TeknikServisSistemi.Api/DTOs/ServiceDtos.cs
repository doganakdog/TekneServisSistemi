namespace TekneServisSistemi.DTOs;

public record AddServiceItemDto(
    string Description,       // Örn: "ZSM350 membran değişimi" veya "Tekne elektrik arıza işçiliği"
    string? ItemType,        // Örn: "Parca", "Iscilik", "Sarf"
    decimal Quantity,        // Miktar
    decimal UnitPrice,       // Birim fiyat (TRY veya EUR)
    string Currency = "TRY"  // "TRY" / "EUR"
);

public record UpdateServiceItemDto(
    string Description,
    string? ItemType,
    decimal Quantity,
    decimal UnitPrice,
    string Currency
);

public record ServiceItemResponseDto(
    int Id,
    int ServiceId,
    string Description,
    string? ItemType,
    decimal Quantity,
    decimal UnitPrice,
    decimal LineTotal,
    string Currency
);

public record UpdateServiceStatusDto(
    string Status,           // Örn: "Beklemede", "DevamEdiyor", "ParcaBekleniyor", "Tamamlandi", "Iptal"
    string? TechnicianNote   // Opsiyonel durum/saha notu
);

public record ServiceSummaryDto(
    int Id,
    string Status,
    decimal TotalAmount,
    DateTime UpdatedAt
);
