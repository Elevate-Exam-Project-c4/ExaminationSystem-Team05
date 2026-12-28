using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;

namespace exam_system.Features.Diplomas.GetStudentDashboard.ViewModels;

public sealed record StudentDashboardViewModel(
    IReadOnlyList<StudentDiplomaProgressDto> Diplomas,
    StudentAttemptMetricsDto Metrics,
    IReadOnlyList<StudentRecentAttemptViewModel> RecentAttempts);

public sealed record StudentRecentAttemptViewModel(
    Guid AttemptId, Guid QuizId, string QuizTitle, string Status,
    DateTime StartedAt, DateTime? SubmittedAt, decimal? Score, bool? Passed);
