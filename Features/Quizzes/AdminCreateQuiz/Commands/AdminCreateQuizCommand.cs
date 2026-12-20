using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Commands;

public sealed record AdminCreateQuizCommand(
    Guid DiplomaId,
    string Title,
    string? Instructions,
    DateTime? StartDate,
    DateTime? EndDate,
    int DurationMinutes,
    decimal? PassScore,
    int? MaximumAttempts) : IRequest<RequestResponse<Guid>>;
