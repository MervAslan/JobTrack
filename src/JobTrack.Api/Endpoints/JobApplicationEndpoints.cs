using JobTrack.Application.JobApplications;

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
            CancellationToken cancellationToken) =>
        {
            var id = await handler.HandleAsync(command, cancellationToken);
            return Results.Created($"/api/job-applications/{id}", new { id });
        });

        // GET: tüm başvuruları listeler.
        group.MapGet("/", async (GetJobApplicationsHandler handler, CancellationToken cancellationToken) =>
            Results.Ok(await handler.HandleAsync(cancellationToken)));

        return app;
    }
}
