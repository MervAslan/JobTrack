using JobTrack.Application.Abstractions;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.JobApplications;

public class ChangeJobApplicationStatusHandler
{
    private readonly IJobApplicationRepository _repository;

    public ChangeJobApplicationStatusHandler(IJobApplicationRepository repository)
    {
        _repository = repository;
    }

    // Kayıt yoksa false döner.
    public async Task<bool> HandleAsync(Guid id, ApplicationStatus newStatus, CancellationToken cancellationToken = default)
    {
        var application = await _repository.GetByIdAsync(id, cancellationToken);
        if (application is null)
            return false;

        // Kural handler'da değil, entity'nin içinde.
        application.ChangeStatus(newStatus);
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}