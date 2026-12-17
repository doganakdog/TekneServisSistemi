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
namespace TekneServisSistemi.DTOs;

// Mevcut DTO'ların (AddServiceItemDto, UpdateServiceItemDto, ServiceItemResponseDto,
// UpdateServiceStatusDto, ServiceSummaryDto) altında devam edebilir:

public record BeforePhotoUploadDto(
    string FileName,
    string Base64Content,
    string? Caption = null
);

public record CreateFieldServiceDto(
    int? CustomerId,
    int? BoatId,
    string CustomerName,
    string BoatName,
    string AuthorizedPersonName,
    string? RecipientEmail,
    string? RecipientPhone,
    string WorkSummary,
    string Status, // Örn: "DevamEdiyor" veya "Tamamlandi"
    string? SignatureBase64,
    List<AddServiceItemDto> Items,
    List<BeforePhotoUploadDto> BeforePhotos
);

public record PriceAndInvoiceDto(
    decimal LaborAmount,
    string Currency, // "TRY" veya "EUR"
    bool IsInvoiced,
    string? InvoiceNumber,
    List<UpdateServiceItemDto> Items
);

public record DispatchServiceDto(
    string Channel,   // "Email" veya "WhatsApp"
    string Recipient  // E-posta adresi veya telefon numarası
);

public record ServiceHistoryFilterDto(
    string? Search,
    string? Status,
    int? TechnicianId,
    int? BoatId,
    int? CustomerId,
    DateTime? StartDate,
    DateTime? EndDate
);

public record ServiceHistoryRowDto(
    int Id,
    string TicketNumber,
    DateTime CreatedAt,
    string BoatName,
    string CustomerName,
    string TechnicianName,
    string Status,
    int ItemsCount,
    int BeforePhotosCount,
    bool HasSignature,
    decimal TotalAmount,
    string Currency,
    bool IsInvoiced,
    bool EmailSent,
    bool WhatsAppSent
);
