namespace exam_system.Features.Analytics.SearchAttempts.ViewModels;

public class AdminAttemptSearchViewModel
{
    public Guid AttemptId { get; set; }

    public Guid QuizId { get; set; }

    public string QuizTitle { get; set; } = string.Empty;

    public Guid StudentId { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime Deadline { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public decimal? Score { get; set; }

    public bool? Passed { get; set; }
}
