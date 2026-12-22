using JobTrack.Application.Abstractions;

namespace JobTrack.Application.JobApplications;

public class GetJobApplicationByIdHandler
{
    private readonly IJobApplicationRepository _repository;

    public GetJobApplicationByIdHandler(IJobApplicationRepository repository)
    {
        _repository = repository;
    }

    // null dönerse API 404 Not Found cevabı verir.
    public async Task<JobApplicationDto?> HandleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var x = await _repository.GetByIdAsync(id, cancellationToken);

        return x is null
            ? null
            : new JobApplicationDto(x.Id, x.CompanyName, x.Position, x.JobUrl, x.Status, x.AppliedAt, x.Notes);
    }
}