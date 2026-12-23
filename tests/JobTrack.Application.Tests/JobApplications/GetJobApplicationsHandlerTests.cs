using JobTrack.Application.Tests.Fakes;
using JobTrack.Application.JobApplications;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.Tests.JobApplications;

public class GetJobApplicationsHandlerTests
{
    [Fact]
    public async Task Returns_saved_applications_as_dtos()
    {
        var repository = new FakeJobApplicationRepository();
        repository.Items.Add(new JobApplication("Google", "Backend Developer"));
        var handler = new GetJobApplicationsHandler(repository);

        var result = await handler.HandleAsync();

        var dto = Assert.Single(result.Items);
        Assert.Equal("Google", dto.CompanyName);
        Assert.Equal(ApplicationStatus.Wishlist, dto.Status);
    }

    [Fact]
    public async Task Filters_by_status_and_returns_requested_page()
    {
        var repository = new FakeJobApplicationRepository();
        foreach (var name in new[] { "A", "B", "C" })
        {
            var application = new JobApplication(name, "Developer");
            application.ChangeStatus(ApplicationStatus.Applied);
            repository.Items.Add(application);
        }
        repository.Items.Add(new JobApplication("D", "Developer"));
        var handler = new GetJobApplicationsHandler(repository);

        var result = await handler.HandleAsync(ApplicationStatus.Applied, page: 2, pageSize: 2);

        Assert.Equal(3, result.TotalCount);
        Assert.Equal("C", Assert.Single(result.Items).CompanyName);
    }
}
