using exam_system.Common.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Attempts.SubmitAttempt.Commands;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers
{
    public sealed class FinalizeExpiredAttemptOrchestratorHandler
       : IRequestHandler<FinalizeExpiredAttemptOrchestrator, RequestResponse<AttemptExpiryResult>>
    {
        private readonly IMediator _mediator;

        public FinalizeExpiredAttemptOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse<AttemptExpiryResult>> Handle(
            FinalizeExpiredAttemptOrchestrator request,
            CancellationToken cancellationToken)
        {
            var validation = await _mediator.Send(
                new ValidateAttemptExpiredQuery(request.AttemptId),
                cancellationToken);

            if (!validation.Success)
                return RequestResponse<AttemptExpiryResult>.Fail(validation.StatusCode, validation.Errors);

            if (validation.Data is null)
                return RequestResponse<AttemptExpiryResult>.Fail(500, new Dictionary<string, string[]>
                {
                    { "Attempt", new[] { "Attempt expiry state could not be determined." } }
                });

            // AlreadyFinalized and NotDue are returned as they are: no write happens here.

            if (validation.Data.State != AttemptExpiryState.Due)
                return validation;

            var finalizeResult = await _mediator.Send(new FinalizeAttemptCommand(request.AttemptId, AttemptStatus.TimedOut), 
                cancellationToken);

            if(!finalizeResult.Success)
                return RequestResponse<AttemptExpiryResult>.Fail(finalizeResult.StatusCode, finalizeResult.Errors);
            return validation;

        }
    }
}
