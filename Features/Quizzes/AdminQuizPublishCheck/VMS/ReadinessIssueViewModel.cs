namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.VMS;

public sealed class ReadinessIssueViewModel
{
    public Guid? QuestionId { get; init; }
    public Guid? ChoiceId { get; init; }
    public string Message { get; init; } = string.Empty;
}