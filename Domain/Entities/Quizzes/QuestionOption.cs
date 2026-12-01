using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Quizzes;


public class QuestionOption
{
    public Guid QuestionId { get; set; }
    public Guid OptionId { get; set; }
    public bool IsCorrect { get; set; }
    public int OrderIndex { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    public Question Question { get; set; } = null!;
    public Option Option { get; set; } = null!;
}
