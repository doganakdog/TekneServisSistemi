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
public class BoatsController(AppDbContext _db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BoatResponseDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.Boats
            .AsNoTracking()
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
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new ProblemDetails { Title = "Geçersiz Name", Detail = "Tekne adı zorunludur." });

        var customerExists = await _db.Customers
            .AsNoTracking()
            .AnyAsync(c => c.Id == dto.CustomerId, ct);

        if (!customerExists)
            return BadRequest(new ProblemDetails { Title = "Geçersiz CustomerId", Detail = "Belirtilen müşteri bulunamadı." });

        var entity = new Boat
        {
            CustomerId = dto.CustomerId,
            Name = dto.Name.Trim(),
            HullNumber = NormalizeOptional(dto.HullNumber),
            Model = NormalizeOptional(dto.Model),
            Year = dto.Year,
            LengthMeters = dto.LengthMeters,
            MarinaLocation = NormalizeOptional(dto.MarinaLocation),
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

        var entity = await _db.Boats.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (entity is null)
            return NotFound();

        var customerExists = await _db.Customers
            .AsNoTracking()
            .AnyAsync(c => c.Id == dto.CustomerId, ct);

        if (!customerExists)
            return BadRequest(new ProblemDetails { Title = "Geçersiz CustomerId", Detail = "Belirtilen müşteri bulunamadı." });

        entity.CustomerId = dto.CustomerId;
        entity.Name = dto.Name.Trim();
        entity.HullNumber = NormalizeOptional(dto.HullNumber);
        entity.Model = NormalizeOptional(dto.Model);
        entity.Year = dto.Year;
        entity.LengthMeters = dto.LengthMeters;
        entity.MarinaLocation = NormalizeOptional(dto.MarinaLocation);

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Boats.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (entity is null)
            return NotFound();

        _db.Boats.Remove(entity);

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

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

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
