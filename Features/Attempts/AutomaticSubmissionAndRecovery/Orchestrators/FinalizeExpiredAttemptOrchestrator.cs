using exam_system.Common.Behaviors;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared;
using MediatR;
using System.Data;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators
{
    public sealed record FinalizeExpiredAttemptOrchestrator(Guid AttemptId)
         : IRequest<RequestResponse<AttemptExpiryResult>>, ITransactionalRequest
    {
        public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
    }
}
