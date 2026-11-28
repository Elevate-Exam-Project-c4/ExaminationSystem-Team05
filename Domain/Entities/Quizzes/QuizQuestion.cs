namespace exam_system.Domain.Entities.Quizzes;

// Composite PK: (QuizId, QuestionId)
public class QuizQuestion
{
    public Guid QuizId { get; set; }
    public Guid QuestionId { get; set; }
    public int OrderIndex { get; set; }                        // >= 0, unique per active quiz

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    public Quiz Quiz { get; set; } = null!;
    public Question Question { get; set; } = null!;
}
