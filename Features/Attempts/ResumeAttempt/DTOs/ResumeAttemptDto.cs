using exam_system.Common.Enums;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.SubmitAttempt.DTO;

namespace exam_system.Features.Attempts.ResumeAttempt.DTOs;

public sealed record ResumeAttemptDto(
    Guid AttemptId,
    bool IsFinalized,
    CurrentAttemptQuestionDto? CurrentQuestion,
    AttemptSubmissionSummaryDto? FinalizedSummary);

internal sealed record ResumeAttemptStateDto(AttemptStatus Status, DateTime Deadline);
