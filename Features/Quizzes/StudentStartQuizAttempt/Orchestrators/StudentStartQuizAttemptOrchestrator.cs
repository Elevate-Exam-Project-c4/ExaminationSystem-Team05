using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.StudentStartQuizAttempt.Orchestrators
{
    public sealed record StudentStartQuizAttemptOrchestrator : IRequest<RequestResponse>;
}
