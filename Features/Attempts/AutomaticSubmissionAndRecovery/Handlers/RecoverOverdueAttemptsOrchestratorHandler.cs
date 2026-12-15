using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers
{
    public sealed class RecoverOverdueAttemptsOrchestratorHandler
          : IRequestHandler<RecoverOverdueAttemptsOrchestrator, RequestResponse>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<RecoverOverdueAttemptsOrchestratorHandler> _logger;

        public RecoverOverdueAttemptsOrchestratorHandler(
            IMediator mediator,
            ILogger<RecoverOverdueAttemptsOrchestratorHandler> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public async Task<RequestResponse> Handle(
            RecoverOverdueAttemptsOrchestrator request,
            CancellationToken cancellationToken)
        {
            var overdueResult = await _mediator.Send(
                new GetOverAttemptsQuery(),
                cancellationToken);

            if (!overdueResult.Success)
                return RequestResponse.Fail(overdueResult.StatusCode, overdueResult.Errors);

            if (overdueResult.Data is null)
                return RequestResponse.Fail(500, new Dictionary<string, string[]>
                {
                    { "Recovery", new[] { "The overdue attempts list is missing." } }
                });

            if (overdueResult.Data.Count == 0)
                return RequestResponse.Ok();

            foreach (var attemptId in overdueResult.Data)
            {
                try
                {
                    var result = await _mediator.Send(
                        new FinalizeExpiredAttemptOrchestrator(attemptId),
                        cancellationToken);

                    if (!result.Success)
                    {
                        if (result.StatusCode == 404)
                        {
                            _logger.LogInformation(
                                "Skipped attempt {AttemptId} during recovery: not found or deleted.",
                                attemptId);
                        }
                        else
                        {
                            _logger.LogWarning(
                                "Recovery could not finalize attempt {AttemptId}. StatusCode: {StatusCode}",
                                attemptId,
                                result.StatusCode);
                        }
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(
                        ex,
                        "Failed to recover overdue attempt {AttemptId}. Continuing with remaining attempts.",
                        attemptId);
                }
            }

            return RequestResponse.Ok();
        }
    }
}
