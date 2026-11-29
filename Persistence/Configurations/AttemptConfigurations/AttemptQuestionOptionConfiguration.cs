using exam_system.Domain.Entities.Attempts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.AttemptConfigurations;

public class AttemptQuestionOptionConfiguration : IEntityTypeConfiguration<AttemptQuestionOption>
{
    public void Configure(EntityTypeBuilder<AttemptQuestionOption> builder)
    {
        builder.ToTable("AttemptQuestionOptions", table =>
        {
            table.HasCheckConstraint(
                "CK_AttemptQuestionOptions_OrderIndex",
                "[OrderIndex] >= 0");
        });
        builder.HasKey(o => new { o.AttemptId, o.QuestionId, o.OptionId });
        builder.Property(o => o.Text).IsRequired();
        builder.HasIndex(o => new { o.AttemptId, o.QuestionId, o.OrderIndex }).IsUnique();
        builder.HasOne(o => o.AttemptQuestion).WithMany(q => q.Options)
            .HasForeignKey(o => new { o.AttemptId, o.QuestionId }).OnDelete(DeleteBehavior.Restrict);
    }
}