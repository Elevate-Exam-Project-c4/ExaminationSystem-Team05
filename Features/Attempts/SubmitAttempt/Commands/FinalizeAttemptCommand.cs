using exam_system.Common.Enums;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.SubmitAttempt.Commands
{
    public sealed record FinalizeAttemptCommand(
        Guid AttemptId,
        AttemptStatus FinalStatus) : IRequest<RequestResponse>;
}
