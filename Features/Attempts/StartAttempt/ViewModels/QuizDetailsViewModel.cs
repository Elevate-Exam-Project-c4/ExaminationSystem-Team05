namespace exam_system.Features.Attempts.StartAttempt.ViewModels
{
    public sealed record QuizDetailsViewModel(Guid QuizId, string Title, string? Instructions, DateTime StartDate,
        DateTime EndDate, int DurationMinutes, int QuestionCount, decimal PassScore,
        int? MaxAttempts, int? RemainingAttempts);
}
