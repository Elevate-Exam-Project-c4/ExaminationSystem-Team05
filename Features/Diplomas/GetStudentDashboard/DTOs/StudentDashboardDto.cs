using exam_system.Common.Enums;

namespace exam_system.Features.Diplomas.GetStudentDashboard.DTOs;

public sealed record StudentDashboardDto(
    IReadOnlyList<StudentDiplomaProgressDto> Diplomas,
    StudentAttemptMetricsDto Metrics,
    IReadOnlyList<StudentRecentAttemptDto> RecentAttempts);

public sealed record StudentDiplomaProgressDto(
    Guid DiplomaId, string Title, int TotalQuizzes, int AttemptedQuizzes,
    int PassedQuizzes, bool IsCompleted, IReadOnlyList<StudentQuizProgressDto> Quizzes);

public sealed record StudentQuizProgressDto(
    Guid QuizId, string Title, decimal? BestScore, bool IsAttempted, bool IsPassed);

public sealed record StudentAttemptMetricsDto(
    int FinalizedAttempts, decimal AverageScore, decimal PassRate, long TimeSpentSeconds);

public sealed record StudentRecentAttemptDto(
    Guid AttemptId, Guid QuizId, string QuizTitle, AttemptStatus Status,
    DateTime StartedAt, DateTime? SubmittedAt, decimal? Score, bool? Passed);

internal sealed record StudentAttemptActivityDto(
    StudentAttemptMetricsDto Metrics, IReadOnlyList<StudentRecentAttemptDto> RecentAttempts);
