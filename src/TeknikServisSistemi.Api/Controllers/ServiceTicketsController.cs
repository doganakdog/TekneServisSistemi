using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Application.DTOs;
using TeknikServisSistemi.Domain.Entities;
using TeknikServisSistemi.Persistence;

namespace TeknikServisSistemi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceTicketsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceTicketDto>>> GetAll(
        [FromQuery] int? boatId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var query = dbContext.ServiceTickets
            .AsNoTracking()
            .Include(t => t.Boat)
            .Include(t => t.Items)
            .AsQueryable();

        if (boatId.HasValue)
        {
            query = query.Where(t => t.BoatId == boatId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status == status.Trim());
        }

        var tickets = await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new ServiceTicketDto(
                t.Id,
                t.BoatId,
                t.Boat.Name,
                t.Title,
                t.Description,
                t.Status,
                t.CreatedAt,
                t.CompletedAt,
                t.Items.Sum(i => i.Amount),
                t.Items
                    .OrderBy(i => i.Id)
                    .Select(i => new ServiceItemDto(
                        i.Id,
                        i.ServiceTicketId,
                        i.Description,
                        i.Quantity,
                        i.UnitPrice,
                        i.Amount))
                    .ToList()))
            .ToListAsync(cancellationToken);

        return Ok(tickets);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceTicketDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var ticket = await dbContext.ServiceTickets
            .AsNoTracking()
            .Include(t => t.Boat)
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(MapToDto(ticket));
    }

    [HttpPost]
    public async Task<ActionResult<ServiceTicketDto>> Create(
        [FromBody] CreateServiceTicketRequest request,
        CancellationToken cancellationToken)
    {
        var boatExists = await dbContext.Boats
            .AnyAsync(b => b.Id == request.BoatId, cancellationToken);

        if (!boatExists)
        {
            return BadRequest($"BoatId {request.BoatId} bulunamadı.");
        }

        var ticket = new ServiceTicket
        {
            BoatId = request.BoatId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = string.IsNullOrWhiteSpace(request.Status) ? "Yeni" : request.Status.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        if (request.Items is { Count: > 0 })
        {
            foreach (var itemReq in request.Items)
            {
                var qty = itemReq.Quantity <= 0 ? 1m : itemReq.Quantity;
                ticket.Items.Add(new ServiceItem
                {
                    Description = itemReq.Description.Trim(),
                    Quantity = qty,
                    UnitPrice = itemReq.UnitPrice,
                    Amount = Math.Round(qty * itemReq.UnitPrice, 2)
                });
            }
        }

        dbContext.ServiceTickets.Add(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);

        await dbContext.Entry(ticket).Reference(t => t.Boat).LoadAsync(cancellationToken);
        var dto = MapToDto(ticket);

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateServiceTicketRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await dbContext.ServiceTickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
        {
            return NotFound();
        }

        ticket.Title = request.Title.Trim();
        ticket.Description = request.Description?.Trim();
        ticket.Status = request.Status.Trim();
        ticket.CompletedAt = request.CompletedAt;

        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:int}/items")]
    public async Task<ActionResult<ServiceItemDto>> AddItem(
        int id,
        [FromBody] CreateServiceItemRequest request,
        CancellationToken cancellationToken)
    {
        var ticketExists = await dbContext.ServiceTickets
            .AnyAsync(t => t.Id == id, cancellationToken);

        if (!ticketExists)
        {
            return NotFound();
        }

        var qty = request.Quantity <= 0 ? 1m : request.Quantity;
        var item = new ServiceItem
        {
            ServiceTicketId = id,
            Description = request.Description.Trim(),
            Quantity = qty,
            UnitPrice = request.UnitPrice,
            Amount = Math.Round(qty * request.UnitPrice, 2)
        };

        dbContext.ServiceItems.Add(item);
        await dbContext.SaveChangesAsync(cancellationToken);

        var dto = new ServiceItemDto(
            item.Id,
            item.ServiceTicketId,
            item.Description,
            item.Quantity,
            item.UnitPrice,
            item.Amount);

        return CreatedAtAction(nameof(GetById), new { id }, dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var ticket = await dbContext.ServiceTickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
        {
            return NotFound();
        }

        dbContext.ServiceTickets.Remove(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static ServiceTicketDto MapToDto(ServiceTicket ticket)
    {
        var items = ticket.Items
            .OrderBy(i => i.Id)
            .Select(i => new ServiceItemDto(
                i.Id,
                i.ServiceTicketId,
                i.Description,
                i.Quantity,
                i.UnitPrice,
                i.Amount))
            .ToList();

        return new ServiceTicketDto(
            ticket.Id,
            ticket.BoatId,
            ticket.Boat?.Name ?? string.Empty,
            ticket.Title,
            ticket.Description,
            ticket.Status,
            ticket.CreatedAt,
            ticket.CompletedAt,
            items.Sum(i => i.Amount),
            items);
    }
}
