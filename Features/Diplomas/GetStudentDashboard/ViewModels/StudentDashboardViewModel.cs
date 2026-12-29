namespace exam_system.Features.Diplomas.GetStudentDashboard.ViewModels;

public sealed record StudentDashboardViewModel(
    IReadOnlyList<StudentDiplomaProgressViewModel> Diplomas,
    StudentAttemptMetricsViewModel Metrics,
    IReadOnlyList<StudentRecentAttemptViewModel> RecentAttempts);

public sealed record StudentDiplomaProgressViewModel(
    Guid DiplomaId, string Title, int TotalQuizzes, int AttemptedQuizzes,
    int PassedQuizzes, bool IsCompleted, IReadOnlyList<StudentQuizProgressViewModel> Quizzes);

public sealed record StudentQuizProgressViewModel(
    Guid QuizId, string Title, decimal? BestScore, bool IsAttempted, bool IsPassed);

public sealed record StudentAttemptMetricsViewModel(
    int FinalizedAttempts, decimal AverageScore, decimal PassRate, long TimeSpentSeconds);

public sealed record StudentRecentAttemptViewModel(
    Guid AttemptId, Guid QuizId, string QuizTitle, string Status,
    DateTime StartedAt, DateTime? SubmittedAt, decimal? Score, bool? Passed);
