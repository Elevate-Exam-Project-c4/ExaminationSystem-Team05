using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands
{
    public sealed record ScheduleAttemptDeadlineCommand(Guid AttemptId, DateTime Deadline)
         : IRequest<RequestResponse>;
}
