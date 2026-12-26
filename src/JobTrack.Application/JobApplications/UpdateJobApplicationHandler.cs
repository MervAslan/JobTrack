using JobTrack.Application.Abstractions;

namespace JobTrack.Application.JobApplications;

public class UpdateJobApplicationHandler
{
    private readonly IJobApplicationRepository _repository;

    public UpdateJobApplicationHandler(IJobApplicationRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> HandleAsync(Guid id, CreateJobApplicationCommand details, CancellationToken cancellationToken = default)
    {
        var application = await _repository.GetByIdAsync(id, cancellationToken);
        if (application is null)
            return false;

        application.UpdateDetails(details.CompanyName, details.Position, details.JobUrl);
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}