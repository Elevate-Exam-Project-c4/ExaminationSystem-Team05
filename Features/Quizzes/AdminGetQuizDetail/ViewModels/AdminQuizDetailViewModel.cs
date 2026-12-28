namespace exam_system.Features.Quizzes.AdminGetQuizDetail.ViewModels;

public class AdminQuizDetailViewModel
{
    public Guid QuizId { get; set; }

    public Guid DiplomaId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Instructions { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int DurationMinutes { get; set; }

    public decimal PassScore { get; set; }

    public int? MaximumAttempts { get; set; }
}
