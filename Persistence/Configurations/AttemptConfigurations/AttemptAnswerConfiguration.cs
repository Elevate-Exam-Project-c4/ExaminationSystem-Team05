using exam_system.Domain.Entities.Attempts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.AttemptConfigurations;

public class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
{
    public void Configure(EntityTypeBuilder<AttemptAnswer> builder)
    {
        builder.ToTable("AttemptAnswers");
        builder.HasKey(a => a.Id);
        builder.HasIndex(a => new { a.AttemptId, a.QuestionId }).IsUnique();
        builder.HasOne(a => a.Attempt).WithMany(attempt => attempt.Answers)
            .HasForeignKey(a => a.AttemptId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.AttemptQuestion).WithMany()
            .HasForeignKey(a => new { a.AttemptId, a.QuestionId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AttemptQuestionOption>().WithMany()
            .HasForeignKey(a => new { a.AttemptId, a.QuestionId, a.SelectedOptionId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
