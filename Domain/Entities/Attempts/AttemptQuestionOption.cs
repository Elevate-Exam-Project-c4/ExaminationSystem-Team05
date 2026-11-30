namespace exam_system.Domain.Entities.Attempts;


public class AttemptQuestionOption
{
    public Guid AttemptId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid OptionId { get; set; }                         
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public int OrderIndex { get; set; }                        
    public AttemptQuestion AttemptQuestion { get; set; } = null!;
}
