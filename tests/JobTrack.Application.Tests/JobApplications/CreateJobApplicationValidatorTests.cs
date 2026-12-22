using JobTrack.Application.JobApplications;

namespace JobTrack.Application.Tests.JobApplications;

public class CreateJobApplicationValidatorTests
{
    private readonly CreateJobApplicationValidator _validator = new();

    [Theory]
    [InlineData("Google", "Developer", null, true)]
    [InlineData("Google", "Developer", "https://example.com/job", true)]
    [InlineData("", "Developer", null, false)]
    [InlineData("Google", "Developer", "gecersiz-adres", false)]
    public void Validates_input(string company, string position, string? url, bool expected)
    {
        var result = _validator.Validate(new CreateJobApplicationCommand(company, position, url));

        Assert.Equal(expected, result.IsValid);
    }

    [Fact]
    public void Too_long_company_name_is_invalid()
    {
        var command = new CreateJobApplicationCommand(new string('a', 201), "Developer", null);

        Assert.False(_validator.Validate(command).IsValid);
    }
}