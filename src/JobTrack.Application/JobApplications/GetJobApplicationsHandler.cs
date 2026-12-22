using JobTrack.Application.Abstractions;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.JobApplications;

// DTO: dışarıya döndürdüğümüz veri şekli. Entity'yi doğrudan döndürmüyoruz.
public record JobApplicationDto(
    Guid Id,
    string CompanyName,
    string Position,
    string? JobUrl,
    ApplicationStatus Status,
    DateTime? AppliedAt,
    string? Notes);

// Query tarafı: yalnızca okur, hiçbir şeyi değiştirmez.
public class GetJobApplicationsHandler
{
    private readonly IJobApplicationRepository _repository;

    public GetJobApplicationsHandler(IJobApplicationRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<JobApplicationDto>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var applications = await _repository.GetAllAsync(cancellationToken);

        return applications
            .Select(x => new JobApplicationDto(x.Id, x.CompanyName, x.Position, x.JobUrl, x.Status, x.AppliedAt, x.Notes))
            .ToList();
    }
}
