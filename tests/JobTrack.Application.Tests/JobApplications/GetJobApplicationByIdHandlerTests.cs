using JobTrack.Application.JobApplications;
using JobTrack.Application.Tests.Fakes;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.Tests.JobApplications;

public class GetJobApplicationByIdHandlerTests
{
    [Fact]
    public async Task Returns_application_when_it_exists()
    {
        var repository = new FakeJobApplicationRepository();
        var application = new JobApplication("Google", "Backend Developer");
        repository.Items.Add(application);
        var handler = new GetJobApplicationByIdHandler(repository);

        var result = await handler.HandleAsync(application.Id);

        Assert.NotNull(result);
        Assert.Equal("Google", result.CompanyName);
    }

    [Fact]
    public async Task Returns_null_when_it_does_not_exist()
    {
        var handler = new GetJobApplicationByIdHandler(new FakeJobApplicationRepository());

        var result = await handler.HandleAsync(Guid.NewGuid());

        Assert.Null(result);
    }
}