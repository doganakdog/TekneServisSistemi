using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Application.Services;
using TeknikServisSistemi.Domain.Entities;
using TeknikServisSistemi.Persistence;

namespace TeknikServisSistemi.Infrastructure.Messaging;

public sealed class DispatchServiceForm(
    AppDbContext dbContext,
    IEmailDispatchSender emailSender,
    IWhatsAppDispatchSender whatsAppSender)
{
    public async Task<ServiceResult<DispatchServiceFormResult>> ExecuteAsync(
        DispatchServiceFormRequest request,
        CancellationToken cancellationToken = default)
    {
        var ticket = await dbContext.ServiceTickets
            .Include(t => t.Boat)
                .ThenInclude(b => b.Customer)
            .FirstOrDefaultAsync(t => t.Id == request.ServiceTicketId, cancellationToken);

        if (ticket is null)
            return ServiceResult<DispatchServiceFormResult>.NotFound("Servis kaydı bulunamadı.");

        var targetEmail = !string.IsNullOrWhiteSpace(request.OverrideEmail)
            ? request.OverrideEmail.Trim()
            : ticket.RecipientEmail ?? ticket.Boat?.Customer?.Email;

        var targetPhone = !string.IsNullOrWhiteSpace(request.OverridePhone)
            ? request.OverridePhone.Trim()
            : ticket.RecipientPhone ?? ticket.Boat?.Customer?.Phone;

        var now = DateTimeOffset.UtcNow;
        bool emailSent = false;
        string? emailError = null;
        string? waStatus = null;
        string? waShareUrl = null;
        string? waError = null;

        if (request.SendEmail)
        {
            if (string.IsNullOrWhiteSpace(targetEmail))
            {
                emailError = "Alıcı e-posta adresi bulunamadı.";
            }
            else
            {
                var subject = $"DC Marin Servis Formu - {ticket.TicketNumber} ({ticket.Boat?.Name ?? "Tekne"})";
                var htmlBody = $"""
                    <h3>DC Marin Servis Yatçılık Elektronik ve Tic. Ltd. Şti.</h3>
                    <p><strong>Servis Form No:</strong> {ticket.TicketNumber}</p>
                    <p><strong>Tekne:</strong> {ticket.Boat?.Name ?? "-"}</p>
                    <p><strong>şlem Başlığı:</strong> {ticket.Title}</p>
                    <p><strong>Yetkili Kişi:</strong> {ticket.AuthorizedPersonName ?? "-"}</p>
                    <p><strong>Toplam Tutar:</strong> {ticket.TotalAmount:N2} {ticket.Currency}</p>
                    """;

                try
                {
                    await emailSender.SendServiceFormAsync(
                        targetEmail,
                        subject,
                        htmlBody,
                        request.OverrideBccEmail,
                        cancellationToken);

                    emailSent = true;
                    ticket.RecipientEmail = targetEmail;
                    dbContext.ServiceDispatches.Add(new ServiceDispatch
                    {
                        ServiceTicketId = ticket.Id,
                        Channel = "Email",
                        Recipient = targetEmail,
                        Status = "Sent",
                        SentAt = now
                    });
                }
                catch (Exception ex)
                {
                    emailError = ex.Message;
                    dbContext.ServiceDispatches.Add(new ServiceDispatch
                    {
                        ServiceTicketId = ticket.Id,
                        Channel = "Email",
                        Recipient = targetEmail,
                        Status = "Failed",
                        SentAt = now
                    });
                }
            }
        }

        if (request.SendWhatsApp)
        {
            if (string.IsNullOrWhiteSpace(targetPhone))
            {
                waError = "Alıcı telefon numarası bulunamadı.";
            }
            else
            {
                var summary =
                    $"*DC Marin Servis Formu*\n" +
                    $"Form No: {ticket.TicketNumber}\n" +
                    $"Tekne: {ticket.Boat?.Name ?? "-"}\n" +
                    $"şlem: {ticket.Title}\n" +
                    $"Toplam: {ticket.TotalAmount:N2} {ticket.Currency}";

                try
                {
                    var waResult = await whatsAppSender.SendServiceSummaryAsync(
                        targetPhone,
                        summary,
                        cancellationToken);

                    waStatus = waResult.Status;
                    waShareUrl = waResult.ShareUrl;
                    ticket.RecipientPhone = targetPhone;

                    dbContext.ServiceDispatches.Add(new ServiceDispatch
                    {
                        ServiceTicketId = ticket.Id,
                        Channel = "WhatsApp",
                        Recipient = targetPhone,
                        Status = waResult.Status,
                        SentAt = now
                    });
                }
                catch (Exception ex)
                {
                    waError = ex.Message;
                    dbContext.ServiceDispatches.Add(new ServiceDispatch
                    {
                        ServiceTicketId = ticket.Id,
                        Channel = "WhatsApp",
                        Recipient = targetPhone,
                        Status = "Failed",
                        SentAt = now
                    });
                }
            }
        }

        ticket.UpdatedAt = now;
        await dbContext.SaveChangesAsync(cancellationToken);

        return ServiceResult<DispatchServiceFormResult>.Success(new DispatchServiceFormResult(
            ticket.Id,
            ticket.TicketNumber,
            emailSent,
            emailError,
            waStatus,
            waShareUrl,
            waError));
    }
}
