namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.ViewModels;

public class QuizPerformanceItemViewModel
{
    public Guid QuizId { get; set; }

    public string QuizTitle { get; set; } = string.Empty;

    public int TotalAttempts { get; set; }

    public int PassedAttempts { get; set; }

    public int FailedAttempts { get; set; }

    public decimal PassRate { get; set; }
}
