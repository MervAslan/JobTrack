using FluentValidation;

namespace JobTrack.Application.JobApplications;

// Gelen isteğin biçimini kontrol eder. Uzunluk sınırları veritabanı kolonlarıyla aynıdır.
public class CreateJobApplicationValidator : AbstractValidator<CreateJobApplicationCommand>
{
    public CreateJobApplicationValidator()
    {
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(200);

        RuleFor(x => x.Position).NotEmpty().MaximumLength(200);

        RuleFor(x => x.JobUrl)
            .MaximumLength(2000)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri)
                         && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            .WithMessage("JobUrl geçerli bir http/https adresi olmalı.")
            .When(x => !string.IsNullOrEmpty(x.JobUrl));
    }
}