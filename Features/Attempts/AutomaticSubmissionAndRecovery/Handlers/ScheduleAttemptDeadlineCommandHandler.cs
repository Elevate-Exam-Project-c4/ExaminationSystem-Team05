using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;
using exam_system.Features.Shared;
using Hangfire;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers
{
    public sealed class ScheduleAttemptDeadlineCommandHandler
        : IRequestHandler<ScheduleAttemptDeadlineCommand, RequestResponse>
    {
        public Task<RequestResponse> Handle(
            ScheduleAttemptDeadlineCommand request,
            CancellationToken cancellationToken)
        {
            // The Deadline is stored in UTC, but EF returns it with Kind = Unspecified.
            var deadlineUtc = new DateTimeOffset(
                DateTime.SpecifyKind(request.Deadline, DateTimeKind.Utc));

            var attemptId = request.AttemptId;

            BackgroundJob.Schedule<AttemptDeadlineJob>(
                job => job.ExecuteAsync(attemptId, CancellationToken.None),
                deadlineUtc);

            return Task.FromResult(RequestResponse.Ok());
        }
    }
}
