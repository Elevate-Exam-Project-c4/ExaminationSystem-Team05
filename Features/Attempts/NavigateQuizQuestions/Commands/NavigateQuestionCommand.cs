using System.Data;
using exam_system.Common.Behaviors;
using exam_system.Features.Attempts.NavigateQuizQuestions.Enums;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Commands;

internal sealed record NavigateQuestionCommand(
    Guid AttemptId, Guid StudentId, Guid CurrentQuestionId,
    int ExpectedNavigationVersion, NavigationAction Action, int? TargetQuestionNumber)
    : IRequest<RequestResponse>, ITransactionalRequest
{
    internal const string ExpiredAttemptConflict = "AttemptExpired";

    public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
}
