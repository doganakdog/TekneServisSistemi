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
            .Select(c => MapToDto(c))
            .ToListAsync(ct);

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerResponseDto>> GetById(int id, CancellationToken ct)
    {
        var item = await context.Customers
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => MapToDto(c))
            .FirstOrDefaultAsync(ct);

        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponseDto>> Create(CustomerCreateDto dto, CancellationToken ct)
    {
        var entity = new Customer
        {
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone?.Trim(),
            Email = dto.Email?.Trim(),
            TaxNumber = dto.TaxNumber?.Trim(),
            Address = dto.Address?.Trim()
        };

        context.Customers.Add(entity);
        await context.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, MapToDto(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CustomerUpdateDto dto, CancellationToken ct)
    {
        var entity = await context.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null)
            return NotFound();

        entity.FullName = dto.FullName.Trim();
        entity.Phone = dto.Phone?.Trim();
        entity.Email = dto.Email?.Trim();
        entity.TaxNumber = dto.TaxNumber?.Trim();
        entity.Address = dto.Address?.Trim();

        await context.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await context.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null)
            return NotFound();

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
                Detail = "Bu müşteriye bağlı tekneler bulunduğu için silme işlemi engellendi."
            });
        }
    }

    private static CustomerResponseDto MapToDto(Customer c) =>
        new(c.Id, c.FullName, c.Phone, c.Email, c.TaxNumber, c.Address);
}
