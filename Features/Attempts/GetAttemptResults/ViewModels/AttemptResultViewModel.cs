namespace exam_system.Features.Attempts.GetAttemptResults.ViewModels
{
    public sealed record AttemptResultViewModel(
        Guid AttemptId,
        string? Status,
        decimal? Score,
        bool? Passed,
        decimal? BestScore,
        DateTime? SubmittedAt,
        DateTime? ReviewReleaseAt,
        bool IsReviewAvailable,
        IReadOnlyList<AttemptQuestionResultViewModel>? Questions);

    public sealed record AttemptQuestionResultViewModel(
        int QuestionNumber,
        string QuestionText,
        IReadOnlyList<AttemptOptionResultViewModel> Options,
        Guid? SelectedOptionId,
        bool IsCorrect,
        Guid? CorrectOptionId,
        string? Explanation);

    public sealed record AttemptOptionResultViewModel(
        Guid OptionId,
        string Text,
        bool IsCorrect);
}
