using JobTrack.Application.JobApplications;
using JobTrack.Application.Tests.Fakes;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.Tests.JobApplications;

public class DeleteJobApplicationHandlerTests
{
    [Fact]
    public async Task Removes_existing_application()
    {
        var repository = new FakeJobApplicationRepository();
        var application = new JobApplication("Google", "Backend Developer");
        repository.Items.Add(application);
        var handler = new DeleteJobApplicationHandler(repository);

        var deleted = await handler.HandleAsync(application.Id);

        Assert.True(deleted);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task Returns_false_for_unknown_id()
    {
        var handler = new DeleteJobApplicationHandler(new FakeJobApplicationRepository());

        Assert.False(await handler.HandleAsync(Guid.NewGuid()));
    }
}