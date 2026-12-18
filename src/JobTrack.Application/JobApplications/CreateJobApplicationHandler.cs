using JobTrack.Application.Abstractions;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.JobApplications;

public class CreateJobApplicationHandler
{
    private readonly IJobApplicationRepository _repository;

    public CreateJobApplicationHandler(IJobApplicationRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> HandleAsync(
        CreateJobApplicationCommand command,
        CancellationToken cancellationToken = default)
    {
        var application = new JobApplication(command.CompanyName, command.Position, command.JobUrl);

        await _repository.AddAsync(application, cancellationToken);

        return application.Id;
    }
}
