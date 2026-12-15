using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs
{
    public class OverdueAttemptsRecoveryJob
    {
        private readonly IMediator _mediator;

        public OverdueAttemptsRecoveryJob(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new RecoverOverdueAttemptsOrchestrator(),
                cancellationToken);
            if(!result.Success)
            {
                throw new InvalidOperationException(
                    $"Recovering overdue attempts failed with status {result.StatusCode}.");
            }
        }
    }
}
