using Microsoft.EntityFrameworkCore;

namespace TeknikServisSistemi.Persistence;

public sealed class TeknikServisDbContext(DbContextOptions<TeknikServisDbContext> options)
    : DbContext(options)
{
    public DbSet<Tekne> Tekneler => Set<Tekne>();
    public DbSet<ServisTalebi> ServisTalepleri => Set<ServisTalebi>();
    public DbSet<BakimKalemi> BakimKalemleri => Set<BakimKalemi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TeknikServisDbContext).Assembly);
    }
}

public sealed class Tekne
{
    public Guid Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string? KayitNumarasi { get; set; }
    public double? BoyMetre { get; set; }
    public List<ServisTalebi> ServisTalepleri { get; set; } = [];
}

public sealed class ServisTalebi
{
    public Guid Id { get; set; }
    public Guid TekneId { get; set; }
    public Tekne Tekne { get; set; } = null!;
    public string Baslik { get; set; } = string.Empty;
    public string Durum { get; set; } = "Yeni";
    public DateTimeOffset OlusturulmaTarihi { get; set; } = DateTimeOffset.UtcNow;
    public List<BakimKalemi> BakimKalemleri { get; set; } = [];
}

public sealed class BakimKalemi
{
    public Guid Id { get; set; }
    public Guid ServisTalebiId { get; set; }
    public ServisTalebi ServisTalebi { get; set; } = null!;
    public string Aciklama { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
}
