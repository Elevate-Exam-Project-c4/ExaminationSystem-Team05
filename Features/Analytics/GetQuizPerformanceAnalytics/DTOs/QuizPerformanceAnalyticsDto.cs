namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.DTOs;

public class QuizPerformanceAnalyticsDto
{
    public List<QuizPerformanceItemDto> QuizPerformance { get; set; } = new();

    public List<WeakQuestionDto> WeakQuestions { get; set; } = new();
}
