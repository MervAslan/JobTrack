using FluentValidation;
using JobTrack.Application.JobApplications;
using JobTrack.Domain.Entities;

namespace JobTrack.Api.Endpoints;

public static class JobApplicationEndpoints
{
    public static IEndpointRouteBuilder MapJobApplicationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/job-applications");

        // POST: yeni kayıt oluşturur, 201 Created döner.
        group.MapPost("/", async (
            CreateJobApplicationCommand command,
            CreateJobApplicationHandler handler,
            IValidator<CreateJobApplicationCommand> validator,
            CancellationToken cancellationToken) =>
        {
            var validation = await validator.ValidateAsync(command, cancellationToken);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            var id = await handler.HandleAsync(command, cancellationToken);
            return Results.Created($"/api/job-applications/{id}", new { id });
        });

        // GET: tüm başvuruları listeler.
        // Örnek: /api/job-applications?status=Applied&page=1&pageSize=20
        group.MapGet("/", async (
            GetJobApplicationsHandler handler,
            CancellationToken cancellationToken,
            ApplicationStatus? status = null,
            int page = 1,
            int pageSize = 20) =>
            Results.Ok(await handler.HandleAsync(status, page, pageSize, cancellationToken)));

        // {id:guid}: adresteki değer Guid değilse bu endpoint eşleşmez.
        group.MapGet("/{id:guid}", async (
            Guid id,
            GetJobApplicationByIdHandler handler,
            CancellationToken cancellationToken) =>
        {
            var application = await handler.HandleAsync(id, cancellationToken);
            return application is null ? Results.NotFound() : Results.Ok(application);
        });

        // PATCH: kaydın tamamını değil, yalnızca bir parçasını değiştirir.
        group.MapPatch("/{id:guid}/status", async (
            Guid id,
            ChangeStatusRequest request,
            ChangeJobApplicationStatusHandler handler,
            CancellationToken cancellationToken) =>
        {
            var found = await handler.HandleAsync(id, request.Status, cancellationToken);
            return found ? Results.NoContent() : Results.NotFound();
        });

        // DELETE: başarılı olursa gövdesiz 204 No Content döner.
        group.MapDelete("/{id:guid}", async (
            Guid id,
            DeleteJobApplicationHandler handler,
            CancellationToken cancellationToken) =>
        {
            var deleted = await handler.HandleAsync(id, cancellationToken);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        // PUT: notun tamamını yenisiyle değiştirir.
        group.MapPut("/{id:guid}/notes", async (
            Guid id,
            UpdateNotesRequest request,
            UpdateJobApplicationNotesHandler handler,
            CancellationToken cancellationToken) =>
        {
            var found = await handler.HandleAsync(id, request.Notes, cancellationToken);
            return found ? Results.NoContent() : Results.NotFound();
        });

        // PUT: başvuru bilgilerini değiştirir. Alanlar ve kurallar oluştururkenkiyle aynı.
        group.MapPut("/{id:guid}", async (
            Guid id,
            CreateJobApplicationCommand details,
            UpdateJobApplicationHandler handler,
            IValidator<CreateJobApplicationCommand> validator,
            CancellationToken cancellationToken) =>
        {
            var validation = await validator.ValidateAsync(details, cancellationToken);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            var found = await handler.HandleAsync(id, details, cancellationToken);
            return found ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}

public record ChangeStatusRequest(ApplicationStatus Status);
public record UpdateNotesRequest(string? Notes);
