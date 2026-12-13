using exam_system.Common.Enums;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.ViewModels;

public record DiplomaQuizViewModel(
        Guid QuizId,
        string Title,
        string? Instructions,
        DateTime StartDate,
        DateTime EndDate,
        int DurationMinutes,
        int QuestionCount,
        decimal PassScore,
        decimal? BestFinalizedScore,
        int? RemainingAttempts,
        QuizAvailability Availability,
        bool CanStart,
        Guid? AttemptId,
        bool CanResume,
        QuizStartBlockReason? BlockingReason
);