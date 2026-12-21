using System.Data;
using exam_system.Common.Behaviors;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;

public sealed record AdminUpdateQuizCommand(
    Guid QuizId,
    string Title,
    string? Instructions,
    DateTime? StartDate,
    DateTime? EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaximumAttempts) : IRequest<RequestResponse<Guid>>, ITransactionalRequest
{
    public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
}
