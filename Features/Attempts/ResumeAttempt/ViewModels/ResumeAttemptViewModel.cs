using exam_system.Features.Attempts.StartAttempt.ViewModels;
using exam_system.Features.Attempts.SubmitAttempt.ViewModels;

namespace exam_system.Features.Attempts.ResumeAttempt.ViewModels;

public sealed record ResumeAttemptViewModel(
    Guid AttemptId,
    bool IsFinalized,
    CurrentAttemptQuestionViewModel? CurrentQuestion,
    AttemptSubmissionSummaryViewModel? FinalizedSummary);
