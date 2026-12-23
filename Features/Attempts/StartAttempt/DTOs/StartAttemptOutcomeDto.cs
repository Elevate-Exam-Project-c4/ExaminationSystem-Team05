namespace exam_system.Features.Attempts.StartAttempt.DTOs;

public sealed record StartAttemptOutcomeDto(
    Guid AttemptId, DateTime Deadline, bool Created, bool RequiresFinalization = false);
