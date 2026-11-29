using exam_system.Domain.Entities.Diplomas;
using exam_system.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.DiplomaConfigurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("Enrollments");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.IsDeleted).HasDefaultValue(false);
        builder.HasIndex(e => new { e.StudentId, e.DiplomaId }).IsUnique();
        builder.HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Diploma).WithMany(d => d.Enrollments)
            .HasForeignKey(e => e.DiplomaId).OnDelete(DeleteBehavior.Restrict);
    }
}
