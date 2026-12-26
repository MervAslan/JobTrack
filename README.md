# JobTrack

İş başvurularını takip eden ve her ilana özel CV hazırlamaya yardım eden bir platform. (Geliştirme aşamasında)

## Şu an neler çalışıyor
- Başvuru ekleme, listeleme, tek kayıt getirme ve silme
- Durum takibi (Wishlist → Applied → HrInterview → TechnicalInterview → Offer / Rejected)
- Not ekleme ve güncelleme
- Duruma göre filtreleme ve sayfalama
- Giriş doğrulama ve standart hata cevapları (ProblemDetails)

## Planlanan özellikler
- Kullanıcı girişi
- Ana CV profili ve ilana özel CV versiyonları, PDF çıktısı
- Web arayüzü
- Hatırlatıcılar, ilan ile CV uyum analizi, başvuru istatistikleri

## Teknolojiler
.NET 9, ASP.NET Core Minimal API, Entity Framework Core, PostgreSQL, FluentValidation, Serilog, xUnit, Docker Compose

## Mimari
Clean Architecture:

```
src/
  JobTrack.Domain          Entity, enum, iş kuralları
  JobTrack.Application     Use case'ler (command/query), arayüzler
  JobTrack.Infrastructure  EF Core, repository, migration
  JobTrack.Api             HTTP endpoint'leri
tests/
  JobTrack.Application.Tests
```

Bağımlılıklar içeriye doğrudur: Domain hiçbir katmana bağlı değildir. Application yalnızca Domain'i bilir, veritabanına arayüz üzerinden erişir.

## Çalıştırma
Gerekenler: .NET 9 SDK, Docker Desktop, `dotnet-ef` aracı.

```
docker compose up -d
dotnet ef database update --project src/JobTrack.Infrastructure --startup-project src/JobTrack.Api
dotnet run --project src/JobTrack.Api --launch-profile http
```

API'yi de Docker'da çalıştırmak için (adres `http://localhost:8080`):
```
docker compose up -d --build
```
Migration'lar otomatik uygulanmaz; yeni bir veritabanında önce yukarıdaki `dotnet ef database update` komutunu çalıştırın.

Testler:
```
dotnet test
```

## API
Adres: `http://localhost:5271`

| Metot | Yol | Açıklama |
|---|---|---|
| POST | `/api/job-applications` | Yeni başvuru |
| GET | `/api/job-applications?status=Applied&page=1&pageSize=20` | Listeleme |
| GET | `/api/job-applications/{id}` | Tek başvuru |
| PUT | `/api/job-applications/{id}` | Bilgileri düzenleme |
| PATCH | `/api/job-applications/{id}/status` | Durum değiştirme |
| PUT | `/api/job-applications/{id}/notes` | Not güncelleme |
| DELETE | `/api/job-applications/{id}` | Silme |
