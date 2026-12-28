namespace exam_system.Features.Attempts.StartAttempt.DTOs
{
    public sealed record QuizStartDto(Guid Id, Guid DiplomaId, string Title, DateTime StartDate,
    DateTime EndDate, int DurationMinutes, decimal PassScore, int? MaxAttempts);
}
