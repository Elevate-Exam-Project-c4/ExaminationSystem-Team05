namespace exam_system.Features.Attempts.StartAttempt.ViewModels;

public sealed record StartAttemptViewModel(
    Guid AttemptId, bool RequiresResume, CurrentAttemptQuestionViewModel? CurrentQuestion);

public sealed record CurrentAttemptQuestionViewModel(
    Guid AttemptId, Guid QuizId, string QuizTitle, DateTime StartTime, DateTime Deadline,
    int DurationMinutes, DateTime ServerTime, int TotalQuestions, int AnsweredCount,
    int NavigationVersion, Guid QuestionId, int QuestionNumber, string QuestionText,
    IReadOnlyList<CurrentAttemptOptionViewModel> Options, Guid? SelectedOptionId,
    DateTime? AnsweredAt, bool HasPrevious, bool HasNext);

public sealed record CurrentAttemptOptionViewModel(Guid OptionId, string Text);
