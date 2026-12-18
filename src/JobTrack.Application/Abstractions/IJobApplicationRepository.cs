using JobTrack.Domain.Entities;

namespace JobTrack.Application.Abstractions;

// Application katmanı "neye ihtiyacım var" der; "nasıl yapılacağı" Infrastructure'da yazılır.
public interface IJobApplicationRepository
{
    Task AddAsync(JobApplication application, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<JobApplication>> GetAllAsync(CancellationToken cancellationToken = default);
}
