using MediatR;
namespace exam_system.Features.Attempts.StartAttempt.Queries
{
    public record GetStudentIdForQuizAttemptQuery : IRequest<Guid?>;

}
