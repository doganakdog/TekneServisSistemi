using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Api.DTOs;
using TeknikServisSistemi.Domain.Entities;
using TeknikServisSistemi.Persistence;

namespace TeknikServisSistemi.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/services/{serviceTicketId:int}")]
public class ServiceItemsAndStatusController(AppDbContext context) : ControllerBase
{
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Yeni",
        "Beklemede",
        "DevamEdiyor",
        "ParcaBekleniyor",
        "Tamamlandi",
        "Ucretlendirildi",
        "Faturalandirildi",
        "Iptal"
    };

    // 1. Servis Kalemi Ekleme
    [HttpPost("items")]
    public async Task<ActionResult<ServiceItemResponseDto>> AddItem(
        int serviceTicketId,
        [FromBody] AddServiceItemDto dto,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Description) || dto.Quantity <= 0 || dto.UnitPrice < 0)
            return BadRequest(new ProblemDetails { Title = "Geçersiz kalem", Detail = "Açıklama zorunlu, miktar 0'dan büyük ve birim fiyat negatif olmamalıdır." });

        var ticket = await context.ServiceTickets
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == serviceTicketId, ct);

        if (ticket is null)
            return NotFound(new ProblemDetails { Title = "Bulunamadı", Detail = $"ID={serviceTicketId} olan servis kaydı bulunamadı." });

        var qty = Math.Round(dto.Quantity, 2);
        var amount = Math.Round(qty * dto.UnitPrice, 2);
        var currency = NormalizeCurrency(dto.Currency, ticket.Currency);

        var item = new ServiceItem
        {
            ServiceTicketId = serviceTicketId,
            Description = dto.Description.Trim(),
            Quantity = qty,
            UnitPrice = dto.UnitPrice,
            Amount = amount
        };

        ticket.Items.Add(item);
        RecalculateTicketTotals(ticket, currency);

        await context.SaveChangesAsync(ct);

        var response = new ServiceItemResponseDto(
            item.Id,
            item.ServiceTicketId,
            item.Description,
            dto.ItemType,
            item.Quantity,
            item.UnitPrice,
            item.Amount,
            currency
        );

        return CreatedAtAction(nameof(GetItemById), new { serviceTicketId, itemId = item.Id }, response);
    }

    // Tek Kalem Okuma
    [HttpGet("items/{itemId:int}")]
    public async Task<ActionResult<ServiceItemResponseDto>> GetItemById(
        int serviceTicketId,
        int itemId,
        CancellationToken ct)
    {
        var item = await context.ServiceItems
            .AsNoTracking()
            .Where(i => i.ServiceTicketId == serviceTicketId && i.Id == itemId)
            .Select(i => new ServiceItemResponseDto(
                i.Id,
                i.ServiceTicketId,
                i.Description,
                null,
                i.Quantity,
                i.UnitPrice,
                i.Amount,
                i.ServiceTicket.Currency
            ))
            .FirstOrDefaultAsync(ct);

        return item is null
            ? NotFound(new ProblemDetails { Title = "Bulunamadı", Detail = "Servis kalemi bulunamadı." })
            : Ok(item);
    }

    // 2. Servis Kalemi Güncelleme
    [HttpPut("items/{itemId:int}")]
    public async Task<ActionResult<ServiceItemResponseDto>> UpdateItem(
        int serviceTicketId,
        int itemId,
        [FromBody] UpdateServiceItemDto dto,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Description) || dto.Quantity <= 0 || dto.UnitPrice < 0)
            return BadRequest(new ProblemDetails { Title = "Geçersiz kalem", Detail = "Açıklama zorunlu, miktar 0'dan büyük ve birim fiyat negatif olmamalıdır." });

        var ticket = await context.ServiceTickets
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == serviceTicketId, ct);

        var item = ticket?.Items.FirstOrDefault(i => i.Id == itemId);
        if (ticket is null || item is null)
            return NotFound(new ProblemDetails { Title = "Bulunamadı", Detail = "Güncellenecek servis kalemi bulunamadı." });

        var qty = Math.Round(dto.Quantity, 2);
        var currency = NormalizeCurrency(dto.Currency, ticket.Currency);

        item.Description = dto.Description.Trim();
        item.Quantity = qty;
        item.UnitPrice = dto.UnitPrice;
        item.Amount = Math.Round(qty * dto.UnitPrice, 2);

        RecalculateTicketTotals(ticket, currency);
        await context.SaveChangesAsync(ct);

        return Ok(new ServiceItemResponseDto(
            item.Id,
            item.ServiceTicketId,
            item.Description,
            dto.ItemType,
            item.Quantity,
            item.UnitPrice,
            item.Amount,
            currency
        ));
    }

    // 3. Servis Kalemi Silme
    [HttpDelete("items/{itemId:int}")]
    public async Task<IActionResult> DeleteItem(
        int serviceTicketId,
        int itemId,
        CancellationToken ct)
    {
        var ticket = await context.ServiceTickets
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == serviceTicketId, ct);

        var item = ticket?.Items.FirstOrDefault(i => i.Id == itemId);
        if (ticket is null || item is null)
            return NotFound(new ProblemDetails { Title = "Bulunamadı", Detail = "Silinecek servis kalemi bulunamadı." });

        context.ServiceItems.Remove(item);
        ticket.Items.Remove(item);
        RecalculateTicketTotals(ticket, ticket.Currency);

        await context.SaveChangesAsync(ct);
        return NoContent();
    }

    // 4. Servis Durumu Güncelleme
    [HttpPatch("status")]
    public async Task<ActionResult<ServiceSummaryDto>> UpdateStatus(
        int serviceTicketId,
        [FromBody] UpdateServiceStatusDto dto,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Status) || !AllowedStatuses.Contains(dto.Status.Trim()))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Geçersiz durum",
                Detail = $"Geçersiz durum: '{dto.Status}'. İzin verilen durumlar: {string.Join(", ", AllowedStatuses)}"
            });
        }

        var ticket = await context.ServiceTickets
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == serviceTicketId, ct);

        if (ticket is null)
            return NotFound(new ProblemDetails { Title = "Bulunamadı", Detail = $"ID={serviceTicketId} olan servis kaydı bulunamadı." });

        var normalizedStatus = AllowedStatuses.First(s => s.Equals(dto.Status.Trim(), StringComparison.OrdinalIgnoreCase));
        ticket.Status = normalizedStatus;

        if (normalizedStatus.Equals("Tamamlandi", StringComparison.OrdinalIgnoreCase))
            ticket.CompletedAt ??= DateTimeOffset.UtcNow;

        if (normalizedStatus.Equals("Faturalandirildi", StringComparison.OrdinalIgnoreCase))
        {
            ticket.IsInvoiced = true;
            ticket.InvoicedAt ??= DateTimeOffset.UtcNow;
        }

        if (!string.IsNullOrWhiteSpace(dto.TechnicianNote))
        {
            var note = $"[{DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm}] {dto.TechnicianNote.Trim()}";
            ticket.Description = string.IsNullOrWhiteSpace(ticket.Description)
                ? note
                : $"{ticket.Description}{Environment.NewLine}{note}";
        }

        RecalculateTicketTotals(ticket, ticket.Currency);
        await context.SaveChangesAsync(ct);

        return Ok(new ServiceSummaryDto(
            ticket.Id,
            ticket.Status,
            ticket.TotalAmount,
            ticket.UpdatedAt.UtcDateTime
        ));
    }

    private static string NormalizeCurrency(string? requested, string fallback) =>
        string.IsNullOrWhiteSpace(requested)
            ? (string.IsNullOrWhiteSpace(fallback) ? "TRY" : fallback.Trim().ToUpperInvariant())
            : requested.Trim().ToUpperInvariant();

    private static void RecalculateTicketTotals(ServiceTicket ticket, string currency)
    {
        ticket.PartsAmount = Math.Round(ticket.Items.Sum(i => i.Amount), 2);
        ticket.TotalAmount = Math.Round(ticket.PartsAmount + ticket.LaborAmount, 2);
        ticket.Currency = currency;
        ticket.UpdatedAt = DateTimeOffset.UtcNow;
    }
}
