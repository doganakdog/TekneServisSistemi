using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using TeknikServisSistemi.Application.Services;

namespace TeknikServisSistemi.Infrastructure.Messaging;

public sealed class WhatsAppDispatchSender(
    HttpClient httpClient,
    IOptions<DispatchOptions> options) : IWhatsAppDispatchSender
{
    private readonly WhatsAppOptions _wa = options.Value.WhatsApp;

    public async Task<WhatsAppDispatchResult> SendServiceSummaryAsync(
        string phoneNumber,
        string messageText,
        CancellationToken cancellationToken = default)
    {
        var normalized = NormalizePhone(phoneNumber);
        var encodedText = Uri.EscapeDataString(messageText);
        var shareUrl = $"https://wa.me/{normalized}?text={encodedText}";

        if (!_wa.UseCloudApi ||
            string.IsNullOrWhiteSpace(_wa.PhoneNumberId) ||
            string.IsNullOrWhiteSpace(_wa.AccessToken))
        {
            return new WhatsAppDispatchResult(
                SentViaApi: false,
                Status: "LinkGenerated",
                ShareUrl: shareUrl);
        }

        var endpoint = $"{_wa.ApiUrl.TrimEnd('/')}/{_wa.PhoneNumberId}/messages";
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _wa.AccessToken);
        request.Content = JsonContent.Create(new
        {
            messaging_product = "whatsapp",
            to = normalized,
            type = "text",
            text = new { body = messageText }
        });

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return new WhatsAppDispatchResult(
            SentViaApi: true,
            Status: "Sent",
            ShareUrl: shareUrl);
    }

    private static string NormalizePhone(string raw)
    {
        var digits = new string(raw.Where(char.IsDigit).ToArray());
        if (digits.StartsWith("00")) digits = digits[2..];
        if (digits.StartsWith('0') && digits.Length == 11) digits = "9" + digits;
        else if (digits.Length == 10 && digits.StartsWith('5')) digits = "90" + digits;
        return digits;
    }
}
