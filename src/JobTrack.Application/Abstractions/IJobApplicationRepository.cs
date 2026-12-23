using JobTrack.Domain.Entities;

namespace JobTrack.Application.Abstractions;

// Application katmanı "neye ihtiyacım var" der; "nasıl yapılacağı" Infrastructure'da yazılır.
public interface IJobApplicationRepository
{
    Task AddAsync(JobApplication application, CancellationToken cancellationToken = default);

    // status null ise filtre uygulanmaz. TotalCount, sayfalamadan önceki toplam kayıt sayısıdır.
    Task<(IReadOnlyList<JobApplication> Items, int TotalCount)> GetPageAsync(
        ApplicationStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    // Kayıt bulunamazsa null döner, bu yüzden dönüş tipi JobApplication?.
    Task<JobApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task RemoveAsync(JobApplication application, CancellationToken cancellationToken = default);

    // Getirilen kayıtta yapılan değişiklikleri kalıcı hale getirir.
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
