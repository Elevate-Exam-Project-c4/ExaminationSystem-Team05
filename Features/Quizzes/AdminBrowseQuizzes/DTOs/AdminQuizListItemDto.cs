using exam_system.Common.Enums;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.DTOs;

public sealed record AdminQuizListItemDto(
    Guid QuizId, string Title, Guid DiplomaId, string DiplomaTitle,
    QuizStatus Status, DateTime StartDate, DateTime EndDate, int DurationMinutes);
