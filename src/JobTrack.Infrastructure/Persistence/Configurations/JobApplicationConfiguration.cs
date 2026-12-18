using JobTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobTrack.Infrastructure.Persistence.Configurations;

// Tablo ayarları Domain sınıfının içine değil, burada yazılır.
// Böylece Domain veritabanını bilmek zorunda kalmaz.
public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
    public void Configure(EntityTypeBuilder<JobApplication> builder)
    {
        builder.ToTable("job_applications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Position)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.JobUrl)
            .HasMaxLength(2000);

        builder.Property(x => x.Notes)
            .HasMaxLength(4000);

        // Enum, veritabanına sayı olarak yazılır (0, 1, 2...).
        // Bu yüzden enum değerlerine elle sayı vermiştik.
        builder.Property(x => x.Status)
            .IsRequired();

        // Duruma göre filtreleme sık yapılacak, indeks sorguyu hızlandırır.
        builder.HasIndex(x => x.Status);
    }
}
