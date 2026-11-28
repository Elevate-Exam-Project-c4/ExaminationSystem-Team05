namespace exam_system.Domain.Entities.Quizzes;

// Composite PK: (QuestionId, OptionId)
public class QuestionOption
{
    public Guid QuestionId { get; set; }
    public Guid OptionId { get; set; }
    public bool IsCorrect { get; set; }
    public int OrderIndex { get; set; }                        // >= 0

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    public Question Question { get; set; } = null!;
    public Option Option { get; set; } = null!;
}
