namespace exam_system.Features.Attempts.ReviewAttempt.ViewModels
{
    public sealed record ReviewAttemptViewModel(
    Guid AttemptId,
    int TotalQuestions,
    int AnsweredCount,
    int UnansweredCount,
    IReadOnlyList<ReviewQuestionStatusViewModel> Questions);

    public sealed record ReviewQuestionStatusViewModel(
        int QuestionNumber,
        bool IsAnswered);
}
