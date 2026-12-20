using exam_system.Common.Enums;

namespace exam_system.Features.Attempts.SubmitAttempt.ViewModels
{
    public sealed record AttemptSubmissionSummaryViewModel(
         Guid AttemptId,
         AttemptStatus Status,
         decimal Score,
         bool Passed,
         decimal PassScoreSnapshot,
         int TotalQuestions,
         int AnsweredQuestions,
         int UnansweredQuestions,
         DateTime? SubmittedAt,
         decimal BestScore,
         DateTime? ReviewReleaseAt,
         bool IsReviewAvailable);
}
