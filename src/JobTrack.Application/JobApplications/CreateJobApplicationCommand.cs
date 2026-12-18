namespace JobTrack.Application.JobApplications;

// Command: "bir şeyi değiştir" isteği. Yalnızca veri taşır.
public record CreateJobApplicationCommand(string CompanyName, string Position, string? JobUrl);
