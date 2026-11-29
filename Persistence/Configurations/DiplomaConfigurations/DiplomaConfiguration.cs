using exam_system.Domain.Entities.Diplomas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.DiplomaConfigurations;

public class DiplomaConfiguration : IEntityTypeConfiguration<Diploma>
{
    public void Configure(EntityTypeBuilder<Diploma> builder)
    {
        builder.ToTable("Diplomas");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.IsDeleted).HasDefaultValue(false);
        builder.Property(d => d.Title).IsRequired().HasMaxLength(200);
        builder.Property(d => d.Description).HasMaxLength(1000);
    }
}
