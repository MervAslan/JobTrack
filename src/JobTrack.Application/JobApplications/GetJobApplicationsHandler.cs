using JobTrack.Application.Abstractions;
using JobTrack.Application.Common;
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

    private const int MaxPageSize = 100;

    public async Task<PagedResult<JobApplicationDto>> HandleAsync(
        ApplicationStatus? status = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        // Geçersiz değerler güvenli aralığa çekilir; kimse tek istekte tüm tabloyu çekemez.
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (applications, totalCount) = await _repository.GetPageAsync(status, page, pageSize, cancellationToken);

        var items = applications
            .Select(x => new JobApplicationDto(x.Id, x.CompanyName, x.Position, x.JobUrl, x.Status, x.AppliedAt, x.Notes))
            .ToList();

        return new PagedResult<JobApplicationDto>(items, page, pageSize, totalCount);
    }
}
