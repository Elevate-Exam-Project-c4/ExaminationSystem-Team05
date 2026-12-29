using System.Data;
using exam_system.Common.Behaviors;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Orchestrators;

internal sealed record SaveAnswerTransactionOrchestrator(SaveAnswerOrchestrator Request)
    : IRequest<RequestResponse>, ITransactionalRequest
{
    public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
}
