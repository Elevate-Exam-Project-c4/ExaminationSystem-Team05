using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries
{
    public sealed record ValidateAttemptExpiredQuery(Guid AttemptId)
        : IRequest<RequestResponse<AttemptExpiryResult>>;

}
