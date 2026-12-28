using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Domain.Entities;
using TeknikServisSistemi.Persistence;
using TeknikServisSistemi.Api.DTOs;

namespace TeknikServisSistemi.Api.Controllers;

[ApiController]
[Route("api/services/{serviceTicketId:int}")]
public class ServiceItemsAndStatusController : ControllerBase
{
    private readonly AppDbContext _context;

    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Yeni",
        "Beklemede",
        "DevamEdiyor",
        "ParcaBekleniyor",
        "Tamamlandi",
        "Faturalandi",
        "Iptal"
    };

    public ServiceItemsAndStatusController(AppDbContext context)
    {
        _context = context;
    }

    // 1. Servis Kalemi Ekleme
    [HttpPost("items")]
    public async Task<ActionResult<ServiceItemResponseDto>> AddItem(
        int serviceTicketId,
        [FromBody] AddServiceItemDto dto,
        CancellationToken ct)
    {
        if (dto.Quantity <= 0 || dto.UnitPrice < 0)
            return BadRequest("Miktar 0'dan büyük ve birim fiyat negatif olmamalıdır.");

        var ticketExists = await _context.ServiceTickets.AnyAsync(s => s.Id == serviceTicketId, ct);
        if (!ticketExists)
            return NotFound($"ID={serviceTicketId} olan servis kaydı bulunamadı.");

        decimal amount = dto.Quantity * dto.UnitPrice;

        var item = new ServiceItem
        {
            ServiceTicketId = serviceTicketId,
            Description = dto.Description.Trim(),
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice,
            Amount = amount
        };

        _context.ServiceItems.Add(item);
        await _context.SaveChangesAsync(ct);

        var response = new ServiceItemResponseDto(
            item.Id,
            item.ServiceTicketId,
            item.Description,
            dto.ItemType,
            item.Quantity,
            item.UnitPrice,
            item.Amount,
            string.IsNullOrWhiteSpace(dto.Currency) ? "TRY" : dto.Currency.Trim().ToUpperInvariant()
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
        var item = await _context.ServiceItems
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.ServiceTicketId == serviceTicketId && i.Id == itemId, ct);

        if (item is null)
            return NotFound("Servis kalemi bulunamadı.");

        return Ok(new ServiceItemResponseDto(
            item.Id,
            item.ServiceTicketId,
            item.Description,
            null,
            item.Quantity,
            item.UnitPrice,
            item.Amount,
            "TRY"
        ));
    }

    // 2. Servis Kalemi Güncelleme
    [HttpPut("items/{itemId:int}")]
    public async Task<ActionResult<ServiceItemResponseDto>> UpdateItem(
        int serviceTicketId,
        int itemId,
        [FromBody] UpdateServiceItemDto dto,
        CancellationToken ct)
    {
        if (dto.Quantity <= 0 || dto.UnitPrice < 0)
            return BadRequest("Miktar 0'dan büyük ve birim fiyat negatif olmamalıdır.");

        var item = await _context.ServiceItems
            .FirstOrDefaultAsync(i => i.ServiceTicketId == serviceTicketId && i.Id == itemId, ct);

        if (item is null)
            return NotFound("Güncellenecek servis kalemi bulunamadı.");

        item.Description = dto.Description.Trim();
        item.Quantity = dto.Quantity;
        item.UnitPrice = dto.UnitPrice;
        item.Amount = dto.Quantity * dto.UnitPrice;

        await _context.SaveChangesAsync(ct);

        return Ok(new ServiceItemResponseDto(
            item.Id,
            item.ServiceTicketId,
            item.Description,
            dto.ItemType,
            item.Quantity,
            item.UnitPrice,
            item.Amount,
            string.IsNullOrWhiteSpace(dto.Currency) ? "TRY" : dto.Currency.Trim().ToUpperInvariant()
        ));
    }

    // 3. Servis Kalemi Silme
    [HttpDelete("items/{itemId:int}")]
    public async Task<IActionResult> DeleteItem(
        int serviceTicketId,
        int itemId,
        CancellationToken ct)
    {
        var item = await _context.ServiceItems
            .FirstOrDefaultAsync(i => i.ServiceTicketId == serviceTicketId && i.Id == itemId, ct);

        if (item is null)
            return NotFound("Silinecek servis kalemi bulunamadı.");

        _context.ServiceItems.Remove(item);
        await _context.SaveChangesAsync(ct);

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
            return BadRequest($"Geçersiz durum: '{dto.Status}'. İzin verilen durumlar: {string.Join(", ", AllowedStatuses)}");
        }

        var ticket = await _context.ServiceTickets
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == serviceTicketId, ct);

        if (ticket is null)
            return NotFound($"ID={serviceTicketId} olan servis kaydı bulunamadı.");

        var normalizedStatus = AllowedStatuses.First(s => s.Equals(dto.Status.Trim(), StringComparison.OrdinalIgnoreCase));
        ticket.Status = normalizedStatus;

        if (normalizedStatus.Equals("Tamamlandi", StringComparison.OrdinalIgnoreCase))
        {
            ticket.CompletedAt ??= DateTimeOffset.UtcNow;
        }

        if (!string.IsNullOrWhiteSpace(dto.TechnicianNote))
        {
            ticket.Description = string.IsNullOrWhiteSpace(ticket.Description)
                ? dto.TechnicianNote.Trim()
                : $"{ticket.Description}{Environment.NewLine}[{DateTime.UtcNow:yyyy-MM-dd HH:mm}] {dto.TechnicianNote.Trim()}";
        }

        await _context.SaveChangesAsync(ct);

        decimal totalAmount = ticket.Items.Sum(i => i.Amount);

        return Ok(new ServiceSummaryDto(
            ticket.Id,
            ticket.Status,
            totalAmount,
            DateTime.UtcNow
        ));
    }
}
