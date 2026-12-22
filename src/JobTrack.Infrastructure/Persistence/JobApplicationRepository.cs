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

    public async Task<IReadOnlyList<JobApplication>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // AsNoTracking: yalnızca okuyacağız, EF'nin değişiklik takibine gerek yok (daha hızlı).
        return await _db.JobApplications
            .AsNoTracking()
            .OrderBy(x => x.CompanyName)
            .ToListAsync(cancellationToken);
    }
}
