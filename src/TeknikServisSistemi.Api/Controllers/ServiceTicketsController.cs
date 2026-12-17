using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Application.Services;
using TeknikServisSistemi.Domain.Entities;
using TeknikServisSistemi.Api.DTOs; // ServiceDtos.cs en üstündeki namespace ile aynı olmalı

using TeknikServisSistemi.Persistence;

namespace TeknikServisSistemi.Controllers; // Kendi Controllers namespace'inle uyumlu tut

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ServiceTicketsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ServiceMediaStorageService _mediaStorage;

    public ServiceTicketsController(AppDbContext db, ServiceMediaStorageService mediaStorage)
    {
        _db = db;
        _mediaStorage = mediaStorage;
    }

    // 1. Saha Servis Kaydı Oluşturma (Tekne/Müşteri, İş Özeti, Kalemler, Öncesi Fotoğraflar, İmza)
    [HttpPost("field")]
    public async Task<ActionResult<ServiceSummaryDto>> CreateFieldService(
        [FromBody] CreateFieldServiceDto dto,
        CancellationToken cancellationToken)
    {
        var boat = await ResolveBoatAsync(dto.BoatId, dto.CustomerId, dto.BoatName, dto.CustomerName, dto.RecipientEmail, dto.RecipientPhone, cancellationToken);
        if (boat is null)
            return BadRequest("Geçerli bir tekne veya müşteri bilgisi bulunamadı.");

        var technicianId = GetCurrentUserId();
        var normalizedStatus = string.IsNullOrWhiteSpace(dto.Status) ? "DevamEdiyor" : dto.Status.Trim();
        var primaryCurrency = dto.Items.FirstOrDefault()?.Currency;
        var currency = string.IsNullOrWhiteSpace(primaryCurrency) ? "TRY" : primaryCurrency.Trim().ToUpperInvariant();

        var ticketNumber = await GenerateTicketNumberAsync(cancellationToken);

        var ticket = new ServiceTicket
        {
            TicketNumber = ticketNumber,
            BoatId = boat.Id,
            TechnicianId = technicianId,
            Title = string.IsNullOrWhiteSpace(dto.WorkSummary)
                ? $"{boat.Name} - Saha Servisi"
                : Truncate(dto.WorkSummary.Trim(), 200),
            Description = dto.WorkSummary.Trim(),
            Status = normalizedStatus,
            AuthorizedPersonName = dto.AuthorizedPersonName.Trim(),
            RecipientEmail = string.IsNullOrWhiteSpace(dto.RecipientEmail) ? boat.Customer?.Email : dto.RecipientEmail.Trim(),
            RecipientPhone = string.IsNullOrWhiteSpace(dto.RecipientPhone) ? boat.Customer?.Phone : dto.RecipientPhone.Trim(),
            Currency = currency,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
            CompletedAt = string.Equals(normalizedStatus, "Tamamlandi", StringComparison.OrdinalIgnoreCase)
                ? DateTimeOffset.UtcNow
                : null
        };

        foreach (var itemDto in dto.Items)
        {
            var qty = itemDto.Quantity <= 0 ? 1m : itemDto.Quantity;
            var lineAmount = Math.Round(qty * itemDto.UnitPrice, 2);

            ticket.Items.Add(new ServiceItem
            {
                Description = itemDto.Description.Trim(),
                Quantity = qty,
                UnitPrice = itemDto.UnitPrice,
                Amount = lineAmount
            });
        }

        ticket.PartsAmount = ticket.Items.Sum(x => x.Amount);
        ticket.TotalAmount = ticket.PartsAmount + ticket.LaborAmount;

        _db.ServiceTickets.Add(ticket);
        await _db.SaveChangesAsync(cancellationToken);

        // İş öncesi fotoğrafları diske ve ServicePhotos tablosuna kaydet
        if (dto.BeforePhotos.Count > 0)
        {
            foreach (var photoDto in dto.BeforePhotos)
            {
                if (string.IsNullOrWhiteSpace(photoDto.Base64Content))
                    continue;

                var savedPath = await _mediaStorage.SaveBeforePhotoAsync(
                    ticket.Id,
                    photoDto.FileName,
                    photoDto.Base64Content,
                    cancellationToken);

                ticket.Photos.Add(new ServicePhoto
                {
                    ServiceTicketId = ticket.Id,
                    Stage = "BeforeWork",
                    FilePath = savedPath,
                    Caption = photoDto.Caption,
                    UploadedAt = DateTimeOffset.UtcNow
                });
            }
        }

        // Tekne yetkilisinin imzasını diske kaydet
        if (!string.IsNullOrWhiteSpace(dto.SignatureBase64))
        {
            ticket.SignaturePath = await _mediaStorage.SaveSignatureAsync(
                ticket.Id,
                dto.SignatureBase64,
                cancellationToken);
        }

        ticket.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new ServiceSummaryDto(
            ticket.Id,
            ticket.Status,
            ticket.TotalAmount,
            ticket.UpdatedAt.UtcDateTime));
    }

    // 2. Servis Geçmişi Listeleme ve Filtreleme
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceHistoryRowDto>>> GetHistory(
        [FromQuery] ServiceHistoryFilterDto filter,
        CancellationToken cancellationToken)
    {
        var query = _db.ServiceTickets
            .AsNoTracking()
            .Include(t => t.Boat)
                .ThenInclude(b => b.Customer)
            .Include(t => t.Technician)
            .Include(t => t.Items)
            .Include(t => t.Photos)
            .Include(t => t.Dispatches)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLower();
            query = query.Where(t =>
                t.TicketNumber.ToLower().Contains(term) ||
                t.Title.ToLower().Contains(term) ||
                (t.Description != null && t.Description.ToLower().Contains(term)) ||
                t.Boat.Name.ToLower().Contains(term) ||
                t.Boat.Customer.FullName.ToLower().Contains(term) ||
                (t.InvoiceNumber != null && t.InvoiceNumber.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var status = filter.Status.Trim();
            query = query.Where(t => t.Status == status);
        }

        if (filter.TechnicianId.HasValue)
            query = query.Where(t => t.TechnicianId == filter.TechnicianId.Value);

        if (filter.BoatId.HasValue)
            query = query.Where(t => t.BoatId == filter.BoatId.Value);

        if (filter.CustomerId.HasValue)
            query = query.Where(t => t.Boat.CustomerId == filter.CustomerId.Value);

        if (filter.StartDate.HasValue)
        {
            var startUtc = new DateTimeOffset(filter.StartDate.Value.Date, TimeSpan.Zero);
            query = query.Where(t => t.CreatedAt >= startUtc);
        }

        if (filter.EndDate.HasValue)
        {
            var endExclusive = new DateTimeOffset(filter.EndDate.Value.Date.AddDays(1), TimeSpan.Zero);
            query = query.Where(t => t.CreatedAt < endExclusive);
        }

        var rows = await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new ServiceHistoryRowDto(
                t.Id,
                t.TicketNumber,
                t.CreatedAt.UtcDateTime,
                t.Boat.Name,
                t.Boat.Customer.FullName,
                t.Technician != null ? t.Technician.FullName : "-",
                t.Status,
                t.Items.Count,
                t.Photos.Count(p => p.Stage == "BeforeWork"),
                !string.IsNullOrEmpty(t.SignaturePath),
                t.TotalAmount,
                t.Currency,
                t.IsInvoiced,
                t.Dispatches.Any(d => d.Channel == "Email" && d.Status == "Sent"),
                t.Dispatches.Any(d => d.Channel == "WhatsApp" && d.Status == "Sent")))
            .ToListAsync(cancellationToken);

        return Ok(rows);
    }

    // 3. Tek Servis Kaydının Detayı (Ofis Ücretlendirme/İnceleme Ekranı İçin)
    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> GetById(int id, CancellationToken cancellationToken)
    {
        var ticket = await _db.ServiceTickets
            .AsNoTracking()
            .Include(t => t.Boat)
                .ThenInclude(b => b.Customer)
            .Include(t => t.Technician)
            .Include(t => t.Items)
            .Include(t => t.Photos)
            .Include(t => t.Dispatches)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
            return NotFound("Servis kaydı bulunamadı.");

        return Ok(new
        {
            ticket.Id,
            ticket.TicketNumber,
            ticket.Status,
            ticket.Title,
            ticket.Description,
            ticket.AuthorizedPersonName,
            ticket.SignaturePath,
            ticket.RecipientEmail,
            ticket.RecipientPhone,
            ticket.LaborAmount,
            ticket.PartsAmount,
            ticket.TotalAmount,
            ticket.Currency,
            ticket.IsInvoiced,
            ticket.InvoiceNumber,
            ticket.CreatedAt,
            ticket.CompletedAt,
            ticket.InvoicedAt,
            Boat = new
            {
                ticket.Boat.Id,
                ticket.Boat.Name,
                ticket.Boat.HullNumber,
                ticket.Boat.MarinaLocation,
                Customer = new
                {
                    ticket.Boat.Customer.Id,
                    ticket.Boat.Customer.FullName,
                    ticket.Boat.Customer.Phone,
                    ticket.Boat.Customer.Email,
                    ticket.Boat.Customer.TaxNumber
                }
            },
            TechnicianName = ticket.Technician?.FullName,
            Items = ticket.Items.Select(i => new ServiceItemResponseDto(
                i.Id,
                i.ServiceTicketId,
                i.Description,
                null,
                i.Quantity,
                i.UnitPrice,
                i.Amount,
                ticket.Currency)),
            Photos = ticket.Photos.Select(p => new
            {
                p.Id,
                p.Stage,
                p.FilePath,
                p.Caption,
                p.UploadedAt
            }),
            Dispatches = ticket.Dispatches.OrderByDescending(d => d.SentAt).Select(d => new
            {
                d.Id,
                d.Channel,
                d.Recipient,
                d.Status,
                d.SentAt
            })
        });
    }

    // 4. Merkez Ofis Ücretlendirme ve Faturalandırma
    [HttpPut("{id:int}/price-invoice")]
    public async Task<ActionResult<ServiceSummaryDto>> PriceAndInvoice(
        int id,
        [FromBody] PriceAndInvoiceDto dto,
        CancellationToken cancellationToken)
    {
        var ticket = await _db.ServiceTickets
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
            return NotFound("Servis kaydı bulunamadı.");

        // Kalemleri güncelle (gönderildiyse mevcut kalemleri yenile)
        if (dto.Items.Count > 0)
        {
            _db.ServiceItems.RemoveRange(ticket.Items);
            ticket.Items.Clear();

            foreach (var itemDto in dto.Items)
            {
                var qty = itemDto.Quantity <= 0 ? 1m : itemDto.Quantity;
                var lineAmount = Math.Round(qty * itemDto.UnitPrice, 2);

                ticket.Items.Add(new ServiceItem
                {
                    ServiceTicketId = ticket.Id,
                    Description = itemDto.Description.Trim(),
                    Quantity = qty,
                    UnitPrice = itemDto.UnitPrice,
                    Amount = lineAmount
                });
            }
        }

        ticket.PartsAmount = ticket.Items.Sum(i => i.Amount);
        ticket.LaborAmount = Math.Round(dto.LaborAmount, 2);
        ticket.TotalAmount = ticket.PartsAmount + ticket.LaborAmount;
        ticket.Currency = string.IsNullOrWhiteSpace(dto.Currency)
            ? ticket.Currency
            : dto.Currency.Trim().ToUpperInvariant();

        ticket.IsInvoiced = dto.IsInvoiced;
        ticket.InvoiceNumber = string.IsNullOrWhiteSpace(dto.InvoiceNumber) ? null : dto.InvoiceNumber.Trim();

        if (dto.IsInvoiced)
        {
            ticket.InvoicedAt ??= DateTimeOffset.UtcNow;
            ticket.Status = "Faturalandirildi";
        }
        else if (ticket.TotalAmount > 0 && ticket.Status != "Tamamlandi")
        {
            ticket.Status = "Ucretlendirildi";
        }

        ticket.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new ServiceSummaryDto(
            ticket.Id,
            ticket.Status,
            ticket.TotalAmount,
            ticket.UpdatedAt.UtcDateTime));
    }

    // 5. E-posta / WhatsApp Gönderim Kaydı ve Tetikleme Noktası
    [HttpPost("{id:int}/dispatch")]
    public async Task<ActionResult<object>> DispatchServiceForm(
        int id,
        [FromBody] DispatchServiceDto dto,
        CancellationToken cancellationToken)
    {
        var ticket = await _db.ServiceTickets
            .Include(t => t.Boat)
                .ThenInclude(b => b.Customer)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
            return NotFound("Servis kaydı bulunamadı.");

        var channel = dto.Channel.Trim();
        var isEmail = string.Equals(channel, "Email", StringComparison.OrdinalIgnoreCase);
        var isWhatsApp = string.Equals(channel, "WhatsApp", StringComparison.OrdinalIgnoreCase);

        if (!isEmail && !isWhatsApp)
            return BadRequest("Kanal yalnızca 'Email' veya 'WhatsApp' olabilir.");

        var recipient = !string.IsNullOrWhiteSpace(dto.Recipient)
            ? dto.Recipient.Trim()
            : (isEmail ? ticket.RecipientEmail ?? ticket.Boat.Customer.Email : ticket.RecipientPhone ?? ticket.Boat.Customer.Phone);

        if (string.IsNullOrWhiteSpace(recipient))
            return BadRequest("Gönderim için geçerli bir alıcı adresi veya telefon numarası gerekli.");

        // İleride gerçek SMTP / WhatsApp Business API servisi buraya enjekte edilip çağrılabilir.
        var dispatch = new ServiceDispatch
        {
            ServiceTicketId = ticket.Id,
            Channel = isEmail ? "Email" : "WhatsApp",
            Recipient = recipient,
            Status = "Sent",
            SentAt = DateTimeOffset.UtcNow
        };

        if (isEmail && string.IsNullOrWhiteSpace(ticket.RecipientEmail))
            ticket.RecipientEmail = recipient;
        if (isWhatsApp && string.IsNullOrWhiteSpace(ticket.RecipientPhone))
            ticket.RecipientPhone = recipient;

        ticket.UpdatedAt = DateTimeOffset.UtcNow;

        _db.ServiceDispatches.Add(dispatch);
        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            dispatch.Id,
            dispatch.ServiceTicketId,
            dispatch.Channel,
            dispatch.Recipient,
            dispatch.Status,
            dispatch.SentAt
        });
    }

    private async Task<Boat?> ResolveBoatAsync(
        int? boatId,
        int? customerId,
        string boatName,
        string customerName,
        string? email,
        string? phone,
        CancellationToken cancellationToken)
    {
        if (boatId.HasValue)
        {
            return await _db.Boats
                .Include(b => b.Customer)
                .FirstOrDefaultAsync(b => b.Id == boatId.Value, cancellationToken);
        }

        Customer? customer = null;
        if (customerId.HasValue)
        {
            customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == customerId.Value, cancellationToken);
        }
        else if (!string.IsNullOrWhiteSpace(customerName))
        {
            var cleanCustomer = customerName.Trim();
            customer = await _db.Customers
                .FirstOrDefaultAsync(c => c.FullName == cleanCustomer, cancellationToken);

            if (customer is null)
            {
                customer = new Customer
                {
                    FullName = cleanCustomer,
                    Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
                    Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
                    CreatedAt = DateTime.UtcNow
                };
                _db.Customers.Add(customer);
                await _db.SaveChangesAsync(cancellationToken);
            }
        }

        if (customer is null || string.IsNullOrWhiteSpace(boatName))
            return null;

        var cleanBoat = boatName.Trim();
        var existingBoat = await _db.Boats
            .Include(b => b.Customer)
            .FirstOrDefaultAsync(b => b.CustomerId == customer.Id && b.Name == cleanBoat, cancellationToken);

        if (existingBoat is not null)
            return existingBoat;

        var newBoat = new Boat
        {
            CustomerId = customer.Id,
            Name = cleanBoat,
            CreatedAt = DateTime.UtcNow
        };
        _db.Boats.Add(newBoat);
        await _db.SaveChangesAsync(cancellationToken);
        newBoat.Customer = customer;
        return newBoat;
    }

    private async Task<string> GenerateTicketNumberAsync(CancellationToken cancellationToken)
    {
        var year = DateTime.UtcNow.Year;
        var prefix = $"SRV-{year}-";
        var countThisYear = await _db.ServiceTickets
            .CountAsync(t => t.TicketNumber.StartsWith(prefix), cancellationToken);

        return $"{prefix}{(countThisYear + 1):D4}";
    }

    private int? GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return int.TryParse(raw, out var id) ? id : null;
    }

    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value[..maxLength];
}
