namespace JobTrack.Domain.Entities;

public class JobApplication
{
    public Guid Id { get; private set; }
    public string CompanyName { get; private set; } = null!;
    public string Position { get; private set; } = null!;
    public string? JobUrl { get; private set; }
    public ApplicationStatus Status { get; private set; }
    public DateTime? AppliedAt { get; private set; }
    public string? Notes { get; private set; }

    
    private JobApplication() { }

    public JobApplication(string companyName, string position, string? jobUrl = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(companyName);
        ArgumentException.ThrowIfNullOrWhiteSpace(position);

        Id = Guid.NewGuid();
        CompanyName = companyName.Trim();
        Position = position.Trim();
        JobUrl = jobUrl;
        Status = ApplicationStatus.Wishlist;
    }

    public void ChangeStatus(ApplicationStatus newStatus)
    {
        
        // API'den sayı gelebilir (örneğin 99). Tanımlı olmayan durum kabul edilmez.
        if (!Enum.IsDefined(newStatus))
            throw new ArgumentException("Geçersiz başvuru durumu.", nameof(newStatus));

        if (Status == newStatus)
            return;

        Status = newStatus;

        if (newStatus == ApplicationStatus.Applied && !AppliedAt.HasValue)
        {
            AppliedAt = DateTime.UtcNow;
        }
    }
}
