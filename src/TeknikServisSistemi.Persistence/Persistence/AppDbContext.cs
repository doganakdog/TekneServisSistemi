using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Domain.Entities;

namespace TeknikServisSistemi.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Boat> Boats => Set<Boat>();
    public DbSet<ServiceTicket> ServiceTickets => Set<ServiceTicket>();
    public DbSet<ServiceItem> ServiceItems => Set<ServiceItem>();
    public DbSet<ServicePhoto> ServicePhotos => Set<ServicePhoto>();
    public DbSet<ServiceDispatch> ServiceDispatches => Set<ServiceDispatch>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
            entity.Property(e => e.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Role).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.TaxNumber).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(500);
        });

        modelBuilder.Entity<Boat>(entity =>
        {
            entity.ToTable("Boats");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
            entity.Property(e => e.HullNumber).HasMaxLength(100);
            entity.Property(e => e.Model).HasMaxLength(150);
            entity.Property(e => e.MarinaLocation).HasMaxLength(200);
            entity.Property(e => e.LengthMeters).HasPrecision(6, 2);

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Boats)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ServiceTicket>(entity =>
        {
            entity.ToTable("ServiceTickets");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

            entity.Property(e => e.TicketNumber).HasMaxLength(32).IsRequired();
            entity.HasIndex(e => e.TicketNumber)
                .IsUnique()
                .HasDatabaseName("UX_ServiceTickets_TicketNumber");

            entity.Property(e => e.AuthorizedPersonName).HasMaxLength(120);
            entity.Property(e => e.SignaturePath).HasMaxLength(255);
            entity.Property(e => e.RecipientEmail).HasMaxLength(160);
            entity.Property(e => e.RecipientPhone).HasMaxLength(40);
            entity.Property(e => e.Currency).HasMaxLength(8).IsRequired();
            entity.Property(e => e.InvoiceNumber).HasMaxLength(64);

            entity.Property(e => e.LaborAmount).HasPrecision(18, 2);
            entity.Property(e => e.PartsAmount).HasPrecision(18, 2);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

            entity.HasIndex(e => new { e.BoatId, e.CreatedAt })
                .HasDatabaseName("IX_ServiceTickets_BoatId_CreatedAt");
            entity.HasIndex(e => new { e.Status, e.CreatedAt })
                .HasDatabaseName("IX_ServiceTickets_Status_CreatedAt");

            entity.HasOne(e => e.Boat)
                .WithMany()
                .HasForeignKey(e => e.BoatId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Technician)
                .WithMany()
                .HasForeignKey(e => e.TechnicianId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.Photos)
                .WithOne(p => p.ServiceTicket)
                .HasForeignKey(p => p.ServiceTicketId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Dispatches)
                .WithOne(d => d.ServiceTicket)
                .HasForeignKey(d => d.ServiceTicketId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ServiceItem>(entity =>
        {
            entity.ToTable("ServiceItems");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).HasMaxLength(300).IsRequired();
            entity.Property(e => e.Quantity).HasPrecision(10, 2);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.Amount).HasPrecision(18, 2);

            entity.HasOne(e => e.ServiceTicket)
                .WithMany(t => t.Items)
                .HasForeignKey(e => e.ServiceTicketId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ServicePhoto>(entity =>
        {
            entity.ToTable("ServicePhotos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Stage).HasMaxLength(24).IsRequired();
            entity.Property(e => e.FilePath).HasMaxLength(255).IsRequired();
            entity.Property(e => e.Caption).HasMaxLength(255);

            entity.HasOne(e => e.ServiceTicket)
                .WithMany(t => t.Photos)
                .HasForeignKey(e => e.ServiceTicketId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ServiceDispatch>(entity =>
        {
            entity.ToTable("ServiceDispatches");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Channel).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Recipient).HasMaxLength(160).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(24).IsRequired();

            entity.HasIndex(e => new { e.ServiceTicketId, e.SentAt })
                .HasDatabaseName("IX_ServiceDispatches_ServiceTicketId_SentAt");
        });
    }
}
