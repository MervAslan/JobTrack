using JobTrack.Application.Tests.Fakes;
using JobTrack.Application.JobApplications;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.Tests.JobApplications;

public class CreateJobApplicationHandlerTests
{
    [Fact]
    public async Task Creates_and_saves_application()
    {
        var repository = new FakeJobApplicationRepository();
        var handler = new CreateJobApplicationHandler(repository);
        var command = new CreateJobApplicationCommand("Google", "Backend Developer", null);

        var id = await handler.HandleAsync(command);

        var saved = Assert.Single(repository.Items);
        Assert.Equal(id, saved.Id);
        Assert.Equal("Google", saved.CompanyName);
    }
}
