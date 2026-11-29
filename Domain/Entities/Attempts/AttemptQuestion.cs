namespace exam_system.Domain.Entities.Attempts;


public class AttemptQuestion
{
    public Guid AttemptId { get; set; }
    public Guid QuestionId { get; set; }                       
    public string Text { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public int OrderIndex { get; set; }                        

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public QuizAttempt Attempt { get; set; } = null!;
    public ICollection<AttemptQuestionOption> Options { get; set; } = new List<AttemptQuestionOption>();
}
