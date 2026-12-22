using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using TeknikServisSistemi.Application.Services;

namespace TeknikServisSistemi.Infrastructure.Messaging;

public sealed class SmtpEmailDispatchSender(IOptions<DispatchOptions> options) : IEmailDispatchSender
{
    private readonly SmtpOptions _smtp = options.Value.Smtp;

    public async Task SendServiceFormAsync(
        string toEmail,
        string subject,
        string htmlBody,
        string? bccEmail = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_smtp.Host) || string.IsNullOrWhiteSpace(_smtp.FromEmail))
            throw new InvalidOperationException("SMTP ayarları (Host / FromEmail) yapılandırılmamış.");

        using var message = new MailMessage
        {
            From = new MailAddress(_smtp.FromEmail, _smtp.FromName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };

        message.To.Add(toEmail.Trim());

        var effectiveBcc = string.IsNullOrWhiteSpace(bccEmail) ? _smtp.AccountingBccEmail : bccEmail.Trim();
        if (!string.IsNullOrWhiteSpace(effectiveBcc) &&
            !string.Equals(effectiveBcc, toEmail.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            message.Bcc.Add(effectiveBcc);
        }

        using var client = new SmtpClient(_smtp.Host, _smtp.Port)
        {
            EnableSsl = _smtp.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(_smtp.Username, _smtp.Password)
        };

        await client.SendMailAsync(message, cancellationToken);
    }
}
