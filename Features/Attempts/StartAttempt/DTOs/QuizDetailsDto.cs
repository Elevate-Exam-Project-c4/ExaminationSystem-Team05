
namespace exam_system.Features.Attempts.StartAttempt.DTOs;

public sealed record QuizDetailsDto(Guid QuizId, string Title, string? Instructions, DateTime StartDate,
    DateTime EndDate, int DurationMinutes, int QuestionCount, decimal PassScore,
    int? MaxAttempts, int? RemainingAttempts);
