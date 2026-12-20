using exam_system.Common.Enums;

namespace exam_system.Features.Attempts.SubmitAttempt.DTO
{
    public sealed record AttemptSubmissionSummaryDto(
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
