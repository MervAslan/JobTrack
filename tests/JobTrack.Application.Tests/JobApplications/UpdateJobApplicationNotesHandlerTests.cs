using JobTrack.Application.JobApplications;
using JobTrack.Application.Tests.Fakes;
using JobTrack.Domain.Entities;

namespace JobTrack.Application.Tests.JobApplications;

public class UpdateJobApplicationNotesHandlerTests
{
    [Theory]
    [InlineData("  Referans ile başvuruldu ", "Referans ile başvuruldu")]
    [InlineData("   ", null)]
    public async Task Updates_notes(string input, string? expected)
    {
        var repository = new FakeJobApplicationRepository();
        var application = new JobApplication("Google", "Backend Developer");
        repository.Items.Add(application);
        var handler = new UpdateJobApplicationNotesHandler(repository);

        var found = await handler.HandleAsync(application.Id, input);

        Assert.True(found);
        Assert.Equal(expected, application.Notes);
    }
}