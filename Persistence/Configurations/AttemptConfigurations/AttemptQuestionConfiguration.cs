using exam_system.Domain.Entities.Attempts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.AttemptConfigurations;

public class AttemptQuestionConfiguration : IEntityTypeConfiguration<AttemptQuestion>
{
    public void Configure(EntityTypeBuilder<AttemptQuestion> builder)
    {
        builder.ToTable("AttemptQuestions", table =>
        {
            table.HasCheckConstraint(
                "CK_AttemptQuestions_OrderIndex",
                "[OrderIndex] >= 0");
        });
        builder.HasKey(q => new { q.AttemptId, q.QuestionId });
        builder.Property(q => q.Text).IsRequired();
        builder.HasIndex(q => new { q.AttemptId, q.OrderIndex }).IsUnique();
        builder.HasOne(q => q.Attempt).WithMany(a => a.Questions)
            .HasForeignKey(q => q.AttemptId).OnDelete(DeleteBehavior.Restrict);
    }
}
