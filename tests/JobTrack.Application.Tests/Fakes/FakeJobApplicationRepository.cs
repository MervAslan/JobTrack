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

    public Task<IReadOnlyList<JobApplication>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<JobApplication>>(Items);

    public Task<JobApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Items.FirstOrDefault(x => x.Id == id));
}