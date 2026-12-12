using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TeknikServisSistemi.Persistence.Configurations;

internal sealed class TekneConfiguration : IEntityTypeConfiguration<Tekne>
{
    public void Configure(EntityTypeBuilder<Tekne> builder)
    {
        builder.ToTable("Tekneler");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Ad).HasMaxLength(160).IsRequired();
        builder.Property(x => x.KayitNumarasi).HasMaxLength(64);
    }
}

internal sealed class ServisTalebiConfiguration : IEntityTypeConfiguration<ServisTalebi>
{
    public void Configure(EntityTypeBuilder<ServisTalebi> builder)
    {
        builder.ToTable("ServisTalepleri");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Baslik).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Durum).HasMaxLength(32).IsRequired();

        builder.HasOne(x => x.Tekne)
            .WithMany(x => x.ServisTalepleri)
            .HasForeignKey(x => x.TekneId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BakimKalemiConfiguration : IEntityTypeConfiguration<BakimKalemi>
{
    public void Configure(EntityTypeBuilder<BakimKalemi> builder)
    {
        builder.ToTable("BakimKalemleri");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Aciklama).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Tutar).HasPrecision(18, 2);

        builder.HasOne(x => x.ServisTalebi)
            .WithMany(x => x.BakimKalemleri)
            .HasForeignKey(x => x.ServisTalebiId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
