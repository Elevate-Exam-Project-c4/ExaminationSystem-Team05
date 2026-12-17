namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.VMS;

public sealed class ReadinessCheckViewModel
{
    public string Code { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public bool Passed { get; init; }
    public List<ReadinessIssueViewModel> Issues { get; init; } = [];
}