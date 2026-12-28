namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.ViewModels;

public sealed record AdminQuizListItemViewModel(
    Guid QuizId, string Title, Guid DiplomaId, string DiplomaTitle,
    string Status, DateTime StartDate, DateTime EndDate, int DurationMinutes);
