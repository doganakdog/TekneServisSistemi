namespace TeknikServisSistemi.Domain.Entities;

public class ServicePhoto
{
    public int Id { get; set; }
    public int ServiceTicketId { get; set; }
    public string Stage { get; set; } = "BeforeWork";
    public string FilePath { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public DateTimeOffset UploadedAt { get; set; } = DateTimeOffset.UtcNow;

    public ServiceTicket ServiceTicket { get; set; } = null!;
}

public class ServiceDispatch
{
    public int Id { get; set; }
    public int ServiceTicketId { get; set; }
    public string Channel { get; set; } = "Email";
    public string Recipient { get; set; } = string.Empty;
    public string Status { get; set; } = "Sent";
    public DateTimeOffset SentAt { get; set; } = DateTimeOffset.UtcNow;

    public ServiceTicket ServiceTicket { get; set; } = null!;
}
