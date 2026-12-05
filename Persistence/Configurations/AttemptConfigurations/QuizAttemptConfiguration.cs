using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.AttemptConfigurations;

public class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
{
    public void Configure(EntityTypeBuilder<QuizAttempt> builder)
    {
        builder.ToTable("QuizAttempts", table =>
        {
            table.HasCheckConstraint(
                "CK_QuizAttempts_Status",
                "[Status] IN ('in_progress', 'submitted', 'timed_out')");
            table.HasCheckConstraint(
                "CK_QuizAttempts_Score",
                "[Score] IS NULL OR ([Score] >= 0 AND [Score] <= 100)");
            table.HasCheckConstraint(
                "CK_QuizAttempts_PassScoreSnapshot",
                "[PassScoreSnapshot] >= 0 AND [PassScoreSnapshot] <= 100");
            table.HasCheckConstraint(
                "CK_QuizAttempts_Deadline_After_StartTime",
                "[Deadline] > [StartTime]");
            table.HasCheckConstraint(
                "CK_QuizAttempts_QuizDurationMinutesSnapshot",
                "[QuizDurationMinutesSnapshot] IS NULL OR [QuizDurationMinutesSnapshot] > 0");
        });
        builder.HasKey(a => a.Id);
        builder.Property(a => a.IsDeleted).HasDefaultValue(false);
        builder.Property(a => a.Status)
            .HasConversion(
                status => ToDatabaseStatus(status),
                value => FromDatabaseStatus(value))
            .HasMaxLength(20)
            .HasDefaultValue(AttemptStatus.InProgress);
        builder.Property(a => a.QuizTitleSnapshot).IsRequired().HasMaxLength(200);
        builder.Property(a => a.Score).HasPrecision(5, 2);
        builder.Property(a => a.PassScoreSnapshot).HasPrecision(5, 2);
        builder.Property(a => a.NavigationVersion)
            .HasDefaultValue(0);
        builder.Property(a => a.CurrentQuestionIndex)
            .HasDefaultValue(0);
        builder.HasIndex(a => a.StudentId).IsUnique()
            .HasFilter("[Status] = 'in_progress' AND [IsDeleted] = 0");
        builder.HasIndex(a => new { a.QuizId, a.Status });
        builder.HasIndex(a => new { a.Status, a.Deadline });
        builder.HasIndex(a => new { a.StudentId, a.SubmittedAt });
        builder.HasIndex(a => a.SubmittedAt);
        builder.HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(a => a.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.Quiz).WithMany(q => q.Attempts)
            .HasForeignKey(a => a.QuizId).OnDelete(DeleteBehavior.Restrict);
    }

    private static string ToDatabaseStatus(AttemptStatus status) => status switch
    {
        AttemptStatus.InProgress => "in_progress",
        AttemptStatus.Submitted => "submitted",
        AttemptStatus.TimedOut => "timed_out",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };

    private static AttemptStatus FromDatabaseStatus(string value) => value switch
    {
        "in_progress" => AttemptStatus.InProgress,
        "submitted" => AttemptStatus.Submitted,
        "timed_out" => AttemptStatus.TimedOut,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };
}
