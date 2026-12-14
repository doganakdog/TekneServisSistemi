namespace TeknikServisSistemi.Domain.Entities;

public class Boat
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? HullNumber { get; set; }
    public string? Model { get; set; }
    public int? Year { get; set; }
    public decimal? LengthMeters { get; set; }
    public string? MarinaLocation { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Customer Customer { get; set; } = null!;
}
