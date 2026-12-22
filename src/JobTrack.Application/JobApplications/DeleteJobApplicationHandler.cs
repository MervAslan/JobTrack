using JobTrack.Application.Abstractions;

namespace JobTrack.Application.JobApplications;

public class DeleteJobApplicationHandler
{
    private readonly IJobApplicationRepository _repository;

    public DeleteJobApplicationHandler(IJobApplicationRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> HandleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var application = await _repository.GetByIdAsync(id, cancellationToken);
        if (application is null)
            return false;

        await _repository.RemoveAsync(application, cancellationToken);
        return true;
    }
}