using exam_system.Features.Attempts.SubmitAttempt.DTO;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.SubmitAttempt.Queries
{
    public sealed record GetAttemptSubmissionSummaryQuery(
        Guid AttemptId,
        Guid StudentId) : IRequest<RequestResponse<AttemptSubmissionSummaryDto>>;
}
