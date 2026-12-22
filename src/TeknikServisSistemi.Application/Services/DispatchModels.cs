namespace TeknikServisSistemi.Application.Services;

public sealed record DispatchServiceFormRequest(
    int ServiceTicketId,
    bool SendEmail,
    bool SendWhatsApp,
    string? OverrideEmail = null,
    string? OverridePhone = null,
    string? OverrideBccEmail = null);

public sealed record DispatchServiceFormResult(
    int ServiceTicketId,
    string TicketNumber,
    bool EmailSent,
    string? EmailError,
    string? WhatsAppStatus,
    string? WhatsAppShareUrl,
    string? WhatsAppError);
