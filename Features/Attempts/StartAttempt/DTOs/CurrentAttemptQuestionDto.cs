namespace exam_system.Features.Attempts.StartAttempt.DTOs;

public sealed record CurrentAttemptQuestionDto(
    Guid AttemptId, Guid QuizId, string QuizTitle, DateTime StartTime, DateTime Deadline,
    int DurationMinutes, DateTime ServerTime, int TotalQuestions, int AnsweredCount,
    int NavigationVersion, Guid QuestionId, int QuestionNumber, string QuestionText,
    IReadOnlyList<CurrentAttemptOptionDto> Options, Guid? SelectedOptionId,
    DateTime? AnsweredAt, bool HasPrevious, bool HasNext);

public sealed record CurrentAttemptOptionDto(Guid OptionId, string Text);
