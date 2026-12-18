using JobTrack.Application.Abstractions;
using JobTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace JobTrack.Infrastructure;

public static class DependencyInjection
{
    // Api katmanı Program.cs'te tek satırla çağırır: builder.Services.AddInfrastructure(connectionString);
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        // AddDbContext varsayılan olarak Scoped'dır: her HTTP isteği için bir DbContext.
        services.AddDbContext<JobTrackDbContext>(options => options.UseNpgsql(connectionString));

        // Interface istenince gerçek sınıf verilir. Scoped, DbContext ile aynı ömürde olsun diye.
        services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();

        return services;
    }
}
