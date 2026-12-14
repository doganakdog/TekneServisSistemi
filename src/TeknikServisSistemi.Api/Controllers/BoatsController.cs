using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    public async Task<ActionResult<IEnumerable<Boat>>> GetAll([FromQuery] int? customerId, CancellationToken ct)
    {
        var query = _db.Boats.AsNoTracking().AsQueryable();

        if (customerId.HasValue)
            query = query.Where(b => b.CustomerId == customerId.Value);

        var items = await query.OrderBy(b => b.Name).ToListAsync(ct);
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Boat>> GetById(int id, CancellationToken ct)
    {
        var boat = await _db.Boats
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, ct);

        return boat is null ? NotFound() : Ok(boat);
    }

    [HttpPost]
    public async Task<ActionResult<Boat>> Create(Boat input, CancellationToken ct)
    {
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == input.CustomerId, ct);
        if (!customerExists)
            return BadRequest(new ProblemDetails { Title = "Geçersiz CustomerId", Detail = "Belirtilen müşteri bulunamadı." });

        input.Id = 0;
        input.CreatedAt = DateTime.UtcNow;

        _db.Boats.Add(input);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = input.Id }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Boat input, CancellationToken ct)
    {
        var existing = await _db.Boats.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (existing is null)
            return NotFound();

        var customerExists = await _db.Customers.AnyAsync(c => c.Id == input.CustomerId, ct);
        if (!customerExists)
            return BadRequest(new ProblemDetails { Title = "Geçersiz CustomerId", Detail = "Belirtilen müşteri bulunamadı." });

        existing.CustomerId = input.CustomerId;
        existing.Name = input.Name;
        existing.HullNumber = input.HullNumber;
        existing.Model = input.Model;
        existing.Year = input.Year;
        existing.LengthMeters = input.LengthMeters;
        existing.MarinaLocation = input.MarinaLocation;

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
