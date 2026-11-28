using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Quizzes;

public class Question : BaseEntity
{
    public string Text { get; set; } = string.Empty;
    public string? Explanation { get; set; }

    public ICollection<QuestionOption> QuestionOptions { get; set; } = new List<QuestionOption>();
    public ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
}
