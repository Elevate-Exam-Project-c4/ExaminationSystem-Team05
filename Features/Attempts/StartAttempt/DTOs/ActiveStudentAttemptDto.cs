namespace exam_system.Features.Attempts.StartAttempt.DTOs;

public sealed record ActiveStudentAttemptDto(Guid AttemptId, Guid QuizId, DateTime Deadline);
