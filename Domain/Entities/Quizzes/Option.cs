using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Quizzes;

public class Option : BaseEntity
{
    public string Text { get; set; } = string.Empty;           // non-blank

    public ICollection<QuestionOption> QuestionOptions { get; set; } = new List<QuestionOption>();
}
