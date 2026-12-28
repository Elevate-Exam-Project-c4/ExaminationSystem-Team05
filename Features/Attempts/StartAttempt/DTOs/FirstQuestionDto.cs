
namespace exam_system.Features.Attempts.StartAttempt.DTOs;

// Deliberately has no correctness, explanation or score fields.
public sealed record FirstQuestionOptionDto(Guid OptionId, string Text);

public sealed record FirstQuestionDto(
    Guid AttemptId, Guid QuizId, string QuizTitle,
    DateTime StartTime, DateTime Deadline, int DurationMinutes, DateTime ServerTime,
    int TotalQuestions, int AnsweredCount,
    Guid QuestionId, string Text, List<FirstQuestionOptionDto> Options, Guid? SelectedOptionId,
    bool HasPrevious, bool HasNext,
    int NavigationVersion, long AnswersVersion);
