using System.Net;
using System.Runtime.CompilerServices;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using TeknikServisSistemi.Application.Services;

[assembly: InternalsVisibleTo("TeknikServisSistemi.Tests")]

namespace TeknikServisSistemi.Infrastructure.Messaging;

public sealed class SmtpEmailDispatchSender : IEmailDispatchSender
{
    private readonly DispatchOptions _options;

    public SmtpEmailDispatchSender(IOptions<DispatchOptions> options)
    {
        _options = options.Value;
    }

    internal MimeMessage BuildMessage(
        string toEmail,
        string subject,
        string body,
        string? bccEmails = null)
    {
        var smtp = _options.Smtp;

        if (string.IsNullOrWhiteSpace(smtp.Host) || string.IsNullOrWhiteSpace(smtp.FromEmail))
        {
            throw new InvalidOperationException("SMTP ayarlari (Host / FromEmail) yapilandirilmamis.");
        }

        if (!MailboxAddress.TryParse(smtp.FromEmail.Trim(), out var fromAddress))
        {
            throw new InvalidOperationException($"Gecersiz gonderen e-posta adresi: {smtp.FromEmail}");
        }

        if (string.IsNullOrWhiteSpace(toEmail) || !MailboxAddress.TryParse(toEmail.Trim(), out var toAddress))
        {
            throw new ArgumentException($"Gecersiz alici e-posta adresi: {toEmail}", nameof(toEmail));
        }

        var message = new MimeMessage();
        var fromName = string.IsNullOrWhiteSpace(smtp.FromName) ? "DC Marin Servis" : smtp.FromName.Trim();
        message.From.Add(new MailboxAddress(fromName, fromAddress.Address));
        message.To.Add(toAddress);

        var bccSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (smtp.DefaultBccEmails is { Length: > 0 })
        {
            foreach (var addr in smtp.DefaultBccEmails)
            {
                AddIfValid(bccSet, addr);
            }
        }

        AddIfValid(bccSet, smtp.AccountingBccEmail);
        AddDelimitedAddresses(bccSet, bccEmails);

        // Alici zaten To satirindaysa BCC listesinde tekrarlamayi onle
        bccSet.Remove(toAddress.Address);

        foreach (var bcc in bccSet)
        {
            message.Bcc.Add(MailboxAddress.Parse(bcc));
        }

        message.Subject = subject;
        message.Body = new BodyBuilder { TextBody = body }.ToMessageBody();
        return message;
    }

    public async Task SendServiceFormAsync(
        string toEmail,
        string subject,
        string body,
        string? bccEmails = null,
        CancellationToken cancellationToken = default)
    {
        var smtp = _options.Smtp;
        var message = BuildMessage(toEmail, subject, body, bccEmails);

        using var client = new SmtpClient();
        client.Timeout = 15000;

        var socketOptions = smtp.Port == 465
            ? SecureSocketOptions.SslOnConnect
            : smtp.EnableSsl
                ? SecureSocketOptions.StartTls
                : SecureSocketOptions.None;

        await client.ConnectAsync(smtp.Host, smtp.Port, socketOptions, cancellationToken);

        if (!string.IsNullOrWhiteSpace(smtp.Username))
        {
            if (string.IsNullOrWhiteSpace(smtp.Password))
            {
                throw new InvalidOperationException("SMTP sifresi (DispatchSettings:Smtp:Password) tanimlanmamis.");
            }

            var credential = new NetworkCredential(smtp.Username, smtp.Password);
            await client.AuthenticateAsync(credential, cancellationToken);
        }

        IMailTransport transport = client;
        await transport.SendAsync(FormatOptions.Default, message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }

    private static void AddDelimitedAddresses(HashSet<string> target, string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return;
        }

        foreach (var part in raw.Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            AddIfValid(target, part);
        }
    }

    private static void AddIfValid(HashSet<string> target, string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return;
        }

        if (MailboxAddress.TryParse(address.Trim(), out var parsed))
        {
            target.Add(parsed.Address);
        }
    }
}
