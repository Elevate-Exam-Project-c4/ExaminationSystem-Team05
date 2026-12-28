using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Commands
{
    public record ScheduleAutoSubmitCommand(Guid AttemptId, DateTime Deadline) : IRequest;
}
