using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Application.Services;
using TeknikServisSistemi.Persistence;

namespace TeknikServisSistemi.Api.Endpoints;

public static class ServisTalebiEndpoints
{
    public static IEndpointRouteBuilder MapServisTalebiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/servis-talepleri")
            .WithTags("Servis Talepleri");

        group.MapGet("/", async (
            TeknikServisDbContext db,
            BakimHesaplayici hesaplayici,
            CancellationToken ct) =>
        {
            var rawItems = await db.ServisTalepleri
                .AsNoTracking()
                .OrderByDescending(x => x.OlusturulmaTarihi)
                .Select(x => new
                {
                    x.Id,
                    x.TekneId,
                    TekneAdi = x.Tekne.Ad,
                    x.Baslik,
                    x.Durum,
                    x.OlusturulmaTarihi,
                    Tutarlar = x.BakimKalemleri.Select(k => k.Tutar).ToList()
                })
                .ToListAsync(ct);

            var items = rawItems.Select(x => new ServisTalebiDto(
                x.Id,
                x.TekneId,
                x.TekneAdi,
                x.Baslik,
                x.Durum,
                x.OlusturulmaTarihi,
                hesaplayici.HesaplaToplamTutar(x.Tutarlar))).ToList();

            return Results.Ok(items);
        });

        group.MapGet("/{id:guid}", async (Guid id, TeknikServisDbContext db, CancellationToken ct) =>
        {
            var item = await db.ServisTalepleri
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new ServisTalebiDetayDto(
                    x.Id,
                    x.TekneId,
                    x.Tekne.Ad,
                    x.Baslik,
                    x.Durum,
                    x.OlusturulmaTarihi,
                    x.BakimKalemleri.Select(k => new BakimKalemiDto(k.Id, k.Aciklama, k.Tutar)).ToList()))
                .FirstOrDefaultAsync(ct);

            return item is null ? Results.NotFound() : Results.Ok(item);
        });

        group.MapPost("/", async (CreateServisTalebiRequest request, TeknikServisDbContext db, CancellationToken ct) =>
        {
            var validation = ValidationHelper.ValidateServisTalebi(request.TekneId, request.Baslik);
            if (validation is not null)
                return validation;

            var tekneExists = await db.Tekneler.AnyAsync(x => x.Id == request.TekneId, ct);
            if (!tekneExists)
                return Results.BadRequest(new { error = "Geçersiz TekneId." });

            var entity = new ServisTalebi
            {
                Id = Guid.NewGuid(),
                TekneId = request.TekneId,
                Baslik = request.Baslik.Trim(),
                Durum = "Yeni",
                OlusturulmaTarihi = DateTimeOffset.UtcNow
            };

            db.ServisTalepleri.Add(entity);
            await db.SaveChangesAsync(ct);

            return Results.Created($"/api/servis-talepleri/{entity.Id}", new { entity.Id });
        });

        group.MapPost("/{id:guid}/kalemler", async (
            Guid id,
            CreateBakimKalemiRequest request,
            TeknikServisDbContext db,
            CancellationToken ct) =>
        {
            var validation = ValidationHelper.ValidateBakimKalemi(request.Aciklama, request.Tutar);
            if (validation is not null)
                return validation;

            var talepExists = await db.ServisTalepleri.AnyAsync(x => x.Id == id, ct);
            if (!talepExists)
                return Results.NotFound();

            var kalem = new BakimKalemi
            {
                Id = Guid.NewGuid(),
                ServisTalebiId = id,
                Aciklama = request.Aciklama.Trim(),
                Tutar = request.Tutar
            };

            db.BakimKalemleri.Add(kalem);
            await db.SaveChangesAsync(ct);

            var dto = new BakimKalemiDto(kalem.Id, kalem.Aciklama, kalem.Tutar);
            return Results.Created($"/api/servis-talepleri/{id}", dto);
        });

        group.MapDelete("/{id:guid}/kalemler/{kalemId:guid}", async (
            Guid id,
            Guid kalemId,
            TeknikServisDbContext db,
            CancellationToken ct) =>
        {
            var deleted = await db.BakimKalemleri
                .Where(k => k.Id == kalemId && k.ServisTalebiId == id)
                .ExecuteDeleteAsync(ct);

            return deleted == 0 ? Results.NotFound() : Results.NoContent();
        });

        group.MapPatch("/{id:guid}/durum", async (
            Guid id,
            UpdateServisDurumuRequest request,
            TeknikServisDbContext db,
            BakimHesaplayici hesaplayici,
            CancellationToken ct) =>
        {
            var entity = await db.ServisTalepleri.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity is null)
                return Results.NotFound();

            var gecis = hesaplayici.DurumGecisiKontrolEt(entity.Durum, request.Durum);
            if (!gecis.IsSuccess)
            {
                return gecis.ErrorKind == ServiceErrorKind.Conflict
                    ? Results.Conflict(new { errors = gecis.Errors })
                    : Results.ValidationProblem(gecis.Errors!);
            }

            entity.Durum = request.Durum.Trim();
            await db.SaveChangesAsync(ct);

            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (Guid id, TeknikServisDbContext db, CancellationToken ct) =>
        {
            var deleted = await db.ServisTalepleri
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync(ct);

            return deleted == 0 ? Results.NotFound() : Results.NoContent();
        });

        return app;
    }
}

public sealed record CreateServisTalebiRequest(Guid TekneId, string Baslik);
public sealed record CreateBakimKalemiRequest(string Aciklama, decimal Tutar);
public sealed record UpdateServisDurumuRequest(string Durum);
public sealed record BakimKalemiDto(Guid Id, string Aciklama, decimal Tutar);

public sealed record ServisTalebiDto(
    Guid Id,
    Guid TekneId,
    string TekneAdi,
    string Baslik,
    string Durum,
    DateTimeOffset OlusturulmaTarihi,
    decimal ToplamTutar);

public sealed record ServisTalebiDetayDto(
    Guid Id,
    Guid TekneId,
    string TekneAdi,
    string Baslik,
    string Durum,
    DateTimeOffset OlusturulmaTarihi,
    IReadOnlyList<BakimKalemiDto> BakimKalemleri);
