using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.QuizConfigurations;

public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.ToTable("Quizzes", table =>
        {
            table.HasCheckConstraint("CK_Quizzes_Schedule", "[EndDate] > [StartDate]");
            table.HasCheckConstraint("CK_Quizzes_Duration", "[DurationMinutes] > 0");
            table.HasCheckConstraint("CK_Quizzes_PassScore", "[PassScore] BETWEEN 0 AND 100");
            table.HasCheckConstraint("CK_Quizzes_MaxAttempts", "[MaxAttempts] IS NULL OR [MaxAttempts] > 0");
        });
        builder.HasKey(q => q.Id);
        builder.Property(q => q.IsDeleted).HasDefaultValue(false);
        builder.Property(q => q.Title).IsRequired().HasMaxLength(200);
        builder.Property(q => q.Status).HasConversion(
            status => status.ToString().ToLowerInvariant(),
            value => Enum.Parse<QuizStatus>(value, true)).HasMaxLength(20)
            .HasDefaultValue(QuizStatus.Draft);
        builder.Property(q => q.PassScore).HasPrecision(5, 2).HasDefaultValue(60m);
        builder.HasIndex(q => new { q.DiplomaId, q.Status, q.IsDeleted });
        builder.HasOne(q => q.Diploma).WithMany(d => d.Quizzes)
            .HasForeignKey(q => q.DiplomaId).OnDelete(DeleteBehavior.Restrict);
    }
}
