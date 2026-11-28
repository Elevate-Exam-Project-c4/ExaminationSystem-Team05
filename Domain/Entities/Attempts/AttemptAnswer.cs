using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Attempts;

// Unique: (AttemptId, QuestionId)
// Composite FK: (AttemptId, QuestionId, SelectedOptionId) -> AttemptQuestionOptions
public class AttemptAnswer : BaseEntity
{
    public Guid AttemptId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid? SelectedOptionId { get; set; }                // null = unanswered / cleared
    public bool? IsCorrect { get; set; }                       // null until graded
    public DateTime AnsweredAt { get; set; }

    public QuizAttempt Attempt { get; set; } = null!;
    public AttemptQuestion AttemptQuestion { get; set; } = null!;
}
