using exam_system.Common.Enums;

namespace exam_system.Features.Attempts.StartAttempt.DTOs;

// Internal snapshot source; never returned to students.
public sealed record QuizStartDataDto(
    Guid QuizId, string Title, QuizStatus Status, DateTime StartDate, DateTime EndDate,
    int DurationMinutes, decimal PassScore, int? MaxAttempts, bool IsEnrolled,
    int FinalizedAttempts, IReadOnlyList<QuizStartQuestionDto> Questions);

public sealed record QuizStartQuestionDto(
    Guid QuestionId, string Text, string? Explanation,
    IReadOnlyList<QuizStartOptionDto> Options);

public sealed record QuizStartOptionDto(
    Guid OptionId, string Text, bool IsCorrect);
