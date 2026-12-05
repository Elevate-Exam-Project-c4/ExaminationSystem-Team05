using exam_system.Features.Attempts.GetAttemptHistory.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.GetAttemptHistory.Queries
{
    public record GetMyAttemptHistoryQuery(Guid StudentId, int PageNumber, int PageSize) : IRequest<RequestResponse<PaginatedResult<AttemptHistoryDTO>>>;
    
}
