namespace exam_system.Features.Attempts.StartAttempt.ViewModels
{

    public sealed record FirstQuestionViewModel(
        Guid AttemptId, Guid QuizId, string QuizTitle,
        DateTime StartTime, DateTime Deadline, int DurationMinutes, DateTime ServerTime,
        int TotalQuestions, int AnsweredCount,
        Guid QuestionId, string Text, List<FirstQuestionOptionViewModel> Options, Guid? SelectedOptionId,
        bool HasPrevious, bool HasNext,
        int NavigationVersion, long AnswersVersion);
}
