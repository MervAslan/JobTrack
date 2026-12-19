using JobTrack.Application.Abstractions;
using JobTrack.Application.JobApplications;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.Tests.JobApplications;

public class GetJobApplicationsHandlerTests
{
    private class FakeRepository : IJobApplicationRepository
    {
        public List<JobApplication> Items { get; } = new();

        public Task AddAsync(JobApplication application, CancellationToken cancellationToken = default)
        {
            Items.Add(application);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<JobApplication>> GetAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<JobApplication>>(Items);
    }

    [Fact]
    public async Task Returns_saved_applications_as_dtos()
    {
        var repository = new FakeRepository();
        repository.Items.Add(new JobApplication("Google", "Backend Developer"));
        var handler = new GetJobApplicationsHandler(repository);

        var result = await handler.HandleAsync();

        var dto = Assert.Single(result);
        Assert.Equal("Google", dto.CompanyName);
        Assert.Equal(ApplicationStatus.Wishlist, dto.Status);
    }
}
