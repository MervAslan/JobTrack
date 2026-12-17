using JobTrack.Domain.Entities;

namespace JobTrack.Application.Tests.Domain;

public class JobApplicationTests
{
    [Fact]
    public void New_application_starts_as_wishlist()
    {
        
        var application = new JobApplication("  Google ", "Backend Developer");

        
        Assert.Equal(ApplicationStatus.Wishlist, application.Status);
        Assert.Equal("Google", application.CompanyName);
        Assert.Null(application.AppliedAt);
    }

    [Theory] //aynı testi farklı verilerle çalıştırmak için kullandık
    [InlineData("", "Developer")]
    [InlineData("   ", "Developer")]
    [InlineData("Google", "")]
    public void Empty_company_or_position_is_rejected(string company, string position)
    {
        Assert.Throws<ArgumentException>(() => new JobApplication(company, position));
    }

    [Fact]
    public void Changing_to_applied_sets_applied_date()
    {
        var application = new JobApplication("Google", "Backend Developer");

        application.ChangeStatus(ApplicationStatus.Applied);

        Assert.Equal(ApplicationStatus.Applied, application.Status);
        Assert.NotNull(application.AppliedAt);
    }

    [Fact]
    public void First_applied_date_is_kept()
    {
        var application = new JobApplication("Google", "Backend Developer");
        application.ChangeStatus(ApplicationStatus.Applied);
        var firstDate = application.AppliedAt;

        application.ChangeStatus(ApplicationStatus.HrInterview);
        application.ChangeStatus(ApplicationStatus.Applied);

        Assert.Equal(firstDate, application.AppliedAt);
    }

    [Fact]
    public void Changing_to_rejected_does_not_set_applied_date()
    {
        var application = new JobApplication("Google", "Backend Developer");
        application.ChangeStatus(ApplicationStatus.Rejected);
        Assert.Equal(ApplicationStatus.Rejected, application.Status);
        Assert.Null(application.AppliedAt);
    }
}
