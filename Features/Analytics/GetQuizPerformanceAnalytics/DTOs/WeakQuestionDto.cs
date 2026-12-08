namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.DTOs;

public class WeakQuestionDto
{
    public Guid QuestionId { get; set; }

    public string QuestionText { get; set; } = string.Empty;

    public int TotalAppearances { get; set; }

    public int CorrectResponses { get; set; }

    public int IncorrectResponses { get; set; }

    public decimal CorrectRate { get; set; }
}
