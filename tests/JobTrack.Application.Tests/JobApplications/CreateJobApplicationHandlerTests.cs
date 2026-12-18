using JobTrack.Application.Abstractions;
using JobTrack.Application.JobApplications;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.Tests.JobApplications;

public class CreateJobApplicationHandlerTests
{
    // Gerçek veritabanı yerine bellekte liste tutan sahte (fake) repository.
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
    public async Task Creates_and_saves_application()
    {
        var repository = new FakeRepository();
        var handler = new CreateJobApplicationHandler(repository);
        var command = new CreateJobApplicationCommand("Google", "Backend Developer", null);

        var id = await handler.HandleAsync(command);

        var saved = Assert.Single(repository.Items);
        Assert.Equal(id, saved.Id);
        Assert.Equal("Google", saved.CompanyName);
    }
}
