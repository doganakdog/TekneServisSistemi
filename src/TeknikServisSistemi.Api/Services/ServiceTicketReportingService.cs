namespace TeknikServisSistemi.Api.Services;

using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Api.Contracts.History;
using TeknikServisSistemi.Api.Contracts.Tickets;
using TeknikServisSistemi.Domain.Entities;
using TeknikServisSistemi.Persistence;

public sealed class ServiceTicketReportingService
{
    private readonly AppDbContext _db;

    public ServiceTicketReportingService(AppDbContext db) => _db = db;

    public async Task<TicketSummaryResponseDto> GetSummaryAsync(
        TicketSummaryQueryDto query,
        CancellationToken ct = default)
    {
        var anchor = query.AnchorDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var (startUtc, endUtc) = GetPeriodBoundsUtc(query.Period, anchor);

        var baseQuery = _db.ServiceTickets
            .AsNoTracking()
            .Where(t => t.CreatedAt >= startUtc && t.CreatedAt < endUtc);

        if (query.TechnicianId.HasValue)
            baseQuery = baseQuery.Where(t => t.TechnicianId == query.TechnicianId.Value);

        var tickets = await baseQuery
            .Select(t => new
            {
                t.Status,
                t.IsInvoiced,
                t.LaborAmount,
                t.PartsAmount,
                t.TotalAmount
            })
            .ToListAsync(ct);

        TicketStatusBucketDto BuildBucket(ServiceTicketStatus status)
        {
            var items = tickets.Where(x => MapStatus(x.Status, x.IsInvoiced) == status).ToList();
            var subtotal = items.Sum(x => x.LaborAmount + x.PartsAmount);
            var total = items.Sum(x => x.TotalAmount > 0m ? x.TotalAmount : x.LaborAmount + x.PartsAmount);
            var tax = Math.Max(0m, total - subtotal);

            return new TicketStatusBucketDto(
                status,
                items.Count,
                subtotal,
                tax,
                total);
        }

        var open = BuildBucket(ServiceTicketStatus.Acik);
        var closed = BuildBucket(ServiceTicketStatus.Kapali);
        var invoiced = BuildBucket(ServiceTicketStatus.Faturalandi);

        return new TicketSummaryResponseDto(
            query.Period,
            startUtc,
            endUtc,
            open,
            closed,
            invoiced,
            open.Count + closed.Count + invoiced.Count,
            open.TotalAmount + closed.TotalAmount + invoiced.TotalAmount);
    }

    public async Task<TicketPricingResponseDto> UpdatePricingAsync(
        int ticketId,
        UpdateTicketPricingRequestDto request,
        CancellationToken ct = default)
    {
        var ticket = await _db.ServiceTickets
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.Id == ticketId, ct)
            ?? throw new KeyNotFoundException($"Service ticket {ticketId} not found.");

        var currentStatus = MapStatus(ticket.Status, ticket.IsInvoiced);

        if (currentStatus == ServiceTicketStatus.Faturalandi && ticket.InvoicedAt.HasValue)
            throw new InvalidOperationException("Invoiced tickets cannot be repriced directly.");

        if (request.MarkInvoiceReady && currentStatus != ServiceTicketStatus.Kapali)
            throw new InvalidOperationException("Ticket must be closed before marking ready for invoice.");

        var pricingByLineId = request.Materials.ToDictionary(m => m.MaterialLineId);
        decimal partsSubtotal = 0m;
        decimal partsTax = 0m;

        foreach (ServiceItem item in ticket.Items)
        {
            if (pricingByLineId.TryGetValue(item.Id, out var pricing))
            {
                item.UnitPrice = pricing.UnitPrice;
                item.Amount = Math.Round(item.Quantity * item.UnitPrice, 2, MidpointRounding.AwayFromZero);

                partsSubtotal += item.Amount;
                partsTax += Math.Round(item.Amount * (pricing.TaxRatePercent / 100m), 2, MidpointRounding.AwayFromZero);
            }
            else
            {
                var fallbackAmount = item.Amount > 0m
                    ? item.Amount
                    : Math.Round(item.Quantity * item.UnitPrice, 2, MidpointRounding.AwayFromZero);
                partsSubtotal += fallbackAmount;
            }
        }

        var laborSubtotal = Math.Round(request.LaborHours * request.LaborHourlyRate, 2, MidpointRounding.AwayFromZero);
        var discountedNet = Math.Max(0m, partsSubtotal + laborSubtotal - request.DiscountAmount);
        var laborTax = Math.Round(laborSubtotal * (request.LaborTaxRatePercent / 100m), 2, MidpointRounding.AwayFromZero);
        var taxTotal = partsTax + laborTax;

