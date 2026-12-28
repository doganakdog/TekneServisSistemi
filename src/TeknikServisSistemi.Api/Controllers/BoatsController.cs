using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Api.DTOs;
using TeknikServisSistemi.Domain.Entities;
using TeknikServisSistemi.Persistence;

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
        var query = _db.Boats.AsNoTracking();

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
            .FirstOrDefaultAsync(b => b.Id == id, ct);

        return boat is null ? NotFound() : Ok(MapToDto(boat));
    }

    [HttpPost]
    public async Task<ActionResult<BoatResponseDto>> Create(BoatCreateDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new ProblemDetails { Title = "Geçersiz Name", Detail = "Tekne adı zorunludur." });

        var customerExists = await _db.Customers.AnyAsync(c => c.Id == dto.CustomerId, ct);
        if (!customerExists)
            return BadRequest(new ProblemDetails { Title = "Geçersiz CustomerId", Detail = "Belirtilen müşteri bulunamadı." });

        var entity = new Boat
        {
            CustomerId = dto.CustomerId,
            Name = dto.Name.Trim(),
            HullNumber = string.IsNullOrWhiteSpace(dto.HullNumber) ? null : dto.HullNumber.Trim(),
            Model = string.IsNullOrWhiteSpace(dto.Model) ? null : dto.Model.Trim(),
            Year = dto.Year,
            LengthMeters = dto.LengthMeters,
            MarinaLocation = string.IsNullOrWhiteSpace(dto.MarinaLocation) ? null : dto.MarinaLocation.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Boats.Add(entity);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, MapToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BoatUpdateDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new ProblemDetails { Title = "Geçersiz Name", Detail = "Tekne adı zorunludur." });

        var existing = await _db.Boats.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (existing is null)
            return NotFound();

        var customerExists = await _db.Customers.AnyAsync(c => c.Id == dto.CustomerId, ct);
        if (!customerExists)
            return BadRequest(new ProblemDetails { Title = "Geçersiz CustomerId", Detail = "Belirtilen müşteri bulunamadı." });

        existing.CustomerId = dto.CustomerId;
        existing.Name = dto.Name.Trim();
        existing.HullNumber = string.IsNullOrWhiteSpace(dto.HullNumber) ? null : dto.HullNumber.Trim();
        existing.Model = string.IsNullOrWhiteSpace(dto.Model) ? null : dto.Model.Trim();
        existing.Year = dto.Year;
        existing.LengthMeters = dto.LengthMeters;
        existing.MarinaLocation = string.IsNullOrWhiteSpace(dto.MarinaLocation) ? null : dto.MarinaLocation.Trim();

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

        try
        {
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Tekne silinemiyor",
                Detail = "Bu tekneye bağlı servis kayıtları bulunduğu için silme işlemi engellendi."
            });
        }
    }

    private static BoatResponseDto MapToDto(Boat b) =>
        new(
            b.Id,
            b.CustomerId,
            b.Name,
            b.HullNumber,
            b.Model,
            b.Year,
            b.LengthMeters,
            b.MarinaLocation,
            b.CreatedAt
        );
}
