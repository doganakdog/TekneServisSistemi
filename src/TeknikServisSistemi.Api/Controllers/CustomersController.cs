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
public class CustomersController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerResponseDto>>> GetAll(CancellationToken ct)
    {
        var items = await context.Customers
            .AsNoTracking()
            .OrderBy(c => c.FullName)
            .Select(c => new CustomerResponseDto(
                c.Id,
                c.FullName,
                c.Phone,
                c.Email,
                c.TaxNumber,
                c.Address
            ))
            .ToListAsync(ct);

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerResponseDto>> GetById(int id, CancellationToken ct)
    {
        var item = await context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        return item is null ? NotFound() : Ok(MapToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponseDto>> Create(CustomerCreateDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
            return BadRequest(new ProblemDetails { Title = "Geçersiz FullName", Detail = "Müşteri adı zorunludur." });

        var entity = new Customer
        {
            FullName = dto.FullName.Trim(),
            Phone = NormalizeOptional(dto.Phone),
            Email = NormalizeEmail(dto.Email),
            TaxNumber = NormalizeOptional(dto.TaxNumber),
            Address = NormalizeOptional(dto.Address)
        };

        context.Customers.Add(entity);
        await context.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, MapToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CustomerUpdateDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
            return BadRequest(new ProblemDetails { Title = "Geçersiz FullName", Detail = "Müşteri adı zorunludur." });

        var entity = await context.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null)
            return NotFound();

        entity.FullName = dto.FullName.Trim();
        entity.Phone = NormalizeOptional(dto.Phone);
        entity.Email = NormalizeEmail(dto.Email);
        entity.TaxNumber = NormalizeOptional(dto.TaxNumber);
        entity.Address = NormalizeOptional(dto.Address);

        await context.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await context.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null)
            return NotFound();

        var hasBoats = await context.Boats.AnyAsync(b => b.CustomerId == id, ct);
        if (hasBoats)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Müşteri silinemiyor",
                Detail = "Bu müşteriye bağlı tekneler bulunduğu için silme işlemi engellendi."
            });
        }

        context.Customers.Remove(entity);

        try
        {
            await context.SaveChangesAsync(ct);
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Müşteri silinemiyor",
                Detail = "Bu müşteriye bağlı kayıtlar bulunduğu için silme işlemi engellendi."
            });
        }
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? NormalizeEmail(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToLowerInvariant();

    private static CustomerResponseDto MapToDto(Customer c) =>
        new(c.Id, c.FullName, c.Phone, c.Email, c.TaxNumber, c.Address);
}
