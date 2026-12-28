using Microsoft.Extensions.Options;
using TeknikServisSistemi.Application.Services;
using TeknikServisSistemi.Infrastructure.Messaging;
using Xunit;

namespace TeknikServisSistemi.Tests.Messaging;

public sealed class SmtpEmailDispatchSenderTests
{
    private const string AccountingEmail = "dogan.akdog@dcmarine.com.tr";

    private static SmtpEmailDispatchSender CreateSender()
    {
        var options = Options.Create(new DispatchOptions
        {
            Smtp = new SmtpDispatchOptions
            {
                Host = "mail.dcmarine.com.tr",
                Port = 587,
                EnableSsl = true,
                FromEmail = AccountingEmail,
                FromName = "DC Marin Servis",
                AccountingBccEmail = AccountingEmail,
                DefaultBccEmails =
                [
                    AccountingEmail,
                    "info@dcmarine.com.tr",
                    "muhasebe@dcmarine.com.tr"
                ]
            }
        });

        return new SmtpEmailDispatchSender(options);
    }

    [Fact]
    public void BuildMessage_CustomerRecipient_IncludesAccountingEmailInBccOnce()
    {
        var sender = CreateSender();

        var message = sender.BuildMessage(
            toEmail: "musteri@example.com",
            subject: "SRV-2026-0001 Servis Formu",
            body: "Servis detayi",
            bccEmails: "muhasebe@dcmarine.com.tr; ekstra@dcmarine.com.tr");

        var toAddresses = message.To.Mailboxes.Select(m => m.Address).ToList();
        var bccAddresses = message.Bcc.Mailboxes.Select(m => m.Address).ToList();

        Assert.Single(toAddresses);
        Assert.Equal("musteri@example.com", toAddresses[0]);

        Assert.Equal(1, bccAddresses.Count(a => string.Equals(a, AccountingEmail, StringComparison.OrdinalIgnoreCase)));
        Assert.Equal(1, bccAddresses.Count(a => string.Equals(a, "muhasebe@dcmarine.com.tr", StringComparison.OrdinalIgnoreCase)));
        Assert.Contains("info@dcmarine.com.tr", bccAddresses, StringComparer.OrdinalIgnoreCase);
        Assert.Contains("ekstra@dcmarine.com.tr", bccAddresses, StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public void BuildMessage_RecipientMatchesAccountingEmailCaseInsensitive_RemovesFromBcc()
    {
        var sender = CreateSender();

        var message = sender.BuildMessage(
            toEmail: $"  {AccountingEmail.ToUpperInvariant()}  ",
            subject: "SRV-2026-0002 Servis Formu",
            body: "Muhasebe dogrudan alici");

        var toAddresses = message.To.Mailboxes.Select(m => m.Address).ToList();
        var bccAddresses = message.Bcc.Mailboxes.Select(m => m.Address).ToList();

        Assert.Single(toAddresses);
        Assert.Equal(AccountingEmail, toAddresses[0], ignoreCase: true);

        Assert.DoesNotContain(AccountingEmail, bccAddresses, StringComparer.OrdinalIgnoreCase);
        Assert.Contains("info@dcmarine.com.tr", bccAddresses, StringComparer.OrdinalIgnoreCase);
        Assert.Contains("muhasebe@dcmarine.com.tr", bccAddresses, StringComparer.OrdinalIgnoreCase);
    }
}
