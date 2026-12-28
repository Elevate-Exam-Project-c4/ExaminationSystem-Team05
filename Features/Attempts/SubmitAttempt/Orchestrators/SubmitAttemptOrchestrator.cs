using exam_system.Common.Behaviors;
using exam_system.Features.Shared;
using MediatR;
using System.Data;

namespace exam_system.Features.Attempts.SubmitAttempt.Orchestrators
{
    public sealed record SubmitAttemptOrchestrator(
          Guid AttemptId,
          Guid StudentId) : IRequest<RequestResponse>, ITransactionalRequest
    {
        public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
    }
}
