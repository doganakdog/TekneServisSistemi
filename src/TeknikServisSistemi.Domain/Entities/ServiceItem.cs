namespace TeknikServisSistemi.Domain.Entities;

public class ServiceItem
{
    public int Id { get; set; }
    public int ServiceTicketId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1m;
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }

    public ServiceTicket ServiceTicket { get; set; } = null!;
}
