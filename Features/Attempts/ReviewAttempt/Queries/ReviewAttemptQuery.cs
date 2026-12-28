using exam_system.Features.Attempts.ReviewAttempt.Dtos;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.ReviewAttempt.Queries
{
    public record ReviewAttemptQuery(Guid AttemptId,Guid StudentId) : IRequest<RequestResponse<ReviewAttemptDto>>;
   
}
