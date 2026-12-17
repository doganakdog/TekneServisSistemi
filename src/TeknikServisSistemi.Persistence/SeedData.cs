using Microsoft.EntityFrameworkCore;
using TeknikServisSistemi.Domain.Entities;

namespace TeknikServisSistemi.Persistence;

public static class SeedData
{
    public static async Task EnsureSeededAsync(
        AppDbContext context,
        Func<string, string> hashPassword,
        CancellationToken ct = default)
    {
        // 1. Yönetici ve Teknisyen Kullanıcıları
        if (!await context.Users.AnyAsync(ct))
        {
            context.Users.AddRange(
                new User
                {
                    FullName = "Doğan Akdoğ",
                    Email = "dogan.akdog@dcmarine.com.tr",
                    PasswordHash = hashPassword("Dcmarinservis242526"),
                    Role = "Admin",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    FullName = "Saha Teknisyeni 1",
                    Email = "teknisyen1@dcmarine.com.tr",
                    PasswordHash = hashPassword("Servis2026!"),
                    Role = "Technician",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            );
            await context.SaveChangesAsync(ct);
        }

        // 2. Müşteri, Tekne ve Örnek Servis Kaydı (ServiceTicket + ServiceItem)
        if (!await context.ServiceTickets.AnyAsync(ct))
        {
            var customer = await context.Customers.FirstOrDefaultAsync(ct);
            if (customer is null)
            {
                customer = new Customer
                {
                    // Kendi Customer entity'ndeki zorunlu alanlara göre doldur
                    Name = "Örnek Müşteri - Bodrum"
                };
                context.Customers.Add(customer);
                await context.SaveChangesAsync(ct);
            }

            var boat = await context.Boats.FirstOrDefaultAsync(ct);
            if (boat is null)
            {
                boat = new Boat
                {
                    // Kendi Boat entity'ndeki zorunlu alanlara göre doldur
                    Name = "M/Y Zerosalt Demo",
                    CustomerId = customer.Id
                };
                context.Boats.Add(boat);
                await context.SaveChangesAsync(ct);
            }

            var ticket = new ServiceTicket
            {
                BoatId = boat.Id,
                Title = "Su Yapıcı Bakım ve Filtre Değişimi",
                Description = "İlk test servis kaydı",
                Status = "DevamEdiyor",
                CreatedAt = DateTimeOffset.UtcNow
            };

            context.ServiceTickets.Add(ticket);
            await context.SaveChangesAsync(ct);

            var item = new ServiceItem
            {
                ServiceTicketId = ticket.Id,
                Description = "Membran ve ön filtre seti",
                Quantity = 1m,
                UnitPrice = 4500m,
                Amount = 4500m
            };

            context.ServiceItems.Add(item);
            await context.SaveChangesAsync(ct);
        }
    }
}
