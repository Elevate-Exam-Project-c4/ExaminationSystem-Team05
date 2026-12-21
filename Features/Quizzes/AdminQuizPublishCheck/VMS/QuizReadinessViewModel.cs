using exam_system.Common.Enums;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.VMS;

public sealed class QuizReadinessViewModel
{
    public Guid QuizId { get; init; }
    public string Title { get; init; } = string.Empty;
    public QuizStatus Status { get; init; }
    public bool IsReady { get; init; }
    public int PassedCount { get; init; }
    public int FailedCount { get; init; }
    public List<ReadinessCheckViewModel> Checks { get; init; } = [];
}