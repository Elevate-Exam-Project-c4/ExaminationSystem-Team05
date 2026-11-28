namespace exam_system.Domain.Entities.Attempts;

// Composite PK: (AttemptId, QuestionId, OptionId) - immutable snapshot
public class AttemptQuestionOption
{
    public Guid AttemptId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid OptionId { get; set; }                         // original option id
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public int OrderIndex { get; set; }                        // unique per attempt question

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public AttemptQuestion AttemptQuestion { get; set; } = null!;
}
