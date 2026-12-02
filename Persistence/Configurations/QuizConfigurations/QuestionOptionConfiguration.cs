using exam_system.Domain.Entities.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.QuizConfigurations;

public class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
{
    public void Configure(EntityTypeBuilder<QuestionOption> builder)
    {
        builder.ToTable("QuestionOptions", table =>
            table.HasCheckConstraint("CK_QuestionOptions_OrderIndex", "[OrderIndex] >= 0"));
        builder.HasKey(qo => new { qo.QuestionId, qo.OptionId });
        builder.Property(qo => qo.IsDeleted).HasDefaultValue(false);
        builder.HasIndex(qo => qo.QuestionId).IsUnique()
            .HasFilter("[IsCorrect] = 1 AND [IsDeleted] = 0");
        builder.HasOne(qo => qo.Question).WithMany(q => q.QuestionOptions)
            .HasForeignKey(qo => qo.QuestionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(qo => qo.Option).WithMany(o => o.QuestionOptions)
            .HasForeignKey(qo => qo.OptionId).OnDelete(DeleteBehavior.Restrict);
    }
}
