using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Quizzes;

public class Option : BaseEntity
{
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } 

    public ICollection<QuestionOption> QuestionOptions { get; set; } = new List<QuestionOption>();
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}