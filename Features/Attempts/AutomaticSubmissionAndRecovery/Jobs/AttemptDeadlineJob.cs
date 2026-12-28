using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using Hangfire;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs
{
    public class AttemptDeadlineJob
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AttemptDeadlineJob> _logger;

        public AttemptDeadlineJob(IMediator mediator, ILogger<AttemptDeadlineJob> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public async Task ExecuteAsync(Guid attemptId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new FinalizeExpiredAttemptOrchestrator(attemptId),
                cancellationToken);

            if (result.Success)
            {
               
                if (result.Data is { State: AttemptExpiryState.NotDue } notDue)
                {
                    var deadlineUtc = new DateTimeOffset(
                        DateTime.SpecifyKind(notDue.Deadline, DateTimeKind.Utc));

                    BackgroundJob.Schedule<AttemptDeadlineJob>(
                        job => job.ExecuteAsync(attemptId, CancellationToken.None),
                        deadlineUtc);
                }

                
                return;
            }

            if (result.StatusCode == 404)
            {
                _logger.LogWarning(
                    "Deadline job skipped: attempt {AttemptId} was not found or deleted.",
                    attemptId);
                return;
            }

            
            throw new InvalidOperationException(
                $"Finalizing attempt {attemptId} failed with status {result.StatusCode}.");
        }
    }
}
