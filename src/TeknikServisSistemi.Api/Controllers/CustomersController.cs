using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Api.DTOs;
using TeknikServisSistemi.Domain.Entities;
using TeknikServisSistemi.Persistence.Persistence;

namespace TeknikServisSistemi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerResponseDto>>> GetAll(CancellationToken ct)
    {
        var items = await context.Customers
            .AsNoTracking()
            .Select(c => new CustomerResponseDto(
                c.Id,
                c.FullName,
                c.Phone,
                c.Email,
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
            .Where(c => c.Id == id)
            .Select(c => new CustomerResponseDto(
                c.Id,
                c.FullName,
                c.Phone,
                c.Email,
                c.Address
            ))
            .FirstOrDefaultAsync(ct);

        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponseDto>> Create(CustomerCreateDto dto, CancellationToken ct)
    {
        var entity = new Customer
        {
            FullName = dto.FullName,
            Phone = dto.Phone,
            Email = dto.Email,
            Address = dto.Address
        };

        context.Customers.Add(entity);
        await context.SaveChangesAsync(ct);

        var response = new CustomerResponseDto(
            entity.Id,
            entity.FullName,
            entity.Phone,
            entity.Email,
            entity.Address
        );

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CustomerUpdateDto dto, CancellationToken ct)
    {
        var entity = await context.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null)
            return NotFound();

        entity.FullName = dto.FullName;
        entity.Phone = dto.Phone;
        entity.Email = dto.Email;
        entity.Address = dto.Address;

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
        await context.SaveChangesAsync(ct);
        return NoContent();
    }
}
