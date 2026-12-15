namespace exam_system.Features.Quizzes.AdminUpdateQuiz.ViewModels;

public class AdminUpdateQuizViewModel
{
    public string Title { get; set; } = string.Empty;

    public string? Instructions { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int DurationMinutes { get; set; }

    public decimal PassScore { get; set; }

    public int? MaximumAttempts { get; set; }
}
