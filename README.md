# JobTrack

İş başvurularını takip eden ve her ilana özel CV hazırlamaya yardım eden bir platform. (Geliştirme aşamasında)

## Planlanan özellikler
- Başvuru takibi: şirket, pozisyon, ilan, durum akışı (Wishlist → Applied → Mülakat → Teklif/Red), notlar, mülakat tarihleri
- Hatırlatıcılar (takip ve mülakat)
- Ana CV profili ve ilana özel CV versiyonları, PDF çıktısı
- İlan ile CV uyum analizi
- Başvuru hunisi istatistikleri

## Mimari
Clean Architecture:

```
src/
  JobTrack.Domain          Entity, value object, domain kuralları
  JobTrack.Application     Use case'ler (CQRS), arayüzler
  JobTrack.Infrastructure  EF Core, dış servisler
  JobTrack.Api             ASP.NET Core Web API
tests/
  JobTrack.Application.Tests
```

Bağımlılık yönü: Api → Infrastructure → Application → Domain.

## Çalıştırma
```
dotnet build
dotnet test
dotnet run --project src/JobTrack.Api
```
