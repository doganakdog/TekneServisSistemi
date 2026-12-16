using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Api.DTOs;
using TeknikServisSistemi.Domain.Entities;
using TeknikServisSistemi.Persistence.Persistence;

namespace TeknikServisSistemi.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BoatsController : ControllerBase
{
    private readonly AppDbContext _db;

    public BoatsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BoatResponseDto>>> GetAll([FromQuery] int? customerId, CancellationToken ct)
    {
        var query = _db.Boats.AsNoTracking().AsQueryable();

        if (customerId.HasValue)
            query = query.Where(b => b.CustomerId == customerId.Value);

        var items = await query
            .OrderBy(b => b.Name)
            .Select(b => new BoatResponseDto(
                b.Id,
                b.CustomerId,
                b.Name,
                b.HullNumber,
                b.Model,
                b.Year,
                b.LengthMeters,
                b.MarinaLocation,
                b.CreatedAt
            ))
            .ToListAsync(ct);

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BoatResponseDto>> GetById(int id, CancellationToken ct)
    {
        var boat = await _db.Boats
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BoatResponseDto(
                b.Id,
                b.CustomerId,
                b.Name,
                b.HullNumber,
                b.Model,
                b.Year,
                b.LengthMeters,
                b.MarinaLocation,
                b.CreatedAt
            ))
            .FirstOrDefaultAsync(ct);

        return boat is null ? NotFound() : Ok(boat);
    }

    [HttpPost]
    public async Task<ActionResult<BoatResponseDto>> Create(BoatCreateDto dto, CancellationToken ct)
    {
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == dto.CustomerId, ct);
        if (!customerExists)
            return BadRequest(new ProblemDetails { Title = "Geçersiz CustomerId", Detail = "Belirtilen müşteri bulunamadı." });

        var entity = new Boat
        {
            CustomerId = dto.CustomerId,
            Name = dto.Name,
            HullNumber = dto.HullNumber,
            Model = dto.Model,
            Year = dto.Year,
            LengthMeters = dto.LengthMeters,
            MarinaLocation = dto.MarinaLocation,
            CreatedAt = DateTime.UtcNow
        };

        _db.Boats.Add(entity);
        await _db.SaveChangesAsync(ct);

        var response = new BoatResponseDto(
            entity.Id,
            entity.CustomerId,
            entity.Name,
            entity.HullNumber,
            entity.Model,
            entity.Year,
            entity.LengthMeters,
            entity.MarinaLocation,
            entity.CreatedAt
        );

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BoatUpdateDto dto, CancellationToken ct)
    {
        var existing = await _db.Boats.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (existing is null)
            return NotFound();

        existing.Name = dto.Name;
        existing.HullNumber = dto.HullNumber;
        existing.Model = dto.Model;
        existing.Year = dto.Year;
        existing.LengthMeters = dto.LengthMeters;
        existing.MarinaLocation = dto.MarinaLocation;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var existing = await _db.Boats.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (existing is null)
            return NotFound();

        _db.Boats.Remove(existing);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
