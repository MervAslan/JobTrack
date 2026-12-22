using JobTrack.Application.Abstractions;

namespace JobTrack.Application.JobApplications;

public class UpdateJobApplicationNotesHandler
{
    private readonly IJobApplicationRepository _repository;

    public UpdateJobApplicationNotesHandler(IJobApplicationRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> HandleAsync(Guid id, string? notes, CancellationToken cancellationToken = default)
    {
        var application = await _repository.GetByIdAsync(id, cancellationToken);
        if (application is null)
            return false;

        application.UpdateNotes(notes);
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}