using exam_system.Features.Attempts.StartAttempt.DTOs;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries
{
    public record GetActiveAttemptQuery(Guid StudentId, DateTime Now) : IRequest<ActiveAttemptDto?>;

}
