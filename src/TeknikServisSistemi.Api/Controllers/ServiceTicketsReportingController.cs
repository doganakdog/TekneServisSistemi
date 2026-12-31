using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeknikServisSistemi.Api.Contracts.History;
using TeknikServisSistemi.Api.Contracts.Tickets;
using TeknikServisSistemi.Api.Services;

namespace TeknikServisSistemi.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/tickets")]
public sealed class ServiceTicketsReportingController(ServiceTicketReportingService reportingService) : ControllerBase
{
    // GET /api/tickets/summary?period=Month&anchorDate=2026-12-29&technicianId=1
    [HttpGet("summary")]
    public async Task<ActionResult<TicketSummaryResponseDto>> GetSummary(
        [FromQuery] TicketSummaryQueryDto query,
        CancellationToken ct)
    {
        var summary = await reportingService.GetSummaryAsync(query, ct);
        return Ok(summary);
    }

    // PUT /api/tickets/{ticketId}/pricing
    [HttpPut("{ticketId:int}/pricing")]
    public async Task<ActionResult<TicketPricingResponseDto>> UpdatePricing(
        int ticketId,
        [FromBody] UpdateTicketPricingRequestDto request,
        CancellationToken ct)
    {
        try
        {
            var result = await reportingService.UpdatePricingAsync(ticketId, request, ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails { Title = "Bulunamadı", Detail = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails { Title = "Durum Uyuşmazlığı", Detail = ex.Message });
        }
    }

    // GET /api/tickets/history?boatName=...&customerName=...&status=Kapali&fromDate=2026-12-01&toDate=2026-12-31&page=1&pageSize=20
    [HttpGet("history")]
    public async Task<ActionResult<IReadOnlyList<ServiceHistoryItemDto>>> SearchHistory(
        [FromQuery] ServiceHistoryFilterDto filter,
        CancellationToken ct)
    {
        var items = await reportingService.SearchHistoryAsync(filter, ct);
        return Ok(items);
    }
}
