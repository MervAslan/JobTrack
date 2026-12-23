using JobTrack.Application.Abstractions;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.Tests.Fakes;

// Testlerde gerçek veritabanı yerine kullanılan bellek içi repository.
public class FakeJobApplicationRepository : IJobApplicationRepository
{
    public List<JobApplication> Items { get; } = new();

    public Task AddAsync(JobApplication application, CancellationToken cancellationToken = default)
    {
        Items.Add(application);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(JobApplication application, CancellationToken cancellationToken = default)
    {
        Items.Remove(application);
        return Task.CompletedTask;
    }

    public int SaveCount { get; private set; }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.CompletedTask;
    }

    public Task<(IReadOnlyList<JobApplication> Items, int TotalCount)> GetPageAsync(
        ApplicationStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var filtered = Items.Where(x => status is null || x.Status == status).ToList();
        IReadOnlyList<JobApplication> pageItems = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult((pageItems, filtered.Count));
    }

    public Task<JobApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Items.FirstOrDefault(x => x.Id == id));
}