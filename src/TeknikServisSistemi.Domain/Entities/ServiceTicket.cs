namespace TeknikServisSistemi.Domain.Entities;

public class ServiceTicket
{
    public int Id { get; set; }
    public int BoatId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = "Yeni";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAt { get; set; }

    public Boat Boat { get; set; } = null!;
    public ICollection<ServiceItem> Items { get; set; } = new List<ServiceItem>();
}
