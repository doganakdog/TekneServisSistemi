# TeknikServisSistemi (TekneServisSistemi)

DC Marin Servis saha servis, tekne/müşteri kaydı ve faturalandırma altyapısı (.NET 10, EF Core 10, MySQL).

## Proje Yapısı
- `src/TeknikServisSistemi.Api`
- `src/TeknikServisSistemi.Application`
- `src/TeknikServisSistemi.Domain`
- `src/TeknikServisSistemi.Infrastructure`
- `src/TeknikServisSistemi.Persistence`
- `tests/TeknikServisSistemi.Tests`

## Mevcut Durum
- EF Core 10.0.16 ve MySQL (`TeknikServisSistemiDb`) bağlantısı doğrulandı.
- API yerel ortamda `http://localhost:5144` üzerinde çalışıyor.
- `wwwroot` klasörünün oluşturulması ve `ServiceTicket` / `ServiceDispatch` indeks uyarılarının `AppDbContext` tarafında temizlenmesi gerekiyor.

## Sonraki Adımlar
- `CustomersController` ve `BoatsController` DTO dönüşümlerinin tamamlanması
- Migration geçmişinin ve gereksiz indekslerin temizlenmesi
- `TeknikServisSistemi.Tests` birim testlerinin çalıştırılması ve GitHub yedeklemesi
