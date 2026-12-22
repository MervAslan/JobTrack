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

        var dto = Assert.Single(result);
        Assert.Equal("Google", dto.CompanyName);
        Assert.Equal(ApplicationStatus.Wishlist, dto.Status);
    }
}
