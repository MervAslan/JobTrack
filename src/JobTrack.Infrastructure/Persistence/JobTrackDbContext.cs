using JobTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Infrastructure.Persistence;

// DbContext: EF Core'un veritabanıyla konuştuğu ana sınıf.
// Her DbSet, veritabanında bir tabloya karşılık gelir.
public class JobTrackDbContext : DbContext
{
    public JobTrackDbContext(DbContextOptions<JobTrackDbContext> options)
        : base(options)
    {
    }

    public DbSet<JobApplication> JobApplications => Set<JobApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurations klasöründeki tüm ayar sınıflarını bulup uygular.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(JobTrackDbContext).Assembly);
    }
}
