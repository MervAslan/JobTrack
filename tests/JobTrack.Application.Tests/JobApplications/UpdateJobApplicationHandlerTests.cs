using JobTrack.Application.JobApplications;
using JobTrack.Application.Tests.Fakes;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.Tests.JobApplications;

public class UpdateJobApplicationHandlerTests
{
    [Fact]
    public async Task Updates_details_and_keeps_status()
    {
        var repository = new FakeJobApplicationRepository();
        var application = new JobApplication("Gogle", "Developer");
        application.ChangeStatus(ApplicationStatus.Applied);
        repository.Items.Add(application);
        var handler = new UpdateJobApplicationHandler(repository);

        var found = await handler.HandleAsync(
            application.Id,
            new CreateJobApplicationCommand("Google", "Backend Developer", null));

        Assert.True(found);
        Assert.Equal("Google", application.CompanyName);
        Assert.Equal("Backend Developer", application.Position);
        Assert.Equal(ApplicationStatus.Applied, application.Status);
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public async Task Returns_false_for_unknown_id()
    {
        var handler = new UpdateJobApplicationHandler(new FakeJobApplicationRepository());

        var found = await handler.HandleAsync(Guid.NewGuid(), new CreateJobApplicationCommand("Google", "Developer", null));

        Assert.False(found);
    }
}