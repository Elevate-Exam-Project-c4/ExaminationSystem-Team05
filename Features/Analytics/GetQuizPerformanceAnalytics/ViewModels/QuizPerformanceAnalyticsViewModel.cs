namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.ViewModels;

public class QuizPerformanceAnalyticsViewModel
{
    public List<QuizPerformanceItemViewModel> QuizPerformance { get; set; } = new();

    public List<WeakQuestionViewModel> WeakQuestions { get; set; } = new();
}
