namespace TeknikServisSistemi.Application.Services;

public interface IEmailDispatchSender
{
    Task SendServiceFormAsync(
        string toEmail,
        string subject,
        string htmlBody,
        string? bccEmail = null,
        CancellationToken cancellationToken = default);
}

public sealed record WhatsAppDispatchResult(
    bool SentViaApi,
    string Status,
    string? ShareUrl);

public interface IWhatsAppDispatchSender
{
    Task<WhatsAppDispatchResult> SendServiceSummaryAsync(
        string phoneNumber,
        string messageText,
        CancellationToken cancellationToken = default);
}
