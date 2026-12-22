using JobTrack.Application.JobApplications;
using JobTrack.Application.Tests.Fakes;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.Tests.JobApplications;

public class ChangeJobApplicationStatusHandlerTests
{
    [Fact]
    public async Task Changes_status_and_saves()
    {
        var repository = new FakeJobApplicationRepository();
        var application = new JobApplication("Google", "Backend Developer");
        repository.Items.Add(application);
        var handler = new ChangeJobApplicationStatusHandler(repository);

        var found = await handler.HandleAsync(application.Id, ApplicationStatus.Applied);

        Assert.True(found);
        Assert.Equal(ApplicationStatus.Applied, application.Status);
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public async Task Returns_false_for_unknown_id()
    {
        var handler = new ChangeJobApplicationStatusHandler(new FakeJobApplicationRepository());

        var found = await handler.HandleAsync(Guid.NewGuid(), ApplicationStatus.Applied);

        Assert.False(found);
    }

    [Fact]
    public void Undefined_status_is_rejected()
    {
        var application = new JobApplication("Google", "Backend Developer");

        Assert.Throws<ArgumentException>(() => application.ChangeStatus((ApplicationStatus)99));
    }
}