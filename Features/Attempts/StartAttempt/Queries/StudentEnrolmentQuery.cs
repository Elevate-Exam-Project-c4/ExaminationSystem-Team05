using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries
{
    public sealed record StudentEnrolmentQuery(Guid StudentId, Guid DiplomaId) : IRequest<bool>;
}
