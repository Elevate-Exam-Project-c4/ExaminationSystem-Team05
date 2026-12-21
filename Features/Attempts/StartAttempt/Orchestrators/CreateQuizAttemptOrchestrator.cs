using System.Data;
using exam_system.Common.Behaviors;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Orchestrators;

internal sealed record CreateQuizAttemptOrchestrator(Guid QuizId, Guid StudentId)
    : IRequest<RequestResponse<StartAttemptOutcomeDto>>, ITransactionalRequest
{
    public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
}
