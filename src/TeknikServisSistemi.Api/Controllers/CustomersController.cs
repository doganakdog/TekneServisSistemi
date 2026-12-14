using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Domain.Entities;
using TeknikServisSistemi.Persistence.Persistence;

namespace TeknikServisSistemi.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;

    public CustomersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Customer>>> GetAll(CancellationToken ct)
    {
        var items = await _db.Customers
            .AsNoTracking()
            .OrderBy(c => c.FullName)
            .ToListAsync(ct);

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Customer>> GetById(int id, CancellationToken ct)
    {
        var customer = await _db.Customers
            .AsNoTracking()
            .Include(c => c.Boats)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> Create(Customer input, CancellationToken ct)
    {
        input.Id = 0;
        input.CreatedAt = DateTime.UtcNow;

        _db.Customers.Add(input);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = input.Id }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Customer input, CancellationToken ct)
    {
        var existing = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (existing is null)
            return NotFound();

        existing.FullName = input.FullName;
        existing.Phone = input.Phone;
        existing.Email = input.Email;
        existing.TaxNumber = input.TaxNumber;
        existing.Address = input.Address;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var existing = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (existing is null)
            return NotFound();

        _db.Customers.Remove(existing);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
