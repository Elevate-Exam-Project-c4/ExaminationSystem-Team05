using System.Data;
using exam_system.Common.Behaviors;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;

internal sealed record UnpublishQuizCommand(Guid QuizId)
    : IRequest<RequestResponse<Guid>>, ITransactionalRequest
{
    internal const string ExpiredAttemptsConflict = "ExpiredAttempts";

    public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
}
