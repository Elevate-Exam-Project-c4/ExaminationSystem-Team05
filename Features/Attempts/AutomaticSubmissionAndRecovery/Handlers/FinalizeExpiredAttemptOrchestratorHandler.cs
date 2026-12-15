using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers
{
    public sealed class FinalizeExpiredAttemptOrchestratorHandler
           : IRequestHandler<FinalizeExpiredAttemptOrchestrator, RequestResponse>
    {
        private readonly IMediator _mediator;

        public FinalizeExpiredAttemptOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse> Handle(
            FinalizeExpiredAttemptOrchestrator request,
            CancellationToken cancellationToken)
        {
            var validationResult = await _mediator.Send(
                new ValidateAttemptExpiredQuery(request.AttemptId),
                cancellationToken);

            if (!validationResult.Success)
                return validationResult;

            // TODO: EXAM-22 - Send FinalizeAttemptCommand(request.AttemptId, AttemptStatus.TimedOut)

            return RequestResponse.Ok();
        }
    }
}