        ticket.LaborAmount = laborSubtotal;
        ticket.PartsAmount = Math.Round(partsSubtotal, 2, MidpointRounding.AwayFromZero);
        ticket.TotalAmount = discountedNet + taxTotal;
        ticket.UpdatedAt = DateTimeOffset.UtcNow;

        if (!string.IsNullOrWhiteSpace(request.AccountingNotes))
        {
            ticket.Description = string.IsNullOrWhiteSpace(ticket.Description)
                ? request.AccountingNotes
                : $"{ticket.Description}{Environment.NewLine}[Muhasebe]: {request.AccountingNotes}";
        }

        if (request.MarkInvoiceReady)
        {
            ticket.Status = nameof(ServiceTicketStatus.Faturalandi);
            ticket.IsInvoiced = true;
            ticket.InvoicedAt ??= DateTimeOffset.UtcNow;
        }

        await _db.SaveChangesAsync(ct);

        var finalStatus = MapStatus(ticket.Status, ticket.IsInvoiced);

        return new TicketPricingResponseDto(
            ticket.Id,
            finalStatus,
            ticket.PartsAmount,
            ticket.LaborAmount,
            request.DiscountAmount,
            taxTotal,
            ticket.TotalAmount,
            ticket.IsInvoiced,
            ticket.InvoicedAt);
    }

    public async Task<IReadOnlyList<ServiceHistoryItemDto>> SearchHistoryAsync(
        ServiceHistoryFilterDto filter,
        CancellationToken ct = default)
    {
        var q = _db.ServiceTickets
            .AsNoTracking()
            .Include(t => t.Boat)
            .Include(t => t.Technician)
            .Include(t => t.Items)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.BoatName))
        {
            var boatTerm = filter.BoatName.Trim();
            q = q.Where(t => EF.Functions.Like(t.Boat.Name, $"%{boatTerm}%"));
        }

        if (!string.IsNullOrWhiteSpace(filter.CustomerName))
        {
            var customerTerm = filter.CustomerName.Trim();
            q = q.Where(t =>
                (t.AuthorizedPersonName != null && EF.Functions.Like(t.AuthorizedPersonName, $"%{customerTerm}%")) ||
                (t.RecipientEmail != null && EF.Functions.Like(t.RecipientEmail, $"%{customerTerm}%")));
        }

        if (filter.FromDate.HasValue)
        {
            var fromUtc = filter.FromDate.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            q = q.Where(t => t.CreatedAt >= fromUtc);
        }

        if (filter.ToDate.HasValue)
        {
            var toUtcExclusive = filter.ToDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            q = q.Where(t => t.CreatedAt < toUtcExclusive);
        }

        var rows = await q
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(ct);

        if (filter.Status.HasValue)
            rows = rows.Where(t => MapStatus(t.Status, t.IsInvoiced) == filter.Status.Value).ToList();

        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);

        return rows
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new ServiceHistoryItemDto(
                t.Id,
                t.TicketNumber,
                t.CreatedAt,
                t.CompletedAt,
                t.InvoicedAt,
                t.Boat.Name,
                t.AuthorizedPersonName ?? t.RecipientEmail ?? "-",
                t.Technician?.Email ?? t.RecipientEmail ?? string.Empty,
                MapStatus(t.Status, t.IsInvoiced),
                t.Items.Count,
                t.TotalAmount,
                t.Items
                    .Select(i => $"{i.Description} ({i.Quantity:0.##} x {i.UnitPrice:0.##})")
                    .ToList()))
            .ToList();
    }

    private static ServiceTicketStatus MapStatus(string? status, bool isInvoiced)
    {
        if (isInvoiced)
            return ServiceTicketStatus.Faturalandi;

        return status?.Trim().ToLowerInvariant() switch
        {
            "faturalandi" => ServiceTicketStatus.Faturalandi,
            "kapali" or "ucretlendirildi" => ServiceTicketStatus.Kapali,
            _ => ServiceTicketStatus.Acik
        };
    }

    private static (DateTimeOffset StartUtc, DateTimeOffset EndUtc) GetPeriodBoundsUtc(
        SummaryPeriod period, DateOnly anchor)
    {
        var start = period == SummaryPeriod.Day
            ? anchor.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
            : new DateTime(anchor.Year, anchor.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var end = period == SummaryPeriod.Day
            ? start.AddDays(1)
            : start.AddMonths(1);

        return (new DateTimeOffset(start), new DateTimeOffset(end));
    }
}
