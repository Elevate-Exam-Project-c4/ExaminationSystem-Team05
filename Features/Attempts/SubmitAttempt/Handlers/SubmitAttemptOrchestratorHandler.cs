using exam_system.Common.Enums;
using exam_system.Features.Attempts.SubmitAttempt.Commands;
using exam_system.Features.Attempts.SubmitAttempt.Orchestrators;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.SubmitAttempt.Handlers
{
    public sealed class SubmitAttemptOrchestratorHandler
        : IRequestHandler<SubmitAttemptOrchestrator, RequestResponse>
    {
        private readonly IMediator _mediator;

        public SubmitAttemptOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse> Handle(
            SubmitAttemptOrchestrator request,
            CancellationToken cancellationToken)
        {
            var validationResult = await _mediator.Send(
                new ValidateSubmitAttemptQuery(request.AttemptId, request.StudentId),
                cancellationToken);

            if (!validationResult.Success)
                return RequestResponse.Fail(validationResult.StatusCode, validationResult.Errors);

            return validationResult.Data switch
            {
                SubmitAttemptValidationState.AlreadyClosed => RequestResponse.Ok(),
                SubmitAttemptValidationState.CanSubmit => await _mediator.Send(
                    new FinalizeAttemptCommand(request.AttemptId, AttemptStatus.Submitted),
                    cancellationToken),
                SubmitAttemptValidationState.Expired => await _mediator.Send(
                    new FinalizeAttemptCommand(request.AttemptId, AttemptStatus.TimedOut),
                    cancellationToken),
                _ => RequestResponse.Fail(400)
            };
        }
    }
}
