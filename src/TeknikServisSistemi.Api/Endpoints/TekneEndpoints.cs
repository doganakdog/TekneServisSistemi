using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Application.Services;
using TeknikServisSistemi.Persistence;

namespace TeknikServisSistemi.Api.Endpoints;

public static class TekneEndpoints
{
    public static IEndpointRouteBuilder MapTekneEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tekneler")
            .WithTags("Tekneler");

        group.MapGet("/", async (TeknikServisDbContext db, CancellationToken ct) =>
        {
            var items = await db.Tekneler
                .AsNoTracking()
                .OrderBy(x => x.Ad)
                .Select(x => new TekneDto(x.Id, x.Ad, x.ServisTalepleri.Count))
                .ToListAsync(ct);

            return Results.Ok(items);
        });

        group.MapGet("/{id:guid}", async (Guid id, TeknikServisDbContext db, CancellationToken ct) =>
        {
            var tekne = await db.Tekneler
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    x.Ad,
                    Talepler = x.ServisTalepleri
                        .Select(s => new TekneServisOzetiDto(s.Id, s.Baslik, s.Durum, s.OlusturulmaTarihi))
                        .ToList()
                })
                .FirstOrDefaultAsync(ct);

            if (tekne is null)
                return Results.NotFound();

            var siraliTalepler = tekne.Talepler
                .OrderByDescending(s => s.OlusturulmaTarihi)
                .ToList();

            return Results.Ok(new TekneDetayDto(tekne.Id, tekne.Ad, siraliTalepler));
        });

        group.MapPost("/", async (
            CreateTekneRequest request,
            TeknikServisDbContext db,
            TekneKurallari kurallar,
            CancellationToken ct) =>
        {
            var adSonuc = kurallar.AdNormalizeEtVeDogrula(request.Ad);
            if (!adSonuc.IsSuccess)
                return Results.ValidationProblem(adSonuc.Errors!);

            var entity = new Tekne
            {
                Id = Guid.NewGuid(),
                Ad = adSonuc.Value!
            };

            db.Tekneler.Add(entity);
            await db.SaveChangesAsync(ct);

            return Results.Created($"/api/tekneler/{entity.Id}", new TekneDto(entity.Id, entity.Ad, 0));
        });

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateTekneRequest request,
            TeknikServisDbContext db,
            TekneKurallari kurallar,
            CancellationToken ct) =>
        {
            var adSonuc = kurallar.AdNormalizeEtVeDogrula(request.Ad);
            if (!adSonuc.IsSuccess)
                return Results.ValidationProblem(adSonuc.Errors!);

            var entity = await db.Tekneler.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity is null)
                return Results.NotFound();

            entity.Ad = adSonuc.Value!;
            await db.SaveChangesAsync(ct);

            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (
            Guid id,
            TeknikServisDbContext db,
            TekneKurallari kurallar,
            CancellationToken ct) =>
        {
            var hasRequests = await db.ServisTalepleri.AnyAsync(x => x.TekneId == id, ct);
            var silmeSonuc = kurallar.SilinebilirMi(hasRequests);
            if (!silmeSonuc.IsSuccess)
                return Results.Conflict(new { errors = silmeSonuc.Errors });

            var deleted = await db.Tekneler
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync(ct);

            return deleted == 0 ? Results.NotFound() : Results.NoContent();
        });

        return app;
    }
}

public sealed record CreateTekneRequest(string Ad);
public sealed record UpdateTekneRequest(string Ad);
public sealed record TekneDto(Guid Id, string Ad, int ServisTalebiSayisi);

public sealed record TekneServisOzetiDto(
    Guid Id,
    string Baslik,
    string Durum,
    DateTimeOffset OlusturulmaTarihi);

public sealed record TekneDetayDto(
    Guid Id,
    string Ad,
    IReadOnlyList<TekneServisOzetiDto> ServisTalepleri);
