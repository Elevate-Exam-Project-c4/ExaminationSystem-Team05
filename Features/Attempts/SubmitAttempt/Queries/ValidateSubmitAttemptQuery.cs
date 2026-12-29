using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.SubmitAttempt.Queries
{
    public enum SubmitAttemptValidationState
    {
        CanSubmit = 0,
        Expired = 1,
        AlreadyClosed = 2
    }

    public sealed record ValidateSubmitAttemptQuery(
        Guid AttemptId,
        Guid StudentId) : IRequest<RequestResponse<SubmitAttemptValidationState>>;
}
