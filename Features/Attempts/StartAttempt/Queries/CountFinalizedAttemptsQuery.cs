using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries
{
    public record CountFinalizedAttemptsQuery(Guid StudentId, Guid QuizId) : IRequest<int>;

}
