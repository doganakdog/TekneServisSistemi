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

    // Saha, yetkili, imza, iletişim, ücretlendirme ve faturalandırma alanları
    public string TicketNumber { get; set; } = string.Empty;
    public int? TechnicianId { get; set; }
    public string? AuthorizedPersonName { get; set; }
    public string? SignaturePath { get; set; }
    public string? RecipientEmail { get; set; }
    public string? RecipientPhone { get; set; }

    public decimal LaborAmount { get; set; }
    public decimal PartsAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "TRY";
    public bool IsInvoiced { get; set; }
    public string? InvoiceNumber { get; set; }
    public DateTimeOffset? InvoicedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Boat Boat { get; set; } = null!;
    public User? Technician { get; set; }
    public ICollection<ServiceItem> Items { get; set; } = new List<ServiceItem>();
    public ICollection<ServicePhoto> Photos { get; set; } = new List<ServicePhoto>();
    public ICollection<ServiceDispatch> Dispatches { get; set; } = new List<ServiceDispatch>();
}
