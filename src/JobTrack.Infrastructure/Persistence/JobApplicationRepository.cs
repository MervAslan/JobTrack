using JobTrack.Application.Abstractions;
using JobTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Infrastructure.Persistence;

// Application katmanındaki interface'in gerçek (PostgreSQL) uygulaması.
public class JobApplicationRepository : IJobApplicationRepository
{
    private readonly JobTrackDbContext _db;

    public JobApplicationRepository(JobTrackDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(JobApplication application, CancellationToken cancellationToken = default)
    {
        _db.JobApplications.Add(application);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<JobApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Burada AsNoTracking yok: bulunan kaydı değiştirebiliriz, EF takip etmeli.
        return _db.JobApplications.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task RemoveAsync(JobApplication application, CancellationToken cancellationToken = default)
    {
        _db.JobApplications.Remove(application);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<JobApplication> Items, int TotalCount)> GetPageAsync(
        ApplicationStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        // IQueryable: sorgu burada yalnızca hazırlanır, veritabanına henüz gidilmez.
        IQueryable<JobApplication> query = _db.JobApplications.AsNoTracking();

        if (status is not null)
            query = query.Where(x => x.Status == status);

        // 1. sorgu: toplam sayı (SELECT COUNT).
        var totalCount = await query.CountAsync(cancellationToken);

        // 2. sorgu: yalnızca istenen sayfa. Id ile ikinci sıralama, sayfalar arası sıra kaymasın diye.
        var items = await query
            .OrderBy(x => x.CompanyName)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
