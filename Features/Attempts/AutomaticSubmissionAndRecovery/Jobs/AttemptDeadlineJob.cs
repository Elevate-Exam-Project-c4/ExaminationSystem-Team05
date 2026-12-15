using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs
{
    public class AttemptDeadlineJob
    {
        private readonly IMediator _mediator;

        public AttemptDeadlineJob(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task ExecuteAsync(Guid attemptId, CancellationToken cancellationToken)
        {
            await _mediator.Send(
                new FinalizeExpiredAttemptOrchestrator(attemptId),
                cancellationToken);
        }
    }
}
